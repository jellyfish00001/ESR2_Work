using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0618_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "authorized",
                table: "bd_expense_senario",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "被授权人");

            migrationBuilder.AddColumn<string>(
                name: "authorizer",
                table: "bd_expense_senario",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "授权人");

            migrationBuilder.AddColumn<int>(
                name: "calmethod",
                table: "bd_expense_senario",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "计算方式：（1：今天-预支付款日期，2：今天-预期冲账日期）");

            migrationBuilder.AddColumn<string>(
                name: "datelevel",
                table: "bd_expense_senario",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "预支冲账日期是否卡关（Y/N）預支沖帳日期是否需限制於一個月內");

            migrationBuilder.AddColumn<int>(
                name: "departday",
                table: "bd_expense_senario",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "部门逾期天数");

            migrationBuilder.AddColumn<DateTime>(
                name: "edate",
                table: "bd_expense_senario",
                type: "timestamp without time zone",
                nullable: true,
                comment: "授权结束日期");

            migrationBuilder.AddColumn<bool>(
                name: "requiresattachment",
                table: "bd_expense_senario",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否需上傳附件");

            migrationBuilder.AddColumn<DateTime>(
                name: "sdate",
                table: "bd_expense_senario",
                type: "timestamp without time zone",
                nullable: true,
                comment: "授权开始日期");

            migrationBuilder.AddColumn<int>(
                name: "sectionday",
                table: "bd_expense_senario",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "处级逾期天数");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "authorized",
                table: "bd_expense_senario");

            migrationBuilder.DropColumn(
                name: "authorizer",
                table: "bd_expense_senario");

            migrationBuilder.DropColumn(
                name: "calmethod",
                table: "bd_expense_senario");

            migrationBuilder.DropColumn(
                name: "datelevel",
                table: "bd_expense_senario");

            migrationBuilder.DropColumn(
                name: "departday",
                table: "bd_expense_senario");

            migrationBuilder.DropColumn(
                name: "edate",
                table: "bd_expense_senario");

            migrationBuilder.DropColumn(
                name: "requiresattachment",
                table: "bd_expense_senario");

            migrationBuilder.DropColumn(
                name: "sdate",
                table: "bd_expense_senario");

            migrationBuilder.DropColumn(
                name: "sectionday",
                table: "bd_expense_senario");
        }
    }
}
