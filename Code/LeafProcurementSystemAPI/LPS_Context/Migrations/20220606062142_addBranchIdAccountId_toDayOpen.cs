using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class addBranchIdAccountId_toDayOpen : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountId",
                table: "DayOpen",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "DayOpen",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "DayOpen");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "DayOpen");
        }
    }
}
