using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HotelDb
{
    /// <inheritdoc />
    public partial class namefieldaddinreviewforhotel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReviewSectionType",
                table: "HotelReviews");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "HotelReviews",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserName",
                table: "HotelReviews");

            migrationBuilder.AddColumn<int>(
                name: "ReviewSectionType",
                table: "HotelReviews",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
