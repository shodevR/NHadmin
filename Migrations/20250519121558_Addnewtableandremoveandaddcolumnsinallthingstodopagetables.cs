using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class Addnewtableandremoveandaddcolumnsinallthingstodopagetables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageWhatToDo");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageWhatToDo");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageTrendingTourPackages");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageTrendingTourPackages");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageTravelInsights");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageTravelInsights");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageTopLandmarks");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageTopLandmarks");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageNearby");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageNearby");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageImages");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageImages");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageFAQ");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageFAQ");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageExploreBeyond");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageExploreBeyond");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "CountryEnum",
                table: "ThingsToDoPageActivity");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageWhatToDo",
                newName: "ThingsToDoPageId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageTrendingTourPackages",
                newName: "ThingsToDoPageId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageTravelInsights",
                newName: "ThingsToDoPageId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageTopLandmarks",
                newName: "ThingsToDoPageId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageNearby",
                newName: "ThingsToDoPageId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageImages",
                newName: "ThingsToDoPageId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageFAQ",
                newName: "ThingsToDoPageId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageExploreBeyond",
                newName: "ThingsToDoPageId");

            migrationBuilder.RenameColumn(
                name: "CountryId",
                table: "ThingsToDoPageActivity",
                newName: "ThingsToDoPageId");

            migrationBuilder.CreateTable(
                name: "ThingsToDoPage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Thumbnail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Alt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryEnum = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThingsToDoPage", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThingsToDoPage");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageWhatToDo",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageTrendingTourPackages",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageTravelInsights",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageTopLandmarks",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageNearby",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageImages",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageFAQ",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageExploreBeyond",
                newName: "CountryId");

            migrationBuilder.RenameColumn(
                name: "ThingsToDoPageId",
                table: "ThingsToDoPageActivity",
                newName: "CountryId");

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageWhatToDo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageWhatToDo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageTrendingTourPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageTrendingTourPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageTravelInsights",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageTravelInsights",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageTopLandmarks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageTopLandmarks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageNearby",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageNearby",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageFAQ",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageFAQ",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageExploreBeyond",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageExploreBeyond",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "ThingsToDoPageActivity",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryEnum",
                table: "ThingsToDoPageActivity",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
