using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class fixingseo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "URL",
                table: "SEOTitles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryOrigin",
                table: "SEOTitles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ModuleType",
                table: "SEOTitles",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryOrigin",
                table: "SEOTitles");

            migrationBuilder.DropColumn(
                name: "ModuleType",
                table: "SEOTitles");

            migrationBuilder.AlterColumn<string>(
                name: "URL",
                table: "SEOTitles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
