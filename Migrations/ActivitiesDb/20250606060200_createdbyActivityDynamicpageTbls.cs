using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class createdbyActivityDynamicpageTbls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPageRaating",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPageRaating",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPageRaating",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPageRaating",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPagePackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPagePackage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPagePackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPagePackage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPageHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPageHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPageHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPageHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPageBannerImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPageBannerImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPageBannerImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPageBannerImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivityCountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivityCountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivityCountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivityCountryCityDynamicPage");
        }
    }
}
