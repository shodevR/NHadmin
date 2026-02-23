using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivitiesImagesFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Alternatetext",
                table: "ActivitiesImages",
                newName: "AlternateText");

            migrationBuilder.RenameColumn(
                name: "Path",
                table: "ActivitiesImages",
                newName: "ImagePath");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AlternateText",
                table: "ActivitiesImages",
                newName: "Alternatetext");

            migrationBuilder.RenameColumn(
                name: "ImagePath",
                table: "ActivitiesImages",
                newName: "Path");
        }
    }
}
