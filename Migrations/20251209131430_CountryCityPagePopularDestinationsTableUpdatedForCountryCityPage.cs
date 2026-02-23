using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class CountryCityPagePopularDestinationsTableUpdatedForCountryCityPage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "CountryCityPagePopularDestinations");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "CountryCityPagePopularDestinations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CountryCityPagePopularDestinations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "CountryCityPagePopularDestinations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
