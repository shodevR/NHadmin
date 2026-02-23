using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class ActivitiesDescriptionsfix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancellationPolicyId",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "IsInstantConfirm",
                table: "ActivitiesDetails");

            migrationBuilder.RenameColumn(
                name: "HighlightsDesc",
                table: "ActivitiesDescriptions",
                newName: "TermsAndConditions");

            migrationBuilder.RenameColumn(
                name: "AdditionalDesc",
                table: "ActivitiesDescriptions",
                newName: "ItineraryDescription");

            migrationBuilder.AddColumn<string>(
                name: "AdditionalInformation",
                table: "ActivitiesDescriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CancellationPolicies",
                table: "ActivitiesDescriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DisciplinaryMeasures",
                table: "ActivitiesDescriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FAQs",
                table: "ActivitiesDescriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HighlightsDescription",
                table: "ActivitiesDescriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HowToRedeem",
                table: "ActivitiesDescriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImportantInformation",
                table: "ActivitiesDescriptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalInformation",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "CancellationPolicies",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "DisciplinaryMeasures",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "FAQs",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "HighlightsDescription",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "HowToRedeem",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "ImportantInformation",
                table: "ActivitiesDescriptions");

            migrationBuilder.RenameColumn(
                name: "TermsAndConditions",
                table: "ActivitiesDescriptions",
                newName: "HighlightsDesc");

            migrationBuilder.RenameColumn(
                name: "ItineraryDescription",
                table: "ActivitiesDescriptions",
                newName: "AdditionalDesc");

            migrationBuilder.AddColumn<int>(
                name: "CancellationPolicyId",
                table: "ActivitiesDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsInstantConfirm",
                table: "ActivitiesDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
