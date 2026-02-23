using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class AddHomePageVisaTableAndChangesOldTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "HomePageTopFeaturedDestinations",
                newName: "Data");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "HomePageStaycationsCityBreaks",
                newName: "Data");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "HomePageDiscoverPackages",
                newName: "Data");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "HomePageActivities",
                newName: "Data");

            migrationBuilder.CreateTable(
                name: "HomePageVisaAssistance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ViewAllLink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomePageVisaAssistance", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HomePageVisaAssistance");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "HomePageTopFeaturedDestinations",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "HomePageStaycationsCityBreaks",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "HomePageDiscoverPackages",
                newName: "Date");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "HomePageActivities",
                newName: "Date");
        }
    }
}
