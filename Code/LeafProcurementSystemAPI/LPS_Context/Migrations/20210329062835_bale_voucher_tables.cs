using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class bale_voucher_tables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BaleRegisterationVouchers",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VoucherCode = table.Column<string>(maxLength: 100, nullable: false),
                    GrowerCode = table.Column<string>(maxLength: 200, nullable: false),
                    GrowerName = table.Column<string>(maxLength: 200, nullable: false),
                    GrowerFather = table.Column<string>(maxLength: 200, nullable: false),
                    GrowerCnic = table.Column<string>(maxLength: 15, nullable: false),
                    CompanyName = table.Column<string>(maxLength: 200, nullable: false),
                    Village = table.Column<string>(maxLength: 1000, nullable: false),
                    PurchaseDate = table.Column<DateTime>(nullable: false),
                    DueDate = table.Column<DateTime>(nullable: false),
                    PaymentMode = table.Column<string>(maxLength: 200, nullable: false),
                    PaymentScheme = table.Column<string>(maxLength: 200, nullable: true),
                    PurchaseCenter = table.Column<string>(maxLength: 1000, nullable: false),
                    LotNo = table.Column<string>(maxLength: 100, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(maxLength: 100, nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaleRegisterationVouchers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BaleRegistrationVoucherDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaleBarCode = table.Column<string>(nullable: false),
                    Grade = table.Column<string>(maxLength: 100, nullable: false),
                    GradeRate = table.Column<float>(nullable: false),
                    NetWeight = table.Column<float>(nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BaleRegistrationVoucherId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaleRegistrationVoucherDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaleRegistrationVoucherDetails_BaleRegisterationVouchers_BaleRegistrationVoucherId",
                        column: x => x.BaleRegistrationVoucherId,
                        principalTable: "BaleRegisterationVouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegistrationVoucherDetails_BaleRegistrationVoucherId",
                table: "BaleRegistrationVoucherDetails",
                column: "BaleRegistrationVoucherId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BaleRegistrationVoucherDetails");

            migrationBuilder.DropTable(
                name: "BaleRegisterationVouchers");
        }
    }
}
