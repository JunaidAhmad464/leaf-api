using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update_location_shed_tables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Locations",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActivationDate",
                table: "Locations",
                maxLength: 100,
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "BankAccountId",
                table: "Locations",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Village",
                table: "Locations",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Locations_BankAccountId",
                table: "Locations",
                column: "BankAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_BankAccounts_BankAccountId",
                table: "Locations",
                column: "BankAccountId",
                principalTable: "BankAccounts",
                principalColumn: "AccountID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_BankAccounts_BankAccountId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_BankAccountId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "ActivationDate",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "BankAccountId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Village",
                table: "Locations");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Locations",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 2000,
                oldNullable: true);
        }
    }
}
