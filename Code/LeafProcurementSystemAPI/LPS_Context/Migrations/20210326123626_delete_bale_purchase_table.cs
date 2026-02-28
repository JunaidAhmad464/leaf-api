using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class delete_bale_purchase_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BalePurchases");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BalePurchases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaleBarCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaleRegistrationCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DayOpenId = table.Column<int>(type: "int", nullable: false),
                    GrowerId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    ReClassifiedGradeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubGradeId = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Weight = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BalePurchases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BalePurchases_DayOpen_DayOpenId",
                        column: x => x.DayOpenId,
                        principalTable: "DayOpen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BalePurchases_Growers_GrowerId",
                        column: x => x.GrowerId,
                        principalTable: "Growers",
                        principalColumn: "GrowerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BalePurchases_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "LocationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BalePurchases_SubGrades_SubGradeId",
                        column: x => x.SubGradeId,
                        principalTable: "SubGrades",
                        principalColumn: "SubGradeID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BalePurchases_DayOpenId",
                table: "BalePurchases",
                column: "DayOpenId");

            migrationBuilder.CreateIndex(
                name: "IX_BalePurchases_GrowerId",
                table: "BalePurchases",
                column: "GrowerId");

            migrationBuilder.CreateIndex(
                name: "IX_BalePurchases_LocationId",
                table: "BalePurchases",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_BalePurchases_SubGradeId",
                table: "BalePurchases",
                column: "SubGradeId");
        }
    }
}
