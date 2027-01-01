# Rename the template to your plugin

Turns the copy of the template into a plugin of its own. Run it once, right after the first-run questions
([`first-run.md`](first-run.md)), on a clean working tree, so the whole rename is one reviewable change.

## Names to settle first

| Name | Template value | Example | Option of `tools/rename.cs` | Rule |
|---|---|---|---|---|
| Namespace / project prefix | `Eremi.Starter` | `Contoso.VisitPlanner` | `--prefix` | `<Company>.<Plugin>`; **never** start with `Eremi.` — that prefix belongs to Eremi's own plugins |
| Plugin id / folder name | `plugin-starter` | `visit-planner` | `--id` | kebab case, unique, stable forever |
| Display name | `Plugin Starter` | `Visit Planner` | `--name` | shown in Eremi and the store |
| Repository name | `Eremi.Plugin.Starter` | `Contoso.VisitPlanner` | `--repo` | default: the prefix |
| Contract class | `StarterContract` | `VisitPlannerContract` | `--contract` | default: `<Plugin>Contract` |
| String key prefix | `PluginStarter` | `VisitPlanner` | `--keys` | default: `<Plugin>`; keys are `<Plugin>_<Area>_<Name>` |
| Permission prefix | `plugin.starter` | `contoso.visit-planner` | `--permissions` | default: `<company>.<id>`; keys are `<prefix>.<area>.<right>` |
| Plugin GUID | `b7e4d2a1-…` in `plugin.json` | a **new** GUID | (always) | identifies the plugin forever |

Project names keep their endings `.Plugin.DTO/.API/.GUI/.Pack` — Eremi finds the plugin by the file name ending
`.Plugin.GUI.dll`.

## 1. Run the rename tool

From the repository root, with the names from the brief:

```bash
dotnet run tools/rename.cs -- --prefix Contoso.VisitPlanner --id visit-planner --name "Visit Planner"
```

Add `--dry-run` first to see every replacement and rename without changing anything. The tool:

- replaces the template's names in every text file, longest first, and keeps each file's encoding and line endings;
- renames the project folders, `.csproj` files, the solution and the contract file — also when VS Code or another IDE
  has the folder open (it copies and tells you which old folder to delete after closing the editor);
- deletes the old build output, so Eremi never finds the template's assemblies next to the new ones;
- writes a **new `guid`** into `plugin.json`;
- renames the git remote `origin` to `template` when it still points at the Eremi template (nothing gets pushed there by
  accident; template updates stay one fetch away — [`update-from-template.md`](update-from-template.md));
- records the template and its commit in `PLUGIN-BRIEF.md`;
- runs `dotnet format` on the renamed solution (the new prefix sorts the `using` lines differently);
- lists every line that still says "Starter".

It refuses to run on uncommitted changes to tracked files (`--force` overrides) and on a repository that was renamed
already.

## 2. What is left to do by hand

1. **Remaining names:** go through the tool's list of lines that still say "Starter" and decide case by case — the demo
   tool's folder `Services/Tools/Starter/` and its namespace, the demo permissions' display names, the German column of
   `Localization/Strings.csv` (`Plugin-Starter`), comments. Lines in `agents/` that name the other templates stay.
2. **Version:** set `"version"` in `plugin.json` to the first version (default `1.0.0`) and `EremiPluginVersionMode` in
   `Plugin/Directory.Build.props` as the brief says (*Identity → Version*): `manual` or `git`. With `git`, the version
   in `plugin.json` is only the fallback for builds without git.
3. **Store and docs:** update `store/store.json`, `store/description.md` and the titles in `docs/` — or delete `docs/` and
   `store/` if the user wants them later.
4. **Strings:** the display texts in `Localization/Strings.csv` (both language columns).
5. **Migration:** the example migration creates the template's table. If the data model changes anyway, delete
   `Migrations/` and create a fresh initial migration for the real tables ([`database.md`](database.md)); otherwise keep it.
6. **README.md:** replace the template description with a short one for the new plugin.
7. **Repository files:** `CONTRIBUTING.md`, `SECURITY.md`, `SUPPORT.md`, `CODE_OF_CONDUCT.md`, `.github/CODEOWNERS`,
   `.github/ISSUE_TEMPLATE/` and `.github/PULL_REQUEST_TEMPLATE.md` describe the template repository. Ask the user
   whether to adapt them for the plugin's own repository or delete them. Their links now point to
   `github.com/eremi-dev/<repository name>` (the tool lists them; `--owner <account>` sets the owner right away) — fix
   the owner to the user's account or organisation, and keep links to eremi.org (those are about Eremi itself).
   Keep `.github/workflows/`, then check: the branches in `ci.yml`, `codeql.yml` and `.github/dependabot.yml`
   (`target-branch: dev`) exist in the new repository — use its default branch otherwise, or Dependabot reports a
   configuration error; `allow-licenses` of the dependency review in `ci.yml` matches the licences the plugin may depend
   on; `scorecard.yml` publishes a score only for a public repository — delete it for a private one.
8. **Own repository:** when the user has one, `git remote add origin <url>`; never push to the `template` remote.

## Check

- `git grep -n -i "starter"` shows nothing unintended.
- `dotnet build Plugin/<Prefix>.Plugin.sln` succeeds without warnings, and
  `dotnet format Plugin/<Prefix>.Plugin.sln --verify-no-changes` passes.
- Run the plugin in Eremi (see AGENTS.md section 5): it appears with the new name; settings and tool open.
