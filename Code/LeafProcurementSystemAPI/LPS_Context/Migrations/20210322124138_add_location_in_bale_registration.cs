using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class add_location_in_bale_registration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "BaleRegistrations",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegistrations_LocationId",
                table: "BaleRegistrations",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_BaleRegistrations_Locations_LocationId",
                table: "BaleRegistrations",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "LocationId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaleRegistrations_Locations_LocationId",
                table: "BaleRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_BaleRegistrations_LocationId",
                table: "BaleRegistrations");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "BaleRegistrations");
        }
    }
}
