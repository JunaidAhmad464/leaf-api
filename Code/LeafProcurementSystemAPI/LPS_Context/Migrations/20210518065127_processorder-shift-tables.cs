using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class processordershifttables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Shifts",
                columns: table => new
                {
                    ShiftId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShiftLabel = table.Column<string>(maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shifts", x => x.ShiftId);
                });

            migrationBuilder.CreateTable(
                name: "ProcessOrders",
                columns: table => new
                {
                    ProcessOrderId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionDate = table.Column<DateTime>(nullable: false),
                    GreenInput = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LaminaOutPut = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StemOutPut = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ByProductOutPut = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ShiftId = table.Column<int>(nullable: false),
                    GLTId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessOrders", x => x.ProcessOrderId);
                    table.ForeignKey(
                        name: "FK_ProcessOrders_GLTs_GLTId",
                        column: x => x.GLTId,
                        principalTable: "GLTs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcessOrders_Shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Shifts",
                        principalColumn: "ShiftId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessOrders_GLTId",
                table: "ProcessOrders",
                column: "GLTId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessOrders_ShiftId",
                table: "ProcessOrders",
                column: "ShiftId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcessOrders");

            migrationBuilder.DropTable(
                name: "Shifts");
        }
    }
}
