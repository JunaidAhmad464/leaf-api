using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class Procurement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BaleRegistrationId",
                table: "Growers",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BaleRegistrationId1",
                table: "Growers",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BaleRegistrations",
                columns: table => new
                {
                    BaleRegistrationId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RegistrationCode = table.Column<string>(nullable: false),
                    BalesInLot = table.Column<int>(nullable: false),
                    GrowerID = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaleRegistrations", x => x.BaleRegistrationId);
                    table.ForeignKey(
                        name: "FK_BaleRegistrations_Growers_GrowerID",
                        column: x => x.GrowerID,
                        principalTable: "Growers",
                        principalColumn: "GrowerID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaleRegistrationBarCodes",
                columns: table => new
                {
                    BaleBarCodeId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaleBarcode = table.Column<string>(nullable: false),
                    BaleRegistrationId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaleRegistrationBarCodes", x => x.BaleBarCodeId);
                    table.ForeignKey(
                        name: "FK_BaleRegistrationBarCodes_BaleRegistrations_BaleRegistrationId",
                        column: x => x.BaleRegistrationId,
                        principalTable: "BaleRegistrations",
                        principalColumn: "BaleRegistrationId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Growers_BaleRegistrationId1",
                table: "Growers",
                column: "BaleRegistrationId1");

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegistrationBarCodes_BaleRegistrationId",
                table: "BaleRegistrationBarCodes",
                column: "BaleRegistrationId");

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegistrations_GrowerID",
                table: "BaleRegistrations",
                column: "GrowerID");

            migrationBuilder.AddForeignKey(
                name: "FK_Growers_BaleRegistrations_BaleRegistrationId1",
                table: "Growers",
                column: "BaleRegistrationId1",
                principalTable: "BaleRegistrations",
                principalColumn: "BaleRegistrationId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Growers_BaleRegistrations_BaleRegistrationId1",
                table: "Growers");

            migrationBuilder.DropTable(
                name: "BaleRegistrationBarCodes");

            migrationBuilder.DropTable(
                name: "BaleRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_Growers_BaleRegistrationId1",
                table: "Growers");

            migrationBuilder.DropColumn(
                name: "BaleRegistrationId",
                table: "Growers");

            migrationBuilder.DropColumn(
                name: "BaleRegistrationId1",
                table: "Growers");
        }
    }
}
