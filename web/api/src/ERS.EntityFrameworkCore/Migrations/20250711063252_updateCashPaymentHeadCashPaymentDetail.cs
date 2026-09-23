using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashPaymentHeadCashPaymentDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "approver_remark",
                table: "cash_payment_head",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "签核意见",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "签核意见");

            migrationBuilder.AddColumn<string>(
                name: "Payment_recipient",
                table: "cash_payment_head",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "付款对象");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Payment_recipient",
                table: "cash_payment_head");

            migrationBuilder.AlterColumn<DateTime>(
                name: "approver_remark",
                table: "cash_payment_head",
                type: "timestamp without time zone",
                maxLength: 200,
                nullable: true,
                comment: "签核意见",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "签核意见");
        }
    }
}
