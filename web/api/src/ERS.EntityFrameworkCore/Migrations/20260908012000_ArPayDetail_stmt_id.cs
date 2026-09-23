using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ArPayDetail_stmt_id : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "ar_payment_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "狀態：FormStatus Description（temporary／pending_approval／approved／rejected…）",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "狀態：待簽核/簽核中/已簽核/作廢");

            migrationBuilder.AlterColumn<string>(
                name: "check_status",
                table: "ar_payment_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "繳款狀態：Unpaid／Paid／IncorrectAmount",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "繳款狀態：Even/Over paid/Shortfall");

            migrationBuilder.AddColumn<Guid>(
                name: "stmt_id",
                table: "ar_payment_detail",
                type: "uuid",
                nullable: true,
                comment: "對帳單id，對齊銀行對帳單 Table 的 Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "stmt_id",
                table: "ar_payment_detail");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "ar_payment_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "狀態：待簽核/簽核中/已簽核/作廢",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "狀態：FormStatus Description（temporary／pending_approval／approved／rejected…）");

            migrationBuilder.AlterColumn<string>(
                name: "check_status",
                table: "ar_payment_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "繳款狀態：Even/Over paid/Shortfall",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "繳款狀態：Unpaid／Paid／IncorrectAmount");
        }
    }
}
