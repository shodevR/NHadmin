using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedateUpdatedateCreatedByUpdatedByInHomePageandThingstodoPageTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageWhatToDo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageWhatToDo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageWhatToDo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageWhatToDo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageTrendingTourPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageTrendingTourPackages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageTrendingTourPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageTrendingTourPackages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageTravelInsights",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageTravelInsights",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageTravelInsights",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageTravelInsights",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageTopLandmarks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageTopLandmarks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageTopLandmarks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageTopLandmarks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageTopLandmarkData",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageTopLandmarkData",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageTopLandmarkData",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageTopLandmarkData",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageNearby",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageNearby",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageNearby",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageNearby",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageImages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageFAQ",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageFAQ",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageFAQ",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageFAQ",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageExploreBeyondData",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageExploreBeyondData",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageExploreBeyondData",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageExploreBeyondData",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageExploreBeyond",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageExploreBeyond",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageExploreBeyond",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageExploreBeyond",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPageActivity",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "ThingsToDoPageActivity",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPageActivity",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "ThingsToDoPageActivity",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "ThingsToDoPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "ThingsToDoPage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "ThingsToDoPage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HomePageVisaAssistance",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HomePageVisaAssistance",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HomePageVisaAssistance",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HomePageVisaAssistance",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HomePageTopFeaturedDestinations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HomePageTopFeaturedDestinations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HomePageTopFeaturedDestinations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HomePageTopFeaturedDestinations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HomePageStaycationsCityBreaks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HomePageStaycationsCityBreaks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HomePageStaycationsCityBreaks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HomePageStaycationsCityBreaks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HomePageHeding",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HomePageHeding",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HomePageHeding",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HomePageHeding",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HomePageDiscoverPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HomePageDiscoverPackages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HomePageDiscoverPackages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HomePageDiscoverPackages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HomePageBannerImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HomePageBannerImage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HomePageBannerImage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HomePageBannerImage",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "HomePageActivities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "HomePageActivities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "HomePageActivities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "HomePageActivities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageWhatToDo");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageWhatToDo");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageWhatToDo");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageWhatToDo");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageTrendingTourPackages");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageTrendingTourPackages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageTrendingTourPackages");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageTrendingTourPackages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageTravelInsights");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageTravelInsights");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageTravelInsights");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageTravelInsights");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageTopLandmarks");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageTopLandmarks");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageTopLandmarks");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageTopLandmarks");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageTopLandmarkData");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageTopLandmarkData");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageTopLandmarkData");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageTopLandmarkData");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageNearby");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageNearby");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageNearby");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageNearby");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageImages");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageImages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageImages");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageImages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageFAQ");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageFAQ");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageFAQ");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageFAQ");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageExploreBeyondData");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageExploreBeyondData");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageExploreBeyondData");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageExploreBeyondData");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageExploreBeyond");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageExploreBeyond");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageExploreBeyond");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageExploreBeyond");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "ThingsToDoPageActivity");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ThingsToDoPage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "ThingsToDoPage");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "ThingsToDoPage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HomePageVisaAssistance");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HomePageVisaAssistance");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HomePageVisaAssistance");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HomePageVisaAssistance");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HomePageTopFeaturedDestinations");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HomePageTopFeaturedDestinations");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HomePageTopFeaturedDestinations");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HomePageTopFeaturedDestinations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HomePageStaycationsCityBreaks");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HomePageStaycationsCityBreaks");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HomePageStaycationsCityBreaks");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HomePageStaycationsCityBreaks");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HomePageHeding");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HomePageHeding");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HomePageHeding");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HomePageHeding");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HomePageDiscoverPackages");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HomePageDiscoverPackages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HomePageDiscoverPackages");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HomePageDiscoverPackages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HomePageBannerImage");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HomePageBannerImage");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HomePageBannerImage");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HomePageBannerImage");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "HomePageActivities");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "HomePageActivities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "HomePageActivities");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "HomePageActivities");
        }
    }
}
