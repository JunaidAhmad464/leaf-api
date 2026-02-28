using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update_gtn_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReceiverMobile",
                table: "GTNs",
                maxLength: 13,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReceiverMobile",
                table: "GTNs");
        }
    }
}
