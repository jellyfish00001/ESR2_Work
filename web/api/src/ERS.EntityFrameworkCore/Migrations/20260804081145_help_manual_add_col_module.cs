using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class help_manual_add_col_module : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "module",
                table: "help_manual",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "帮助文档类型");

            migrationBuilder.AlterColumn<string>(
                name: "module",
                table: "auth_role",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "適用模組",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "适用模块");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "module",
                table: "help_manual");

            migrationBuilder.AlterColumn<string>(
                name: "module",
                table: "auth_role",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "适用模块",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "適用模組");
        }
    }
}
