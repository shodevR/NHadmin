using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class addcountryenuminhomepagetabes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "HomePageVisaAssistance",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "HomePageTopFeaturedDestinations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "HomePageStaycationsCityBreaks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "HomePageHeding",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "HomePageDiscoverPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "HomePageBannerImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "HomePageActivities",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "HomePageVisaAssistance");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "HomePageTopFeaturedDestinations");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "HomePageStaycationsCityBreaks");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "HomePageHeding");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "HomePageDiscoverPackages");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "HomePageBannerImage");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "HomePageActivities");
        }
    }
}
