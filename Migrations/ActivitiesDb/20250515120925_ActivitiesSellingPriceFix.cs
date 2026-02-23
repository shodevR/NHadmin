using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivitiesSellingPriceFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgentId",
                table: "ActivitiesSellingPrice");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "ActivitiesSellingPrice");

            migrationBuilder.DropColumn(
                name: "RowNo",
                table: "ActivitiesSellingPrice");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AgentId",
                table: "ActivitiesSellingPrice",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "ActivitiesSellingPrice",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RowNo",
                table: "ActivitiesSellingPrice",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
