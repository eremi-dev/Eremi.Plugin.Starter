# Getting started 🚀

Welcome to the **Eremi Plugin Starter** — the official template for building your own Eremi plugin.
It ships one small, complete feature (a text value you can save and read per workspace) so you can see every
moving part wired up correctly, then swap in your own logic. This page gets you from *clone* to *first build*.

> [!TIP]
> The whole template is deliberately tiny. Read it top to bottom once — it is faster than any tutorial, because
> every file here is a real, working example of the pattern you will copy.

## Clone and rename 📦

1. Clone this repository on its own (it is a standalone git repo, not a folder inside the Eremi app).
2. Pick your plugin name and replace `Starter` throughout — the four project names, their root namespaces,
   folder names and the `StarterContract` constants.
3. Give your plugin a **new, permanent GUID** in `Plugin/Eremi.Starter.Plugin.Pack/plugin.json`. The GUID is
   the plugin's stable identity across versions — generate it once and never change it.

> [!NOTE]
> Namespaces mirror the folder structure (analyzer `IDE0130`): a type in `Services/Tools/Starter/` lives in
> `…API.Services.Tools.Starter`. Keep that rule when you rename — no flat catch-all namespace.

## The pack-only rule 🔒

Your plugin talks to the Eremi host **only** through two NuGet packs:

| Pack | Referenced in | Gives you |
|---|---|---|
| `Eremi.Plugin.API.Pack` | `*.Plugin.API` | backend seams: operation handlers, permission guard, DB context helper, migrator |
| `Eremi.Plugin.GUI.Pack` | `*.Plugin.GUI` | UI seams: `EremiPluginView`, `Eremi*` controls, the typed operation client |

Both are referenced at exactly one version, `EremiPacksVersion` in `Plugin/Directory.Build.props`; it also decides the oldest Eremi the plugin runs in, so raise it on purpose. **Never** add a `ProjectReference` to Eremi host source — the packs
are the entire contract. That is what lets an external developer build this plugin without Eremi's source code.

> [!NOTE]
> The packs contain compiled Eremi assemblies and come from **nuget.org** like every other package — no extra feed,
> account or token. For their licence, see the package licence on nuget.org.

## Build standalone 🛠️

From the repository root:

```bash
dotnet build Plugin/Eremi.Starter.Plugin.sln -c Debug
```

A clean clone builds with **zero** errors. If you build a real release, use
`-c Release` so all plugin assemblies are produced for packaging.

## The four projects 🧱

A Eremi plugin is four projects, each with one job. Keep the boundaries and you keep the plugin maintainable.

| Project | Role | What goes here | What must **not** go here |
|---|---|---|---|
| `*.Plugin.DTO` | wire contracts | plugin id, operation names, permission keys, request/response records, shared interfaces | Avalonia, EF Core, SQL, IO, DI |
| `*.Plugin.API` | backend | operation handlers, data access, permission checks, EF Core migrations | Avalonia, UI, hard-coded provider choices |
| `*.Plugin.GUI` | Avalonia UI | views (`EremiPluginView`), catalog registration, localization, typed backend calls | DB access, SQL, permission decisions |
| `*.Plugin.Pack` | release marker | `plugin.json`, optional `store/` assets | feature logic |

> [!TIP]
> A quick sniff test: if a file imports both `Avalonia.*` and `Microsoft.EntityFrameworkCore`, it is in the
> wrong project. UI and data never live together.

## Where to next 🧭

- **[The worked example](example.md)** — follow the text-value feature end-to-end through all four
  projects. This is the fastest way to learn the whole flow.
- **[Extending the template](extending.md)** — add your own tool, operation, settings page or localized string,
  each with a pointer to the matching step-by-step guide in `agents/`.
