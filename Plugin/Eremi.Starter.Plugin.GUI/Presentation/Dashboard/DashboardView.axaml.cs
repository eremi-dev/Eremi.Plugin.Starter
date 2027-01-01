using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Eremi.Controls;
using Eremi.Hosting;
using Eremi.Starter.Plugin.GUI.Services;

namespace Eremi.Starter.Plugin.GUI.Presentation.Dashboard;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "A view is not disposed by its owner; the token source is cancelled and disposed when the view leaves the visual tree.")]
public partial class DashboardView : EremiPluginView
{
    private readonly DashboardState _state = Resolve<DashboardState>();
    private readonly BackendClient _backend = Resolve<BackendClient>();
    private readonly TextBlock _valueText = null!;
    private readonly Button _openButton;
    private CancellationTokenSource? _loadCancellation;

    public DashboardView()
    {
        AvaloniaXamlLoader.Load(this);
        _valueText = this.FindControl<TextBlock>("ValueText")!;

        // The tile is registered with the standard header (PluginCatalog): the host draws icon + title. The view can add
        // two things to that header by setting attached properties on itself — the host reads them from the tile content:
        //   DashboardTile.SetSubtitle(this, text)    grey text after the title, e.g. where the figure comes from (null = none)
        //   DashboardTile.SetActions(this, control)  buttons at the right end of the header (null = none)
        // Both may be set again at any time, for example when the data changes.
        _openButton = new Button().WithAppearance(fill: FillMode.Ghost, icon: "arrow-right");
        _openButton.Click += (_, _) => Resolve<IPluginNavigationService>().NavigateTo(PluginCatalog.HomeToolId);
        DashboardTile.SetActions(this, _openButton);

        OnApplyText();
        ShowValue(0);
    }

    // Runs again on every language switch, so the header texts follow the language like every other text.
    protected override void OnApplyText()
    {
        DashboardTile.SetSubtitle(this, L("PluginStarter_Dashboard_Characters_Subtitle", "saved text"));
        // An icon-only button needs a tooltip and a name; screen readers and AI assistants read the name.
        var open = L("PluginStarter_Dashboard_Open", "Open Plugin Starter");
        ToolTip.SetTip(_openButton, open);
        AutomationProperties.SetName(_openButton, open);
    }

    // The host re-parents views (tabs, docking, another shell layout), so an unload is not the end of the view and
    // OnUnloaded fires only once. App-wide services follow the visual tree: subscribe on attach, drop on detach.
    // Handlers on the view's own children need no unsubscribing — they die with it.
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _state.Changed -= OnRuntimeStateChanged;
        _state.Changed += OnRuntimeStateChanged;
        ShowValue(_state.CharacterCount);
        _ = RefreshValueAsync();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _state.Changed -= OnRuntimeStateChanged;
        _loadCancellation?.Cancel();
        _loadCancellation?.Dispose();
        _loadCancellation = null;
    }

    private void OnRuntimeStateChanged(object? sender, EventArgs e)
    {
        Dispatcher.UIThread.Post(() => ShowValue(_state.CharacterCount));
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsVisibleProperty && IsVisible && VisualRoot is not null)
        {
            _ = RefreshValueAsync();
        }
    }

    // The value is shown as it is. A count-up would need a UI-thread frame timer, and per-frame work belongs on the
    // render thread in Avalonia 12 — for motion, use the composition animations of the Eremi controls instead.
    private void ShowValue(int value) =>
        _valueText.Text = value.ToString(CultureInfo.InvariantCulture);

    private async Task RefreshValueAsync()
    {
        if (_loadCancellation is not null)
        {
            await _loadCancellation.CancelAsync();
            _loadCancellation.Dispose();
        }
        _loadCancellation = new CancellationTokenSource();
        var cancellationToken = _loadCancellation.Token;

        try
        {
            var value = await _backend.GetTextValueAsync(cancellationToken);
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            var previousText = _state.CurrentText;
            _state.SetText(value);
            // An unchanged text raises no Changed event, so show the (re-)loaded value here.
            if (string.Equals(previousText, value ?? string.Empty, StringComparison.Ordinal))
            {
                ShowValue(_state.CharacterCount);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception)
        {
            Debug.WriteLine($"Starter dashboard value refresh failed: {exception}");
        }
    }
}
