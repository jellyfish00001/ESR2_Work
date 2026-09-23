using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashFileCloumnrdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "rdate",
                table: "cash_file",
                type: "timestamp without time zone",
                nullable: true,
                comment: "薪資請款需款日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "薪資請款需款日期");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "rdate",
                table: "cash_file",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "薪資請款需款日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "薪資請款需款日期");
        }
    }
}
