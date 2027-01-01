# Erste Schritte 🚀

Willkommen beim **Eremi Plugin Starter** — der offiziellen Vorlage für dein eigenes Eremi-Plugin.
Sie liefert eine kleine, vollständige Funktion (einen Textwert, den du pro Workspace speichern und lesen kannst),
damit du alle Bausteine korrekt verdrahtet siehst und dann deine eigene Logik einsetzt. Diese Seite bringt dich
vom *Klonen* zum *ersten Build*.

> [!TIP]
> Die Vorlage ist bewusst winzig. Lies sie einmal von oben nach unten — das ist schneller als jedes Tutorial,
> denn jede Datei hier ist ein echtes, funktionierendes Beispiel des Musters, das du kopieren wirst.

## Klonen und umbenennen 📦

1. Klone dieses Repository für sich (es ist ein eigenständiges Git-Repo, kein Ordner in der Eremi-App).
2. Wähle deinen Plugin-Namen und ersetze `Starter` überall — die vier Projektnamen, ihre Root-Namespaces,
   Ordnernamen und die Konstanten in `StarterContract`.
3. Vergib eine **neue, dauerhafte GUID** in `Plugin/Eremi.Starter.Plugin.Pack/plugin.json`. Die GUID ist die
   stabile Identität des Plugins über alle Versionen — einmal erzeugen und nie ändern.

> [!NOTE]
> Namespaces spiegeln die Ordnerstruktur (Analyzer `IDE0130`): ein Typ in `Services/Tools/Starter/` liegt in
> `…API.Services.Tools.Starter`. Behalte diese Regel beim Umbenennen bei — kein flacher Sammel-Namespace.

## Die Pack-only-Regel 🔒

Dein Plugin spricht **ausschließlich** über zwei NuGet-Packs mit dem Eremi-Host:

| Pack | Referenziert in | Liefert |
|---|---|---|
| `Eremi.Plugin.API.Pack` | `*.Plugin.API` | Backend-Nahtstellen: Operation-Handler, Permission-Guard, DB-Context-Helper, Migrator |
| `Eremi.Plugin.GUI.Pack` | `*.Plugin.GUI` | UI-Nahtstellen: `EremiPluginView`, `Eremi*`-Controls, der typisierte Operation-Client |

Beide werden in genau einer Version referenziert, `EremiPacksVersion` in `Plugin/Directory.Build.props`; sie bestimmt auch das älteste Eremi, in dem das Plugin läuft – erhöhe sie also bewusst. Füge **niemals** einen `ProjectReference` auf Eremi-Host-Quellcode
hinzu — die Packs sind der gesamte Contract. Genau das erlaubt es Externen, dieses Plugin ohne Eremis
Quellcode zu bauen.

> [!NOTE]
> Die Packs enthalten kompilierte Eremi-Assemblies und kommen wie jedes andere Paket von **nuget.org** — ohne
> eigenen Feed, Konto oder Token. Zur Lizenz siehe die Paketlizenz auf nuget.org.

## Standalone bauen 🛠️

Aus dem Repository-Wurzelverzeichnis:

```bash
dotnet build Plugin/Eremi.Starter.Plugin.sln -c Debug
```

Ein frischer Klon baut mit **null** Fehlern. Für ein echtes Release nimm
`-c Release`, damit alle Plugin-Assemblies für das Packaging entstehen.

## Die vier Projekte 🧱

Ein Eremi-Plugin besteht aus vier Projekten, jedes mit einer Aufgabe. Halte die Grenzen ein, dann bleibt das
Plugin wartbar.

| Projekt | Rolle | Was hier hingehört | Was hier **nicht** hingehört |
|---|---|---|---|
| `*.Plugin.DTO` | Wire-Contracts | Plugin-ID, Operationsnamen, Permission-Keys, Request/Response-Records, geteilte Interfaces | Avalonia, EF Core, SQL, IO, DI |
| `*.Plugin.API` | Backend | Operation-Handler, Datenzugriff, Permission-Checks, EF-Core-Migrationen | Avalonia, UI, fest verdrahtete Provider-Wahl |
| `*.Plugin.GUI` | Avalonia-UI | Views (`EremiPluginView`), Catalog-Registrierung, Lokalisierung, typisierte Backend-Aufrufe | DB-Zugriff, SQL, Permission-Entscheidungen |
| `*.Plugin.Pack` | Release-Marker | `plugin.json`, optionale `store/`-Assets | Fachlogik |

> [!TIP]
> Ein schneller Test: Importiert eine Datei sowohl `Avalonia.*` als auch `Microsoft.EntityFrameworkCore`, liegt
> sie im falschen Projekt. UI und Daten wohnen nie zusammen.

## Wie es weitergeht 🧭

- **[Das durchgearbeitete Beispiel](example.md)** — verfolge die Textwert-Funktion Ende-zu-Ende durch
  alle vier Projekte. Der schnellste Weg, den ganzen Ablauf zu verstehen.
- **[Die Vorlage erweitern](extending.md)** — füge dein eigenes Tool, eine Operation, eine Einstellungsseite oder
  einen lokalisierten Text hinzu, jeweils mit Verweis auf die passende Schritt-für-Schritt-Anleitung in `agents/`.
