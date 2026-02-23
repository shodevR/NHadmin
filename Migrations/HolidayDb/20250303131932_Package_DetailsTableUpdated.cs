using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class Package_DetailsTableUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntryType",
                table: "Package_Details");

            migrationBuilder.DropColumn(
                name: "Tag",
                table: "Package_Details");

            migrationBuilder.RenameColumn(
                name: "Tags",
                table: "Package_Details",
                newName: "TagOnThumbnail");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CountdownDate",
                table: "Package_Details",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<bool>(
                name: "isActivityIncluded",
                table: "Package_Details",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isMealsIncluded",
                table: "Package_Details",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isVisaIncluded",
                table: "Package_Details",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isActivityIncluded",
                table: "Package_Details");

            migrationBuilder.DropColumn(
                name: "isMealsIncluded",
                table: "Package_Details");

            migrationBuilder.DropColumn(
                name: "isVisaIncluded",
                table: "Package_Details");

            migrationBuilder.RenameColumn(
                name: "TagOnThumbnail",
                table: "Package_Details",
                newName: "Tags");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CountdownDate",
                table: "Package_Details",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryType",
                table: "Package_Details",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tag",
                table: "Package_Details",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
