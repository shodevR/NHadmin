using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivitiesBuyingPricesFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RowNo",
                table: "ActivitiesBuyingPrice");

            migrationBuilder.RenameColumn(
                name: "Slabid",
                table: "ActivitiesBuyingPrice",
                newName: "SlabId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SlabId",
                table: "ActivitiesBuyingPrice",
                newName: "Slabid");

            migrationBuilder.AddColumn<int>(
                name: "RowNo",
                table: "ActivitiesBuyingPrice",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
