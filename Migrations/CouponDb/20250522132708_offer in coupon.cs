using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.CouponDb
{
    /// <inheritdoc />
    public partial class offerincoupon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Offer_Button_URL",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Offer_Description",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Offer_Heading",
                table: "Coupon",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Offer_Button_URL",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "Offer_Description",
                table: "Coupon");

            migrationBuilder.DropColumn(
                name: "Offer_Heading",
                table: "Coupon");
        }
    }
}
