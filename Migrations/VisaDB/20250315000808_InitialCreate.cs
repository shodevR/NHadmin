using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.VisaDB
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Descriptions",
                columns: table => new
                {
                    DescriptionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisaId = table.Column<int>(type: "int", nullable: false),
                    FullDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FAQs = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HowToApply = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Descriptions", x => x.DescriptionID);
                });

            migrationBuilder.CreateTable(
                name: "Nationality",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    VisaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nationality", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Residency",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    VisaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Residency", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SearchVisas",
                columns: table => new
                {
                    CountryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SearchText = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchVisas", x => x.CountryId);
                });

            migrationBuilder.CreateTable(
                name: "VisaBuyings",
                columns: table => new
                {
                    VisaBuyingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisaOptionId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuyingPrice = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    VisaOptionName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisaBuyings", x => x.VisaBuyingId);
                });

            migrationBuilder.CreateTable(
                name: "VisaDetails",
                columns: table => new
                {
                    VisaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SEOKeywords = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SEOName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProcessingTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisaDetails", x => x.VisaId);
                });

            migrationBuilder.CreateTable(
                name: "VisaOptions",
                columns: table => new
                {
                    VisaOptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisaOptionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VisaOptionDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisaOptions", x => x.VisaOptionId);
                });

            migrationBuilder.CreateTable(
                name: "ExtraDescriptions",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescriptionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false),
                    DescriptionId = table.Column<int>(type: "int", nullable: false),
                    DescriptionEntVisaId = table.Column<int>(type: "int", nullable: false),
                    DescriptionEntDescriptionID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraDescriptions", x => x.id);
                    table.ForeignKey(
                        name: "FK_ExtraDescriptions_Descriptions_DescriptionEntDescriptionID",
                        column: x => x.DescriptionEntDescriptionID,
                        principalTable: "Descriptions",
                        principalColumn: "DescriptionID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExtraDescriptions_DescriptionEntDescriptionID",
                table: "ExtraDescriptions",
                column: "DescriptionEntDescriptionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExtraDescriptions");

            migrationBuilder.DropTable(
                name: "Nationality");

            migrationBuilder.DropTable(
                name: "Residency");

            migrationBuilder.DropTable(
                name: "SearchVisas");

            migrationBuilder.DropTable(
                name: "VisaBuyings");

            migrationBuilder.DropTable(
                name: "VisaDetails");

            migrationBuilder.DropTable(
                name: "VisaOptions");

            migrationBuilder.DropTable(
                name: "Descriptions");
        }
    }
}
