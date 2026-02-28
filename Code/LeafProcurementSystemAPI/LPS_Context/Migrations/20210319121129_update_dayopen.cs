using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update_dayopen : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DayOpen_LocationHubs_LocationHubId",
                table: "DayOpen");

            migrationBuilder.DropForeignKey(
                name: "FK_DayOpen_PaymentMode_PaymentModeId",
                table: "DayOpen");

            migrationBuilder.AlterColumn<string>(
                name: "Mode",
                table: "PaymentMode",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DayOpen_LocationHubs_LocationHubId",
                table: "DayOpen",
                column: "LocationHubId",
                principalTable: "LocationHubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DayOpen_PaymentMode_PaymentModeId",
                table: "DayOpen",
                column: "PaymentModeId",
                principalTable: "PaymentMode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DayOpen_LocationHubs_LocationHubId",
                table: "DayOpen");

            migrationBuilder.DropForeignKey(
                name: "FK_DayOpen_PaymentMode_PaymentModeId",
                table: "DayOpen");

            migrationBuilder.AlterColumn<string>(
                name: "Mode",
                table: "PaymentMode",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 100);

            migrationBuilder.AddForeignKey(
                name: "FK_DayOpen_LocationHubs_LocationHubId",
                table: "DayOpen",
                column: "LocationHubId",
                principalTable: "LocationHubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DayOpen_PaymentMode_PaymentModeId",
                table: "DayOpen",
                column: "PaymentModeId",
                principalTable: "PaymentMode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
