using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class RemovingCutPriceInSellingPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CutPrice",
                table: "StaycationSellingPrices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CutPrice",
                table: "StaycationSellingPrices",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
