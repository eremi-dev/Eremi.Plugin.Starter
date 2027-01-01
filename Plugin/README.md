# 🧩 The plugin's projects

This folder is the plugin itself — open `Eremi.Starter.Plugin.sln` in your IDE, or press F5 in VS Code from the
repository root. Eremi loads the development build from here (see the [repository README](../README.md)).

| Project | Runs | What it holds |
|---|---|---|
| [`Eremi.Starter.Plugin.GUI`](Eremi.Starter.Plugin.GUI/README.md) | 🖥️ on every device | the screens: tool page, settings page, dashboard tile, texts, icon |
| [`Eremi.Starter.Plugin.API`](Eremi.Starter.Plugin.API/README.md) | 🛠️ offline on the device, online on the server | rules, permissions, database, migration |
| [`Eremi.Starter.Plugin.DTO`](Eremi.Starter.Plugin.DTO/README.md) | 📄 in both | the contract the two halves share |
| [`Eremi.Starter.Plugin.Pack`](Eremi.Starter.Plugin.Pack/README.md) | 📦 at build time | identity (`plugin.json`) and the installable package |

```text
GUI ──► DTO ◄── API        the GUI and the API never reference each other
```

`Directory.Build.props` holds the settings all four share, among them `EremiPluginName` (the plugin's folder name) and
`EremiPluginVersionMode` (the version from `plugin.json` or from git tags). A Release build writes the installable package
to `Pack/plugin-starter.zip`; `-t:PackagePlugin` on the Pack project also copies it as `plugin-starter-<version>.zip` into your
Downloads folder ([`Eremi.Starter.Plugin.Pack`](Eremi.Starter.Plugin.Pack/README.md)).
