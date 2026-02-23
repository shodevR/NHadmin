using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivitiesImagesUpdateNew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsLANDINGPAGEImage",
                table: "ActivitiesImages",
                newName: "IsLandingPageImage");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsLandingPageImage",
                table: "ActivitiesImages",
                newName: "IsLANDINGPAGEImage");
        }
    }
}
