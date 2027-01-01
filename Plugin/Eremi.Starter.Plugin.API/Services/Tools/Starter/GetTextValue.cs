using System.Text.Json;
using Eremi.Backend.Abstractions;
using Eremi.Contracts.Responses;
using Eremi.Starter.Plugin.DTO.Contract;
using Eremi.Starter.Plugin.DTO.Requests;
using Eremi.Starter.Plugin.DTO.Services;

namespace Eremi.Starter.Plugin.API.Services.Tools.Starter;

public sealed class GetTextValue(IPluginTextValueService service) : IWorkspacePluginOperationHandler
{
    public string PluginId => StarterContract.PluginId;
    public string Operation => StarterContract.GetTextValueOperation;

    public async Task<JsonElement?> HandleAsync(JsonElement payload, CancellationToken cancellationToken = default)
    {
        var request = payload.Deserialize<GetTextValueRequest>() ?? throw new WorkspacePluginOperationException(
                WorkspacePluginOperationErrorCode.InvalidPayload,
                "Plugin payload could not be deserialized.");
        return JsonSerializer.SerializeToElement(await service.GetTextValueAsync(request, cancellationToken));
    }
}
