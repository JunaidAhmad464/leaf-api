using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update_baleregistrationcodes_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReClassifiedGradeId",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.AddColumn<string>(
                name: "ReClassifiedGrade",
                table: "BaleRegistrationBarCodes",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReClassifiedGrade",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.AddColumn<int>(
                name: "ReClassifiedGradeId",
                table: "BaleRegistrationBarCodes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
