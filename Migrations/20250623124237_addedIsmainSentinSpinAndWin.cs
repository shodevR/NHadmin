using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class addedIsmainSentinSpinAndWin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModuleType",
                table: "SEOTitles");

            migrationBuilder.AddColumn<bool>(
                name: "IsMailSent",
                table: "SpinAndWin",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMailSent",
                table: "SpinAndWin");

            migrationBuilder.AddColumn<int>(
                name: "ModuleType",
                table: "SEOTitles",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
