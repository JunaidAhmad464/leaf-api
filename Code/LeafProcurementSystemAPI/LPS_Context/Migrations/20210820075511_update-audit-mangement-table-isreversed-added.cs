using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class updateauditmangementtableisreversedadded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReversed",
                table: "GoodsReceiveAudits",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReversed",
                table: "GoodsReceiveAudits");
        }
    }
}
