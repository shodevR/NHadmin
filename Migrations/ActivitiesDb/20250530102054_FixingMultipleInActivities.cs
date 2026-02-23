using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class FixingMultipleInActivities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageLogoPath",
                table: "ActivitiesType",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

           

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

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "ActivitiesCancellationPolicy",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageLogoPath",
                table: "ActivitiesType");

            

            migrationBuilder.DropColumn(
                name: "CancellationPolicyId",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "IsInstantConfirm",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "ActivitiesCancellationPolicy");
        }
    }
}
