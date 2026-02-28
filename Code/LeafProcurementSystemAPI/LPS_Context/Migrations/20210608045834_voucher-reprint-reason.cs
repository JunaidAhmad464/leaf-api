using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class voucherreprintreason : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VoucherReprintReasons",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reason = table.Column<string>(maxLength: 2000, nullable: false),
                    RePrintedOn = table.Column<DateTime>(nullable: false),
                    VoucherId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherReprintReasons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VoucherReprintReasons_BaleRegisterationVouchers_VoucherId",
                        column: x => x.VoucherId,
                        principalTable: "BaleRegisterationVouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VoucherReprintReasons_VoucherId",
                table: "VoucherReprintReasons",
                column: "VoucherId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VoucherReprintReasons");
        }
    }
}
