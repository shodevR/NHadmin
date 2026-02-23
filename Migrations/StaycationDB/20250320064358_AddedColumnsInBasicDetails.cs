using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class AddedColumnsInBasicDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HotelCategory",
                table: "Staycations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeatured",
                table: "Staycations",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsGuestLove",
                table: "Staycations",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Locality",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfReviews",
                table: "Staycations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "Staycations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewRemark",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HotelCategory",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "IsFeatured",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "IsGuestLove",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "Locality",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "NoOfReviews",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "ReviewRemark",
                table: "Staycations");
        }
    }
}
