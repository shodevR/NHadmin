using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HotelDb
{
    /// <inheritdoc />
    public partial class HotelM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "forCountry",
                table: "TopCity",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "isIndiaExclusive",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isUAEExclusive",
                table: "Hotels",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "forCountry",
                table: "DiscoveredCountry",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "forCountry",
                table: "TopCity");

            migrationBuilder.DropColumn(
                name: "isIndiaExclusive",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "isUAEExclusive",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "forCountry",
                table: "DiscoveredCountry");
        }
    }
}
