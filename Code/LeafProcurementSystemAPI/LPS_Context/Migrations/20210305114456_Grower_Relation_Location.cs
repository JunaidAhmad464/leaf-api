using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class Grower_Relation_Location : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Growers",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Growers_LocationId",
                table: "Growers",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Growers_Locations_LocationId",
                table: "Growers",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Growers_Locations_LocationId",
                table: "Growers");

            migrationBuilder.DropIndex(
                name: "IX_Growers_LocationId",
                table: "Growers");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Growers");
        }
    }
}
