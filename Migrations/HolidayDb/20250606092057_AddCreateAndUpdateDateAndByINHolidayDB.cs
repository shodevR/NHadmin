using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class AddCreateAndUpdateDateAndByINHolidayDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "PackageFeature",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "PackageFeature",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "PackageFeature",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "PackageFeature",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "PackageCityDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "PackageCityDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "PackageCityDetail",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Type",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Type",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Type",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Type",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Transfers_Map",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Transfers_Map",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Transfers_Map",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Transfers_Map",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Transfer_Types",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Transfer_Types",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Transfer_Types",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Transfer_Types",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_States",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_States",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_States",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_States",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Slab",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Slab",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Slab",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Slab",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Sightseeing_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Sightseeing_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Sightseeing_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Sightseeing_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Sightseeing",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Sightseeing",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Sightseeing",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Sightseeing",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Settings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Settings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Settings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Settings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Price",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Price",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Price",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Price",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Occupancy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Occupancy",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Occupancy",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Occupancy",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Meals_Types",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Meals_Types",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Meals_Types",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Meals_Types",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_ItineraryActivity_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_ItineraryActivity_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_ItineraryActivity_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_ItineraryActivity_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Itinerary_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Itinerary_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Itinerary_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Itinerary_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Itinerary",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Itinerary",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Itinerary",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Itinerary",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Inclusion_Exclusion",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Inclusion_Exclusion",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Inclusion_Exclusion",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Inclusion_Exclusion",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Hotels_Map",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Hotels_Map",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Hotels_Map",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Hotels_Map",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Hotels_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Hotels_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Hotels_Image",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Hotels_Image",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Details",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Details",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Details",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Details",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Description",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Description",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Description",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Description",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Date",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Date",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Date",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Date",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_CityMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_CityMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_CityMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_CityMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_CityMap",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_CityMap",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_CityMap",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_CityMap",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Cancellation",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Cancellation",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Cancellation",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Cancellation",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Package_Accommodation_Types",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Package_Accommodation_Types",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "Package_Accommodation_Types",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Package_Accommodation_Types",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HolidayMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HolidayMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HolidayMaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HolidayMaster",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "CountryCityDynamicPageRaating",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "CountryCityDynamicPageRaating",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "CountryCityDynamicPageRaating",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "CountryCityDynamicPageRaating",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "CountryCityDynamicPagePackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "CountryCityDynamicPagePackage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "CountryCityDynamicPagePackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "CountryCityDynamicPagePackage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "CountryCityDynamicPageHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "CountryCityDynamicPageHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "CountryCityDynamicPageHeading",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "CountryCityDynamicPageHeading",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "CountryCityDynamicPageBannerImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "CountryCityDynamicPageBannerImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "CountryCityDynamicPageBannerImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "CountryCityDynamicPageBannerImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "CountryCityDynamicPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "CountryCityDynamicPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "CountryCityDynamicPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "CountryCityDynamicPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "PackageFeature");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "PackageFeature");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "PackageFeature");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "PackageFeature");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "PackageCityDetail");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "PackageCityDetail");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "PackageCityDetail");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Type");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Type");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Type");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Type");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Transfers_Map");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Transfers_Map");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Transfers_Map");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Transfers_Map");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Transfer_Types");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Transfer_Types");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Transfer_Types");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Transfer_Types");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_States");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_States");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_States");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_States");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Slab");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Slab");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Slab");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Slab");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Sightseeing_Image");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Sightseeing_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Sightseeing_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Sightseeing_Image");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Sightseeing");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Sightseeing");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Sightseeing");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Sightseeing");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Settings");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Settings");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Settings");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Settings");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Price");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Price");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Price");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Price");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Occupancy");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Occupancy");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Occupancy");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Occupancy");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Meals_Types");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Meals_Types");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Meals_Types");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Meals_Types");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_ItineraryActivity_Image");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_ItineraryActivity_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_ItineraryActivity_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_ItineraryActivity_Image");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Itinerary_Image");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Itinerary_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Itinerary_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Itinerary_Image");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Itinerary");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Inclusion_Exclusion");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Inclusion_Exclusion");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Inclusion_Exclusion");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Inclusion_Exclusion");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Image");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Image");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Hotels_Map");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Hotels_Map");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Hotels_Map");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Hotels_Map");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Hotels_Image");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Hotels_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Hotels_Image");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Hotels_Image");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Details");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Details");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Details");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Details");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Description");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Description");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Description");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Description");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Date");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Date");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Date");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Date");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_CityMaster");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_CityMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_CityMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_CityMaster");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_CityMap");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_CityMap");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_CityMap");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_CityMap");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Cancellation");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Cancellation");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Cancellation");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Cancellation");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Package_Accommodation_Types");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Package_Accommodation_Types");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Package_Accommodation_Types");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Package_Accommodation_Types");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HolidayMaster");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HolidayMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HolidayMaster");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HolidayMaster");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "CountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "CountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "CountryCityDynamicPageRaating");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "CountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "CountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "CountryCityDynamicPagePackage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "CountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "CountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "CountryCityDynamicPageHeading");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "CountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "CountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "CountryCityDynamicPageBannerImages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "CountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "CountryCityDynamicPage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "CountryCityDynamicPage");
        }
    }
}
