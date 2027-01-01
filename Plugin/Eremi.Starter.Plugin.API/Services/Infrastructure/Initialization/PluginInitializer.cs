using Eremi.Backend.Abstractions;
using Eremi.Starter.Plugin.DTO.Contract;
using Eremi.Starter.Plugin.DTO.Requests;
using Eremi.Starter.Plugin.DTO.Services;

namespace Eremi.Starter.Plugin.API.Services.Infrastructure.Initialization;

public sealed class PluginInitializer(IPluginTextValueService dataService) : IWorkspacePluginInitializer
{
    public string PluginId => StarterContract.PluginId;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _ = await dataService.GetTextValueAsync(new GetTextValueRequest("root"), cancellationToken);
    }
}
