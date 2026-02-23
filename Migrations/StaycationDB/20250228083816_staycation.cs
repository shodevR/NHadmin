using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.StaycationDB
{
    /// <inheritdoc />
    public partial class staycation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SavedStaycationMeals",
                columns: table => new
                {
                    StaycationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Meals = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedStaycationMeals", x => x.StaycationId);
                });

            migrationBuilder.CreateTable(
                name: "Slabs",
                columns: table => new
                {
                    SlabId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SlabName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaycationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Slabs", x => x.SlabId);
                });

            migrationBuilder.CreateTable(
                name: "SStaycationBuyingPrices",
                columns: table => new
                {
                    StaycationId = table.Column<int>(type: "int", nullable: false),
                    SlabId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "SStaycationSellingPrices",
                columns: table => new
                {
                    StaycationId = table.Column<int>(type: "int", nullable: false),
                    SlabId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "SStaycationTimes",
                columns: table => new
                {
                    StaycationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SStaycationTimes", x => x.StaycationId);
                });

            migrationBuilder.CreateTable(
                name: "StaycationBuyingPrices",
                columns: table => new
                {
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    MealId = table.Column<int>(type: "int", nullable: false),
                    AdultPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChildPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FromPax = table.Column<int>(type: "int", nullable: false),
                    ToPax = table.Column<int>(type: "int", nullable: false),
                    MealName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuyingId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "StaycationDescriptions",
                columns: table => new
                {
                    StaycationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescriptionId = table.Column<int>(type: "int", nullable: false),
                    TermsNCondition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaycationDescriptions", x => x.StaycationId);
                });

            migrationBuilder.CreateTable(
                name: "StaycationMeals",
                columns: table => new
                {
                    MealId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MealName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaycationMeals", x => x.MealId);
                });

            migrationBuilder.CreateTable(
                name: "Staycations",
                columns: table => new
                {
                    StaycationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaycationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    StaycationType = table.Column<int>(type: "int", nullable: false),
                    TermsNConditions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRecommended = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Languages = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PickupLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DropLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CancellationPolicyId = table.Column<int>(type: "int", nullable: false),
                    ChildAge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfantAge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staycations", x => x.StaycationId);
                });

            migrationBuilder.CreateTable(
                name: "StaycationSellingPrices",
                columns: table => new
                {
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    MealId = table.Column<int>(type: "int", nullable: false),
                    AdultPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChildPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FromPax = table.Column<int>(type: "int", nullable: false),
                    ToPax = table.Column<int>(type: "int", nullable: false),
                    MealName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuyingId = table.Column<int>(type: "int", nullable: false),
                    SellingId = table.Column<int>(type: "int", nullable: false),
                    AdultMarkup = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChildMarkup = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MarkupType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "StaycationTypes",
                columns: table => new
                {
                    StaycationTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaycationTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaycationTypes", x => x.StaycationTypeId);
                });

            migrationBuilder.CreateTable(
                name: "StaycationTimes",
                columns: table => new
                {
                    OptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OptionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinAdult = table.Column<int>(type: "int", nullable: false),
                    MaxAdult = table.Column<int>(type: "int", nullable: false),
                    MinChild = table.Column<int>(type: "int", nullable: false),
                    MaxChild = table.Column<int>(type: "int", nullable: false),
                    SStaycationsTimeEntStaycationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaycationTimes", x => x.OptionId);
                    table.ForeignKey(
                        name: "FK_StaycationTimes_SStaycationTimes_SStaycationsTimeEntStaycationId",
                        column: x => x.SStaycationsTimeEntStaycationId,
                        principalTable: "SStaycationTimes",
                        principalColumn: "StaycationId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_StaycationTimes_SStaycationsTimeEntStaycationId",
                table: "StaycationTimes",
                column: "SStaycationsTimeEntStaycationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavedStaycationMeals");

            migrationBuilder.DropTable(
                name: "Slabs");

            migrationBuilder.DropTable(
                name: "SStaycationBuyingPrices");

            migrationBuilder.DropTable(
                name: "SStaycationSellingPrices");

            migrationBuilder.DropTable(
                name: "StaycationBuyingPrices");

            migrationBuilder.DropTable(
                name: "StaycationDescriptions");

            migrationBuilder.DropTable(
                name: "StaycationMeals");

            migrationBuilder.DropTable(
                name: "Staycations");

            migrationBuilder.DropTable(
                name: "StaycationSellingPrices");

            migrationBuilder.DropTable(
                name: "StaycationTimes");

            migrationBuilder.DropTable(
                name: "StaycationTypes");

            migrationBuilder.DropTable(
                name: "SStaycationTimes");
        }
    }
}
