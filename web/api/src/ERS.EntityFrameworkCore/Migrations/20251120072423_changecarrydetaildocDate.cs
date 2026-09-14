using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class changecarrydetaildocDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "baslindate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "Base line date, 入帳日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "Base line date, 生成入帳清單日期");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "baslindate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "Base line date, 生成入帳清單日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "Base line date, 入帳日期");
        }
    }
}
