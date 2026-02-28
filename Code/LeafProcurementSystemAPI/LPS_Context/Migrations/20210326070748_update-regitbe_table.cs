using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class updateregitbe_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaleRegistrationBarCodes_SubGrades_SubGradeId",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.RenameColumn(
                name: "SubGradeId",
                table: "BaleRegistrationBarCodes",
                newName: "SubGradeID");

            migrationBuilder.RenameIndex(
                name: "IX_BaleRegistrationBarCodes_SubGradeId",
                table: "BaleRegistrationBarCodes",
                newName: "IX_BaleRegistrationBarCodes_SubGradeID");

            migrationBuilder.AlterColumn<int>(
                name: "SubGradeID",
                table: "BaleRegistrationBarCodes",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "BaleRegistrationBarCodes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GradeId",
                table: "BaleRegistrationBarCodes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GradeRate",
                table: "BaleRegistrationBarCodes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_BaleRegistrationBarCodes_SubGrades_SubGradeID",
                table: "BaleRegistrationBarCodes",
                column: "SubGradeID",
                principalTable: "SubGrades",
                principalColumn: "SubGradeID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BaleRegistrationBarCodes_SubGrades_SubGradeID",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.DropColumn(
                name: "GradeRate",
                table: "BaleRegistrationBarCodes");

            migrationBuilder.RenameColumn(
                name: "SubGradeID",
                table: "BaleRegistrationBarCodes",
                newName: "SubGradeId");

            migrationBuilder.RenameIndex(
                name: "IX_BaleRegistrationBarCodes_SubGradeID",
                table: "BaleRegistrationBarCodes",
                newName: "IX_BaleRegistrationBarCodes_SubGradeId");

            migrationBuilder.AlterColumn<int>(
                name: "SubGradeId",
                table: "BaleRegistrationBarCodes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BaleRegistrationBarCodes_SubGrades_SubGradeId",
                table: "BaleRegistrationBarCodes",
                column: "SubGradeId",
                principalTable: "SubGrades",
                principalColumn: "SubGradeID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
