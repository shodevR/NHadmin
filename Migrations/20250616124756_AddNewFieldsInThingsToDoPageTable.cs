using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class AddNewFieldsInThingsToDoPageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActivitiesLink",
                table: "ThingsToDoPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DealLink",
                table: "ThingsToDoPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HolidaysLink",
                table: "ThingsToDoPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StaycationsLink",
                table: "ThingsToDoPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TravelUpdateLink",
                table: "ThingsToDoPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VisaLink",
                table: "ThingsToDoPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivitiesLink",
                table: "ThingsToDoPage");

            migrationBuilder.DropColumn(
                name: "DealLink",
                table: "ThingsToDoPage");

            migrationBuilder.DropColumn(
                name: "HolidaysLink",
                table: "ThingsToDoPage");

            migrationBuilder.DropColumn(
                name: "StaycationsLink",
                table: "ThingsToDoPage");

            migrationBuilder.DropColumn(
                name: "TravelUpdateLink",
                table: "ThingsToDoPage");

            migrationBuilder.DropColumn(
                name: "VisaLink",
                table: "ThingsToDoPage");
        }
    }
}
