using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.BlogDb
{
    /// <inheritdoc />
    public partial class TGtablesupdate3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ListTitle",
                table: "TravelGuideDescList",
                newName: "ImagePath");

            migrationBuilder.AddColumn<string>(
                name: "ImageAltText",
                table: "TravelGuideDescList",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageAltText",
                table: "TravelGuideDescList");

            migrationBuilder.RenameColumn(
                name: "ImagePath",
                table: "TravelGuideDescList",
                newName: "ListTitle");
        }
    }
}
