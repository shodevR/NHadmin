using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivitiesDetailsAddedSomeField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CouponTag",
                table: "ActivitiesDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountTag",
                table: "ActivitiesDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GrandTotalTag",
                table: "ActivitiesDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeatsLeftTag",
                table: "ActivitiesDetails",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CouponTag",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "DiscountTag",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "GrandTotalTag",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "SeatsLeftTag",
                table: "ActivitiesDetails");
        }
    }
}
