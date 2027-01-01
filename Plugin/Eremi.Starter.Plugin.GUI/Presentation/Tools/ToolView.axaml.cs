using System.Globalization;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Eremi.Controls;
using Eremi.Hosting;
using Eremi.Starter.Plugin.DTO.Models;
using Eremi.Starter.Plugin.GUI.Services;

namespace Eremi.Starter.Plugin.GUI.Presentation.Tools;

public partial class ToolView : EremiPluginView
{
    private readonly BackendClient _backend = Resolve<BackendClient>();
    private readonly DashboardState _dashboardState = Resolve<DashboardState>();
    private Metric _charactersMetric = null!;
    private Metric _wordsMetric = null!;
    private Metric _statusMetric = null!;
    private EremiCard _textCard = null!;
    private TextBox _valueTextBox = null!;
    private Button _reloadButton = null!;
    private Button _saveButton = null!;
    private EremiCard _howCard = null!;
    private SettingRow _storageRow = null!;
    private TextBlock _storageText = null!;
    private SettingRow _dashboardRow = null!;
    private TextBlock _dashboardText = null!;
    private SettingRow _conflictRow = null!;
    private TextBlock _conflictText = null!;
    private bool _suppressRuntimeChangeTracking;

    // The value as last loaded or saved — sent with the next save so a change by someone else is not overwritten.
    private string _loadedValue = string.Empty;
    private bool _savedHere;

    public ToolView()
    {
        AvaloniaXamlLoader.Load(this);
        WireControls();
        OnApplyText();
        BindEvents();
        _ = LoadAsync();
    }

    private void WireControls()
    {
        _charactersMetric = this.FindControl<Metric>("CharactersMetric")!;
        _wordsMetric = this.FindControl<Metric>("WordsMetric")!;
        _statusMetric = this.FindControl<Metric>("StatusMetric")!;
        _textCard = this.FindControl<EremiCard>("TextCard")!;
        _valueTextBox = this.FindControl<TextBox>("ValueTextBox")!;
        _reloadButton = this.FindControl<Button>("ReloadButton")!;
        _saveButton = this.FindControl<Button>("SaveButton")!;
        _howCard = this.FindControl<EremiCard>("HowCard")!;
        _storageRow = this.FindControl<SettingRow>("StorageRow")!;
        _storageText = this.FindControl<TextBlock>("StorageText")!;
        _dashboardRow = this.FindControl<SettingRow>("DashboardRow")!;
        _dashboardText = this.FindControl<TextBlock>("DashboardText")!;
        _conflictRow = this.FindControl<SettingRow>("ConflictRow")!;
        _conflictText = this.FindControl<TextBlock>("ConflictText")!;
    }

    private void BindEvents()
    {
        _reloadButton.Click += OnReloadClicked;
        _saveButton.Click += OnSaveClicked;
        _valueTextBox.TextChanged += OnValueTextChanged;
    }

    private async void OnReloadClicked(object? sender, RoutedEventArgs e) => await LoadAsync();

    private async void OnSaveClicked(object? sender, RoutedEventArgs e)
    {
        var value = _valueTextBox.Text ?? string.Empty;
        try
        {
            await _backend.SetTextValueAsync(value, basis: new PluginTextValueDto(_loadedValue));
            _loadedValue = value;
            _savedHere = true;
            ShowFigures();
        }
        catch (RecordConflictException conflict)
        {
            // Someone else saved meanwhile. The host popup asks; only "Reload" replaces the input with the stored value.
            if (await ShowRecordConflictAsync(conflict))
            {
                await LoadAsync();
            }
        }
    }

    private async Task LoadAsync()
    {
        var value = await _backend.GetTextValueAsync();
        _loadedValue = value;
        _suppressRuntimeChangeTracking = true;
        _valueTextBox.Text = value;
        _dashboardState.SetText(value);
        _suppressRuntimeChangeTracking = false;
        _savedHere = false;
        ShowFigures();
    }

    private void OnValueTextChanged(object? sender, EventArgs e)
    {
        if (_suppressRuntimeChangeTracking)
        {
            return;
        }

        _dashboardState.SetText(_valueTextBox.Text);
        ShowFigures();
    }

    // The figures at the top: they follow the input while typing, and say whether it is stored yet.
    private void ShowFigures()
    {
        var text = _valueTextBox.Text ?? string.Empty;
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        _charactersMetric.Value = text.Length.ToString(CultureInfo.CurrentCulture);
        _wordsMetric.Value = words.ToString(CultureInfo.CurrentCulture);

        var isStored = string.Equals(text, _loadedValue, StringComparison.Ordinal);
        _statusMetric.Value = !isStored
            ? L("PluginStarter_Tool_StatusChanged", "Not saved yet")
            : _savedHere
                ? L("PluginStarter_Tool_StatusSaved", "Saved")
                : L("PluginStarter_Tool_StatusLoaded", "Loaded");
    }

    protected override void OnApplyText()
    {
        _charactersMetric.Label = L("PluginStarter_Tool_Characters", "Characters");
        _wordsMetric.Label = L("PluginStarter_Tool_Words", "Words");
        _statusMetric.Label = L("PluginStarter_Tool_Status", "Status");

        var textLabel = L("PluginStarter_Tool_InputLabel", "Text value");
        _textCard.Header = textLabel;
        // The box has no label of its own; screen readers and AI assistants read this name.
        AutomationProperties.SetName(_valueTextBox, textLabel);
        _valueTextBox.PlaceholderText = L("PluginStarter_Tool_InputWatermark", "Enter text...");
        _reloadButton.Content = L("PluginStarter_Tool_Reload", "Reload");
        _saveButton.Content = L("PluginStarter_Tool_Save", "Save");

        _howCard.Header = L("PluginStarter_Tool_HowTitle", "How it works");
        _storageRow.Label = L("PluginStarter_Tool_StorageTitle", "Database");
        _storageText.Text = L(
            "PluginStarter_Tool_StorageText",
            "Saved in the plugin's own table, separately for each workspace.");
        _dashboardRow.Label = L("PluginStarter_Tool_DashboardTitle", "Dashboard");
        _dashboardText.Text = L(
            "PluginStarter_Tool_DashboardText",
            "The tile shows the character count and follows while you type.");
        _conflictRow.Label = L("PluginStarter_Tool_ConflictTitle", "Working together");
        _conflictText.Text = L(
            "PluginStarter_Tool_ConflictText",
            "If someone else saved in the meantime, Eremi asks before anything is lost.");
        ShowFigures();
    }

    // No OnUnloaded cleanup: the buttons and the text box are this view's own children, so their handlers die with it.
    // OnUnloaded fires on the first re-parent (tabs, docking, another shell layout) and the view comes back afterwards —
    // unsubscribing them there would leave the tool deaf.
}
