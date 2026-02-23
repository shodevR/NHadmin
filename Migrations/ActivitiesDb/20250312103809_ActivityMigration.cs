using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivityMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TourTypeName",
                table: "ActivitiesType",
                newName: "ActivityTypeName");

            migrationBuilder.RenameColumn(
                name: "TourTypeId",
                table: "ActivitiesType",
                newName: "ActivityTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ActivityTypeName",
                table: "ActivitiesType",
                newName: "TourTypeName");

            migrationBuilder.RenameColumn(
                name: "ActivityTypeId",
                table: "ActivitiesType",
                newName: "TourTypeId");
        }
    }
}
