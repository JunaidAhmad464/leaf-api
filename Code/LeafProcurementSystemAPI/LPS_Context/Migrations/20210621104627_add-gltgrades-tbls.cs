using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class addgltgradestbls : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GLTGrades",
                columns: table => new
                {
                    GradeId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeDescription = table.Column<string>(maxLength: 2000, nullable: false),
                    IsSync = table.Column<bool>(nullable: false),
                    GLTId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GLTGrades", x => x.GradeId);
                    table.ForeignKey(
                        name: "FK_GLTGrades_GLTs_GLTId",
                        column: x => x.GLTId,
                        principalTable: "GLTs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GLTSubGrades",
                columns: table => new
                {
                    SubGradeId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubGradeDescription = table.Column<string>(maxLength: 1000, nullable: false),
                    SubGradeRate = table.Column<float>(nullable: false),
                    IsSync = table.Column<bool>(nullable: false),
                    GradeId = table.Column<int>(nullable: false),
                    CreatedBy = table.Column<int>(nullable: false),
                    UpdatedBy = table.Column<int>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),
                    UpdatedOn = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GLTSubGrades", x => x.SubGradeId);
                    table.ForeignKey(
                        name: "FK_GLTSubGrades_GLTGrades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "GLTGrades",
                        principalColumn: "GradeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GLTGrades_GLTId",
                table: "GLTGrades",
                column: "GLTId");

            migrationBuilder.CreateIndex(
                name: "IX_GLTSubGrades_GradeId",
                table: "GLTSubGrades",
                column: "GradeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GLTSubGrades");

            migrationBuilder.DropTable(
                name: "GLTGrades");
        }
    }
}
