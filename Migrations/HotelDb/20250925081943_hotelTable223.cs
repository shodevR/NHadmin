using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.HotelDb
{
    /// <inheritdoc />
    public partial class hotelTable223 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoomGroupId",
                table: "RoomGroups",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Balcony",
                table: "RoomDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BathroomType",
                table: "RoomDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Bedding",
                table: "RoomDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Club",
                table: "RoomDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Family",
                table: "RoomDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sex",
                table: "RoomDetails",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoomGroupId",
                table: "RoomGroups");

            migrationBuilder.DropColumn(
                name: "Balcony",
                table: "RoomDetails");

            migrationBuilder.DropColumn(
                name: "BathroomType",
                table: "RoomDetails");

            migrationBuilder.DropColumn(
                name: "Bedding",
                table: "RoomDetails");

            migrationBuilder.DropColumn(
                name: "Club",
                table: "RoomDetails");

            migrationBuilder.DropColumn(
                name: "Family",
                table: "RoomDetails");

            migrationBuilder.DropColumn(
                name: "Sex",
                table: "RoomDetails");
        }
    }
}
