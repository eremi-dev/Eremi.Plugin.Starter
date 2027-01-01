using Eremi.Starter.Plugin.DTO.Models;
using Eremi.Starter.Plugin.DTO.Requests;

namespace Eremi.Starter.Plugin.DTO.Services;

public interface IPluginTextValueService
{
    Task<PluginTextValueDto> GetTextValueAsync(GetTextValueRequest request, CancellationToken cancellationToken = default);
    Task SetTextValueAsync(SetTextValueRequest request, CancellationToken cancellationToken = default);
}
