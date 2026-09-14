using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class deleteAuthMenupk : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_auth_menu",
                table: "auth_menu");

            migrationBuilder.AlterColumn<string>(
                name: "menuname",
                table: "auth_menu",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "菜单名称",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "菜单名称");

            migrationBuilder.AddPrimaryKey(
                name: "PK_auth_menu",
                table: "auth_menu",
                column: "menukey");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_auth_menu",
                table: "auth_menu");

            migrationBuilder.AlterColumn<string>(
                name: "menuname",
                table: "auth_menu",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "菜单名称",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "菜单名称");

            migrationBuilder.AddPrimaryKey(
                name: "PK_auth_menu",
                table: "auth_menu",
                columns: new[] { "menukey", "menuname" });
        }
    }
}
