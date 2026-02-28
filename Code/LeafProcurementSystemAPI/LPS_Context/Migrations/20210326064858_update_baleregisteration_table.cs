using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class update_baleregisteration_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "BaleRegistrations",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ReClassifiedGradeId",
                table: "BaleRegistrationBarCodes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SubGradeId",
                table: "BaleRegistrationBarCodes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "Weight",
                table: "BaleRegistrationBarCodes",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.CreateIndex(
                name: "IX_BaleRegistrationBarCodes_SubGradeId",
                table: "BaleRegistrationBarCodes",
                column: "SubGradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_BaleRegistrationBarCodes_SubGrades_SubGradeId",
                table: "BaleRegistrationBarCodes",
                column: "SubGradeId",
                principalTable: "SubGrades",
                principalColumn: "SubGradeID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaleRegistrationBarCodes_SubGrades_SubGradeId",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.DropIndex(
                name: "IX_BaleRegistrationBarCodes_SubGradeId",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "BaleRegistrations");

            migrationBuilder.DropColumn(
                name: "ReClassifiedGradeId",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.DropColumn(
                name: "SubGradeId",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "BaleRegistrationBarCodes");
        }
    }
}
