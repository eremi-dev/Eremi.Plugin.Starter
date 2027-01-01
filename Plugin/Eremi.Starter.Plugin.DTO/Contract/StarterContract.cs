namespace Eremi.Starter.Plugin.DTO.Contract;

public static class StarterContract
{
    public const string PluginId = "plugin-starter";
    public const string SecurityPrefix = "plugin.starter";
    public const string Category = "Eremi.Plugin.Starter";
    public const string Key = "PluginStarterTextValue";
    public const string GetTextValueOperation = "get-text-value";
    public const string SetTextValueOperation = "set-text-value";

    public const string ToolReadPermission = SecurityPrefix + ".tool.read";
    public const string ToolWritePermission = SecurityPrefix + ".tool.write";

    // Admin-overridable managed settings (registered on BOTH BackendOptions and FrontendOptions).
    // The manage-right gates the admin (global/group) layers; end users still set their own preference.
    public const string SettingsManagePermission = SecurityPrefix + ".settings.manage";
    public const string DemoFlagSetting = SecurityPrefix + ".demo-flag";
    public const string DemoModeSetting = SecurityPrefix + ".demo-mode";
}
