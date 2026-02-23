using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class discover : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "DiscoverOpt");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "DiscoverOpt");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "DiscoverOpt",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "DiscoverOpt");

            migrationBuilder.AddColumn<int>(
                name: "City",
                table: "DiscoverOpt",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Country",
                table: "DiscoverOpt",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
