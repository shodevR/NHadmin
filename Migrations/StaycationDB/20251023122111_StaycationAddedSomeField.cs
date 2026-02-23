using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class StaycationAddedSomeField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TagOnPrice",
                table: "Staycations",
                newName: "TagOnThumbnail");

            migrationBuilder.RenameColumn(
                name: "MidTagline",
                table: "Staycations",
                newName: "Tag2OfCard");

            migrationBuilder.AddColumn<string>(
                name: "CouponTag",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountTag",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GrandTotalTag",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeatsLeftTag",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CouponTag",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "DiscountTag",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "GrandTotalTag",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "SeatsLeftTag",
                table: "Staycations");

            migrationBuilder.RenameColumn(
                name: "TagOnThumbnail",
                table: "Staycations",
                newName: "TagOnPrice");

            migrationBuilder.RenameColumn(
                name: "Tag2OfCard",
                table: "Staycations",
                newName: "MidTagline");
        }
    }
}
