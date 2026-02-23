using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class HomePagePopupEnquiriesAddedSomeField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmailOrPhone",
                table: "HomePagePopupEnquiries",
                newName: "Email");

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                table: "HomePagePopupEnquiries",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CountryCode",
                table: "HomePagePopupEnquiries");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "HomePagePopupEnquiries",
                newName: "EmailOrPhone");
        }
    }
}
