using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class AddTransferAndMealToItinerary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PackageMealId",
                table: "Package_Itinerary",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TransferTypesId",
                table: "Package_Itinerary",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Package_Itinerary_PackageMealId",
                table: "Package_Itinerary",
                column: "PackageMealId");

            migrationBuilder.CreateIndex(
                name: "IX_Package_Itinerary_TransferTypesId",
                table: "Package_Itinerary",
                column: "TransferTypesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Package_Itinerary_Package_Meals_Types_PackageMealId",
                table: "Package_Itinerary",
                column: "PackageMealId",
                principalTable: "Package_Meals_Types",
                principalColumn: "PackageMealId");

            migrationBuilder.AddForeignKey(
                name: "FK_Package_Itinerary_Package_Transfer_Types_TransferTypesId",
                table: "Package_Itinerary",
                column: "TransferTypesId",
                principalTable: "Package_Transfer_Types",
                principalColumn: "TransferTypesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Package_Itinerary_Package_Meals_Types_PackageMealId",
                table: "Package_Itinerary");

            migrationBuilder.DropForeignKey(
                name: "FK_Package_Itinerary_Package_Transfer_Types_TransferTypesId",
                table: "Package_Itinerary");

            migrationBuilder.DropIndex(
                name: "IX_Package_Itinerary_PackageMealId",
                table: "Package_Itinerary");

            migrationBuilder.DropIndex(
                name: "IX_Package_Itinerary_TransferTypesId",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "PackageMealId",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "TransferTypesId",
                table: "Package_Itinerary");
        }
    }
}
