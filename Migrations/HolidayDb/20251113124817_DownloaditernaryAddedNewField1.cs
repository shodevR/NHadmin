using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class DownloaditernaryAddedNewField1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "Downloaditernary",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CurrentPageUrl",
                table: "Downloaditernary",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "Downloaditernary");

            migrationBuilder.DropColumn(
                name: "CurrentPageUrl",
                table: "Downloaditernary");
        }
    }
}
