using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.VisaDB
{
    /// <inheritdoc />
    public partial class UpdateVisaDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Eligiblitytext",
                table: "Descriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Holidayassit",
                table: "Descriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Visadocs",
                table: "Descriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "specialnotes",
                table: "Descriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Howtoapplies",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Visaid = table.Column<int>(type: "int", nullable: false),
                    Applytext = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionEntDescriptionID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Howtoapplies", x => x.id);
                    table.ForeignKey(
                        name: "FK_Howtoapplies_Descriptions_DescriptionEntDescriptionID",
                        column: x => x.DescriptionEntDescriptionID,
                        principalTable: "Descriptions",
                        principalColumn: "DescriptionID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Howtoapplies_DescriptionEntDescriptionID",
                table: "Howtoapplies",
                column: "DescriptionEntDescriptionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Howtoapplies");

            migrationBuilder.DropColumn(
                name: "Eligiblitytext",
                table: "Descriptions");

            migrationBuilder.DropColumn(
                name: "Holidayassit",
                table: "Descriptions");

            migrationBuilder.DropColumn(
                name: "Visadocs",
                table: "Descriptions");

            migrationBuilder.DropColumn(
                name: "specialnotes",
                table: "Descriptions");
        }
    }
}
