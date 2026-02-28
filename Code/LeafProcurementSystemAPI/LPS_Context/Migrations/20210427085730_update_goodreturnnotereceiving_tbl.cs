using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update_goodreturnnotereceiving_tbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GoodReturnNoteId",
                table: "GoodReturnNoteReceivings",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_GoodReturnNoteReceivings_GoodReturnNoteId",
                table: "GoodReturnNoteReceivings",
                column: "GoodReturnNoteId");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodReturnNoteReceivings_GoodReturnNotes_GoodReturnNoteId",
                table: "GoodReturnNoteReceivings",
                column: "GoodReturnNoteId",
                principalTable: "GoodReturnNotes",
                principalColumn: "GoodReturnNoteId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GoodReturnNoteReceivings_GoodReturnNotes_GoodReturnNoteId",
                table: "GoodReturnNoteReceivings");

            migrationBuilder.DropIndex(
                name: "IX_GoodReturnNoteReceivings_GoodReturnNoteId",
                table: "GoodReturnNoteReceivings");

            migrationBuilder.DropColumn(
                name: "GoodReturnNoteId",
                table: "GoodReturnNoteReceivings");
        }
    }
}
