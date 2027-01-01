using Eremi.Core;
using Eremi.Hosting;
using Eremi.Starter.Plugin.DTO.Contract;
using Eremi.Starter.Plugin.DTO.Models;
using Eremi.Starter.Plugin.DTO.Requests;

namespace Eremi.Starter.Plugin.GUI.Services;

/// <summary>
/// GUI-side client for the starter plugin's backend operations. Names the operations and supplies the acting
/// user; the typed <c>InvokeAsync</c> helper (from the GUI pack) handles serialization and transport.
/// </summary>
public sealed class BackendClient(
    IWorkspacePluginOperationClient operationClient,
    CurrentWorkspace currentWorkspace)
{
    public async Task<string> GetTextValueAsync(CancellationToken cancellationToken = default)
    {
        var dto = await operationClient.InvokeAsync<GetTextValueRequest, PluginTextValueDto>(
            StarterContract.PluginId,
            StarterContract.GetTextValueOperation,
            new GetTextValueRequest(Actor()),
            cancellationToken);
        return dto?.Value ?? string.Empty;
    }

    /// <summary>
    /// Saves the value. <paramref name="basis"/> is the value as this view loaded it: when someone else saved in the
    /// meantime, the host refuses the stale write with <see cref="WorkspaceRecordConflictException"/> instead of
    /// silently overwriting it. Without a basis the last write wins.
    /// </summary>
    public Task SetTextValueAsync(string value, PluginTextValueDto? basis = null, CancellationToken cancellationToken = default) =>
        operationClient.InvokeWithBasisAsync(
            StarterContract.PluginId,
            StarterContract.SetTextValueOperation,
            new SetTextValueRequest(Actor(), value),
            basis,
            cancellationToken);

    private string Actor() => currentWorkspace.UserName?.Trim() ?? string.Empty;
}
