using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReXReportBuilder.Migrations
{
    public partial class ReportDetailsTabWithFileDetailsUsersTeamsInit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "report");

            migrationBuilder.CreateTable(
                name: "ReportDetails",
                schema: "report",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FileSteamInBytes = table.Column<byte[]>(type: "bytea", nullable: false),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TeamsId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FileName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Teams",
                schema: "report",
                columns: table => new
                {
                    TeamsId = table.Column<string>(type: "text", nullable: false),
                    TeamsName = table.Column<string>(type: "text", nullable: false),
                    TeamsMemberCount = table.Column<int>(type: "integer", nullable: false),
                    TeamsOwner = table.Column<string>(type: "text", nullable: false),
                    TeamsCreatedDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TeamsUpdatedDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teams", x => x.TeamsId);
                });

            migrationBuilder.CreateTable(
                name: "User",
                schema: "report",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserEmailAddress = table.Column<string>(type: "text", nullable: false),
                    TeamsId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Teams_User",
                        column: x => x.TeamsId,
                        principalSchema: "report",
                        principalTable: "Teams",
                        principalColumn: "TeamsId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportDetails_TeamsId",
                schema: "report",
                table: "ReportDetails",
                column: "TeamsId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportDetails_UserId",
                schema: "report",
                table: "ReportDetails",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_UserId",
                schema: "report",
                table: "Teams",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_User_TeamsId",
                schema: "report",
                table: "User",
                column: "TeamsId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReportDetails_Teams_TeamsId",
                schema: "report",
                table: "ReportDetails",
                column: "TeamsId",
                principalSchema: "report",
                principalTable: "Teams",
                principalColumn: "TeamsId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReportDetails_User_UserId",
                schema: "report",
                table: "ReportDetails",
                column: "UserId",
                principalSchema: "report",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_User_Teams",
                schema: "report",
                table: "Teams",
                column: "UserId",
                principalSchema: "report",
                principalTable: "User",
                principalColumn: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teams_User",
                schema: "report",
                table: "User");

            migrationBuilder.DropTable(
                name: "ReportDetails",
                schema: "report");

            migrationBuilder.DropTable(
                name: "Teams",
                schema: "report");

            migrationBuilder.DropTable(
                name: "User",
                schema: "report");
        }
    }
}
