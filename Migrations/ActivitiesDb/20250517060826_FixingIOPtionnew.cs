using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class FixingIOPtionnew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivitiesOptionSlots");

            migrationBuilder.DropColumn(
                name: "CloseTime",
                table: "ActivitiesOptions");

            migrationBuilder.RenameColumn(
                name: "OpenTime",
                table: "ActivitiesOptions",
                newName: "StartTime");

            migrationBuilder.CreateTable(
                name: "ActivitiesOperatingHours",
                columns: table => new
                {
                    OperatingHoursId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    DayId = table.Column<int>(type: "int", nullable: false),
                    OpenTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    CloseTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesOperatingHours", x => x.OperatingHoursId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivitiesOperatingHours");

            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "ActivitiesOptions",
                newName: "OpenTime");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "CloseTime",
                table: "ActivitiesOptions",
                type: "time",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ActivitiesOptionSlots",
                columns: table => new
                {
                    OptionSlotId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    CloseTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    DayId = table.Column<int>(type: "int", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    OpenTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesOptionSlots", x => x.OptionSlotId);
                });
        }
    }
}
