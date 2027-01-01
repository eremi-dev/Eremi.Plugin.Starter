using Eremi.Backend.Abstractions;
using Eremi.Backend.Configuration;
using Eremi.Backend.Plugins;
using Eremi.Backend.Plugins.Infrastructure;
using Eremi.Contracts.Settings;
using Eremi.Starter.Plugin.API.Services.Infrastructure.Data;
using Eremi.Starter.Plugin.API.Services.Infrastructure.Initialization;
using Eremi.Starter.Plugin.API.Services.Tools.Starter;
using Eremi.Starter.Plugin.DTO.Contract;
using Eremi.Starter.Plugin.DTO.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Eremi.Starter.Plugin.API;

public sealed class Plugin : IEremiBackendPlugin
{
    public void Register(BackendOptions options)
    {
        options.RegisterPermission(
            StarterContract.ToolReadPermission,
            "Starter Tool Read",
            "Allows reading starter tool data.",
            PermissionLevel.Read, "PluginStarter_Permission_ToolRead", "PluginStarter_Permission_ToolRead_Description");
        options.RegisterPermission(
            StarterContract.ToolWritePermission,
            "Starter Tool Write",
            "Allows writing starter tool data.",
            PermissionLevel.Edit, "PluginStarter_Permission_ToolWrite", "PluginStarter_Permission_ToolWrite_Description");

        // Manage-right for the admin-overridable managed settings below. Holding it lets an admin
        // force/lock the global or group layer; everyone else can still set their own preference.
        options.RegisterPermission(
            StarterContract.SettingsManagePermission,
            "Starter Settings Manage",
            "Allows managing admin-overridable starter settings (global/group layers).",
            PermissionLevel.Manage, "PluginStarter_Permission_SettingsManage", "PluginStarter_Permission_SettingsManage_Description");

        // Groups for everyday jobs, made without members on the server. Plugins that name the same group fill it together.
        options.RegisterDefaultGroup(new PluginDefaultGroup(
            "Staff",
            [StarterContract.ToolReadPermission, StarterContract.ToolWritePermission])
        {
            Description = "What everybody in the workspace may do.",
            NameKey = "PluginStarter_Group_Staff",
            DescriptionKey = "PluginStarter_Group_Staff_Description",
            Opens = ["plugin-starter-home"],
        });

        // Admin-overridable managed settings — declared here so the server resolves + gates them.
        // The SAME descriptors are also registered on FrontendOptions in the GUI plugin so the client
        // can render the row and read the effective value. Register on BOTH sides.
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

        options.ConfigureServices(services =>
        {
            // Provider (SQLite offline / PostgreSQL online) is chosen by the host — the plugin only names its context.
            services.AddWorkspacePluginDbContext<WorkspaceDbContext>();

            services.AddScoped<IWorkspacePluginInitializer, PluginInitializer>();
            services.AddScoped<DataService>();
            services.AddScoped<IPluginTextValueService>(sp => sp.GetRequiredService<DataService>());

            services.AddScoped<IWorkspacePluginOperationHandler, GetTextValue>();
            services.AddScoped<IWorkspacePluginOperationHandler, SetTextValue>();
        });
    }
}
