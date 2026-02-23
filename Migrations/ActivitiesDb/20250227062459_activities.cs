using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class activities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "ActivitiesBuyingPrice",
            //    columns: table => new
            //    {
            //        BuyingId = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        ActivityId = table.Column<int>(type: "int", nullable: false),
            //        Slabid = table.Column<int>(type: "int", nullable: false),
            //        Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        OptionId = table.Column<int>(type: "int", nullable: false),
            //        TransferId = table.Column<int>(type: "int", nullable: false),
            //        AdultPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            //        ChildPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            //        FromPax = table.Column<int>(type: "int", nullable: false),
            //        ToPax = table.Column<int>(type: "int", nullable: false),
            //        StatusFlag = table.Column<bool>(type: "bit", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_ActivitiesBuyingPrice", x => x.BuyingId);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "ActivitiesCustomDescription",
            //    columns: table => new
            //    {
            //        DescriptionId = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        ActivityId = table.Column<int>(type: "int", nullable: false),
            //        DescriptionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        StatusFlag = table.Column<bool>(type: "bit", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_ActivitiesCustomDescription", x => x.DescriptionId);
            //    });

            migrationBuilder.CreateTable(
                name: "ActivitiesDescriptions",
                columns: table => new
                {
                    DescriptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourId = table.Column<int>(type: "int", nullable: false),
                    TermsNCondition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesDescriptions", x => x.DescriptionId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesImages",
                columns: table => new
                {
                    ImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    IsFrontImage = table.Column<bool>(type: "bit", nullable: false),
                    Alternatetext = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesImages", x => x.ImageId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesOptions",
                columns: table => new
                {
                    OptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    OptionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsMultipleTimeSlot = table.Column<bool>(type: "bit", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesOptions", x => x.OptionId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesSellingPrice",
                columns: table => new
                {
                    SellingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    SlabId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    TransferId = table.Column<int>(type: "int", nullable: false),
                    FromPax = table.Column<int>(type: "int", nullable: false),
                    ToPax = table.Column<int>(type: "int", nullable: false),
                    AdultMarkup = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChildMarkup = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    AgentId = table.Column<int>(type: "int", nullable: false),
                    MarkupType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesSellingPrice", x => x.SellingId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesSlab",
                columns: table => new
                {
                    SlabId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    BookingFromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BookingToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SlabName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesSlab", x => x.SlabId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesTransfers",
                columns: table => new
                {
                    Mapid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Activityid = table.Column<int>(type: "int", nullable: false),
                    Transferid = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesTransfers", x => x.Mapid);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesType",
                columns: table => new
                {
                    TourTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusFlag = table.Column<int>(type: "int", nullable: false),
                    Slug = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesType", x => x.TourTypeId);
                });

            migrationBuilder.CreateTable(
                name: "CartActivities",
                columns: table => new
                {
                    TourCartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    OptionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransferId = table.Column<int>(type: "int", nullable: false),
                    TransferType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransferName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionAdultPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OptionChildPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalOptionAdultPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalOptionChildPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalOptionPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransferPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NoOfAdult = table.Column<int>(type: "int", nullable: false),
                    NoOfChild = table.Column<int>(type: "int", nullable: false),
                    TravelDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoOfInfant = table.Column<int>(type: "int", nullable: false),
                    IsApi = table.Column<bool>(type: "bit", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    TimeSlotId = table.Column<int>(type: "int", nullable: false),
                    SupplierAdultPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SupplierChildPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SupplierServiceTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SupplierRef = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartActivities", x => x.TourCartId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivitiesBuyingPrice");

            migrationBuilder.DropTable(
                name: "ActivitiesCustomDescription");

            migrationBuilder.DropTable(
                name: "ActivitiesDescriptions");

            migrationBuilder.DropTable(
                name: "ActivitiesImages");

            migrationBuilder.DropTable(
                name: "ActivitiesOptions");

            migrationBuilder.DropTable(
                name: "ActivitiesSellingPrice");

            migrationBuilder.DropTable(
                name: "ActivitiesSlab");

            migrationBuilder.DropTable(
                name: "ActivitiesTransfers");

            migrationBuilder.DropTable(
                name: "ActivitiesType");

            migrationBuilder.DropTable(
                name: "CartActivities");
        }
    }
}
