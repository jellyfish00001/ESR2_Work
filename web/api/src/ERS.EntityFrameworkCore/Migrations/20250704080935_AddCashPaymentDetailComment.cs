using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashPaymentDetailComment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "payment",
                table: "cash_payment_detail");

            migrationBuilder.AlterColumn<string>(
                name: "usage",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "类别",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "temsign",
                table: "cash_payment_detail",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "temsign",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "sysno",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "付款流水号",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<int>(
                name: "sysitem",
                table: "cash_payment_detail",
                type: "integer",
                nullable: false,
                comment: "sysitem",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "base currency");

            migrationBuilder.AlterColumn<string>(
                name: "stat",
                table: "cash_payment_detail",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "状态",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "seq",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "seq",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "scname",
                table: "cash_payment_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "收款人名字",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "申请单号",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "postdate",
                table: "cash_payment_detail",
                type: "timestamp without time zone",
                nullable: false,
                comment: "PostDate",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<string>(
                name: "paymentmethod",
                table: "cash_payment_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "付款方式",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "payment method.支付方式");

            migrationBuilder.AlterColumn<string>(
                name: "paymentid",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "付款人",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "入賬會計");

            migrationBuilder.AlterColumn<string>(
                name: "paymentcurr",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "付款币别",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "付款幣別");

            migrationBuilder.AlterColumn<string>(
                name: "payeeid",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "收款人",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "payeeaccount",
                table: "cash_payment_detail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                comment: "银行卡号",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "identification",
                table: "cash_payment_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "会计",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "formcode",
                table: "cash_payment_detail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "单据类型代码",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "docno",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "传票号",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "部门代码",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "contnt",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "摘要",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "Content");

            migrationBuilder.AlterColumn<string>(
                name: "basecurr",
                table: "cash_payment_detail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "币别",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "bank",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                comment: "银行名称",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<decimal>(
                name: "amt",
                table: "cash_payment_detail",
                type: "numeric(18,2)",
                nullable: false,
                comment: "金额",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AddColumn<DateTime>(
                name: "payment_date",
                table: "cash_payment_detail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "付款日期");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "payment_date",
                table: "cash_payment_detail");

            migrationBuilder.AlterColumn<string>(
                name: "usage",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "类别");

            migrationBuilder.AlterColumn<string>(
                name: "temsign",
                table: "cash_payment_detail",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true,
                oldComment: "temsign");

            migrationBuilder.AlterColumn<string>(
                name: "sysno",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "付款流水号");

            migrationBuilder.AlterColumn<int>(
                name: "sysitem",
                table: "cash_payment_detail",
                type: "integer",
                nullable: false,
                comment: "base currency",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "sysitem");

            migrationBuilder.AlterColumn<string>(
                name: "stat",
                table: "cash_payment_detail",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true,
                oldComment: "状态");

            migrationBuilder.AlterColumn<string>(
                name: "seq",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "seq");

            migrationBuilder.AlterColumn<string>(
                name: "scname",
                table: "cash_payment_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "收款人名字");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "申请单号");

            migrationBuilder.AlterColumn<DateTime>(
                name: "postdate",
                table: "cash_payment_detail",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "PostDate");

            migrationBuilder.AlterColumn<string>(
                name: "paymentmethod",
                table: "cash_payment_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "payment method.支付方式",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "付款方式");

            migrationBuilder.AlterColumn<string>(
                name: "paymentid",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "入賬會計",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "付款人");

            migrationBuilder.AlterColumn<string>(
                name: "paymentcurr",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "付款幣別",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "付款币别");

            migrationBuilder.AlterColumn<string>(
                name: "payeeid",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "收款人");

            migrationBuilder.AlterColumn<string>(
                name: "payeeaccount",
                table: "cash_payment_detail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldComment: "银行卡号");

            migrationBuilder.AlterColumn<string>(
                name: "identification",
                table: "cash_payment_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "会计");

            migrationBuilder.AlterColumn<string>(
                name: "formcode",
                table: "cash_payment_detail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "单据类型代码");

            migrationBuilder.AlterColumn<string>(
                name: "docno",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "传票号");

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "cash_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "部门代码");

            migrationBuilder.AlterColumn<string>(
                name: "contnt",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "Content",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "摘要");

            migrationBuilder.AlterColumn<string>(
                name: "basecurr",
                table: "cash_payment_detail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "币别");

            migrationBuilder.AlterColumn<string>(
                name: "bank",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldComment: "银行名称");

            migrationBuilder.AlterColumn<decimal>(
                name: "amt",
                table: "cash_payment_detail",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "金额");

            migrationBuilder.AddColumn<DateTime>(
                name: "payment",
                table: "cash_payment_detail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "Payment Date");
        }
    }
}
