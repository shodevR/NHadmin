using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class Addingcutprice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PickupLocation",
                table: "Activities",
                newName: "TagOnThumbnail");

            migrationBuilder.RenameColumn(
                name: "DropLocation",
                table: "Activities",
                newName: "Tag2OfCard");

            migrationBuilder.AddColumn<int>(
                name: "CutPricePercent",
                table: "Activities",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CutPricePercent",
                table: "Activities");

            migrationBuilder.RenameColumn(
                name: "TagOnThumbnail",
                table: "Activities",
                newName: "PickupLocation");

            migrationBuilder.RenameColumn(
                name: "Tag2OfCard",
                table: "Activities",
                newName: "DropLocation");
        }
    }
}
