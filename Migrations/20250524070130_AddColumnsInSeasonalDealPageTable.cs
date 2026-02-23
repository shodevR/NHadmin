using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnsInSeasonalDealPageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppPageThumbnailAlt",
                table: "SeasonalDealPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "SeasonalDealPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PageThumbnailAlt",
                table: "SeasonalDealPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppPageThumbnailAlt",
                table: "SeasonalDealPage");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "SeasonalDealPage");

            migrationBuilder.DropColumn(
                name: "PageThumbnailAlt",
                table: "SeasonalDealPage");
        }
    }
}
