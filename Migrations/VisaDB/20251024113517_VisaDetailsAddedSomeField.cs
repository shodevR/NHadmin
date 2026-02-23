using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.VisaDB
{
    /// <inheritdoc />
    public partial class VisaDetailsAddedSomeField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CouponTag",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountTag",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GrandTotalTag",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeatsLeftTag",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tag2OfCard",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TagOnThumbnail",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CouponTag",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "DiscountTag",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "GrandTotalTag",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "SeatsLeftTag",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "Tag2OfCard",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "TagOnThumbnail",
                table: "VisaDetails");
        }
    }
}
