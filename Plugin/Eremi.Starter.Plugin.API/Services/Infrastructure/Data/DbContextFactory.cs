using Eremi.Backend.Plugins.Infrastructure;

namespace Eremi.Starter.Plugin.API.Services.Infrastructure.Data;

/// <summary>
/// Lets <c>dotnet ef migrations</c> construct the context at design time. All behavior comes from the
/// host-provided base; this exists only so the EF tooling can discover a concrete factory in this assembly.
/// </summary>
public sealed class DbContextFactory : DesignTimeSqliteDbContextFactory<WorkspaceDbContext>;
