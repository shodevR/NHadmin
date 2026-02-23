using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.BlogDb
{
    /// <inheritdoc />
    public partial class createdbyinBlogandTravelGuide : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "TravelGuideDescription",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "TravelGuideDescription",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "TravelGuideDescription",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "TravelGuideDescription",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "TravelGuideDescList",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "TravelGuideDescList",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "TravelGuideDescList",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "TravelGuideDescList",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "TravelGuide",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "TravelGuide",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "TravelGuide",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "TravelGuide",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "BlogFaq",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "BlogFaq",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "BlogFaq",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "BlogFaq",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "BlogDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "BlogDetail",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "BlogDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "BlogDetail",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TravelGuideDescription");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "TravelGuideDescription");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "TravelGuideDescription");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "TravelGuideDescription");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TravelGuideDescList");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "TravelGuideDescList");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "TravelGuideDescList");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "TravelGuideDescList");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TravelGuide");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "TravelGuide");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "TravelGuide");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "TravelGuide");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "BlogFaq");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "BlogFaq");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "BlogFaq");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "BlogFaq");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "BlogDetail");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "BlogDetail");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "BlogDetail");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "BlogDetail");
        }
    }
}
