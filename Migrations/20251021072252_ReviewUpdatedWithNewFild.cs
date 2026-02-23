using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class ReviewUpdatedWithNewFild : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublish",
                table: "Review",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ServiceId",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "Review",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublish",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "Review");
        }
    }
}
