# Administration 🛡️

This page is for **workspace admins**. The Plugin Starter is a harmless demo — it stores one text value per
workspace — but it still ships real permissions and admin-overridable settings, so you can see exactly how a
plugin is governed from the admin side.

> [!NOTE]
> Everything here is **online only**. Offline workspaces have no user management — the single local user may do
> everything, and there is nothing to configure.

## Permissions 🔑

The Starter defines three permissions. Grant them per user or group under
**Settings › Users & permissions**.

| Permission | Lets a user … |
| --- | --- |
| **Starter Tool Read** | open the tool and read the stored text value |
| **Starter Tool Write** | save or change the stored text value |
| **Starter Settings Manage** | force/lock the plugin's settings for other users (see below) |

> [!TIP]
> A user with **read** but not **write** sees the value but cannot change it — a good way to test how the tool
> behaves when an operation is denied.

## Settings you can enforce ⚙️

The Starter's demo settings page (**Settings › Tools › Plugin Starter**) carries two sample settings — a flag
and a mode. By default every user picks their own value. A holder of **Starter Settings Manage** can instead
**force** a value for everyone, or for a single group, via the shield button next to each setting.

> [!INFO]
> Forced settings are part of Eremi's generic settings system — the same shield governs dashboard tiles, the
> sidebar and app preferences. Learn the pattern once and it applies everywhere.

## Where to next 👉

The sidebar has two more views of this plugin: **App** shows what the tool does day to day for users, and
**Dev** covers the code — the worked example and how to extend the template.
