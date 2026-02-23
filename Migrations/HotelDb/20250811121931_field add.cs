using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HotelDb
{
    /// <inheritdoc />
    public partial class fieldadd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HoteltempbookingDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    Hid = table.Column<int>(type: "int", nullable: false),
                    hash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    checkin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    checkout = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    amount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    residency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    rooms = table.Column<int>(type: "int", nullable: false),
                    language = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    adults = table.Column<int>(type: "int", nullable: false),
                    children = table.Column<int>(type: "int", nullable: false),
                    room_group_id = table.Column<int>(type: "int", nullable: false),
                    roomname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    book_hash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    match_hash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    meal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    has_breakfast = table.Column<bool>(type: "bit", nullable: false),
                    no_child_meal = table.Column<bool>(type: "bit", nullable: false),
                    payment_type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    payment_amount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    payment_currency_code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    vat_amount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    vat_currency_code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    room_type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    room_view = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    capacity = table.Column<int>(type: "int", nullable: false),
                    bedrooms = table.Column<int>(type: "int", nullable: false),
                    bathrooms = table.Column<int>(type: "int", nullable: false),
                    daily_price = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    included_taxes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    free_cancellation_before = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoteltempbookingDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelCartPolicytemp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HotelCartDetailId = table.Column<int>(type: "int", nullable: false),
                    start_at = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    end_at = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    amount_charge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    amount_show = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    show_amount_gross = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    show_amount_net = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    show_commission = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    charge_amount_gross = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    charge_amount_net = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    charge_commission = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoteltempbookingDetailsId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelCartPolicytemp", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HotelCartPolicytemp_HotelCartDetails_HotelCartDetailId",
                        column: x => x.HotelCartDetailId,
                        principalTable: "HotelCartDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HotelCartPolicytemp_HoteltempbookingDetails_HoteltempbookingDetailsId",
                        column: x => x.HoteltempbookingDetailsId,
                        principalTable: "HoteltempbookingDetails",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_HotelCartPolicytemp_HotelCartDetailId",
                table: "HotelCartPolicytemp",
                column: "HotelCartDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_HotelCartPolicytemp_HoteltempbookingDetailsId",
                table: "HotelCartPolicytemp",
                column: "HoteltempbookingDetailsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HotelCartPolicytemp");

            migrationBuilder.DropTable(
                name: "HoteltempbookingDetails");
        }
    }
}
