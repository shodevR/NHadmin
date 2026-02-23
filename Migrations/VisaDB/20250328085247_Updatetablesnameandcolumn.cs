using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.VisaDB
{
    /// <inheritdoc />
    public partial class Updatetablesnameandcolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExtraDescriptions_Descriptions_DescriptionEntDescriptionID",
                table: "ExtraDescriptions");

            migrationBuilder.DropTable(
                name: "Howtoapplies");

            migrationBuilder.DropTable(
                name: "SearchVisas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Residency",
                table: "Residency");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Nationality",
                table: "Nationality");

            migrationBuilder.DropPrimaryKey(
                name: "PK_image",
                table: "image");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FAQ",
                table: "FAQ");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExtraDescriptions",
                table: "ExtraDescriptions");

            migrationBuilder.DropIndex(
                name: "IX_ExtraDescriptions_DescriptionEntDescriptionID",
                table: "ExtraDescriptions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Descriptions",
                table: "Descriptions");

            migrationBuilder.DropColumn(
                name: "Stayperiod",
                table: "VisaOptions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "DescriptionEntDescriptionID",
                table: "ExtraDescriptions");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ExtraDescriptions");

            migrationBuilder.RenameTable(
                name: "Residency",
                newName: "Visa_Residency");

            migrationBuilder.RenameTable(
                name: "Nationality",
                newName: "Visa_Nationality");

            migrationBuilder.RenameTable(
                name: "image",
                newName: "Visa_image");

            migrationBuilder.RenameTable(
                name: "FAQ",
                newName: "Visa_FAQ");

            migrationBuilder.RenameTable(
                name: "ExtraDescriptions",
                newName: "Visa_ExtraDescriptions");

            migrationBuilder.RenameTable(
                name: "Descriptions",
                newName: "Visa_Descriptions");

            migrationBuilder.RenameColumn(
                name: "ProcessingTime",
                table: "VisaDetails",
                newName: "Slug");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Visa_Residency",
                newName: "MapId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Visa_Nationality",
                newName: "MapId");

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "VisaOptions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "VisaDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "VisaBuyings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "Visa_Residency",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "Visa_Nationality",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "Visa_FAQ",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "StatusFlag",
                table: "Visa_ExtraDescriptions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Visa_Residency",
                table: "Visa_Residency",
                column: "MapId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Visa_Nationality",
                table: "Visa_Nationality",
                column: "MapId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Visa_image",
                table: "Visa_image",
                column: "VisaimageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Visa_FAQ",
                table: "Visa_FAQ",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Visa_ExtraDescriptions",
                table: "Visa_ExtraDescriptions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Visa_Descriptions",
                table: "Visa_Descriptions",
                column: "DescriptionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Visa_Residency",
                table: "Visa_Residency");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Visa_Nationality",
                table: "Visa_Nationality");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Visa_image",
                table: "Visa_image");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Visa_FAQ",
                table: "Visa_FAQ");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Visa_ExtraDescriptions",
                table: "Visa_ExtraDescriptions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Visa_Descriptions",
                table: "Visa_Descriptions");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "VisaOptions");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "VisaDetails");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "VisaBuyings");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "Visa_Residency");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "Visa_Nationality");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "Visa_FAQ");

            migrationBuilder.DropColumn(
                name: "StatusFlag",
                table: "Visa_ExtraDescriptions");

            migrationBuilder.RenameTable(
                name: "Visa_Residency",
                newName: "Residency");

            migrationBuilder.RenameTable(
                name: "Visa_Nationality",
                newName: "Nationality");

            migrationBuilder.RenameTable(
                name: "Visa_image",
                newName: "image");

            migrationBuilder.RenameTable(
                name: "Visa_FAQ",
                newName: "FAQ");

            migrationBuilder.RenameTable(
                name: "Visa_ExtraDescriptions",
                newName: "ExtraDescriptions");

            migrationBuilder.RenameTable(
                name: "Visa_Descriptions",
                newName: "Descriptions");

            migrationBuilder.RenameColumn(
                name: "Slug",
                table: "VisaDetails",
                newName: "ProcessingTime");

            migrationBuilder.RenameColumn(
                name: "MapId",
                table: "Residency",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "MapId",
                table: "Nationality",
                newName: "Id");

            migrationBuilder.AddColumn<string>(
                name: "Stayperiod",
                table: "VisaOptions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "VisaDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DescriptionEntDescriptionID",
                table: "ExtraDescriptions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IsActive",
                table: "ExtraDescriptions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Residency",
                table: "Residency",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Nationality",
                table: "Nationality",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_image",
                table: "image",
                column: "VisaimageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FAQ",
                table: "FAQ",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExtraDescriptions",
                table: "ExtraDescriptions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Descriptions",
                table: "Descriptions",
                column: "DescriptionID");

            migrationBuilder.CreateTable(
                name: "Howtoapplies",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Applytext = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Visaid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Howtoapplies", x => x.id);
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

            migrationBuilder.CreateIndex(
                name: "IX_ExtraDescriptions_DescriptionEntDescriptionID",
                table: "ExtraDescriptions",
                column: "DescriptionEntDescriptionID");

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraDescriptions_Descriptions_DescriptionEntDescriptionID",
                table: "ExtraDescriptions",
                column: "DescriptionEntDescriptionID",
                principalTable: "Descriptions",
                principalColumn: "DescriptionID");
        }
    }
}
