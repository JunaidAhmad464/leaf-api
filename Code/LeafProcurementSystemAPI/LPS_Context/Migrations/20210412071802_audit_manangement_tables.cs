using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class audit_manangement_tables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GoodsReceiveAudits",
                columns: table => new
                {
                    GoodsReceiveAuditId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoodsReceiveAuditCode = table.Column<string>(maxLength: 50, nullable: false),
                    GoodsReceiveAuditDate = table.Column<DateTime>(nullable: false),
                    FromLocation = table.Column<string>(maxLength: 100, nullable: true),
                    CurrentLocation = table.Column<string>(maxLength: 100, nullable: true),
                    FromLocationId = table.Column<int>(nullable: false),
                    CurrentLocationId = table.Column<int>(nullable: false),
                    TotalPhysicalCount = table.Column<int>(nullable: false),
                    TotalBalesDispatch = table.Column<int>(nullable: false),
                    GTNId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceiveAudits", x => x.GoodsReceiveAuditId);
                    table.ForeignKey(
                        name: "FK_GoodsReceiveAudits_GTNs_GTNId",
                        column: x => x.GTNId,
                        principalTable: "GTNs",
                        principalColumn: "GTNId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceiveAuditDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarCode = table.Column<string>(maxLength: 30, nullable: false),
                    ReWeightment = table.Column<float>(nullable: false),
                    WeightDifference = table.Column<float>(nullable: false),
                    Comment = table.Column<string>(nullable: true),
                    GoodsReceiveAuditId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceiveAuditDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsReceiveAuditDetails_GoodsReceiveAudits_GoodsReceiveAuditId",
                        column: x => x.GoodsReceiveAuditId,
                        principalTable: "GoodsReceiveAudits",
                        principalColumn: "GoodsReceiveAuditId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiveAuditDetails_GoodsReceiveAuditId",
                table: "GoodsReceiveAuditDetails",
                column: "GoodsReceiveAuditId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiveAudits_GTNId",
                table: "GoodsReceiveAudits",
                column: "GTNId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GoodsReceiveAuditDetails");

            migrationBuilder.DropTable(
                name: "GoodsReceiveAudits");
        }
    }
}
