using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class Change_BaleRegistraion_Grower : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Growers_BaleRegistrations_BaleRegistrationId1",
                table: "Growers");

            migrationBuilder.DropIndex(
                name: "IX_Growers_BaleRegistrationId1",
                table: "Growers");

            migrationBuilder.DropColumn(
                name: "BaleRegistrationId",
                table: "Growers");

            migrationBuilder.DropColumn(
                name: "BaleRegistrationId1",
                table: "Growers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BaleRegistrationId",
                table: "Growers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BaleRegistrationId1",
                table: "Growers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Growers_BaleRegistrationId1",
                table: "Growers",
                column: "BaleRegistrationId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Growers_BaleRegistrations_BaleRegistrationId1",
                table: "Growers",
                column: "BaleRegistrationId1",
                principalTable: "BaleRegistrations",
                principalColumn: "BaleRegistrationId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
