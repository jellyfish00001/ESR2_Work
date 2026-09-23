using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateUberMonthRawAndUberTransactionalDay : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invoices",
                table: "uber_transactional_day",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "發票",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "發票");

            migrationBuilder.AlterColumn<string>(
                name: "invoices",
                table: "uber_month_raw",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "發票",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "發票");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invoices",
                table: "uber_transactional_day",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "發票");

            migrationBuilder.AlterColumn<string>(
                name: "invoices",
                table: "uber_month_raw",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "發票");
        }
    }
}
