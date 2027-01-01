# Die Vorlage erweitern 🧩

Sobald das [durchgearbeitete Beispiel](example.md) sitzt, erweiterst du das Plugin, indem du dieselben
Muster wiederholst. Zu jeder Aufgabe unten gibt es eine passende **Anleitung** im Ordner `agents/` des Repos, die dich (oder deinen
Coding-Agenten) Schritt für Schritt führt — diese Seite ist die Karte, die Anleitungen sind die Abbiegehinweise.

## Eine UI-Fläche hinzufügen (Tool / Settings / Dashboard) 🖥️

Eine Tool-Seite, eine Einstellungsseite und eine Dashboard-Kachel werden alle gleich registriert, in
`GUI/Presentation/PluginCatalog.cs`:

- `AddToolView<T>(...)` — ein Sidebar-Tool.
- `AddSettingsView<T>(...)` — eine Seite unter **Einstellungen › Tools**.
- `AddDashboardView<T>(...)` — eine Dashboard-Kachel.

Jede View leitet von `EremiPluginView` ab, jede Registrierung braucht eine **stabile ID** und einen
`TitleResourceKey`, und Order-Werte steigen in Schritten von `10`.

> [!TIP]
> Anleitung **`agents/add-view.md`** — legt die Avalonia-View plus ihre Catalog-Registrierung mit lokalisiertem Titel und
> stabiler ID an.

## Eine Backend-Operation hinzufügen ⚙️

Eine neue Operation ist die volle DTO → API → GUI-Kette aus dem durchgearbeiteten Beispiel:

1. Lege die Request/Response-Records in `*.Plugin.DTO` an und ergänze Op-Name + Permission-Key in
   `StarterContract`.
2. Lege einen Handler in `API/Services/Tools/<Tool>/` an und registriere ihn in `Plugin.cs`.
3. Ergänze die Data-Service-Methode mit ihrem Permission-Check.
4. Rufe sie aus der GUI über `IWorkspacePluginOperationClient.InvokeAsync` auf.

Bleib beim Verb-Vokabular (`Get`/`List`/`Insert`/`Set`/`Delete`), damit Op-Name, Handler und Request ein Verb
teilen.

> [!TIP]
> Anleitung **`agents/add-operation.md`** — scaffoldet die ganze Ende-zu-Ende-Operation inklusive Permission-Key.

> [!WARNING]
> Änderst du die Datenbank? Füge eine **neue EF-Migration** hinzu — halte sie provider-neutral (`CreateTable`,
> beide Value-Gen-Annotationen, kein rohes SQL), damit sie weiterhin auf SQLite und PostgreSQL läuft. Scaffolde
> mit der Design-Time-`DbContextFactory` im API-Projekt.

## Einen lokalisierten Text hinzufügen 🌍

Jeder sichtbare Text lebt in `GUI/Localization/Strings.csv` (UTF-8, echte Umlaute) und wird mit
`L("Key", "Englischer Fallback")` gelesen. Hardcode nie UI-Text. Nutze stabile Schlüssel
`Plugin<Name>_<Bereich>_<Name>` und gib jeder Sprachspalte einen Wert.

> [!TIP]
> Anleitung **`agents/localization.md`** — das `Strings.csv`-Format und der `L(key, fallback)`-Lookup samt
> Namenskonvention.

## Die goldenen Regeln 📏

Halte sie ein, und dein Plugin bleibt sauber, portabel und reviewbar:

- **Pack-only** — referenziere nie Eremi-Host-Quellcode per `ProjectReference`; die zwei Packs sind der ganze
  Contract.
- **Grenzen** — DTO hat kein UI/DB, GUI hat kein DB/SQL/Permission-Entscheidungen, API besitzt Daten und
  Berechtigungen.
- **Ein neutraler DB-Pfad** — verzweige nie nach dem Provider; eine Migration für beide Datenbanken.
- **Permissions zuerst** — sichere sensible Operationen in der API, bevor du Daten anfasst.
- **Alles lokalisiert** — kein sichtbarer Text außerhalb von `Strings.csv`.

> [!NOTE]
> Änderst du Struktur oder einen Flow, aktualisiere im selben Schritt die betroffene Projekt-`README.md` **und**
> die `AGENTS.md` des Plugins, mit echten Pfad-/Typ-Verweisen. Die Doku ist Teil des Codes.

## Wie es weitergeht 🧭

- **[Erste Schritte](README.md)** — Klonen, Umbenennen, die Pack-only-Regel, Standalone-Build.
- **[Das durchgearbeitete Beispiel](example.md)** — die Textwert-Funktion durch alle vier Projekte
  verfolgt.
