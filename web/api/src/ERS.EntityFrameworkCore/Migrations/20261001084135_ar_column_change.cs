using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_column_change : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bank",
                table: "ar_cash_carryhead");

            migrationBuilder.DropColumn(
                name: "stat",
                table: "ar_cash_carryhead");

            migrationBuilder.DropColumn(
                name: "sysno",
                table: "ar_cash_carryhead");

            migrationBuilder.DropColumn(
                name: "bank",
                table: "ar_cash_carrydetail");

            migrationBuilder.DropColumn(
                name: "certificate",
                table: "ar_cash_carrydetail");

            migrationBuilder.DropColumn(
                name: "unifycode",
                table: "ar_cash_carrydetail");

            migrationBuilder.AlterColumn<string>(
                name: "print_invoice",
                table: "ar_payment_head",
                type: "character varying(5)",
                maxLength: 5,
                nullable: true,
                comment: "是否列印發票（TW）N/Y",
                oldClrType: typeof(string),
                oldType: "character varying(5)",
                oldMaxLength: 5,
                oldNullable: true,
                oldComment: "是否打印發票（TW）N/Y");

            migrationBuilder.AddColumn<string>(
                name: "charity_id",
                table: "ar_payment_head",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "愛心碼（TW），勾選是時放入設定的 charity_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "charity_id",
                table: "ar_payment_head");

            migrationBuilder.AlterColumn<string>(
                name: "print_invoice",
                table: "ar_payment_head",
                type: "character varying(5)",
                maxLength: 5,
                nullable: true,
                comment: "是否打印發票（TW）N/Y",
                oldClrType: typeof(string),
                oldType: "character varying(5)",
                oldMaxLength: 5,
                oldNullable: true,
                oldComment: "是否列印發票（TW）N/Y");

            migrationBuilder.AddColumn<string>(
                name: "bank",
                table: "ar_cash_carryhead",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "銀行");

            migrationBuilder.AddColumn<string>(
                name: "stat",
                table: "ar_cash_carryhead",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "",
                comment: "狀態 Y=有效 / N=無效");

            migrationBuilder.AddColumn<string>(
                name: "sysno",
                table: "ar_cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "系統編號");

            migrationBuilder.AddColumn<string>(
                name: "bank",
                table: "ar_cash_carrydetail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "銀行");

            migrationBuilder.AddColumn<string>(
                name: "certificate",
                table: "ar_cash_carrydetail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "憑證號");

            migrationBuilder.AddColumn<string>(
                name: "unifycode",
                table: "ar_cash_carrydetail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "統一編號");
        }
    }
}
