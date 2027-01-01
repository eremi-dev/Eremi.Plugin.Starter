# 🖥️ Eremi.Starter.Plugin.GUI

The **client half** of the plugin: everything people see and touch. It runs on every device — desktop, phone and in the
browser — and talks to the server half only through the operations in the shared contract.

## 📁 What's inside

| File | What it does |
|---|---|
| `Plugin.cs` | the entry point: texts, services and the admin-lockable settings, then `PluginCatalog.Register` |
| `Presentation/PluginCatalog.cs` | registers everything you can open: the tool, its settings page, the dashboard tile, the menu colour |
| `Presentation/Tools/ToolView.axaml(.cs)` | the tool page: load a text, edit it, save it |
| `Presentation/Settings/SettingsView.axaml(.cs)` | the settings page |
| `Presentation/Dashboard/DashboardView.axaml(.cs)` | the dashboard tile with the live character count |
| `Services/BackendClient.cs` | calls the server half (typed operation calls, no hand-written HTTP) |
| `Services/DashboardState.cs` | shares the current text between the tool page and the tile |
| `Localization/Strings.csv` | every visible text, English and German |
| `Assets/Glyph/plugin.svg` | the icon in the menu |
| `Properties/launchSettings.json` | the start profile *Eremi* for Visual Studio and Rider |

## 💡 Good to know

- Views derive from `EremiPluginView`, which brings localized text (`L(key, fallback)`), live language switching and
  access to Eremi's services (`Resolve<T>()`) — no boilerplate of your own.
- Colours and sizes come from the Eremi theme, so the plugin follows whatever theme the user picks.
- Eremi's packages arrive through `Eremi.Plugin.GUI.Pack` from nuget.org; the contract comes from the DTO project.

## ▶️ Run it

Make this project the startup project and press F5 (profile *Eremi*), or run
`dotnet run --project Plugin/Eremi.Starter.Plugin.GUI` from the repository root. That builds both halves, checks your
Eremi and starts it with the plugin — see the [repository README](../../README.md).
