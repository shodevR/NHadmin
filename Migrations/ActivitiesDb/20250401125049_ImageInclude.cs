using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ImageInclude : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IncludesImagePath",
                table: "IncludesType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncludesImagePath",
                table: "IncludesType");
        }
    }
}
