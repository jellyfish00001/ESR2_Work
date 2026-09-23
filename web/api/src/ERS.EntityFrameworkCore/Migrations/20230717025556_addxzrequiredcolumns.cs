using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addxzrequiredcolumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "category",
                table: "finreview",
                type: "integer",
                maxLength: 20,
                nullable: false,
                defaultValue: 0,
                comment: "单据类型，0：报销预支；1：薪资请款");

            migrationBuilder.AddColumn<string>(
                name: "companycode",
                table: "cash_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "公司别代码");

            migrationBuilder.AlterColumn<int>(
                name: "category",
                table: "bdexp",
                type: "integer",
                nullable: false,
                comment: "類型區分：1.報銷 2.預支 3.薪资请款",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "類型區分：1.報銷 2.預支");

            migrationBuilder.AddColumn<string>(
                name: "authorized",
                table: "bdexp",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "被授权人");

            migrationBuilder.AddColumn<string>(
                name: "authorizer",
                table: "bdexp",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "授权人");

            migrationBuilder.AddColumn<DateTime>(
                name: "edate",
                table: "bdexp",
                type: "timestamp without time zone",
                nullable: true,
                comment: "授权结束日期");

            migrationBuilder.AddColumn<DateTime>(
                name: "sdate",
                table: "bdexp",
                type: "timestamp without time zone",
                nullable: true,
                comment: "授权开始日期");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "category",
                table: "finreview");

            migrationBuilder.DropColumn(
                name: "companycode",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "authorized",
                table: "bdexp");

            migrationBuilder.DropColumn(
                name: "authorizer",
                table: "bdexp");

            migrationBuilder.DropColumn(
                name: "edate",
                table: "bdexp");

            migrationBuilder.DropColumn(
                name: "sdate",
                table: "bdexp");

            migrationBuilder.AlterColumn<int>(
                name: "category",
                table: "bdexp",
                type: "integer",
                nullable: false,
                comment: "類型區分：1.報銷 2.預支",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "類型區分：1.報銷 2.預支 3.薪资请款");
        }
    }
}
