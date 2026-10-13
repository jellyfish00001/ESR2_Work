using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_sys_sd_customer_cloumn5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BUKRS",
                table: "sub_sd_customer",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "公司代碼");

            migrationBuilder.AddColumn<string>(
                name: "COUNTRY",
                table: "sub_sd_customer",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true,
                comment: "國別");

            migrationBuilder.AddColumn<DateTime>(
                name: "ERDAT",
                table: "sub_sd_customer",
                type: "timestamp without time zone",
                nullable: true,
                comment: "客戶建立日");

            migrationBuilder.AddColumn<string>(
                name: "LOEVM",
                table: "sub_sd_customer",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "凍結註記（Company Code Level），X 為凍結");

            migrationBuilder.AddColumn<string>(
                name: "STCEG",
                table: "sub_sd_customer",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "增值稅登記號碼");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_date",
                table: "ar_sys_sd_customer",
                type: "timestamp without time zone",
                nullable: true,
                comment: "客戶建立日（ERDAT）",
                oldClrType: typeof(DateTime),
                oldType: "date",
                oldNullable: true,
                oldComment: "客戶建立日（ERDAT）");

            migrationBuilder.AlterColumn<string>(
                name: "company_code",
                table: "ar_sys_sd_customer",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "公司代碼（BUKRS）",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "公司代碼（BUKRS）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BUKRS",
                table: "sub_sd_customer");

            migrationBuilder.DropColumn(
                name: "COUNTRY",
                table: "sub_sd_customer");

            migrationBuilder.DropColumn(
                name: "ERDAT",
                table: "sub_sd_customer");

            migrationBuilder.DropColumn(
                name: "LOEVM",
                table: "sub_sd_customer");

            migrationBuilder.DropColumn(
                name: "STCEG",
                table: "sub_sd_customer");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_date",
                table: "ar_sys_sd_customer",
                type: "date",
                nullable: true,
                comment: "客戶建立日（ERDAT）",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "客戶建立日（ERDAT）");

            migrationBuilder.AlterColumn<string>(
                name: "company_code",
                table: "ar_sys_sd_customer",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "公司代碼（BUKRS）",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true,
                oldComment: "公司代碼（BUKRS）");
        }
    }
}
