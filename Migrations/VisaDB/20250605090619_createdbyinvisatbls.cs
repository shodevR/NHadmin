using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.VisaDB
{
    /// <inheritdoc />
    public partial class createdbyinvisatbls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "VisaOptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "VisaOptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "VisaOptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "VisaOptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "VisaFacilities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "VisaFacilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "VisaFacilities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "VisaFacilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "VisaDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "VisaDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "VisaDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "VisaDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Visa_image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Visa_image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Visa_image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Visa_image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Visa_FAQ",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Visa_FAQ",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Visa_FAQ",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Visa_FAQ",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Visa_ExtraDescriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Visa_ExtraDescriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Visa_ExtraDescriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Visa_ExtraDescriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Visa_Descriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Visa_Descriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Visa_Descriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Visa_Descriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VisaOptions");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "VisaOptions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VisaOptions");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "VisaOptions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VisaFacilities");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "VisaFacilities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VisaFacilities");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "VisaFacilities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Visa_image");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Visa_image");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Visa_image");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Visa_image");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Visa_FAQ");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Visa_FAQ");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Visa_FAQ");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Visa_FAQ");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Visa_ExtraDescriptions");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Visa_ExtraDescriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Visa_ExtraDescriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Visa_ExtraDescriptions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Visa_Descriptions");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Visa_Descriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Visa_Descriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Visa_Descriptions");
        }
    }
}
