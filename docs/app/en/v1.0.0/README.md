# Plugin Starter ✍️

The **Plugin Starter** is a tiny demo tool that comes with the Eremi plugin template. It does one thing: it
saves a short piece of text and reads it back — separately for each workspace. It exists so developers can see a
plugin working end-to-end, but you can use it as a simple scratch note too.

> [!NOTE]
> This is a demonstration plugin. It stores one text value per workspace and nothing more — no personal data,
> no special setup.

## Open it 🧭

Look for **Plugin Starter** in the sidebar (the plugin icon). A click opens the tool page.

## Use it ⌨️

1. Type any text into the **Text value** box.
2. Press **Save** — the text is stored in the current workspace.
3. Press **Reload** any time to fetch the saved value back from storage.

The figures at the top count characters and words while you type, and **Status** tells you whether the text is
stored (*Loaded*, *Saved* or *Not saved yet*). Switch to another workspace
and you get its own separate value — the text never leaks between workspaces.

> [!TIP]
> The **Plugin Starter** dashboard tile shows a live character count of your text. Add it from the dashboard and
> watch it update as you type.

## Settings ⚙️

Under **Settings › Tools › Plugin Starter** you will find a small demo settings page with a couple of sample
options. They only illustrate how plugin settings look and behave — nothing there changes your saved text.
