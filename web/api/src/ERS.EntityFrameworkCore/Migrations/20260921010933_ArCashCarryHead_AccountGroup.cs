using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ArCashCarryHead_AccountGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "account_group",
                table: "ar_sys_sd_customer",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "account group，分類客戶帳戶");

            migrationBuilder.AlterColumn<string>(
                name: "stat",
                table: "ar_cash_carryhead",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                comment: "狀態 Y=有效 / N=無效",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldComment: "狀態 A=有效 / I=無效");

            migrationBuilder.AlterColumn<string>(
                name: "post_status",
                table: "ar_cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "過賬狀態，參考 ERS 請款",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "過賬狀態");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "account_group",
                table: "ar_sys_sd_customer");

            migrationBuilder.AlterColumn<string>(
                name: "stat",
                table: "ar_cash_carryhead",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                comment: "狀態 A=有效 / I=無效",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldComment: "狀態 Y=有效 / N=無效");

            migrationBuilder.AlterColumn<string>(
                name: "post_status",
                table: "ar_cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "過賬狀態",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "過賬狀態，參考 ERS 請款");
        }
    }
}
