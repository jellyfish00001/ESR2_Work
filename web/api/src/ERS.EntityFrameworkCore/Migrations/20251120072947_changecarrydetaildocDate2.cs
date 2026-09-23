using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class changecarrydetaildocDate2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "docdate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "費用發生日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "費用發生日期");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "docdate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "費用發生日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "費用發生日期");
        }
    }
}
