using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class createdbyInActivityTbls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesTransfersMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesTransfersMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesTransfersMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesTransfersMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesStates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesStates",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesStates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesStates",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesSlab",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesSlab",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesSlab",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesSlab",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesSellingPrice",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesSellingPrice",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesSellingPrice",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesSellingPrice",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesOptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesOptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesOptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesOptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesOperatingHours",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesOperatingHours",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesOperatingHours",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesOperatingHours",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesInclusionExclusion",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesInclusionExclusion",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesInclusionExclusion",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesInclusionExclusion",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesIncludesType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesIncludesType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesIncludesType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesIncludesType",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesDescriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesDescriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesDescriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesDescriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesCity",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesCity",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesCity",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesCity",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesCancellationPolicy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesCancellationPolicy",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesCancellationPolicy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesCancellationPolicy",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ActivitiesBuyingPrice",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ActivitiesBuyingPrice",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ActivitiesBuyingPrice",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ActivitiesBuyingPrice",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesType");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesType");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesType");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesType");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesTransfersMaster");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesTransfersMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesTransfersMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesTransfersMaster");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesStates");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesStates");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesStates");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesStates");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesSlab");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesSlab");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesSlab");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesSlab");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesSellingPrice");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesSellingPrice");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesSellingPrice");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesSellingPrice");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesOptions");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesOptions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesOptions");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesOptions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesOperatingHours");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesOperatingHours");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesOperatingHours");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesOperatingHours");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesInclusionExclusion");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesInclusionExclusion");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesInclusionExclusion");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesInclusionExclusion");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesIncludesType");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesIncludesType");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesIncludesType");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesIncludesType");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesImages");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesImages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesImages");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesImages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesDescriptions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesCity");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesCity");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesCity");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesCity");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesCancellationPolicy");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesCancellationPolicy");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesCancellationPolicy");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesCancellationPolicy");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ActivitiesBuyingPrice");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ActivitiesBuyingPrice");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ActivitiesBuyingPrice");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ActivitiesBuyingPrice");
        }
    }
}
