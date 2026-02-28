using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class updategrowertabletypecolumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Growers",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "Growers");
        }
    }
}
