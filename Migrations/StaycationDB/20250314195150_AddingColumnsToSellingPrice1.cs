using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class AddingColumnsToSellingPrice1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropPrimaryKey(
            //    name: "PK_StaycationSellingPrices",
            //    table: "StaycationSellingPrices");

            migrationBuilder.DropColumn(
                name: "SellingId",
                table: "StaycationSellingPrices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "SellingId",
            //    table: "StaycationSellingPrices",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0)
            //    .Annotation("SqlServer:Identity", "1, 1");

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK_StaycationSellingPrices",
            //    table: "StaycationSellingPrices",
            //    column: "SellingId");
        }
    }
}
