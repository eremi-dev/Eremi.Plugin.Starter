# 📄 Eremi.Starter.Plugin.DTO

The **contract** between the two halves: what the GUI may ask for and what the server half answers. Both halves
reference this project, so they always agree. It holds plain data only — no screens, no database, no logic.

## 📁 What's inside

| Folder | What it holds |
|---|---|
| `Contract/StarterContract.cs` | the plugin id, the operation names, the permission and setting keys |
| `Models/` | shared records, such as `PluginTextValueDto` |
| `Requests/` | one request per operation, named after its verb: `GetTextValueRequest`, `SetTextValueRequest` |
| `Services/` | the service interface the server half implements |

## 💡 Good to know

- `StarterContract.PluginId` (`plugin-starter`) must match `pluginId` in `plugin.json`.
- Operations use a small set of verbs: `Get` (one), `List` (many), `Insert` (create), `Set` (update), `Delete`
  (remove). Operation names are kebab case, for example `get-text-value`.
- Start every new feature here: define the request and response first, then the server half and the screen.
