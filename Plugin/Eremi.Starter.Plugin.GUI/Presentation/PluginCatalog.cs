using Eremi.Hosting;
using Eremi.Starter.Plugin.GUI.Presentation.Dashboard;
using Eremi.Starter.Plugin.GUI.Presentation.Settings;
using Eremi.Starter.Plugin.GUI.Presentation.Tools;

namespace Eremi.Starter.Plugin.GUI.Presentation;

public static class PluginCatalog
{
    private const string ToolIconSource = "plugin";

    /// <summary>The id of the tool view; the dashboard tile's header button opens it.</summary>
    internal const string HomeToolId = "plugin-starter-home";

    public static void Register(FrontendOptions options)
    {
        options.AddManagedPlugin(new ManagedPluginDefinition
        {
            Id = "plugin-starter",
            Title = "Plugin Starter",
            TitleResourceKey = "PluginStarter_Settings_Group_Title",
            Order = 200,
            DatabaseTables = ["PluginTextValues"]
        });


        // EremiDashboardHeader.Standard: the host draws the tile header (this icon + the registered title), so the tile's
        // content shows no title of its own. The view may add a grey subtitle and header buttons (see DashboardView).
        // EremiDashboardHeader.Widget instead leaves the whole tile to the view: no header, the content draws everything.
        options.AddDashboardView<DashboardView>(
            "plugin-starter-dashboard-characters",
            "Character Count",
            ToolIconSource,
            EremiDashboardHeader.Standard,
            order: 200,
            titleResourceKey: "PluginStarter_Dashboard_Characters_Title",
            initialWidth: 280,
            initialHeight: 170,
            minWidth: 220,
            minHeight: 140);

        options.AddSettingsView<SettingsView>(
            "plugin-starter-settings",
            "Plugin Starter",
            "PluginStarter_Settings_Page_Title",
            "plugin-starter",
            200,
            descriptionResourceKey: "PluginStarter_Settings_Page_Description");

        options.AddToolView<ToolView>(
            HomeToolId,
            "Plugin Starter",
            ToolIconSource,
            order: 200,
            toolKey: "plugin-starter",
            titleResourceKey: "PluginStarter_Tool_Home");
        // Optional: a predefined accent colour for the sidebar icon box + dashboard "Module" card.
        // A user colour override in the sidebar settings always wins. Pick your own brand hex.
        options.WithNavigationColor(HomeToolId, "#6366F1");
    }
}
