using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HotelDb
{
    /// <inheritdoc />
    public partial class fildaddforreview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HotelReviews_Hotels_Hid",
                table: "HotelReviews");

            migrationBuilder.DropIndex(
                name: "IX_HotelReviews_Hid",
                table: "HotelReviews");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_HotelReviews_Hid",
                table: "HotelReviews",
                column: "Hid");

            migrationBuilder.AddForeignKey(
                name: "FK_HotelReviews_Hotels_Hid",
                table: "HotelReviews",
                column: "Hid",
                principalTable: "Hotels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
