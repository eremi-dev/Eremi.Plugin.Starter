# Administration 🛡️

Diese Seite richtet sich an **Workspace-Admins**. Der Plugin Starter ist ein harmloses Demo — er speichert pro
Workspace einen Textwert — bringt aber echte Berechtigungen und admin-übersteuerbare Einstellungen mit. So siehst
du genau, wie ein Plugin von der Admin-Seite gesteuert wird.

> [!NOTE]
> Alles hier ist **nur online**. Offline-Workspaces haben keine Benutzerverwaltung — der einzige lokale Nutzer
> darf alles, und es gibt nichts einzustellen.

## Berechtigungen 🔑

Der Starter definiert drei Berechtigungen. Vergib sie pro Nutzer oder Gruppe unter
**Einstellungen › Benutzer & Berechtigungen**.

| Berechtigung | Erlaubt einem Nutzer … |
| --- | --- |
| **Starter Tool Read** | das Tool zu öffnen und den gespeicherten Textwert zu lesen |
| **Starter Tool Write** | den gespeicherten Textwert zu speichern oder zu ändern |
| **Starter Settings Manage** | die Plugin-Einstellungen für andere zu erzwingen/sperren (siehe unten) |

> [!TIP]
> Ein Nutzer mit **Read**, aber ohne **Write**, sieht den Wert, kann ihn aber nicht ändern — ideal, um zu
> testen, wie sich das Tool bei einer verweigerten Operation verhält.

## Einstellungen, die du erzwingen kannst ⚙️

Die Demo-Einstellungsseite des Starters (**Einstellungen › Tools › Plugin Starter**) trägt zwei Beispiel-
Einstellungen — ein Flag und einen Modus. Standardmäßig wählt jeder Nutzer seinen eigenen Wert. Wer
**Starter Settings Manage** hält, kann per Schild-Button neben einer Einstellung stattdessen einen Wert für
alle oder für eine einzelne Gruppe **erzwingen**.

> [!INFO]
> Erzwungene Einstellungen sind Teil von Eremis generischem Settings-System — dasselbe Schild steuert
> Dashboard-Kacheln, die Sidebar und App-Präferenzen. Einmal verstanden, gilt das Muster überall.

## Wie geht's weiter 👉

Die Sidebar hat zwei weitere Sichten auf dieses Plugin: **App** zeigt, was das Tool im Alltag für Nutzer tut,
und **Dev** behandelt den Code — das durchgearbeitete Beispiel und wie du die Vorlage erweiterst.
