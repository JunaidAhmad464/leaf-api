using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update2_paymentvoucher : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AmountPaid",
                table: "BaleRegisterationVouchers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "EncashmentDate",
                table: "BaleRegisterationVouchers",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "Variance",
                table: "BaleRegisterationVouchers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmountPaid",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropColumn(
                name: "EncashmentDate",
                table: "BaleRegisterationVouchers");

            migrationBuilder.DropColumn(
                name: "Variance",
                table: "BaleRegisterationVouchers");
        }
    }
}
