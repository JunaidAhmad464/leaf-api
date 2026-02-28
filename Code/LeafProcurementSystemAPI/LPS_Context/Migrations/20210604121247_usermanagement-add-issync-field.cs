using Microsoft.EntityFrameworkCore.Migrations;

namespace LPS_Context.Migrations
{
    public partial class usermanagementaddissyncfield : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "UserPermissions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "RolePermissions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "Menus",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "AspNetUsers",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "AspNetUserRoles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSync",
                table: "AspNetRoles",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "UserPermissions");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "RolePermissions");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "AspNetUserRoles");

            migrationBuilder.DropColumn(
                name: "IsSync",
                table: "AspNetRoles");
        }
    }
}
