using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class addActivityCountryCityPageTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.CreateTable(
                name: "ActivityCountryCityDynamicPage",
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
                    table.PrimaryKey("PK_ActivityCountryCityDynamicPage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityCountryCityDynamicPageBannerImages",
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
                    table.PrimaryKey("PK_ActivityCountryCityDynamicPageBannerImages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityCountryCityDynamicPageHeading",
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
                    table.PrimaryKey("PK_ActivityCountryCityDynamicPageHeading", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityCountryCityDynamicPagePackage",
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
                    table.PrimaryKey("PK_ActivityCountryCityDynamicPagePackage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityCountryCityDynamicPageRaating",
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
                    table.PrimaryKey("PK_ActivityCountryCityDynamicPageRaating", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityCountryCityDynamicPage");

            migrationBuilder.DropTable(
                name: "ActivityCountryCityDynamicPageBannerImages");

            migrationBuilder.DropTable(
                name: "ActivityCountryCityDynamicPageHeading");

            migrationBuilder.DropTable(
                name: "ActivityCountryCityDynamicPagePackage");

            migrationBuilder.DropTable(
                name: "ActivityCountryCityDynamicPageRaating");

            
        }
    }
}
