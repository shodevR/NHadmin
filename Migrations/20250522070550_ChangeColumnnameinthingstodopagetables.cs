using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class ChangeColumnnameinthingstodopagetables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "slug",
                table: "ThingsToDoPageExploreBeyondData",
                newName: "URL");

            migrationBuilder.AddColumn<string>(
                name: "URL",
                table: "ThingsToDoPageTopLandmarkData",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "URL",
                table: "ThingsToDoPageTopLandmarkData");

            migrationBuilder.RenameColumn(
                name: "URL",
                table: "ThingsToDoPageExploreBeyondData",
                newName: "slug");
        }
    }
}
