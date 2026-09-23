using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddAuthMenuispublic : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ispublic",
                table: "auth_menu",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否为公共菜单");

            migrationBuilder.AlterColumn<Guid>(
                name: "nextflowid",
                table: "approval_flow",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ispublic",
                table: "auth_menu");

            migrationBuilder.AlterColumn<Guid>(
                name: "nextflowid",
                table: "approval_flow",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");
        }
    }
}
