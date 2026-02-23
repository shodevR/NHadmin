using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivityOptionSlotcolumTypechangeapply1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ActivityMapIncluded1",
                table: "ActivityMapIncluded1");

            migrationBuilder.RenameTable(
                name: "ActivityMapIncluded1",
                newName: "ActivityMapIncluded");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActivityMapIncluded",
                table: "ActivityMapIncluded",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ActivityMapIncluded",
                table: "ActivityMapIncluded");

            migrationBuilder.RenameTable(
                name: "ActivityMapIncluded",
                newName: "ActivityMapIncluded1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActivityMapIncluded1",
                table: "ActivityMapIncluded1",
                column: "Id");
        }
    }
}
