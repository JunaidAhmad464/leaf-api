using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class goodreceivingcode_add_tbls : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GoodReturnNoteReceivings",
                columns: table => new
                {
                    GoodReturnNoteReceivingId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoodReturnNoteReceivingCode = table.Column<string>(maxLength: 50, nullable: false),
                    DispatchLocationFrom = table.Column<string>(maxLength: 200, nullable: false),
                    ReceiveLocationIn = table.Column<string>(maxLength: 200, nullable: true),
                    ReceivingDate = table.Column<string>(nullable: true),
                    DispatchLocationFromId = table.Column<int>(nullable: false),
                    ReceiveLocationInId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodReturnNoteReceivings", x => x.GoodReturnNoteReceivingId);
                });

            migrationBuilder.CreateTable(
                name: "GoodReturnNoteReceivingDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BarCode = table.Column<string>(maxLength: 50, nullable: false),
                    GoodReturnNoteReceivingId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodReturnNoteReceivingDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodReturnNoteReceivingDetails_GoodReturnNoteReceivings_GoodReturnNoteReceivingId",
                        column: x => x.GoodReturnNoteReceivingId,
                        principalTable: "GoodReturnNoteReceivings",
                        principalColumn: "GoodReturnNoteReceivingId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoodReturnNoteReceivingDetails_GoodReturnNoteReceivingId",
                table: "GoodReturnNoteReceivingDetails",
                column: "GoodReturnNoteReceivingId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GoodReturnNoteReceivingDetails");

            migrationBuilder.DropTable(
                name: "GoodReturnNoteReceivings");
        }
    }
}
