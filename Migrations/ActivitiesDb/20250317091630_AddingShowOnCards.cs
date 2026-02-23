using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class AddingShowOnCards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "Modifiedby",
            //    table: "Activities");

            migrationBuilder.AddColumn<string>(
                name: "TransferName",
                table: "ActivitiesTransfers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Showoncards",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityID = table.Column<int>(type: "int", nullable: false),
                    InstantConfirmation = table.Column<bool>(type: "bit", nullable: false),
                    Transfers = table.Column<bool>(type: "bit", nullable: false),
                    TourGuide = table.Column<bool>(type: "bit", nullable: false),
                    FreeCancellation = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Showoncards", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Showoncards");

            migrationBuilder.DropColumn(
                name: "TransferName",
                table: "ActivitiesTransfers");

            migrationBuilder.AddColumn<string>(
                name: "Modifiedby",
                table: "Activities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
