using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_column_changes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "person_in_charge",
                table: "ar_sys_payment_item",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "承辦人工號",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldComment: "承辦人工號");

            migrationBuilder.AlterColumn<string>(
                name: "finance2_pic",
                table: "ar_sys_payment_item",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "財務2工號",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldComment: "財務2工號");

            migrationBuilder.AlterColumn<DateTime>(
                name: "stmt_date",
                table: "ar_bank_stmt_qr",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "對賬單日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "對賬單日期");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "person_in_charge",
                table: "ar_sys_payment_item",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                comment: "承辦人工號",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "承辦人工號");

            migrationBuilder.AlterColumn<string>(
                name: "finance2_pic",
                table: "ar_sys_payment_item",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                comment: "財務2工號",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "財務2工號");

            migrationBuilder.AlterColumn<DateTime>(
                name: "stmt_date",
                table: "ar_bank_stmt_qr",
                type: "timestamp without time zone",
                nullable: true,
                comment: "對賬單日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "對賬單日期");
        }
    }
}
