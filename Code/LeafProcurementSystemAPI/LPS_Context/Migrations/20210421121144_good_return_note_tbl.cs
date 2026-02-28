using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class good_return_note_tbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GoodReturnNotes",
                columns: table => new
                {
                    GoodReturnNoteId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoodReturnNoteCode = table.Column<string>(maxLength: 50, nullable: false),
                    DispatchLocation = table.Column<string>(maxLength: 200, nullable: false),
                    ReceiveLocation = table.Column<string>(maxLength: 200, nullable: true),
                    DispatchDate = table.Column<string>(nullable: true),
                    DispatchLocationId = table.Column<int>(nullable: false),
                    ReceiveLocationId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodReturnNotes", x => x.GoodReturnNoteId);
                });

            migrationBuilder.CreateTable(
                name: "GoodReturnNoteDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarCode = table.Column<string>(maxLength: 50, nullable: false),
                    GoodReturnNoteId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodReturnNoteDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodReturnNoteDetails_GoodReturnNotes_GoodReturnNoteId",
                        column: x => x.GoodReturnNoteId,
                        principalTable: "GoodReturnNotes",
                        principalColumn: "GoodReturnNoteId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoodReturnNoteDetails_GoodReturnNoteId",
                table: "GoodReturnNoteDetails",
                column: "GoodReturnNoteId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GoodReturnNoteDetails");

            migrationBuilder.DropTable(
                name: "GoodReturnNotes");
        }
    }
}
