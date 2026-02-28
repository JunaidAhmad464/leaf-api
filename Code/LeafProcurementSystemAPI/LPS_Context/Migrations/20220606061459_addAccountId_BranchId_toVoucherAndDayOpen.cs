using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class addAccountId_BranchId_toVoucherAndDayOpen : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountId",
                table: "BaleRegisterationVouchers",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "BaleRegisterationVouchers",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegisterationVouchers_AccountId",
                table: "BaleRegisterationVouchers",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegisterationVouchers_BranchId",
                table: "BaleRegisterationVouchers",
                column: "BranchId");

            migrationBuilder.AddForeignKey(
                name: "FK_BaleRegisterationVouchers_BankAccounts_AccountId",
                table: "BaleRegisterationVouchers",
                column: "AccountId",
                principalTable: "BankAccounts",
                principalColumn: "AccountID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BaleRegisterationVouchers_BankBranches_BranchId",
                table: "BaleRegisterationVouchers",
                column: "BranchId",
                principalTable: "BankBranches",
                principalColumn: "BranchID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaleRegisterationVouchers_BankAccounts_AccountId",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropForeignKey(
                name: "FK_BaleRegisterationVouchers_BankBranches_BranchId",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropIndex(
                name: "IX_BaleRegisterationVouchers_AccountId",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropIndex(
                name: "IX_BaleRegisterationVouchers_BranchId",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "BaleRegisterationVouchers");
        }
    }
}
