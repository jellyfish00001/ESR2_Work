using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashFileCloumn_rdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "cancelreason",
                table: "cash_head",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "Cancel Reason",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Approve Reason");

            migrationBuilder.AddColumn<DateTime>(
                name: "rdate",
                table: "cash_file",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "薪資請款需款日期");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "rdate",
                table: "cash_file");

            migrationBuilder.AlterColumn<string>(
                name: "cancelreason",
                table: "cash_head",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "Approve Reason",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Cancel Reason");
        }
    }
}
