using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class grn_table_added : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GRNs",
                columns: table => new
                {
                    GRNId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GRNCode = table.Column<string>(maxLength: 50, nullable: false),
                    GRNDate = table.Column<DateTime>(nullable: false),
                    FromLocation = table.Column<string>(maxLength: 100, nullable: true),
                    CurrentLocation = table.Column<string>(maxLength: 100, nullable: true),
                    FromLocationId = table.Column<int>(nullable: false),
                    CurrentLocationId = table.Column<int>(nullable: false),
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
                    table.PrimaryKey("PK_GRNs", x => x.GRNId);
                    table.ForeignKey(
                        name: "FK_GRNs_GTNs_GTNId",
                        column: x => x.GTNId,
                        principalTable: "GTNs",
                        principalColumn: "GTNId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GRNDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarCode = table.Column<string>(maxLength: 30, nullable: false),
                    GRNId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GRNDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GRNDetails_GRNs_GRNId",
                        column: x => x.GRNId,
                        principalTable: "GRNs",
                        principalColumn: "GRNId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GRNDetails_GRNId",
                table: "GRNDetails",
                column: "GRNId");

            migrationBuilder.CreateIndex(
                name: "IX_GRNs_GTNId",
                table: "GRNs",
                column: "GTNId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GRNDetails");

            migrationBuilder.DropTable(
                name: "GRNs");
        }
    }
}
