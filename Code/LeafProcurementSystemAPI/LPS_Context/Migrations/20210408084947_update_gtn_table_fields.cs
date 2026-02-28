using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update_gtn_table_fields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DispatchTime",
                table: "GTNs",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceivingTime",
                table: "GTNs",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ReverseConfirmationMobile",
                table: "GTNs",
                maxLength: 14,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TSANumber",
                table: "GTNs",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "ReWeightment",
                table: "GRNDetails",
                nullable: false,
                defaultValue: 0f);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DispatchTime",
                table: "GTNs");

            migrationBuilder.DropColumn(
                name: "ReceivingTime",
                table: "GTNs");

            migrationBuilder.DropColumn(
                name: "ReverseConfirmationMobile",
                table: "GTNs");

            migrationBuilder.DropColumn(
                name: "TSANumber",
                table: "GTNs");

            migrationBuilder.DropColumn(
                name: "ReWeightment",
                table: "GRNDetails");
        }
    }
}
