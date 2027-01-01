using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Eremi.Controls;
using Eremi.Hosting;

namespace Eremi.Starter.Plugin.GUI.Presentation.Settings;

public partial class SettingsView : EremiPluginView
{
    private readonly EremiCard _managedCard;
    private readonly EremiCard _partsCard;
    private readonly SettingRow _guiRow;
    private readonly TextBlock _guiText;
    private readonly SettingRow _dtoRow;
    private readonly TextBlock _dtoText;
    private readonly SettingRow _apiRow;
    private readonly TextBlock _apiText;
    private readonly EremiCard _commandsCard;
    private readonly SettingRow _runRow;
    private readonly SettingRow _packageRow;

    public SettingsView()
    {
        AvaloniaXamlLoader.Load(this);
        _managedCard = this.FindControl<EremiCard>("ManagedCard")!;
        _partsCard = this.FindControl<EremiCard>("PartsCard")!;
        _guiRow = this.FindControl<SettingRow>("GuiRow")!;
        _guiText = this.FindControl<TextBlock>("GuiText")!;
        _dtoRow = this.FindControl<SettingRow>("DtoRow")!;
        _dtoText = this.FindControl<TextBlock>("DtoText")!;
        _apiRow = this.FindControl<SettingRow>("ApiRow")!;
        _apiText = this.FindControl<TextBlock>("ApiText")!;
        _commandsCard = this.FindControl<EremiCard>("CommandsCard")!;
        _runRow = this.FindControl<SettingRow>("RunRow")!;
        _packageRow = this.FindControl<SettingRow>("PackageRow")!;
        OnApplyText();
    }

    protected override void OnApplyText()
    {
        _managedCard.Header = L("PluginStarter_Settings_Managed_Title", "Example settings");
        // A card's description is the "?" beside its title.
        _managedCard.Description = L(
            "PluginStarter_Settings_Managed_Subtitle",
            "Everyone picks their own value. In a team, an administrator can set one for all with the shield.");

        _partsCard.Header = L("PluginStarter_Settings_Parts_Title", "What is inside");
        _guiRow.Label = L("PluginStarter_Settings_Gui_Label", "Interface");
        _guiText.Text = L(
            "PluginStarter_Settings_Gui_Text",
            "The tool page, this settings page, the dashboard tile and all texts.");
        _dtoRow.Label = L("PluginStarter_Settings_Dto_Label", "Contract");
        _dtoText.Text = L(
            "PluginStarter_Settings_Dto_Text",
            "The requests and data both halves share.");
        _apiRow.Label = L("PluginStarter_Settings_Api_Label", "Backend");
        _apiText.Text = L(
            "PluginStarter_Settings_Api_Text",
            "Operations, permissions and the database table. Runs on the device or on the server.");

        _commandsCard.Header = L("PluginStarter_Settings_Commands_Title", "Commands");
        _runRow.Label = L("PluginStarter_Settings_Run_Label", "Start Eremi with the plugin");
        _packageRow.Label = L("PluginStarter_Settings_Package_Label", "Build the package to install");
    }
}
