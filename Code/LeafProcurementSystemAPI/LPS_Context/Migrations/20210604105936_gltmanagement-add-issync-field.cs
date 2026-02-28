using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class gltmanagementaddissyncfield : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Shifts",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "ProcessOrders",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "PrizedLeafReceivings",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "PrizedGrades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Packings",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "MaterialTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GreenLeafIssues",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "ProcessOrders");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "PrizedLeafReceivings");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "PrizedGrades");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Packings");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "MaterialTypes");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GreenLeafIssues");
        }
    }
}
