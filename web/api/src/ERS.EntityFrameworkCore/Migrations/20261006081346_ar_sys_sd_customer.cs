using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_sys_sd_customer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "company_code",
                table: "ar_sys_sd_customer",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "公司代碼（BUKRS）");

            migrationBuilder.AddColumn<string>(
                name: "country_key",
                table: "ar_sys_sd_customer",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true,
                comment: "國別（COUNTRY）");

            migrationBuilder.AddColumn<DateTime>(
                name: "created_date",
                table: "ar_sys_sd_customer",
                type: "date",
                nullable: true,
                comment: "客戶建立日（ERDAT）");

            migrationBuilder.AddColumn<string>(
                name: "is_block",
                table: "ar_sys_sd_customer",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "凍結註記（LOEVM），X 為凍結");

            migrationBuilder.AddColumn<string>(
                name: "vat_no",
                table: "ar_sys_sd_customer",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "增值稅登記號碼（STCEG）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company_code",
                table: "ar_sys_sd_customer");

            migrationBuilder.DropColumn(
                name: "country_key",
                table: "ar_sys_sd_customer");

            migrationBuilder.DropColumn(
                name: "created_date",
                table: "ar_sys_sd_customer");

            migrationBuilder.DropColumn(
                name: "is_block",
                table: "ar_sys_sd_customer");

            migrationBuilder.DropColumn(
                name: "vat_no",
                table: "ar_sys_sd_customer");
        }
    }
}
