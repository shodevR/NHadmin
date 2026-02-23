using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class StaycationTypeChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SstaycationType");

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "StaycationTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "StaycationTypCode",
                table: "StaycationTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "StaycationTypes");

            migrationBuilder.DropColumn(
                name: "StaycationTypCode",
                table: "StaycationTypes");

            migrationBuilder.CreateTable(
                name: "SstaycationType",
                columns: table => new
                {
                    StaycationTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    StaycationTypCode = table.Column<int>(type: "int", nullable: false),
                    StaycationTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SstaycationType", x => x.StaycationTypeId);
                });
        }
    }
}
