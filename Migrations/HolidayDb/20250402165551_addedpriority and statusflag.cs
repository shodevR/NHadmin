using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class addedpriorityandstatusflag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Priority",
                table: "PageOptions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "Package_DynamicBannerImage",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Priority",
                table: "PageOptions");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "Package_DynamicBannerImage");
        }
    }
}
