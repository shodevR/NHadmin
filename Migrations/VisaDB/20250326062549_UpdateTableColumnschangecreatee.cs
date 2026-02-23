using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.VisaDB
{
    /// <inheritdoc />
    public partial class UpdateTableColumnschangecreatee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Howtoapplies_Descriptions_DescriptionEntDescriptionID",
                table: "Howtoapplies");

            migrationBuilder.DropIndex(
                name: "IX_Howtoapplies_DescriptionEntDescriptionID",
                table: "Howtoapplies");

            migrationBuilder.DropColumn(
                name: "DescriptionEntDescriptionID",
                table: "Howtoapplies");

            migrationBuilder.DropColumn(
                name: "FAQs",
                table: "Descriptions");

            migrationBuilder.DropColumn(
                name: "HowToApply",
                table: "Descriptions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DescriptionEntDescriptionID",
                table: "Howtoapplies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FAQs",
                table: "Descriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HowToApply",
                table: "Descriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Howtoapplies_DescriptionEntDescriptionID",
                table: "Howtoapplies",
                column: "DescriptionEntDescriptionID");

            migrationBuilder.AddForeignKey(
                name: "FK_Howtoapplies_Descriptions_DescriptionEntDescriptionID",
                table: "Howtoapplies",
                column: "DescriptionEntDescriptionID",
                principalTable: "Descriptions",
                principalColumn: "DescriptionID");
        }
    }
}
