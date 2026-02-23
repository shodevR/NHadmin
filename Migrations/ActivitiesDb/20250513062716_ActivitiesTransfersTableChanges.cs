using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivitiesTransfersTableChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransferName",
                table: "ActivitiesTransfers");

            migrationBuilder.RenameColumn(
                name: "Transferid",
                table: "ActivitiesTransfers",
                newName: "TransferId");

            migrationBuilder.RenameColumn(
                name: "Mapid",
                table: "ActivitiesTransfers",
                newName: "ActivitiesTransfersId");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ActivitiesTransfers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ActivitiesTransfers");

            migrationBuilder.RenameColumn(
                name: "TransferId",
                table: "ActivitiesTransfers",
                newName: "Transferid");

            migrationBuilder.RenameColumn(
                name: "ActivitiesTransfersId",
                table: "ActivitiesTransfers",
                newName: "Mapid");

            migrationBuilder.AddColumn<string>(
                name: "TransferName",
                table: "ActivitiesTransfers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
