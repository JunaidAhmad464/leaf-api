using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class AlterGltTableForMaxWeight : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<bool>(
            //    name: "IsReversed",
            //    table: "GoodsReceiveAudits",
            //    nullable: false,
            //    defaultValue: false);

            migrationBuilder.AddColumn<float>(
                name: "MaximumWeightLimit",
                table: "GLTs",
                nullable: true);

            //migrationBuilder.CreateTable(
            //    name: "UserAuthHistories",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        SignedIn = table.Column<DateTime>(nullable: false),
            //        SignedOut = table.Column<DateTime>(nullable: false),
            //        Duration = table.Column<string>(nullable: true),
            //        UserId = table.Column<int>(nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_UserAuthHistories", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_UserAuthHistories_AspNetUsers_UserId",
            //            column: x => x.UserId,
            //            principalTable: "AspNetUsers",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Restrict);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_UserAuthHistories_UserId",
            //    table: "UserAuthHistories",
            //    column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "UserAuthHistories");

            //migrationBuilder.DropColumn(
            //    name: "IsReversed",
            //    table: "GoodsReceiveAudits");

            migrationBuilder.DropColumn(
                name: "MaximumWeightLimit",
                table: "GLTs");
        }
    }
}
