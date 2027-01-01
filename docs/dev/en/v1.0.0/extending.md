# Extending the template 🧩

Once the [worked example](example.md) makes sense, you extend the plugin by repeating the same patterns.
Each task below has a matching **guide** in the repository's `agents/` folder that walks you (or your coding agent)
through it step by step — this page is the map, the guides are the turn-by-turn directions.

## Add a UI surface (tool / settings / dashboard) 🖥️

A tool page, a settings page and a dashboard tile are all registered the same way, in
`GUI/Presentation/PluginCatalog.cs`:

- `AddToolView<T>(...)` — a sidebar tool.
- `AddSettingsView<T>(...)` — a page under **Settings › Tools**.
- `AddDashboardView<T>(...)` — a dashboard tile.

Each view derives from `EremiPluginView`, each registration needs a **stable id** and a `TitleResourceKey`, and
order values go up in steps of `10`.

> [!TIP]
> Guide **`agents/add-view.md`** — adds the Avalonia view plus its catalog registration with a localized title and a
> stable id.

## Add a backend operation ⚙️

A new operation is the full DTO → API → GUI chain from the worked example:

1. Add the request/response records in `*.Plugin.DTO` and the op name + permission key to `StarterContract`.
2. Add a handler in `API/Services/Tools/<Tool>/` and register it in `Plugin.cs`.
3. Add the data-service method with its permission check.
4. Call it from the GUI via `IWorkspacePluginOperationClient.InvokeAsync`.

Stick to the verb vocabulary (`Get`/`List`/`Insert`/`Set`/`Delete`) so the op name, handler and request all
share one verb.

> [!TIP]
> Guide **`agents/add-operation.md`** — scaffolds the whole end-to-end operation, including the permission key.

> [!WARNING]
> Changing the database? Add a **new EF migration** — keep it provider-neutral (`CreateTable`, both value-gen
> annotations, no raw SQL) so it still runs on SQLite and PostgreSQL alike. Scaffold with the design-time
> `DbContextFactory` in the API project.

## Add a localized string 🌍

Every visible text lives in `GUI/Localization/Strings.csv` (UTF-8, real umlauts) and is read with
`L("Key", "English fallback")`. Never hard-code UI text. Use stable `Plugin<Name>_<Area>_<Name>` keys, and give
every language column a value.

> [!TIP]
> Guide **`agents/localization.md`** — the `Strings.csv` format and the `L(key, fallback)` lookup, plus the naming
> convention.

## The golden rules 📏

Keep these and your plugin stays clean, portable and reviewable:

- **Pack-only** — never `ProjectReference` Eremi host source; the two packs are the whole contract.
- **Boundaries** — DTO has no UI/DB, GUI has no DB/SQL/permission decisions, API owns data and permissions.
- **One neutral DB path** — never branch on the provider; one migration for both databases.
- **Permissions first** — guard sensitive operations in the API before touching data.
- **Everything localized** — no visible string outside `Strings.csv`.

> [!NOTE]
> When you change structure or a flow, update the affected project `README.md` **and** the plugin's `AGENTS.md`
> in the same step, with real path/type pointers. The docs are part of the code.

## Where to next 🧭

- **[Getting started](README.md)** — clone, rename, the pack-only rule, standalone build.
- **[The worked example](example.md)** — the text-value feature traced through all four projects.
