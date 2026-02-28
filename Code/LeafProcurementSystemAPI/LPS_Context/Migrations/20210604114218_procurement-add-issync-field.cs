using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class procurementaddissyncfield : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "BaleRegistrationVoucherDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "BaleRegistrations",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "BaleRegistrationBarCodes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "BaleRegisterationVouchers",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "BaleRegistrationVoucherDetails");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "BaleRegistrations");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "BaleRegisterationVouchers");
        }
    }
}
