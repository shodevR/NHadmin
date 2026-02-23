using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class UpdateActivityMapIncluded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "ActivityMapIncluded");

            migrationBuilder.RenameColumn(
                name: "IncludedId",
                table: "ActivityMapIncluded",
                newName: "IncludesTypeId");

            migrationBuilder.RenameColumn(
                name: "Active",
                table: "ActivityMapIncluded",
                newName: "IsActive");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "ActivityMapIncluded",
                newName: "Active");

            migrationBuilder.RenameColumn(
                name: "IncludesTypeId",
                table: "ActivityMapIncluded",
                newName: "IncludedId");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "ActivityMapIncluded",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
