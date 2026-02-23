using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.CouponDb
{
    /// <inheritdoc />
    public partial class UpdateCouponTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DiscountCategory",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsAutoApply",
                table: "Coupon",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ModuleId",
                table: "Coupon",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModuleServiceId",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PerAdultMaxDiscount",
                table: "Coupon",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PerAdultMinSpend",
                table: "Coupon",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PerAdultPercentage_Amount",
                table: "Coupon",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PerChildMaxDiscount",
                table: "Coupon",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PerChildMinSpend",
                table: "Coupon",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PerChildPercentage_Amount",
                table: "Coupon",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountCategory",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "IsAutoApply",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "ModuleId",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "ModuleServiceId",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "PerAdultMaxDiscount",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "PerAdultMinSpend",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "PerAdultPercentage_Amount",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "PerChildMaxDiscount",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "PerChildMinSpend",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "PerChildPercentage_Amount",
                table: "Coupon");
        }
    }
}
