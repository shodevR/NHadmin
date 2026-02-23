using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class changestaycationTableColumnNameTypeIntToString : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StaycationTypeId",
                table: "Staycations");

            migrationBuilder.AddColumn<string>(
                name: "StaycationTypeIds",
                table: "Staycations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StaycationTypeIds",
                table: "Staycations");

            migrationBuilder.AddColumn<int>(
                name: "StaycationTypeId",
                table: "Staycations",
                type: "int",
                nullable: true);
        }
    }
}
