using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class TablesmodifiedForCountryCityPage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MediaUrl",
                table: "CountryCityPageTopBanner",
                newName: "WebImageUrl");

            migrationBuilder.RenameColumn(
                name: "AltTag",
                table: "CountryCityPageTopBanner",
                newName: "WebAltTag");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "CountryCityPageMidBanner",
                newName: "WebImageUrl");

            migrationBuilder.RenameColumn(
                name: "AppRedirectRoute",
                table: "CountryCityPageMidBanner",
                newName: "WebAltTag");

            migrationBuilder.RenameColumn(
                name: "AltTag",
                table: "CountryCityPageMidBanner",
                newName: "MobileRedirectRoute");

            migrationBuilder.AddColumn<string>(
                name: "MobileAltTag",
                table: "CountryCityPageTopBanner",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileImageUrl",
                table: "CountryCityPageTopBanner",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VideoIframe",
                table: "CountryCityPageTopBanner",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileAltTag",
                table: "CountryCityPageMidBanner",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MobileImageUrl",
                table: "CountryCityPageMidBanner",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MobileAltTag",
                table: "CountryCityPageTopBanner");

            migrationBuilder.DropColumn(
                name: "MobileImageUrl",
                table: "CountryCityPageTopBanner");

            migrationBuilder.DropColumn(
                name: "VideoIframe",
                table: "CountryCityPageTopBanner");

            migrationBuilder.DropColumn(
                name: "MobileAltTag",
                table: "CountryCityPageMidBanner");

            migrationBuilder.DropColumn(
                name: "MobileImageUrl",
                table: "CountryCityPageMidBanner");

            migrationBuilder.RenameColumn(
                name: "WebImageUrl",
                table: "CountryCityPageTopBanner",
                newName: "MediaUrl");

            migrationBuilder.RenameColumn(
                name: "WebAltTag",
                table: "CountryCityPageTopBanner",
                newName: "AltTag");

            migrationBuilder.RenameColumn(
                name: "WebImageUrl",
                table: "CountryCityPageMidBanner",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "WebAltTag",
                table: "CountryCityPageMidBanner",
                newName: "AppRedirectRoute");

            migrationBuilder.RenameColumn(
                name: "MobileRedirectRoute",
                table: "CountryCityPageMidBanner",
                newName: "AltTag");
        }
    }
}
