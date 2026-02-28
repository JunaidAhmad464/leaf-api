using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class prizedleaf : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaterialTypes",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Label = table.Column<string>(maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Packings",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Label = table.Column<string>(maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Packings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrizedGrades",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrizedGrades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrizedLeafReceivings",
                columns: table => new
                {
                    PrizedLeafReceivingId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrizedLeafReceivingCode = table.Column<string>(maxLength: 200, nullable: false),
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
                    table.PrimaryKey("PK_PrizedLeafReceivings", x => x.PrizedLeafReceivingId);
                    table.ForeignKey(
                        name: "FK_PrizedLeafReceivings_ProcessOrders_ProcessOrderId",
                        column: x => x.ProcessOrderId,
                        principalTable: "ProcessOrders",
                        principalColumn: "ProcessOrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrizedLeafReceivingDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nos = table.Column<int>(nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrizedLeafReceivingId = table.Column<int>(nullable: false),
                    MaterialTypeId = table.Column<int>(nullable: false),
                    PrizedGradeId = table.Column<int>(nullable: false),
                    PackingId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrizedLeafReceivingDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrizedLeafReceivingDetails_MaterialTypes_MaterialTypeId",
                        column: x => x.MaterialTypeId,
                        principalTable: "MaterialTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrizedLeafReceivingDetails_Packings_PackingId",
                        column: x => x.PackingId,
                        principalTable: "Packings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrizedLeafReceivingDetails_PrizedGrades_PrizedGradeId",
                        column: x => x.PrizedGradeId,
                        principalTable: "PrizedGrades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrizedLeafReceivingDetails_PrizedLeafReceivings_PrizedLeafReceivingId",
                        column: x => x.PrizedLeafReceivingId,
                        principalTable: "PrizedLeafReceivings",
                        principalColumn: "PrizedLeafReceivingId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafReceivingDetails_MaterialTypeId",
                table: "PrizedLeafReceivingDetails",
                column: "MaterialTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafReceivingDetails_PackingId",
                table: "PrizedLeafReceivingDetails",
                column: "PackingId");

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafReceivingDetails_PrizedGradeId",
                table: "PrizedLeafReceivingDetails",
                column: "PrizedGradeId");

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafReceivingDetails_PrizedLeafReceivingId",
                table: "PrizedLeafReceivingDetails",
                column: "PrizedLeafReceivingId");

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafReceivings_ProcessOrderId",
                table: "PrizedLeafReceivings",
                column: "ProcessOrderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrizedLeafReceivingDetails");

            migrationBuilder.DropTable(
                name: "MaterialTypes");

            migrationBuilder.DropTable(
                name: "Packings");

            migrationBuilder.DropTable(
                name: "PrizedGrades");

            migrationBuilder.DropTable(
                name: "PrizedLeafReceivings");
        }
    }
}
