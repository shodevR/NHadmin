using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations
{
    /// <inheritdoc />
    public partial class addcommanbannertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BannerImage",
                columns: table => new
                {
                    BannerImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BannerImageURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BannerType = table.Column<int>(type: "int", nullable: false),
                    RedirectionURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BannerImage", x => x.BannerImageId);
                });

            //migrationBuilder.CreateTable(
            //    name: "TP_CityMaster",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            //        CountryID = table.Column<int>(type: "int", nullable: false),
            //        Slug = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
            //        Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_TP_CityMaster", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "TP_CountryMaster",
            //    columns: table => new
            //    {
            //        ID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
            //        CountryCode = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
            //        Nationality = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
            //        MobileCode = table.Column<int>(type: "int", nullable: true),
            //        Slug = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_TP_CountryMaster", x => x.ID);
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BannerImage");

            //migrationBuilder.DropTable(
            //    name: "TP_CityMaster");

            //migrationBuilder.DropTable(
            //    name: "TP_CountryMaster");
        }
    }
}
