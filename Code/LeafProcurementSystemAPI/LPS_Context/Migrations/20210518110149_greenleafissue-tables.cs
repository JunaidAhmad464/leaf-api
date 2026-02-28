using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class greenleafissuetables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsIssued",
                table: "ProcessOrders",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "GreenLeafIssues",
                columns: table => new
                {
                    GreenLeafIssueId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GreenLeafIssueCode = table.Column<string>(maxLength: 200, nullable: false),
                    ProcessOrderId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GreenLeafIssues", x => x.GreenLeafIssueId);
                    table.ForeignKey(
                        name: "FK_GreenLeafIssues_ProcessOrders_ProcessOrderId",
                        column: x => x.ProcessOrderId,
                        principalTable: "ProcessOrders",
                        principalColumn: "ProcessOrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GreenLeafIssueDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarCode = table.Column<string>(maxLength: 25, nullable: false),
                    PurchaseWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PurchaseGrade = table.Column<string>(maxLength: 200, nullable: false),
                    ReWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ReGrade = table.Column<string>(maxLength: 200, nullable: false),
                    GainLoss = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GreenLeafIssueId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GreenLeafIssueDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GreenLeafIssueDetails_GreenLeafIssues_GreenLeafIssueId",
                        column: x => x.GreenLeafIssueId,
                        principalTable: "GreenLeafIssues",
                        principalColumn: "GreenLeafIssueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GreenLeafIssueDetails_GreenLeafIssueId",
                table: "GreenLeafIssueDetails",
                column: "GreenLeafIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_GreenLeafIssues_ProcessOrderId",
                table: "GreenLeafIssues",
                column: "ProcessOrderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GreenLeafIssueDetails");

            migrationBuilder.DropTable(
                name: "GreenLeafIssues");

            migrationBuilder.DropColumn(
                name: "IsIssued",
                table: "ProcessOrders");
        }
    }
}
