using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class AddedColumnsINPackageItineray : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActivityText",
                table: "Package_Itinerary",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FlightText",
                table: "Package_Itinerary",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HotelStayText",
                table: "Package_Itinerary",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransferText",
                table: "Package_Itinerary",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivityText",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "FlightText",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "HotelStayText",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "TransferText",
                table: "Package_Itinerary");
        }
    }
}
