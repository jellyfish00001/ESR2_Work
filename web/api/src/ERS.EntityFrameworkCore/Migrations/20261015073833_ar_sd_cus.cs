using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_sd_cus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            // PostgreSQL varchar 轉 timestamp 須明確 USING，空字串視為 null
            migrationBuilder.Sql(
                "ALTER TABLE ar_sys_sd_customer ALTER COLUMN created_date TYPE timestamp without time zone " +
                "USING NULLIF(TRIM(created_date), '')::timestamp without time zone;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.Sql(
                "ALTER TABLE ar_sys_sd_customer ALTER COLUMN created_date TYPE character varying(8) " +
                "USING TO_CHAR(created_date, 'YYYYMMDD');");
        }
    }
}
