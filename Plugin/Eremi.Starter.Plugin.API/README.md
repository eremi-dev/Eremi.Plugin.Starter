# 🛠️ Eremi.Starter.Plugin.API

The **server half** of the plugin: its rules, permissions and data. Offline it runs inside Eremi on the user's device;
online it runs on the Eremi server for the whole team. The same code does both — only this half decides what is allowed
and what gets stored.

## 📁 What's inside

| File | What it does |
|---|---|
| `Plugin.cs` | the entry point: permissions, settings, the database, the services and the operations |
| `Services/Tools/Starter/GetTextValue.cs` · `SetTextValue.cs` | the two operations the tool page calls |
| `Services/Infrastructure/Data/DbContext.cs` | the database model (`WorkspaceDbContext` and its one table) |
| `Services/Infrastructure/Data/DataService.cs` | the one data-access path, the same for SQLite and PostgreSQL |
| `Services/Infrastructure/Initialization/PluginInitializer.cs` | the plugin's set-up hook: a first read, so its table is ready |
| `Migrations/` | **one** migration that works on both databases |
| `Services/Infrastructure/Data/DbContextFactory.cs` | only for the `dotnet ef` tool at design time |

## 💡 Good to know

- **Eremi picks the database** — SQLite offline, PostgreSQL online. The plugin only names its `DbContext`
  (`AddWorkspacePluginDbContext<>()`); it never looks at the provider or a connection string.
- Every operation **checks the permission first** (`IWorkspacePluginPermissionGuard`); the GUI only hides what this
  half would refuse anyway.
- Eremi's packages arrive through `Eremi.Plugin.API.Pack` from nuget.org; the contract comes from the DTO project.

## 🧱 Add a feature

1. Describe the request and response in the DTO project.
2. Extend the entity and the `DbContext` (no database-specific column types).
3. Add **one** migration with `dotnet ef migrations add <Name>` and check it in.
4. Write the operation handler and check the permission first.

## ▶️ Try it

You start from the GUI project (F5 or `dotnet run --project Plugin/Eremi.Starter.Plugin.GUI`) — that builds this
project too. An **offline** workspace runs it straight from `bin/`. For an **online** workspace, use the local test
server: a real Eremi server never runs a development build. See the [repository README](../../README.md).
