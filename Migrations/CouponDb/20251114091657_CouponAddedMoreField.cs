using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.CouponDb
{
    /// <inheritdoc />
    public partial class CouponAddedMoreField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "Coupon");

            migrationBuilder.RenameColumn(
                name: "ModuleServiceId",
                table: "Coupon",
                newName: "VisaIds");

            migrationBuilder.AddColumn<string>(
                name: "ActivityIds",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HolidayIds",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HotelIds",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StaycationIds",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivityIds",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "HolidayIds",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "HotelIds",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "StaycationIds",
                table: "Coupon");

            migrationBuilder.RenameColumn(
                name: "VisaIds",
                table: "Coupon",
                newName: "ModuleServiceId");

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "Coupon",
                type: "int",
                nullable: true);
        }
    }
}
