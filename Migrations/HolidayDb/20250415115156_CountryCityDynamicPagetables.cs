using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class CountryCityDynamicPagetables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CountryCityDynamicPage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryCityDynamicPage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CountryCityDynamicPageBannerImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PageId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    imageURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    imageAlt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ButtonURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    statusflag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryCityDynamicPageBannerImages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CountryCityDynamicPageHeading",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PageId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    statusflag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryCityDynamicPageHeading", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CountryCityDynamicPagePackage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PageId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    statusflag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryCityDynamicPagePackage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CountryCityDynamicPageRaating",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PageId = table.Column<int>(type: "int", nullable: false),
                    TripAdvisorRating = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrustpilotRating = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GoogleRating = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReviewsRating = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    statusflag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryCityDynamicPageRaating", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CountryCityDynamicPage");

            migrationBuilder.DropTable(
                name: "CountryCityDynamicPageBannerImages");

            migrationBuilder.DropTable(
                name: "CountryCityDynamicPageHeading");

            migrationBuilder.DropTable(
                name: "CountryCityDynamicPagePackage");

            migrationBuilder.DropTable(
                name: "CountryCityDynamicPageRaating");
        }
    }
}
