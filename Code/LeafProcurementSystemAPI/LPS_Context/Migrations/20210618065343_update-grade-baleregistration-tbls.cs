using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class updategradebaleregistrationtbls : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Grades",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "PurchaseDate",
                table: "BaleRegistrations",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Grades_LocationId",
                table: "Grades",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Grades_Locations_LocationId",
                table: "Grades",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Grades_Locations_LocationId",
                table: "Grades");

            migrationBuilder.DropIndex(
                name: "IX_Grades_LocationId",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "PurchaseDate",
                table: "BaleRegistrations");
        }
    }
}
