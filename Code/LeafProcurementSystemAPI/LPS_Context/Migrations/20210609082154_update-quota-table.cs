using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class updatequotatable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GrowerMaxAllowedWeight",
                table: "Quotas");

            migrationBuilder.DropColumn(
                name: "WeightCeiling",
                table: "Quotas");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "GrowerMaxAllowedWeight",
                table: "Quotas",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "WeightCeiling",
                table: "Quotas",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
