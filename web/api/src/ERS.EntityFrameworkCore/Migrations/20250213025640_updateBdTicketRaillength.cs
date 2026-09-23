using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateBdTicketRaillength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "voucheryear",
                table: "bd_ticket_rail",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true,
                comment: "凭证年份",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true,
                oldComment: "凭证年份");

            migrationBuilder.AlterColumn<string>(
                name: "vouchermonth",
                table: "bd_ticket_rail",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true,
                comment: "凭证月份",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true,
                oldComment: "凭证月份");

            migrationBuilder.AlterColumn<string>(
                name: "currentnumber",
                table: "bd_ticket_rail",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "当前序号",
                oldClrType: typeof(string),
                oldType: "character varying(8)",
                oldMaxLength: 8,
                oldNullable: true,
                oldComment: "当前序号");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "voucheryear",
                table: "bd_ticket_rail",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "凭证年份",
                oldClrType: typeof(string),
                oldType: "character varying(2)",
                oldMaxLength: 2,
                oldNullable: true,
                oldComment: "凭证年份");

            migrationBuilder.AlterColumn<string>(
                name: "vouchermonth",
                table: "bd_ticket_rail",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "凭证月份",
                oldClrType: typeof(string),
                oldType: "character varying(2)",
                oldMaxLength: 2,
                oldNullable: true,
                oldComment: "凭证月份");

            migrationBuilder.AlterColumn<string>(
                name: "currentnumber",
                table: "bd_ticket_rail",
                type: "character varying(8)",
                maxLength: 8,
                nullable: true,
                comment: "当前序号",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true,
                oldComment: "当前序号");
        }
    }
}
