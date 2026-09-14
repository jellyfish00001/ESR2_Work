using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable1027 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "postdate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "入帳日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "入帳日期");

            migrationBuilder.AddColumn<string>(
                name: "invtypecodelist",
                table: "bd_expense_senario",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Invoice Type Code List");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invtypecodelist",
                table: "bd_expense_senario");

            migrationBuilder.AlterColumn<DateTime>(
                name: "postdate",
                table: "cash_carrydetail",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "入帳日期",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "入帳日期");
        }
    }
}
