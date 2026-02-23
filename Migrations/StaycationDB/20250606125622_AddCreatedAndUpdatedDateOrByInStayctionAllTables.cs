using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class AddCreatedAndUpdatedDateOrByInStayctionAllTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationTypes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationTypes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationSellingPrices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationSellingPrices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationSellingPrices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationSellingPrices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Staycations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Staycations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Staycations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Staycations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationFeature",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationFeature",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationFeature",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationFeature",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationFacilities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationFacilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationFacilities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationFacilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationDescriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationDescriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationDescriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationDescriptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPageRaating",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPageRaating",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPageRaating",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPageRaating",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPagePackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPagePackage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPagePackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPagePackage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPageHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPageHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPageHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPageHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPageBannerImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPageBannerImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPageBannerImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPageBannerImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "StaycationBuyingPrices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "StaycationBuyingPrices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "StaycationBuyingPrices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "StaycationBuyingPrices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Staycation_Room_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Staycation_Room_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Staycation_Room_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Staycation_Room_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Staycation_PropertyImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Staycation_PropertyImage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Staycation_PropertyImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Staycation_PropertyImage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Staycation_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Staycation_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Staycation_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Staycation_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Staycation_CityMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Staycation_CityMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Staycation_CityMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Staycation_CityMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "SRoomMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "SRoomMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "SRoomMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "SRoomMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Slabs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Slabs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Slabs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Slabs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "RoomOptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "RoomOptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "RoomOptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "RoomOptions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "RoomFacilities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "RoomFacilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "RoomFacilities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "RoomFacilities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Meals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Meals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Meals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Meals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HouseRule",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HouseRule",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HouseRule",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HouseRule",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "FacilityMaps",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "FacilityMaps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "FacilityMaps",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "FacilityMaps",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "FacilityMapRooms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "FacilityMapRooms",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "FacilityMapRooms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "FacilityMapRooms",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationTypes");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationTypes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationSellingPrices");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationSellingPrices");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationSellingPrices");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationSellingPrices");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Staycations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationFeature");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationFeature");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationFeature");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationFeature");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationFacilities");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationFacilities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationFacilities");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationFacilities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationDescriptions");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationDescriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationDescriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationDescriptions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationCountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationCountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationCountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationCountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "StaycationBuyingPrices");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "StaycationBuyingPrices");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "StaycationBuyingPrices");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "StaycationBuyingPrices");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Staycation_Room_Image");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Staycation_Room_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Staycation_Room_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Staycation_Room_Image");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Staycation_PropertyImage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Staycation_PropertyImage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Staycation_PropertyImage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Staycation_PropertyImage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Staycation_Image");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Staycation_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Staycation_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Staycation_Image");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Staycation_CityMaster");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Staycation_CityMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Staycation_CityMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Staycation_CityMaster");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "SRoomMaster");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "SRoomMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "SRoomMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "SRoomMaster");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Slabs");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Slabs");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Slabs");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Slabs");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RoomOptions");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "RoomOptions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "RoomOptions");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "RoomOptions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "RoomFacilities");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "RoomFacilities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "RoomFacilities");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "RoomFacilities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HouseRule");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HouseRule");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HouseRule");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HouseRule");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FacilityMaps");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "FacilityMaps");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "FacilityMaps");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "FacilityMaps");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FacilityMapRooms");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "FacilityMapRooms");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "FacilityMapRooms");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "FacilityMapRooms");
        }
    }
}
