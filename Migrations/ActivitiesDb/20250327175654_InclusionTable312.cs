using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class InclusionTable312 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullDescription",
                table: "ActivitiesDescriptions",
                newName: "HighlightsDesc");

            migrationBuilder.RenameColumn(
                name: "DescriptionTitle",
                table: "ActivitiesDescriptions",
                newName: "AdditionalDesc");

            migrationBuilder.RenameColumn(
                name: "DescriptionId",
                table: "ActivitiesDescriptions",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HighlightsDesc",
                table: "ActivitiesDescriptions",
                newName: "FullDescription");

            migrationBuilder.RenameColumn(
                name: "AdditionalDesc",
                table: "ActivitiesDescriptions",
                newName: "DescriptionTitle");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ActivitiesDescriptions",
                newName: "DescriptionId");
        }
    }
}
