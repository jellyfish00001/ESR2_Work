using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class refactorcash_carrydetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "seq",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "序號",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "ref",
                table: "cash_carrydetail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "關聯單號",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "Reference 3, ERS申請單號");

            migrationBuilder.AlterColumn<decimal>(
                name: "rate",
                table: "cash_carrydetail",
                type: "numeric(10,5)",
                nullable: false,
                comment: "匯率,默認為1",
                oldClrType: typeof(decimal),
                oldType: "numeric(10,5)",
                oldComment: "exchange rate, 默認為1");

            migrationBuilder.AlterColumn<DateTime>(
                name: "postdate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: false,
                comment: "入帳日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "Posting date, 生成入帳清單日期");

            migrationBuilder.AlterColumn<int>(
                name: "item",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "序號",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "相同傳票seq流水號");

            migrationBuilder.AlterColumn<DateTime>(
                name: "docdate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: false,
                comment: "費用發生日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "Document date,費用發生日期");

            migrationBuilder.AlterColumn<string>(
                name: "companysap",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "SAP公司代碼",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "SAP company code,公司別");

            migrationBuilder.AlterColumn<string>(
                name: "carryno",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "入賬清單流水號",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<int>(
                name: "carritem",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "unknown",
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "basecurr",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "本位幣別",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "base currency, 本位幣");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "seq",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "序號");

            migrationBuilder.AlterColumn<string>(
                name: "ref",
                table: "cash_carrydetail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "Reference 3, ERS申請單號",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "關聯單號");

            migrationBuilder.AlterColumn<decimal>(
                name: "rate",
                table: "cash_carrydetail",
                type: "numeric(10,5)",
                nullable: false,
                comment: "exchange rate, 默認為1",
                oldClrType: typeof(decimal),
                oldType: "numeric(10,5)",
                oldComment: "匯率,默認為1");

            migrationBuilder.AlterColumn<DateTime>(
                name: "postdate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: false,
                comment: "Posting date, 生成入帳清單日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "入帳日期");

            migrationBuilder.AlterColumn<int>(
                name: "item",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "相同傳票seq流水號",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "序號");

            migrationBuilder.AlterColumn<DateTime>(
                name: "docdate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: false,
                comment: "Document date,費用發生日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "費用發生日期");

            migrationBuilder.AlterColumn<string>(
                name: "companysap",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "SAP company code,公司別",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "SAP公司代碼");

            migrationBuilder.AlterColumn<string>(
                name: "carryno",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "入賬清單流水號");

            migrationBuilder.AlterColumn<int>(
                name: "carritem",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "unknown");

            migrationBuilder.AlterColumn<string>(
                name: "basecurr",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "base currency, 本位幣",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "本位幣別");
        }
    }
}
