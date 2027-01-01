# The worked example 🔍

The template ships one complete feature: a **single text value stored per workspace**, with a *get* and a *set*
operation. Small as it is, it exercises the whole plugin stack — DTO, API, database, permissions, migration and
GUI. Follow it once and you have seen every seam you will ever touch.

The data flows in a straight line:

> **GUI** → typed operation client → **API handler** → data service (permission + DB) → **workspace database**

## 1 — The contract (DTO) 📜

Everything shared between GUI and API lives in `*.Plugin.DTO`, free of UI and database code.

`DTO/Contract/StarterContract.cs` is the single source of stable identifiers:

```csharp
public const string PluginId = "plugin-starter";
public const string GetTextValueOperation = "get-text-value";
public const string SetTextValueOperation = "set-text-value";
public const string ToolReadPermission  = SecurityPrefix + ".tool.read";
public const string ToolWritePermission = SecurityPrefix + ".tool.write";
```

The request/response types are plain records:

- `DTO/Requests/GetTextValueRequest.cs` → `GetTextValueRequest(string ActorUserName)`
- `DTO/Requests/SetTextValueRequest.cs` → `SetTextValueRequest(string ActorUserName, string Value)`
- `DTO/Models/PluginTextValueDto.cs` → `PluginTextValueDto(string Value)`

> [!NOTE]
> Wire DTOs keep their suffix (`…Request` / `…Response` / `…Dto`) so call sites read clearly. Handlers and
> services drop redundant suffixes — the folder plus the interface already say what they are.

### The verb vocabulary

Operations use a fixed set of verbs so every plugin reads the same way. The handler class, wire op name and
request type all share the verb:

| Verb | Meaning | Example op name |
|---|---|---|
| `Get` | read one item | `get-text-value` |
| `List` | read many | `list-text-values` |
| `Insert` | create | `insert-text-value` |
| `Set` | update / upsert | `set-text-value` |
| `Delete` | remove | `delete-text-value` |

## 2 — The operation handlers (API) ⚙️

Each operation is a thin handler in `API/Services/Tools/Starter/` implementing `IWorkspacePluginOperationHandler`.
It only deserializes the payload and delegates — no business logic:

```csharp
public sealed class GetTextValue(IPluginTextValueService service) : IWorkspacePluginOperationHandler
{
    public string PluginId  => StarterContract.PluginId;
    public string Operation => StarterContract.GetTextValueOperation;

    public async Task<JsonElement?> HandleAsync(JsonElement payload, CancellationToken ct = default)
    {
        var request = payload.Deserialize<GetTextValueRequest>()
            ?? throw new WorkspacePluginOperationException(
                WorkspacePluginOperationErrorCode.InvalidPayload, "Plugin payload could not be deserialized.");
        return JsonSerializer.SerializeToElement(await service.GetTextValueAsync(request, ct));
    }
}
```

> [!TIP]
> Handlers are **transport-agnostic**. The exact same class runs offline (in-process against SQLite) and online
> (dispatched server-side after an HTTP call). Never assume a local file path or an HTTP context.

## 3 — Permission + persistence (API) 🛡️

The real work sits in `API/Services/Infrastructure/Data/DataService.cs`, which implements the shared
`IPluginTextValueService`. Two host seams do the heavy lifting:

- **Permission guard** — `IWorkspacePluginPermissionGuard.EnsureAsync(...)` runs *before* any read or write.
  Enforced the same way online and offline.
- **Migrator** — `WorkspacePluginDatabaseMigrator<T>.EnsureMigratedAsync(...)` ensures the schema exists.

```csharp
public async Task SetTextValueAsync(SetTextValueRequest request, CancellationToken ct = default)
{
    await permissionGuard.EnsureAsync(request.ActorUserName, StarterContract.ToolWritePermission, ct);
    await migrator.EnsureMigratedAsync(ct);

    var entry = await dbContext.TextValues.FirstOrDefaultAsync(x => x.EntryKey == StarterContract.Key, ct)
                ?? dbContext.TextValues.Add(new PluginTextValueEntity { EntryKey = StarterContract.Key }).Entity;
    entry.Value = request.Value ?? string.Empty;
    entry.UpdatedAtUtc = DateTime.UtcNow;
    await dbContext.SaveChangesAsync(ct);
}
```

> [!WARNING]
> Do the permission check **first**, before touching data. It is your only line of defence on sensitive
> operations — and the host cannot add it for you.

### One database, one migration

The host — not the plugin — picks the provider. `Plugin.cs` registers the context with the pack helper:

```csharp
services.AddWorkspacePluginDbContext<WorkspaceDbContext>();
```

That selects **SQLite (offline)** or **PostgreSQL (online)** automatically. So:

- `WorkspaceDbContext` maps `PluginTextValueEntity` to the `PluginTextValues` table with **no** provider-specific
  column types.
- The single migration `Migrations/InitialPluginStarterSchema.cs` uses `CreateTable(...)` (never raw `.Sql`) and
  carries **both** value-generation annotations on the key column (`Sqlite:Autoincrement` +
  `Npgsql:ValueGenerationStrategy`), so it applies unchanged to either database.

> [!DANGER]
> Never branch on the provider, parse a connection string or open a raw connection in a plugin. One neutral EF
> path is the contract; breaking it breaks online or offline silently.

## 4 — The GUI call 🖥️

The view never serializes anything by hand. `GUI/Services/BackendClient.cs` wraps the typed pack helper
`IWorkspacePluginOperationClient.InvokeAsync`:

```csharp
public async Task<string> GetTextValueAsync(CancellationToken ct = default)
{
    var dto = await operationClient.InvokeAsync<GetTextValueRequest, PluginTextValueDto>(
        StarterContract.PluginId, StarterContract.GetTextValueOperation, new GetTextValueRequest(Actor()), ct);
    return dto?.Value ?? string.Empty;
}
```

`Presentation/Tools/ToolView.cs` (a `EremiPluginView`) calls that on load and on save, and mirrors the value
into the dashboard tile. It resolves host services with `Resolve<T>()` and localizes every label with
`L(key, fallback)` — no manual language plumbing.

## The full round trip 🔁

1. `ToolView` calls `BackendClient.SetTextValueAsync("hello")`.
2. `InvokeAsync` routes it — in-process offline, or over HTTP to the Eremi server online.
3. The `SetTextValue` handler deserializes the request and calls the data service.
4. The data service checks the write permission, ensures the schema, upserts the row.
5. On the next `GetTextValueAsync` the value comes back and lands in the tool and the dashboard.

Same code, both transports. That is the pattern every Eremi plugin follows.

## Where to next 🧭

- **[Extending the template](extending.md)** — add your own operation, tool, settings page or string.
- **[Getting started](README.md)** — the project anatomy and the pack-only rule, if you skipped ahead.
