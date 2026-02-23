using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class RemoveIdentityFromColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropPrimaryKey(
            //    name: "PK_StaycationBuyingPrices",
            //    table: "StaycationBuyingPrices");

            migrationBuilder.DropColumn(
                name: "BuyingId",
                table: "StaycationBuyingPrices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BuyingId",
                table: "StaycationBuyingPrices",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK_StaycationBuyingPrices",
            //    table: "StaycationBuyingPrices",
            //    column: "BuyingId");
        }
    }
}
