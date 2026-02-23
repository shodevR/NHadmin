using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivitiesMapIncluded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "ActivitiesMapIncluded",
                newName: "IsActiveOnList");

            migrationBuilder.AddColumn<bool>(
                name: "IsActiveOnDetails",
                table: "ActivitiesMapIncluded",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActiveOnDetails",
                table: "ActivitiesMapIncluded");

            migrationBuilder.RenameColumn(
                name: "IsActiveOnList",
                table: "ActivitiesMapIncluded",
                newName: "IsActive");
        }
    }
}
