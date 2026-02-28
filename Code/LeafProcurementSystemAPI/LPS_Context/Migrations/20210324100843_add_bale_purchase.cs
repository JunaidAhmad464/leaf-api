using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class add_bale_purchase : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BalePurchases",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaleBarCode = table.Column<string>(nullable: false),
                    BaleRegistrationCode = table.Column<string>(nullable: false),
                    Status = table.Column<string>(nullable: false),
                    LocationId = table.Column<int>(nullable: false),
                    GrowerId = table.Column<int>(nullable: false),
                    SubGradeId = table.Column<int>(nullable: false),
                    DayOpenId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BalePurchases");
        }
    }
}
