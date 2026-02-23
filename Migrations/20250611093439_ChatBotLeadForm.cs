using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class ChatBotLeadForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChatBotLeadForm",
                columns: table => new
                {
                    EnquiryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Modul = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HealpIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnquiryFromSource = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CityOrCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TravelDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoOfNights = table.Column<int>(type: "int", nullable: true),
                    NoOfTravelar = table.Column<int>(type: "int", nullable: true),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasBookedFlight = table.Column<bool>(type: "bit", nullable: true),
                    FromCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TravelPlanType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeOfVisa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActivityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnquiryFromCountrySource = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatBotLeadForm", x => x.EnquiryId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatBotLeadForm");
        }
    }
}
