using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HotelDb
{
    /// <inheritdoc />
    public partial class chngsincartpolicytemptable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HotelCartPolicytemp_HotelCartDetails_HotelCartDetailId",
                table: "HotelCartPolicytemp");

            migrationBuilder.DropForeignKey(
                name: "FK_HotelCartPolicytemp_HoteltempbookingDetails_HoteltempbookingDetailsId",
                table: "HotelCartPolicytemp");

            migrationBuilder.DropIndex(
                name: "IX_HotelCartPolicytemp_HoteltempbookingDetailsId",
                table: "HotelCartPolicytemp");

            migrationBuilder.DropColumn(
                name: "HoteltempbookingDetailsId",
                table: "HotelCartPolicytemp");

            migrationBuilder.AddForeignKey(
                name: "FK_HotelCartPolicytemp_HoteltempbookingDetails_HotelCartDetailId",
                table: "HotelCartPolicytemp",
                column: "HotelCartDetailId",
                principalTable: "HoteltempbookingDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HotelCartPolicytemp_HoteltempbookingDetails_HotelCartDetailId",
                table: "HotelCartPolicytemp");

            migrationBuilder.AddColumn<int>(
                name: "HoteltempbookingDetailsId",
                table: "HotelCartPolicytemp",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HotelCartPolicytemp_HoteltempbookingDetailsId",
                table: "HotelCartPolicytemp",
                column: "HoteltempbookingDetailsId");

            migrationBuilder.AddForeignKey(
                name: "FK_HotelCartPolicytemp_HotelCartDetails_HotelCartDetailId",
                table: "HotelCartPolicytemp",
                column: "HotelCartDetailId",
                principalTable: "HotelCartDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HotelCartPolicytemp_HoteltempbookingDetails_HoteltempbookingDetailsId",
                table: "HotelCartPolicytemp",
                column: "HoteltempbookingDetailsId",
                principalTable: "HoteltempbookingDetails",
                principalColumn: "Id");
        }
    }
}
