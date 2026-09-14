using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifybdinvoicefoldertable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "postingdate",
                table: "bd_invoice_folder",
                type: "timestamp without time zone",
                nullable: true,
                comment: "付款時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "付款時間");

            migrationBuilder.AlterColumn<DateTime>(
                name: "invdate",
                table: "bd_invoice_folder",
                type: "timestamp without time zone",
                nullable: true,
                comment: "發票日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "發票日期");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "postingdate",
                table: "bd_invoice_folder",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "付款時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "付款時間");

            migrationBuilder.AlterColumn<DateTime>(
                name: "invdate",
                table: "bd_invoice_folder",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "發票日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "發票日期");
        }
    }
}
