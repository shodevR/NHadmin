using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NHBackendMigration.Migrations.ActivitiesDb
{
    /// <inheritdoc />
    public partial class fixActivitiewError : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Activities");

            migrationBuilder.DropTable(
                name: "ActivityMapIncluded");

            migrationBuilder.DropTable(
                name: "CancellationPolicy");

            migrationBuilder.DropTable(
                name: "IncludesType");

            migrationBuilder.DropTable(
                name: "OptionDays");

            migrationBuilder.DropTable(
                name: "OptionSlots");

            migrationBuilder.DropTable(
                name: "Showoncards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ActivityInclusionExclusion",
                table: "ActivityInclusionExclusion");

            migrationBuilder.RenameTable(
                name: "ActivityInclusionExclusion",
                newName: "ActivitiesInclusionExclusion");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActivitiesInclusionExclusion",
                table: "ActivitiesInclusionExclusion",
                column: "InclusionExclusionId");

            migrationBuilder.CreateTable(
                name: "ActivitiesCancellationPolicy",
                columns: table => new
                {
                    CancellationPolicyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CancellationPolicyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CPDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesCancellationPolicy", x => x.CancellationPolicyId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesDetails",
                columns: table => new
                {
                    ActivityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    ActivityTypeId = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancellationPolicyId = table.Column<int>(type: "int", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChildAge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfantAge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChildNotAllowed = table.Column<bool>(type: "bit", nullable: false),
                    InfantNotAllowed = table.Column<bool>(type: "bit", nullable: false),
                    CutPricePercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TagOnThumbnail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tag2OfCard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInstantConfirm = table.Column<bool>(type: "bit", nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReviewRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoOfReviews = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesDetails", x => x.ActivityId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesIncludesType",
                columns: table => new
                {
                    IncludesTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IncludesTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncludesImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesIncludesType", x => x.IncludesTypeId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesMapIncluded",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    IncludesTypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesMapIncluded", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesOptionDays",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DaysName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesOptionDays", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesOptionSlots",
                columns: table => new
                {
                    OptionSlotId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    DayId = table.Column<int>(type: "int", nullable: false),
                    OpenTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    CloseTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesOptionSlots", x => x.OptionSlotId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivitiesCancellationPolicy");

            migrationBuilder.DropTable(
                name: "ActivitiesDetails");

            migrationBuilder.DropTable(
                name: "ActivitiesIncludesType");

            migrationBuilder.DropTable(
                name: "ActivitiesMapIncluded");

            migrationBuilder.DropTable(
                name: "ActivitiesOptionDays");

            migrationBuilder.DropTable(
                name: "ActivitiesOptionSlots");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ActivitiesInclusionExclusion",
                table: "ActivitiesInclusionExclusion");

            migrationBuilder.RenameTable(
                name: "ActivitiesInclusionExclusion",
                newName: "ActivityInclusionExclusion");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ActivityInclusionExclusion",
                table: "ActivityInclusionExclusion",
                column: "InclusionExclusionId");

            migrationBuilder.CreateTable(
                name: "Activities",
                columns: table => new
                {
                    ActivityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActivityTypeId = table.Column<int>(type: "int", nullable: false),
                    CancellationPolicyId = table.Column<int>(type: "int", nullable: false),
                    ChildAge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChildNotAllowed = table.Column<bool>(type: "bit", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    CutPricePercent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InfantAge = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InfantNotAllowed = table.Column<bool>(type: "bit", nullable: false),
                    IsInstantConfirm = table.Column<bool>(type: "bit", nullable: false),
                    NoOfReviews = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReviewRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false),
                    Tag2OfCard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TagOnThumbnail = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.ActivityId);
                });

            migrationBuilder.CreateTable(
                name: "ActivityMapIncluded",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    IncludesTypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityMapIncluded", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CancellationPolicy",
                columns: table => new
                {
                    CancellationPolicyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CPDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancellationPolicyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CancellationPolicy", x => x.CancellationPolicyId);
                });

            migrationBuilder.CreateTable(
                name: "IncludesType",
                columns: table => new
                {
                    IncludesTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IncludesImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncludesTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncludesType", x => x.IncludesTypeId);
                });

            migrationBuilder.CreateTable(
                name: "OptionDays",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DaysName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionDays", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "OptionSlots",
                columns: table => new
                {
                    OptionSlotId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    CloseTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    DayId = table.Column<int>(type: "int", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    OpenTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    OptionId = table.Column<int>(type: "int", nullable: false),
                    StatusFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptionSlots", x => x.OptionSlotId);
                });

            migrationBuilder.CreateTable(
                name: "Showoncards",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityID = table.Column<int>(type: "int", nullable: false),
                    FreeCancellation = table.Column<bool>(type: "bit", nullable: false),
                    InstantConfirmation = table.Column<bool>(type: "bit", nullable: false),
                    TourGuide = table.Column<bool>(type: "bit", nullable: false),
                    Transfers = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Showoncards", x => x.ID);
                });
        }
    }
}
