using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FrontEndObjectAGI.Server.Migrations
{
    /// <inheritdoc />
    public partial class InitialAppSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "appsettings");

            migrationBuilder.CreateTable(
                name: "AppSettingsDefinitions",
                schema: "appsettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SettingKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ControlType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Options = table.Column<string>(type: "text", nullable: true),
                    DefaultValue = table.Column<string>(type: "text", nullable: true),
                    IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    HelperText = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettingsDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppSettingsValues",
                schema: "appsettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    SettingKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ValueJson = table.Column<string>(type: "jsonb", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettingsValues", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "UQ_AppSettingsDefinition_Section_Key",
                schema: "appsettings",
                table: "AppSettingsDefinitions",
                columns: new[] { "Section", "SettingKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_AppSettingsValue_User_Key",
                schema: "appsettings",
                table: "AppSettingsValues",
                columns: new[] { "UserId", "SettingKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettingsDefinitions",
                schema: "appsettings");

            migrationBuilder.DropTable(
                name: "AppSettingsValues",
                schema: "appsettings");
        }
    }
}
