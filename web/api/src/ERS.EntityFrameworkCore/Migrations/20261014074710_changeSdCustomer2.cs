using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class changeSdCustomer2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "is_block",
                table: "ar_sys_sd_customer",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "凍結註記（LOEVM），X 為凍結",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true,
                oldComment: "凍結註記（LOEVM），X 為凍結");

            migrationBuilder.AlterColumn<string>(
                name: "created_date",
                table: "ar_sys_sd_customer",
                type: "character varying(8)",
                maxLength: 8,
                nullable: true,
                comment: "客戶建立日（ERDAT）",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "客戶建立日（ERDAT）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "is_block",
                table: "ar_sys_sd_customer",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "凍結註記（LOEVM），X 為凍結",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "凍結註記（LOEVM），X 為凍結");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_date",
                table: "ar_sys_sd_customer",
                type: "timestamp without time zone",
                nullable: true,
                comment: "客戶建立日（ERDAT）",
                oldClrType: typeof(string),
                oldType: "character varying(8)",
                oldMaxLength: 8,
                oldNullable: true,
                oldComment: "客戶建立日（ERDAT）");
        }
    }
}
