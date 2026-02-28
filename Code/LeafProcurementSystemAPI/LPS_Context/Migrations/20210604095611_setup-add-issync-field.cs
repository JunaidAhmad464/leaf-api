using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class setupaddissyncfield : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "WareHouses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Types",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "SubGrades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Sheds",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "ReClassificationGrades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Quotas",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Lots",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Locations",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "LocationHubs",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Growers",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Grades",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GLTs",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "CompanySignatories",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Companies",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Banks",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "BankBranches",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "BankAccounts",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "WareHouses");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Types");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "SubGrades");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Sheds");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "ReClassificationGrades");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Quotas");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Lots");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "LocationHubs");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Growers");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Grades");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GLTs");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "CompanySignatories");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Banks");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "BankBranches");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "BankAccounts");
        }
    }
}
