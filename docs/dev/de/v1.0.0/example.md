# Das durchgearbeitete Beispiel 🔍

Die Vorlage liefert eine vollständige Funktion: einen **pro Workspace gespeicherten Textwert**, mit einer
*Get*- und einer *Set*-Operation. So klein sie ist, durchläuft sie den ganzen Plugin-Stack — DTO, API, Datenbank,
Berechtigungen, Migration und GUI. Verfolge sie einmal, und du hast jede Nahtstelle gesehen, die du je anfassen
wirst.

Die Daten fließen in einer geraden Linie:

> **GUI** → typisierter Operation-Client → **API-Handler** → Data-Service (Permission + DB) → **Workspace-Datenbank**

## 1 — Der Contract (DTO) 📜

Alles Geteilte zwischen GUI und API liegt in `*.Plugin.DTO`, frei von UI- und Datenbank-Code.

`DTO/Contract/StarterContract.cs` ist die einzige Quelle stabiler Bezeichner:

```csharp
public const string PluginId = "plugin-starter";
public const string GetTextValueOperation = "get-text-value";
public const string SetTextValueOperation = "set-text-value";
public const string ToolReadPermission  = SecurityPrefix + ".tool.read";
public const string ToolWritePermission = SecurityPrefix + ".tool.write";
```

Die Request/Response-Typen sind schlichte Records:

- `DTO/Requests/GetTextValueRequest.cs` → `GetTextValueRequest(string ActorUserName)`
- `DTO/Requests/SetTextValueRequest.cs` → `SetTextValueRequest(string ActorUserName, string Value)`
- `DTO/Models/PluginTextValueDto.cs` → `PluginTextValueDto(string Value)`

> [!NOTE]
> Wire-DTOs behalten ihren Suffix (`…Request` / `…Response` / `…Dto`), damit Aufrufstellen klar lesbar sind.
> Handler und Services lassen redundante Suffixe weg — Ordner und Interface sagen bereits, was sie sind.

### Das Verb-Vokabular

Operationen nutzen einen festen Satz Verben, damit jedes Plugin gleich liest. Handler-Klasse, Wire-Op-Name und
Request-Typ teilen sich das Verb:

| Verb | Bedeutung | Beispiel-Op-Name |
|---|---|---|
| `Get` | ein Element lesen | `get-text-value` |
| `List` | viele lesen | `list-text-values` |
| `Insert` | anlegen | `insert-text-value` |
| `Set` | aktualisieren / upsert | `set-text-value` |
| `Delete` | entfernen | `delete-text-value` |

## 2 — Die Operation-Handler (API) ⚙️

Jede Operation ist ein schlanker Handler in `API/Services/Tools/Starter/`, der `IWorkspacePluginOperationHandler`
implementiert. Er deserialisiert nur die Payload und delegiert — keine Fachlogik:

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
> Handler sind **transport-agnostisch**. Genau dieselbe Klasse läuft offline (in-process gegen SQLite) und online
> (serverseitig nach einem HTTP-Aufruf dispatcht). Setze nie einen lokalen Dateipfad oder HTTP-Kontext voraus.

## 3 — Permission + Persistenz (API) 🛡️

Die eigentliche Arbeit sitzt in `API/Services/Infrastructure/Data/DataService.cs`, der das geteilte
`IPluginTextValueService` implementiert. Zwei Host-Nahtstellen tragen die Last:

- **Permission-Guard** — `IWorkspacePluginPermissionGuard.EnsureAsync(...)` läuft *vor* jedem Lesen oder
  Schreiben. Online wie offline gleich erzwungen.
- **Migrator** — `WorkspacePluginDatabaseMigrator<T>.EnsureMigratedAsync(...)` stellt das Schema sicher.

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
> Führe den Permission-Check **zuerst** aus, bevor du Daten anfasst. Er ist deine einzige Verteidigungslinie bei
> sensiblen Operationen — und der Host kann ihn nicht für dich ergänzen.

### Eine Datenbank, eine Migration

Der Host — nicht das Plugin — wählt den Provider. `Plugin.cs` registriert den Context mit dem Pack-Helper:

```csharp
services.AddWorkspacePluginDbContext<WorkspaceDbContext>();
```

Das wählt automatisch **SQLite (offline)** oder **PostgreSQL (online)**. Deshalb:

- `WorkspaceDbContext` mappt `PluginTextValueEntity` auf die Tabelle `PluginTextValues` **ohne**
  provider-spezifische Spaltentypen.
- Die einzige Migration `Migrations/InitialPluginStarterSchema.cs` nutzt `CreateTable(...)` (nie rohes `.Sql`) und
  trägt **beide** Value-Generation-Annotationen auf der Key-Spalte (`Sqlite:Autoincrement` +
  `Npgsql:ValueGenerationStrategy`), sodass sie unverändert auf beide Datenbanken passt.

> [!DANGER]
> Verzweige in einem Plugin nie nach dem Provider, parse keinen Connection-String und öffne keine rohe
> Verbindung. Ein neutraler EF-Pfad ist der Contract; ihn zu brechen zerstört online oder offline still.

## 4 — Der GUI-Aufruf 🖥️

Die View serialisiert nichts von Hand. `GUI/Services/BackendClient.cs` kapselt den typisierten Pack-Helper
`IWorkspacePluginOperationClient.InvokeAsync`:

```csharp
public async Task<string> GetTextValueAsync(CancellationToken ct = default)
{
    var dto = await operationClient.InvokeAsync<GetTextValueRequest, PluginTextValueDto>(
        StarterContract.PluginId, StarterContract.GetTextValueOperation, new GetTextValueRequest(Actor()), ct);
    return dto?.Value ?? string.Empty;
}
```

`Presentation/Tools/ToolView.cs` (ein `EremiPluginView`) ruft das beim Laden und beim Speichern und spiegelt den
Wert in die Dashboard-Kachel. Host-Services löst es mit `Resolve<T>()` auf, jedes Label lokalisiert es mit
`L(key, fallback)` — keine manuelle Sprach-Verdrahtung.

## Der ganze Rundlauf 🔁

1. `ToolView` ruft `BackendClient.SetTextValueAsync("hello")`.
2. `InvokeAsync` routet es — offline in-process, online per HTTP an den Eremi-Server.
3. Der `SetTextValue`-Handler deserialisiert den Request und ruft den Data-Service.
4. Der Data-Service prüft die Schreib-Berechtigung, stellt das Schema sicher, upsertet die Zeile.
5. Beim nächsten `GetTextValueAsync` kommt der Wert zurück und landet im Tool und im Dashboard.

Derselbe Code, beide Transporte. Genau diesem Muster folgt jedes Eremi-Plugin.

## Wie es weitergeht 🧭

- **[Die Vorlage erweitern](extending.md)** — füge deine eigene Operation, ein Tool, eine Einstellungsseite oder
  einen Text hinzu.
- **[Erste Schritte](README.md)** — die Projekt-Anatomie und die Pack-only-Regel, falls du vorgesprungen bist.
