using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class createdbyinSeasonaldealstbls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "SeasonalDealPagePackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "SeasonalDealPagePackage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "SeasonalDealPagePackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SeasonalDealPagePackage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "SeasonalDealPageHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "SeasonalDealPageHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "SeasonalDealPageHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SeasonalDealPageHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "SeasonalDealPageFAQ",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "SeasonalDealPageFAQ",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "SeasonalDealPageFAQ",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SeasonalDealPageFAQ",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "SeasonalDealPageBannerImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "SeasonalDealPageBannerImage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "SeasonalDealPageBannerImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SeasonalDealPageBannerImage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "SeasonalDealPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "SeasonalDealPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "SeasonalDealPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SeasonalDealPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SeasonalDealPagePackage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "SeasonalDealPagePackage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SeasonalDealPagePackage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SeasonalDealPagePackage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SeasonalDealPageHeading");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "SeasonalDealPageHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SeasonalDealPageHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SeasonalDealPageHeading");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SeasonalDealPageFAQ");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "SeasonalDealPageFAQ");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SeasonalDealPageFAQ");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SeasonalDealPageFAQ");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SeasonalDealPageBannerImage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "SeasonalDealPageBannerImage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SeasonalDealPageBannerImage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SeasonalDealPageBannerImage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SeasonalDealPage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "SeasonalDealPage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SeasonalDealPage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SeasonalDealPage");
        }
    }
}
