using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class updatedescriptionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FullDescription",
                table: "StaycationDescriptions");

            migrationBuilder.RenameColumn(
                name: "TermsNCondition",
                table: "StaycationDescriptions",
                newName: "DescriptionName");

            migrationBuilder.RenameColumn(
                name: "ShortDescription",
                table: "StaycationDescriptions",
                newName: "Description");

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "StaycationDescriptions",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "StaycationDescriptions");

            migrationBuilder.RenameColumn(
                name: "DescriptionName",
                table: "StaycationDescriptions",
                newName: "TermsNCondition");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "StaycationDescriptions",
                newName: "ShortDescription");

            migrationBuilder.AddColumn<string>(
                name: "FullDescription",
                table: "StaycationDescriptions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
