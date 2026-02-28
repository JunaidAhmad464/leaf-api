using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class addColumnBankId_toVoucher : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BankId",
                table: "BaleRegisterationVouchers",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegisterationVouchers_BankId",
                table: "BaleRegisterationVouchers",
                column: "BankId");

            migrationBuilder.AddForeignKey(
                name: "FK_BaleRegisterationVouchers_Banks_BankId",
                table: "BaleRegisterationVouchers",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "BankID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaleRegisterationVouchers_Banks_BankId",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropIndex(
                name: "IX_BaleRegisterationVouchers_BankId",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "BaleRegisterationVouchers");
        }
    }
}
