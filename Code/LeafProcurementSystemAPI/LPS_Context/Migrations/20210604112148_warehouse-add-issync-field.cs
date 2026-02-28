using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class warehouseaddissyncfield : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "PrizedLeafReceivingDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GTNs",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GTNDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GRNs",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GRNDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GreenLeafIssueDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GoodReturnNotes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GoodReturnNoteReceivings",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GoodReturnNoteReceivingDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GoodReturnNoteDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GoodIssueNotes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "GoodIssueNoteDetails",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "PrizedLeafReceivingDetails");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GTNs");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GTNDetails");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GRNs");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GRNDetails");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GreenLeafIssueDetails");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GoodReturnNotes");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GoodReturnNoteReceivings");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GoodReturnNoteReceivingDetails");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GoodReturnNoteDetails");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GoodIssueNotes");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "GoodIssueNoteDetails");
        }
    }
}
