using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class AddedColumnsinStaycations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BeachesNearby",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosestAirports",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublicTransport",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RestaurantsAndCafes",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TopAttractions",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsNearBy",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BeachesNearby",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "ClosestAirports",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "PublicTransport",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "RestaurantsAndCafes",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "TopAttractions",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "WhatsNearBy",
                table: "Staycations");
        }
    }
}
