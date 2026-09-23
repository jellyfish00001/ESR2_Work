using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modify_proxy_cash : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Updatetime",
                table: "proxy_cash");

            migrationBuilder.DropColumn(
                name: "item",
                table: "proxy_cash");

            migrationBuilder.DropColumn(
                name: "upuser",
                table: "proxy_cash");

            migrationBuilder.AlterColumn<string>(
                name: "remplid",
                table: "proxy_cash",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "代报销人工号",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "aemplid",
                table: "proxy_cash",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "报销人工号",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "remplid",
                table: "proxy_cash",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "代报销人工号");

            migrationBuilder.AlterColumn<string>(
                name: "aemplid",
                table: "proxy_cash",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "报销人工号");

            migrationBuilder.AddColumn<DateTime>(
                name: "Updatetime",
                table: "proxy_cash",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "item",
                table: "proxy_cash",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "upuser",
                table: "proxy_cash",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
