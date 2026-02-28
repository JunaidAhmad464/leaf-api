using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update_baleregistration_barcodes_tbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "BaleRegistrationBarCodes",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "BaleRegistrationBarCodes",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "BaleRegistrationBarCodes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 200,
                oldNullable: true);
        }
    }
}
