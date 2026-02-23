using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HotelDb
{
    /// <inheritdoc />
    public partial class hotel131025 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReviewId = table.Column<int>(type: "int", nullable: false),
                    HotelId = table.Column<int>(type: "int", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    Created = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TravellerType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TripType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReviewPlus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReviewMinus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HotelCleanness = table.Column<double>(type: "float", nullable: true),
                    HotelLocation = table.Column<double>(type: "float", nullable: true),
                    HotelPrice = table.Column<double>(type: "float", nullable: true),
                    HotelServices = table.Column<double>(type: "float", nullable: true),
                    HotelRoom = table.Column<double>(type: "float", nullable: true),
                    HotelMeal = table.Column<double>(type: "float", nullable: true),
                    HotelWifi = table.Column<double>(type: "float", nullable: true),
                    HotelHygiene = table.Column<double>(type: "float", nullable: true),
                    Cleanness = table.Column<double>(type: "float", nullable: true),
                    Location = table.Column<double>(type: "float", nullable: true),
                    Price = table.Column<double>(type: "float", nullable: true),
                    Services = table.Column<double>(type: "float", nullable: true),
                    Room = table.Column<double>(type: "float", nullable: true),
                    Meal = table.Column<double>(type: "float", nullable: true),
                    Wifi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hygiene = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Hotels_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hotels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_HotelId",
                table: "Reviews",
                column: "HotelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");
        }
    }
}
