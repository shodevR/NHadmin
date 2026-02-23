using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class enqAddedNewFieldInMultiple : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnquiryFromCountrySource",
                table: "ChatBotLeadForm");

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "HomePagePopupEnquiries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ExitPageEnquiry",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CurrentPageUrl",
                table: "ExitPageEnquiry",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "EnquiryLeadForm",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CurrentPageUrl",
                table: "EnquiryLeadForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "Contactus",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ChatBotLeadForm",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "HomePagePopupEnquiries");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ExitPageEnquiry");

            migrationBuilder.DropColumn(
                name: "CurrentPageUrl",
                table: "ExitPageEnquiry");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "EnquiryLeadForm");

            migrationBuilder.DropColumn(
                name: "CurrentPageUrl",
                table: "EnquiryLeadForm");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "Contactus");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ChatBotLeadForm");

            migrationBuilder.AddColumn<string>(
                name: "EnquiryFromCountrySource",
                table: "ChatBotLeadForm",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
