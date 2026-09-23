using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CashDetailColAddRequire : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company",
                table: "corporate_registration");

            migrationBuilder.AlterColumn<DateTime>(
                name: "rdate",
                table: "cash_detail",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "Reimburse date",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "Reimburse date");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "company",
                table: "corporate_registration",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "rdate",
                table: "cash_detail",
                type: "timestamp without time zone",
                nullable: true,
                comment: "Reimburse date",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "Reimburse date");
        }
    }
}
