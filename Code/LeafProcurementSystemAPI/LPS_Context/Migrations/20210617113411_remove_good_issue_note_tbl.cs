using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class remove_good_issue_note_tbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GoodIssueNoteDetails");

            migrationBuilder.DropTable(
                name: "GoodIssueNotes");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GoodIssueNotes",
                columns: table => new
                {
                    GoodIssueNoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DispatchDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DispatchLocation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DispatchLocationId = table.Column<int>(type: "int", nullable: false),
                    GoodIssueNoteCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsReceived = table.Column<bool>(type: "bit", nullable: false),
                    IsSync = table.Column<bool>(type: "bit", nullable: false),
                    ReceiveLocation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReceiveLocationId = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodIssueNotes", x => x.GoodIssueNoteId);
                });

            migrationBuilder.CreateTable(
                name: "GoodIssueNoteDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GoodIssueNoteId = table.Column<int>(type: "int", nullable: false),
                    IsIssued = table.Column<bool>(type: "bit", nullable: false),
                    IsSync = table.Column<bool>(type: "bit", nullable: false)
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
    }
}
