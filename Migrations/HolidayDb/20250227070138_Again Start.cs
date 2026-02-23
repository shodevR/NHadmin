using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HolidayDb
{
    /// <inheritdoc />
    public partial class AgainStart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Package_CityMap",
                columns: table => new
                {
                    CityMapId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    Nights = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    HotelName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_CityMap", x => x.CityMapId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Date",
                columns: table => new
                {
                    DateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Date", x => x.DateId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Description",
                columns: table => new
                {
                    DescriptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescriptionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Description", x => x.DescriptionId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Details",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFlightIncluded = table.Column<bool>(type: "bit", nullable: false),
                    IsHotelIncluded = table.Column<bool>(type: "bit", nullable: false),
                    IsTransferIncluded = table.Column<bool>(type: "bit", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancellationPolicyId = table.Column<int>(type: "int", nullable: false),
                    Tnc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    IsDynamicPackage = table.Column<bool>(type: "bit", nullable: false),
                    Nights = table.Column<int>(type: "int", nullable: false),
                    EntryType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSoldOut = table.Column<bool>(type: "bit", nullable: false),
                    InclusionPdf = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    CutPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsCountdownShow = table.Column<bool>(type: "bit", nullable: false),
                    CountdownDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tag = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tag2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Details", x => x.PackageId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Image",
                columns: table => new
                {
                    PackageImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFrontImage = table.Column<bool>(type: "bit", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    AlternateText = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Image", x => x.PackageImageId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Inclusion",
                columns: table => new
                {
                    InclusionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Day = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Inclusion", x => x.InclusionId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Occupancy",
                columns: table => new
                {
                    OccupancyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Adult = table.Column<int>(type: "int", nullable: false),
                    Child1 = table.Column<int>(type: "int", nullable: false),
                    Child2 = table.Column<int>(type: "int", nullable: false),
                    Infant = table.Column<int>(type: "int", nullable: false),
                    MaxPax = table.Column<int>(type: "int", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Occupancy", x => x.OccupancyId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Price",
                columns: table => new
                {
                    PriceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OptionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromAdult = table.Column<int>(type: "int", nullable: false),
                    ToAdult = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CutPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    SlabId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Price", x => x.PriceId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Settings",
                columns: table => new
                {
                    SettingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Child1From = table.Column<int>(type: "int", nullable: false),
                    Child1To = table.Column<int>(type: "int", nullable: false),
                    Child2From = table.Column<int>(type: "int", nullable: false),
                    Child2To = table.Column<int>(type: "int", nullable: false),
                    InfantFrom = table.Column<int>(type: "int", nullable: false),
                    InfantTo = table.Column<int>(type: "int", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    Child1Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Child2Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InfantPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Child1Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Child2Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InfantName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SlabId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Settings", x => x.SettingId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Slab",
                columns: table => new
                {
                    SlabId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SlabName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Slab", x => x.SlabId);
                });

            migrationBuilder.CreateTable(
                name: "Package_Type",
                columns: table => new
                {
                    PackageTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PackageTypeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Type", x => x.PackageTypeId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Package_CityMap");

            migrationBuilder.DropTable(
                name: "Package_Date");

            migrationBuilder.DropTable(
                name: "Package_Description");

            migrationBuilder.DropTable(
                name: "Package_Details");

            migrationBuilder.DropTable(
                name: "Package_Image");

            migrationBuilder.DropTable(
                name: "Package_Inclusion");

            migrationBuilder.DropTable(
                name: "Package_Occupancy");

            migrationBuilder.DropTable(
                name: "Package_Price");

            migrationBuilder.DropTable(
                name: "Package_Settings");

            migrationBuilder.DropTable(
                name: "Package_Slab");

            migrationBuilder.DropTable(
                name: "Package_Type");
        }
    }
}
