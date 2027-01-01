using Microsoft.EntityFrameworkCore;

namespace Eremi.Starter.Plugin.API.Services.Infrastructure.Data;

public sealed class WorkspaceDbContext(DbContextOptions<WorkspaceDbContext> options) : DbContext(options)
{
    public DbSet<PluginTextValueEntity> TextValues => Set<PluginTextValueEntity>();

    /// <summary>
    /// Every <see cref="DateTime"/> column (nullable too) is stored as <c>timestamp without time zone</c>, and its
    /// <see cref="DateTimeKind"/> is dropped on the way to the database. Without this, PostgreSQL maps
    /// <see cref="DateTime"/> to <c>timestamp with time zone</c> and rejects every value whose Kind is not Utc
    /// (dates picked in the GUI are Local/Unspecified); with the type alone it would reject Kind=Utc instead
    /// (<c>DateTime.UtcNow</c> stamps, query parameters). Stripping the Kind lets both through: the column holds the
    /// wall-clock reading as written, exactly like SQLite, which keeps its ISO-8601 text storage and ignores the
    /// declared type. Values read back are Kind=Unspecified on both providers. Use <see cref="DateTimeOffset"/>
    /// (stays <c>timestamp with time zone</c>) for an instant that must carry its offset; <see cref="DateOnly"/> maps
    /// to <c>date</c>. The migrations (Designer + ModelSnapshot included) carry the same column type.
    /// </summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveColumnType(TimestampColumnType)
            .HaveConversion<UnspecifiedKindDateTimeConverter>();
    }

    /// <summary>Provider-neutral, timezone-less timestamp column type (see <see cref="ConfigureConventions"/>).</summary>
    internal const string TimestampColumnType = "timestamp without time zone";

    /// <summary>Writes a <see cref="DateTime"/> with Kind=Unspecified so PostgreSQL accepts any Kind for <c>timestamp without time zone</c>.</summary>
    internal sealed class UnspecifiedKindDateTimeConverter()
        : Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
            value => DateTime.SpecifyKind(value, DateTimeKind.Unspecified),
            value => value);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var textValue = modelBuilder.Entity<PluginTextValueEntity>();
        textValue.ToTable("PluginTextValues");
        textValue.HasKey(x => x.Id);
        textValue.Property(x => x.EntryKey)
            .IsRequired()
            .HasMaxLength(128);
        textValue.Property(x => x.Value)
            .IsRequired()
            .HasDefaultValue(string.Empty);
        // No explicit column type: each provider maps DateTime to its native type (SQLite TEXT / PostgreSQL timestamp).
        textValue.HasIndex(x => x.EntryKey)
            .IsUnique();
    }
}

public sealed class PluginTextValueEntity
{
    public int Id { get; set; }
    public string EntryKey { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; }
}
