using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class refactorcash_carryhead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "報銷單號",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "reference",
                table: "cash_carryhead",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "關聯號碼",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "rate",
                table: "cash_carryhead",
                type: "numeric(10,5)",
                nullable: true,
                comment: "匯率",
                oldClrType: typeof(decimal),
                oldType: "numeric(10,5)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "postdate",
                table: "cash_carryhead",
                type: "timestamp without time zone",
                nullable: true,
                comment: "入賬時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "doctyp",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "文件類型",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "docdate",
                table: "cash_carryhead",
                type: "timestamp without time zone",
                nullable: false,
                comment: "憑證時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<string>(
                name: "companysap",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "SAP公司代碼",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "companycode",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "公司代碼",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "carryno",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "入賬清單流水號",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "basecurr",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "本位幣別",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "bank",
                table: "cash_carryhead",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "銀行別",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "Bank name");

            migrationBuilder.AlterColumn<string>(
                name: "acctant",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "入賬會計",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "Accountant");

            migrationBuilder.AddColumn<string>(
                name: "doc_no",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "傳票號碼");

            migrationBuilder.AddColumn<string>(
                name: "post_status",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "入賬狀態");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "doc_no",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "post_status",
                table: "cash_carryhead");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "報銷單號");

            migrationBuilder.AlterColumn<string>(
                name: "reference",
                table: "cash_carryhead",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "關聯號碼");

            migrationBuilder.AlterColumn<decimal>(
                name: "rate",
                table: "cash_carryhead",
                type: "numeric(10,5)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,5)",
                oldNullable: true,
                oldComment: "匯率");

            migrationBuilder.AlterColumn<DateTime>(
                name: "postdate",
                table: "cash_carryhead",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "入賬時間");

            migrationBuilder.AlterColumn<string>(
                name: "doctyp",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "文件類型");

            migrationBuilder.AlterColumn<DateTime>(
                name: "docdate",
                table: "cash_carryhead",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "憑證時間");

            migrationBuilder.AlterColumn<string>(
                name: "companysap",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "SAP公司代碼");

            migrationBuilder.AlterColumn<string>(
                name: "companycode",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "公司代碼");

            migrationBuilder.AlterColumn<string>(
                name: "carryno",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "入賬清單流水號");

            migrationBuilder.AlterColumn<string>(
                name: "basecurr",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "本位幣別");

            migrationBuilder.AlterColumn<string>(
                name: "bank",
                table: "cash_carryhead",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "Bank name",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "銀行別");

            migrationBuilder.AlterColumn<string>(
                name: "acctant",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "Accountant",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "入賬會計");
        }
    }
}
