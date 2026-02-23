using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class addedcreatedbyBannerReviewSeoMsTbls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "SEOTitles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "SEOTitles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "SEOTitles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SEOTitles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Review",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "MissionStatement",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "MissionStatement",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "MissionStatement",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "MissionStatement",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "FooterHeadingLinks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "FooterHeadingLinks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "FooterHeadingLinks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "FooterHeadingLinks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "FooterHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "FooterHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "FooterHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "FooterHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "BannerImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "BannerImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "BannerImage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SEOTitles");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "SEOTitles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SEOTitles");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SEOTitles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "MissionStatement");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "MissionStatement");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "MissionStatement");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "MissionStatement");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FooterHeadingLinks");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "FooterHeadingLinks");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "FooterHeadingLinks");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "FooterHeadingLinks");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FooterHeading");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "FooterHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "FooterHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "FooterHeading");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "BannerImage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "BannerImage");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "BannerImage");
        }
    }
}
