using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ArSysPaymentItem_InvoiceNameLong : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invoice_name",
                table: "ar_sys_payment_item",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                comment: "發票品名",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "發票品名");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invoice_name",
                table: "ar_sys_payment_item",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "發票品名",
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldNullable: true,
                oldComment: "發票品名");
        }
    }
}
