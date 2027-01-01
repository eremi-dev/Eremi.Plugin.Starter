namespace Eremi.Starter.Plugin.GUI.Services;

/// <summary>
/// Shared runtime state between the tool view and the dashboard tile: the current text and its character count.
/// Raises <see cref="Changed"/> whenever the text changes so the dashboard can show the new value.
/// </summary>
public sealed class DashboardState
{
    private string _currentText = string.Empty;

    public event EventHandler? Changed;

    public string CurrentText => _currentText;
    public int CharacterCount => _currentText.Length;

    public void SetText(string? value)
    {
        var normalizedValue = value ?? string.Empty;
        if (string.Equals(_currentText, normalizedValue, StringComparison.Ordinal))
        {
            return;
        }

        _currentText = normalizedValue;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
