using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddBDTicketRailNote : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "year",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                comment: "年份",
                oldClrType: typeof(decimal),
                oldType: "decimal");

            migrationBuilder.AlterColumn<string>(
                name: "ticketrail",
                table: "bd_ticket_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "车票字轨",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "taxrate",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                comment: "税率",
                oldClrType: typeof(decimal),
                oldType: "decimal");

            migrationBuilder.AlterColumn<string>(
                name: "sn",
                table: "bd_ticket_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "流水号",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "month",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                comment: "月份",
                oldClrType: typeof(decimal),
                oldType: "decimal");

            migrationBuilder.AlterColumn<decimal>(
                name: "item",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                comment: "累计号",
                oldClrType: typeof(decimal),
                oldType: "decimal");

            migrationBuilder.AlterColumn<decimal>(
                name: "initno",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                comment: "初始号",
                oldClrType: typeof(decimal),
                oldType: "decimal");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "year",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "年份");

            migrationBuilder.AlterColumn<string>(
                name: "ticketrail",
                table: "bd_ticket_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "车票字轨");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxrate",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "税率");

            migrationBuilder.AlterColumn<string>(
                name: "sn",
                table: "bd_ticket_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "流水号");

            migrationBuilder.AlterColumn<decimal>(
                name: "month",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "月份");

            migrationBuilder.AlterColumn<decimal>(
                name: "item",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "累计号");

            migrationBuilder.AlterColumn<decimal>(
                name: "initno",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "初始号");
        }
    }
}
