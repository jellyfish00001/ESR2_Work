using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_change : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "docdate",
                table: "ar_cash_carrydetail",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "憑證日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "憑證日期");

            migrationBuilder.AlterColumn<DateTime>(
                name: "txn_time",
                table: "ar_bank_stmt_unified",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "交易時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "交易時間");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "ar_bank_stmt_unified",
                type: "numeric(15,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "入賬金額",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldNullable: true,
                oldComment: "入賬金額");

            migrationBuilder.AlterColumn<string>(
                name: "icbc_order_no",
                table: "ar_bank_stmt_qr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                comment: "工行訂單號／個人支付編碼",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "工行訂單號／個人支付編碼");

            migrationBuilder.AlterColumn<DateTime>(
                name: "txn_time",
                table: "ar_bank_stmt_icbc",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "交易時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "交易時間");

            migrationBuilder.AlterColumn<decimal>(
                name: "balance",
                table: "ar_bank_stmt_icbc",
                type: "numeric(15,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "餘額",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldNullable: true,
                oldComment: "餘額");

            migrationBuilder.AlterColumn<string>(
                name: "detail_no",
                table: "ar_bank_stmt_ccb",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                comment: "明細編號-交易流水號",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "明細編號-交易流水號");

            migrationBuilder.AlterColumn<string>(
                name: "line_content",
                table: "ar_bank_fubon",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                comment: "字串內容",
                oldClrType: typeof(string),
                oldType: "text");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "docdate",
                table: "ar_cash_carrydetail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "憑證日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "憑證日期");

            migrationBuilder.AlterColumn<DateTime>(
                name: "txn_time",
                table: "ar_bank_stmt_unified",
                type: "timestamp without time zone",
                nullable: true,
                comment: "交易時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "交易時間");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "ar_bank_stmt_unified",
                type: "numeric(15,2)",
                nullable: true,
                comment: "入賬金額",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldComment: "入賬金額");

            migrationBuilder.AlterColumn<string>(
                name: "icbc_order_no",
                table: "ar_bank_stmt_qr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "工行訂單號／個人支付編碼",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldComment: "工行訂單號／個人支付編碼");

            migrationBuilder.AlterColumn<DateTime>(
                name: "txn_time",
                table: "ar_bank_stmt_icbc",
                type: "timestamp without time zone",
                nullable: true,
                comment: "交易時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "交易時間");

            migrationBuilder.AlterColumn<decimal>(
                name: "balance",
                table: "ar_bank_stmt_icbc",
                type: "numeric(15,2)",
                nullable: true,
                comment: "餘額",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldComment: "餘額");

            migrationBuilder.AlterColumn<string>(
                name: "detail_no",
                table: "ar_bank_stmt_ccb",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "明細編號-交易流水號",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldComment: "明細編號-交易流水號");

            migrationBuilder.AlterColumn<string>(
                name: "line_content",
                table: "ar_bank_fubon",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldComment: "字串內容");
        }
    }
}
