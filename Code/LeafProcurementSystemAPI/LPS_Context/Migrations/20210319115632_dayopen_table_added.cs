using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class dayopen_table_added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PaymentMode",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Mode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMode", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DayOpen",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrentDate = table.Column<DateTime>(nullable: false),
                    DueDate = table.Column<DateTime>(nullable: false),
                    PaymentModeId = table.Column<int>(nullable: false),
                    LocationHubId = table.Column<int>(nullable: false),
                    IsOpen = table.Column<bool>(nullable: false),
                    OpenBy = table.Column<int>(nullable: false),
                    CloseBy = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DayOpen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DayOpen_LocationHubs_LocationHubId",
                        column: x => x.LocationHubId,
                        principalTable: "LocationHubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DayOpen_PaymentMode_PaymentModeId",
                        column: x => x.PaymentModeId,
                        principalTable: "PaymentMode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DayOpen_LocationHubId",
                table: "DayOpen",
                column: "LocationHubId");

            migrationBuilder.CreateIndex(
                name: "IX_DayOpen_PaymentModeId",
                table: "DayOpen",
                column: "PaymentModeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DayOpen");

            migrationBuilder.DropTable(
                name: "PaymentMode");
        }
    }
}
