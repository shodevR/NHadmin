using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class InclusionTable1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Inclusion",
                table: "Inclusion");

            migrationBuilder.RenameTable(
                name: "Inclusion",
                newName: "ActivityInclusion");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActivityInclusion",
                table: "ActivityInclusion",
                column: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ActivityInclusion",
                table: "ActivityInclusion");

            migrationBuilder.RenameTable(
                name: "ActivityInclusion",
                newName: "Inclusion");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Inclusion",
                table: "Inclusion",
                column: "ID");
        }
    }
}
