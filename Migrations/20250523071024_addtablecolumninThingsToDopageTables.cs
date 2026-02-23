using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class addtablecolumninThingsToDopageTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Alt",
                table: "ThingsToDoPageTopLandmarkData",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Alt",
                table: "ThingsToDoPageImages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Alt",
                table: "ThingsToDoPageExploreBeyondData",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Alt",
                table: "ThingsToDoPageTopLandmarkData");

            migrationBuilder.DropColumn(
                name: "Alt",
                table: "ThingsToDoPageImages");

            migrationBuilder.DropColumn(
                name: "Alt",
                table: "ThingsToDoPageExploreBeyondData");
        }
    }
}
