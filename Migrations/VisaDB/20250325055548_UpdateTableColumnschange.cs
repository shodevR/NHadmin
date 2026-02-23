using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.VisaDB
{
    /// <inheritdoc />
    public partial class UpdateTableColumnschange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SEOKeywords",
                table: "VisaDetails");

            migrationBuilder.RenameColumn(
                name: "SEOName",
                table: "VisaDetails",
                newName: "offers");

            migrationBuilder.AddColumn<decimal>(
                name: "CutPrice",
                table: "VisaDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CutPrice",
                table: "VisaDetails");

            migrationBuilder.RenameColumn(
                name: "offers",
                table: "VisaDetails",
                newName: "SEOName");

            migrationBuilder.AddColumn<string>(
                name: "SEOKeywords",
                table: "VisaDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
