using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class goodissuenotedetailupdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsIssued",
                table: "GoodIssueNoteDetails",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsIssued",
                table: "GoodIssueNoteDetails");
        }
    }
}
