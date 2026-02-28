using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class updateinttofloat_bale : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "GradeRate",
                table: "BaleRegistrationBarCodes",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "GradeRate",
                table: "BaleRegistrationBarCodes",
                type: "int",
                nullable: false,
                oldClrType: typeof(float));
        }
    }
}
