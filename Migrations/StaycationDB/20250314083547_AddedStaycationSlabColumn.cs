using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class AddedStaycationSlabColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SlabId",
                table: "StaycationBuyingPrices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "StaycationBuyingPrices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "StaycationId",
                table: "StaycationBuyingPrices",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SlabId",
                table: "StaycationBuyingPrices");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "StaycationBuyingPrices");

            migrationBuilder.DropColumn(
                name: "StaycationId",
                table: "StaycationBuyingPrices");
        }
    }
}
