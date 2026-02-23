using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class HidenFooterAdded_in_SeasonalDealPageCategory_And_CommonCountryCityDynamicPage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FooterHeading",
                table: "SeasonalDealPageCategory",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FooterHeading",
                table: "CommonCountryCityDynamicPage",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FooterHeading",
                table: "SeasonalDealPageCategory");

            migrationBuilder.DropColumn(
                name: "FooterHeading",
                table: "CommonCountryCityDynamicPage");
        }
    }
}
