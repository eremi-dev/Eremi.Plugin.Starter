using Eremi.Contracts.Settings;
using Eremi.Hosting;
using Eremi.Starter.Plugin.DTO.Contract;
using Eremi.Starter.Plugin.GUI.Presentation;
using Eremi.Starter.Plugin.GUI.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Eremi.Starter.Plugin.GUI;

public sealed class Plugin : IEremiPlugin
{
    public void Register(FrontendOptions options)
    {
        options.AddLocalizationResources<Plugin>("Localization");
        options.ConfigureServices(services =>
        {
            services.AddSingleton<DashboardState>();
            services.AddTransient<BackendClient>();
        });

        // Admin-overridable managed settings — the client mirror of the descriptors registered on
        // BackendOptions in the API plugin. Registering here lets the GUI resolve/render them
        // (e.g. the <eremi:EremiManagedSetting> rows on the settings page). Keep both sides in sync.
        options.RegisterSetting(new EremiSettingDescriptor(
            StarterContract.DemoFlagSetting,
            EremiSettingType.Bool,
            DefaultValue: true,
            SettingScope.Workspace,
            DisplayNameKey: "Starter_Setting_DemoFlag_Label",
            CategoryKey: "PluginStarter_Setting_Category",
            ManageRightKey: StarterContract.SettingsManagePermission));

        options.RegisterSetting(new EremiSettingDescriptor(
            StarterContract.DemoModeSetting,
            EremiSettingType.Enum,
            DefaultValue: "balanced",
            SettingScope.Workspace,
            DisplayNameKey: "Starter_Setting_DemoMode_Label",
            CategoryKey: "PluginStarter_Setting_Category",
            ManageRightKey: StarterContract.SettingsManagePermission,
            Choices:
            [
                new EremiSettingChoice("eco", "Starter_Setting_DemoMode_Eco"),
                new EremiSettingChoice("balanced", "Starter_Setting_DemoMode_Balanced"),
                new EremiSettingChoice("turbo", "Starter_Setting_DemoMode_Turbo"),
            ]));

        PluginCatalog.Register(options);
    }
}
