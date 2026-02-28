using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class prizedleafdispatchtables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrizedLeafDispatches",
                columns: table => new
                {
                    PrizedLeafDispatchId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrizedLeafDispatchCode = table.Column<string>(maxLength: 200, nullable: false),
                    DispatchFromId = table.Column<int>(nullable: false),
                    DispatchFrom = table.Column<string>(maxLength: 200, nullable: false),
                    ReceiveInId = table.Column<int>(nullable: false),
                    ReceiveIn = table.Column<string>(maxLength: 200, nullable: false),
                    DispatchDate = table.Column<DateTime>(nullable: false),
                    TSANumber = table.Column<string>(maxLength: 50, nullable: false),
                    TruckNumber = table.Column<string>(maxLength: 20, nullable: false),
                    DriverCNIC = table.Column<string>(maxLength: 15, nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    IsSync = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrizedLeafDispatches", x => x.PrizedLeafDispatchId);
                });

            migrationBuilder.CreateTable(
                name: "PrizedLeafDispatchDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nos = table.Column<int>(nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrizedLeafDispatchId = table.Column<int>(nullable: false),
                    MaterialTypeId = table.Column<int>(nullable: false),
                    PrizedGradeId = table.Column<int>(nullable: false),
                    PackingId = table.Column<int>(nullable: false),
                    IsSync = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrizedLeafDispatchDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrizedLeafDispatchDetails_MaterialTypes_MaterialTypeId",
                        column: x => x.MaterialTypeId,
                        principalTable: "MaterialTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrizedLeafDispatchDetails_Packings_PackingId",
                        column: x => x.PackingId,
                        principalTable: "Packings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrizedLeafDispatchDetails_PrizedGrades_PrizedGradeId",
                        column: x => x.PrizedGradeId,
                        principalTable: "PrizedGrades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrizedLeafDispatchDetails_PrizedLeafDispatches_PrizedLeafDispatchId",
                        column: x => x.PrizedLeafDispatchId,
                        principalTable: "PrizedLeafDispatches",
                        principalColumn: "PrizedLeafDispatchId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafDispatchDetails_MaterialTypeId",
                table: "PrizedLeafDispatchDetails",
                column: "MaterialTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafDispatchDetails_PackingId",
                table: "PrizedLeafDispatchDetails",
                column: "PackingId");

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafDispatchDetails_PrizedGradeId",
                table: "PrizedLeafDispatchDetails",
                column: "PrizedGradeId");

            migrationBuilder.CreateIndex(
                name: "IX_PrizedLeafDispatchDetails_PrizedLeafDispatchId",
                table: "PrizedLeafDispatchDetails",
                column: "PrizedLeafDispatchId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrizedLeafDispatchDetails");

            migrationBuilder.DropTable(
                name: "PrizedLeafDispatches");
        }
    }
}
