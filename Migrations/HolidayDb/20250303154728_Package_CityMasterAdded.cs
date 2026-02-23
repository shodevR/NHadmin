using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class Package_CityMasterAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "isVisaIncluded",
                table: "Package_Details",
                newName: "IsVisaIncluded");

            migrationBuilder.RenameColumn(
                name: "isMealsIncluded",
                table: "Package_Details",
                newName: "IsMealsIncluded");

            migrationBuilder.RenameColumn(
                name: "isActivityIncluded",
                table: "Package_Details",
                newName: "IsActivityIncluded");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsVisaIncluded",
                table: "Package_Details",
                newName: "isVisaIncluded");

            migrationBuilder.RenameColumn(
                name: "IsMealsIncluded",
                table: "Package_Details",
                newName: "isMealsIncluded");

            migrationBuilder.RenameColumn(
                name: "IsActivityIncluded",
                table: "Package_Details",
                newName: "isActivityIncluded");
        }
    }
}
