using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class updatesmartsearch1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SmarPrefferedHotel",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmartExperience",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmartGroup",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmartInclusion",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MobileImage",
                table: "SmartStaycationGroup",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SmarPrefferedHotel",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "SmartExperience",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "SmartGroup",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "SmartInclusion",
                table: "Staycations");

            migrationBuilder.AlterColumn<string>(
                name: "MobileImage",
                table: "SmartStaycationGroup",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
