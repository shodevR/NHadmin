using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.BlogDb
{
    /// <inheritdoc />
    public partial class EnquiryFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "EnquiryBlog",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "EnquiryBlog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfTravellers",
                table: "EnquiryBlog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TravelDate",
                table: "EnquiryBlog",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "EnquiryBlog");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "EnquiryBlog");

            migrationBuilder.DropColumn(
                name: "NoOfTravellers",
                table: "EnquiryBlog");

            migrationBuilder.DropColumn(
                name: "TravelDate",
                table: "EnquiryBlog");
        }
    }
}
