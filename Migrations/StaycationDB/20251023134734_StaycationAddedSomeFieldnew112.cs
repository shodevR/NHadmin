using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class StaycationAddedSomeFieldnew112 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TagOnThumbnail",
                table: "Staycations",
                newName: "TagOnPrice");

            migrationBuilder.RenameColumn(
                name: "Tag2OfCard",
                table: "Staycations",
                newName: "MidTagline");

            migrationBuilder.RenameColumn(
                name: "CutPricePercent",
                table: "Staycations",
                newName: "CutPrice");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TagOnPrice",
                table: "Staycations",
                newName: "TagOnThumbnail");

            migrationBuilder.RenameColumn(
                name: "MidTagline",
                table: "Staycations",
                newName: "Tag2OfCard");

            migrationBuilder.RenameColumn(
                name: "CutPrice",
                table: "Staycations",
                newName: "CutPricePercent");
        }
    }
}
