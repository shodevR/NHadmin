using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class InclusionTable12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShortDescription",
                table: "ActivitiesDescriptions");

            migrationBuilder.RenameColumn(
                name: "TermsNCondition",
                table: "ActivitiesDescriptions",
                newName: "DescriptionTitle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DescriptionTitle",
                table: "ActivitiesDescriptions",
                newName: "TermsNCondition");

            migrationBuilder.AddColumn<string>(
                name: "ShortDescription",
                table: "ActivitiesDescriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
