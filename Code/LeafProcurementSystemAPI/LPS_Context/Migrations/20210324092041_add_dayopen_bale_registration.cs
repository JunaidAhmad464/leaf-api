using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class add_dayopen_bale_registration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DayOpenId",
                table: "BaleRegistrations",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegistrations_DayOpenId",
                table: "BaleRegistrations",
                column: "DayOpenId");

            migrationBuilder.AddForeignKey(
                name: "FK_BaleRegistrations_DayOpen_DayOpenId",
                table: "BaleRegistrations",
                column: "DayOpenId",
                principalTable: "DayOpen",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaleRegistrations_DayOpen_DayOpenId",
                table: "BaleRegistrations");

            migrationBuilder.DropIndex(
                name: "IX_BaleRegistrations_DayOpenId",
                table: "BaleRegistrations");

            migrationBuilder.DropColumn(
                name: "DayOpenId",
                table: "BaleRegistrations");
        }
    }
}
