using Eremi.Backend.Plugins.Infrastructure;
using Eremi.Starter.Plugin.DTO.Contract;
using Eremi.Starter.Plugin.DTO.Models;
using Eremi.Starter.Plugin.DTO.Requests;
using Eremi.Starter.Plugin.DTO.Services;
using Microsoft.EntityFrameworkCore;

namespace Eremi.Starter.Plugin.API.Services.Infrastructure.Data;

/// <summary>
/// The plugin's data access. Talks to the workspace database purely through EF Core, so the same code runs on
/// SQLite (offline) and PostgreSQL (online); the host picks the provider. Permission checks go through the
/// host-provided <see cref="IWorkspacePluginPermissionGuard"/>; schema is ensured via the host migrator.
/// </summary>
public sealed class DataService(
    WorkspaceDbContext dbContext,
    WorkspacePluginDatabaseMigrator<WorkspaceDbContext> migrator,
    IWorkspacePluginPermissionGuard permissionGuard) : IPluginTextValueService
{
    public async Task<PluginTextValueDto> GetTextValueAsync(GetTextValueRequest request, CancellationToken cancellationToken = default)
    {
        await permissionGuard.EnsureAsync(request.ActorUserName, StarterContract.ToolReadPermission, "Not allowed to read the tool.", cancellationToken);
        await migrator.EnsureMigratedAsync(cancellationToken);

        var entry = await dbContext.TextValues
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.EntryKey == StarterContract.Key, cancellationToken);

        return new PluginTextValueDto(entry?.Value ?? string.Empty);
    }

    public async Task SetTextValueAsync(SetTextValueRequest request, CancellationToken cancellationToken = default)
    {
        await permissionGuard.EnsureAsync(request.ActorUserName, StarterContract.ToolWritePermission, "Not allowed to write the tool.", cancellationToken);
        await migrator.EnsureMigratedAsync(cancellationToken);

        var entry = await dbContext.TextValues
            .FirstOrDefaultAsync(x => x.EntryKey == StarterContract.Key, cancellationToken);
        if (entry is null)
        {
            entry = new PluginTextValueEntity { EntryKey = StarterContract.Key };
            dbContext.TextValues.Add(entry);
        }
        else
        {
            // Keyed by EntryKey, not Id, so name the entity: the host then compares the written Value with the value
            // the GUI loaded (sent along as the basis) and refuses a stale save. Without a basis this does nothing.
            dbContext.ExpectBasis(entry);
        }

        entry.Value = request.Value ?? string.Empty;
        entry.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
