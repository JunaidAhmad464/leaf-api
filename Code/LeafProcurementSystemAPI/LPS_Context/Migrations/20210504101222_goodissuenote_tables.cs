using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class goodissuenote_tables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsIssued",
                table: "GRNDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "GoodIssueNotes",
                columns: table => new
                {
                    GoodIssueNoteId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoodIssueNoteCode = table.Column<string>(maxLength: 50, nullable: false),
                    DispatchLocation = table.Column<string>(maxLength: 200, nullable: false),
                    ReceiveLocation = table.Column<string>(maxLength: 200, nullable: true),
                    DispatchDate = table.Column<string>(nullable: true),
                    DispatchLocationId = table.Column<int>(nullable: false),
                    ReceiveLocationId = table.Column<int>(nullable: false),
                    IsReceived = table.Column<bool>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodIssueNotes", x => x.GoodIssueNoteId);
                });

            migrationBuilder.CreateTable(
                name: "GoodIssueNoteDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarCode = table.Column<string>(maxLength: 50, nullable: false),
                    GoodIssueNoteId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodIssueNoteDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodIssueNoteDetails_GoodIssueNotes_GoodIssueNoteId",
                        column: x => x.GoodIssueNoteId,
                        principalTable: "GoodIssueNotes",
                        principalColumn: "GoodIssueNoteId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoodIssueNoteDetails_GoodIssueNoteId",
                table: "GoodIssueNoteDetails",
                column: "GoodIssueNoteId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GoodIssueNoteDetails");

            migrationBuilder.DropTable(
                name: "GoodIssueNotes");

            migrationBuilder.DropColumn(
                name: "IsIssued",
                table: "GRNDetails");
        }
    }
}
