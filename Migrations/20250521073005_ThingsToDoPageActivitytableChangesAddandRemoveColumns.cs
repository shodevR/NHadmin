using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class ThingsToDoPageActivitytableChangesAddandRemoveColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "Highlights",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "Hour",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "Reviews",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "TimeFrom",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "TimeTo",
                table: "ThingsToDoPageActivity");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "ThingsToDoPageActivity",
                newName: "ActivityIds");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ActivityIds",
                table: "ThingsToDoPageActivity",
                newName: "Title");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ThingsToDoPageActivity",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Highlights",
                table: "ThingsToDoPageActivity",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Hour",
                table: "ThingsToDoPageActivity",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Reviews",
                table: "ThingsToDoPageActivity",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TimeFrom",
                table: "ThingsToDoPageActivity",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TimeTo",
                table: "ThingsToDoPageActivity",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
