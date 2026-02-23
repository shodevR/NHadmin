using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class dynamicimage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BannerImage",
                table: "Package_DynamicPageDetails");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Package_DynamicPageDetails");

            migrationBuilder.CreateTable(
                name: "Package_DynamicBannerImage",
                columns: table => new
                {
                    DynamicBannerImageid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pageid = table.Column<int>(type: "int", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_DynamicBannerImage", x => x.DynamicBannerImageid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Package_DynamicBannerImage");

            migrationBuilder.AddColumn<string>(
                name: "BannerImage",
                table: "Package_DynamicPageDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Package_DynamicPageDetails",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
