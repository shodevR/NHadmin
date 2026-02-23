using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class AddStaycationCountryCityPageTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StaycationCountryCityDynamicPage",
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
                    table.PrimaryKey("PK_StaycationCountryCityDynamicPage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaycationCountryCityDynamicPageBannerImages",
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
                    table.PrimaryKey("PK_StaycationCountryCityDynamicPageBannerImages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaycationCountryCityDynamicPageHeading",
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
                    table.PrimaryKey("PK_StaycationCountryCityDynamicPageHeading", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaycationCountryCityDynamicPagePackage",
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
                    table.PrimaryKey("PK_StaycationCountryCityDynamicPagePackage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaycationCountryCityDynamicPageRaating",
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
                    table.PrimaryKey("PK_StaycationCountryCityDynamicPageRaating", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StaycationCountryCityDynamicPage");

            migrationBuilder.DropTable(
                name: "StaycationCountryCityDynamicPageBannerImages");

            migrationBuilder.DropTable(
                name: "StaycationCountryCityDynamicPageHeading");

            migrationBuilder.DropTable(
                name: "StaycationCountryCityDynamicPagePackage");

            migrationBuilder.DropTable(
                name: "StaycationCountryCityDynamicPageRaating");
        }
    }
}
