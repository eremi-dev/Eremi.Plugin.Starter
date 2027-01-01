using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Eremi.Starter.Plugin.API.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PluginTextValues",
                columns: table => new
                {
                    // This one migration runs on SQLite (offline) AND PostgreSQL (online), so it carries no
                    // SQLite store types (no type: "INTEGER"/"TEXT" - EF takes the type from the model per
                    // provider), and the identity Id needs BOTH annotations: each provider reads only its own.
                    // Without the Npgsql one, PostgreSQL creates a plain integer column and every insert fails
                    // with 23502 (null value in column "Id"). Re-check this after every `dotnet ef migrations add`.
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EntryKey = table.Column<string>(maxLength: 128, nullable: false),
                    Value = table.Column<string>(nullable: false, defaultValue: ""),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PluginTextValues", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PluginTextValues_EntryKey",
                table: "PluginTextValues",
                column: "EntryKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PluginTextValues");
        }
    }
}
