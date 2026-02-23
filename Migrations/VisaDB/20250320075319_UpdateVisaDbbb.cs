using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.VisaDB
{
    /// <inheritdoc />
    public partial class UpdateVisaDbbb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Entry",
                table: "VisaOptions");

            migrationBuilder.DropColumn(
                name: "StayPeriod",
                table: "VisaOptions");

            migrationBuilder.DropColumn(
                name: "Validity",
                table: "VisaOptions");

            migrationBuilder.AddColumn<int>(
                name: "Entry",
                table: "VisaDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "StayPeriod",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Validity",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Entry",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "StayPeriod",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "Validity",
                table: "VisaDetails");

            migrationBuilder.AddColumn<int>(
                name: "Entry",
                table: "VisaOptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "StayPeriod",
                table: "VisaOptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Validity",
                table: "VisaOptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
