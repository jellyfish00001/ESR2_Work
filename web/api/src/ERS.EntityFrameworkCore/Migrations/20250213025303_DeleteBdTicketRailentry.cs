using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class DeleteBdTicketRailentry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "entrymonth",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "entryyear",
                table: "bd_ticket_rail");

            migrationBuilder.AlterColumn<string>(
                name: "voucheryear",
                table: "bd_ticket_rail",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "凭证年份",
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "凭证年份");

            migrationBuilder.AlterColumn<string>(
                name: "vouchermonth",
                table: "bd_ticket_rail",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "凭证月份",
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "凭证月份");

            migrationBuilder.AlterColumn<string>(
                name: "ticketrail",
                table: "bd_ticket_rail",
                type: "character varying(4)",
                maxLength: 4,
                nullable: false,
                comment: "车票字轨",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "车票字轨");

            migrationBuilder.AlterColumn<string>(
                name: "currentnumber",
                table: "bd_ticket_rail",
                type: "character varying(8)",
                maxLength: 8,
                nullable: true,
                comment: "当前序号",
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "当前序号");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "voucheryear",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "凭证年份",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true,
                oldComment: "凭证年份");

            migrationBuilder.AlterColumn<decimal>(
                name: "vouchermonth",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "凭证月份",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true,
                oldComment: "凭证月份");

            migrationBuilder.AlterColumn<string>(
                name: "ticketrail",
                table: "bd_ticket_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "车票字轨",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldComment: "车票字轨");

            migrationBuilder.AlterColumn<decimal>(
                name: "currentnumber",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "当前序号",
                oldClrType: typeof(string),
                oldType: "character varying(8)",
                oldMaxLength: 8,
                oldNullable: true,
                oldComment: "当前序号");

            migrationBuilder.AddColumn<decimal>(
                name: "entrymonth",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "入账月份");

            migrationBuilder.AddColumn<decimal>(
                name: "entryyear",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "入账年份");
        }
    }
}
