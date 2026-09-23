using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateBDTicketRail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "initno",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "item",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "month",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "sn",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "taxrate",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "year",
                table: "bd_ticket_rail");

            migrationBuilder.AddColumn<decimal>(
                name: "currentnumber",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "当前序号");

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

            migrationBuilder.AddColumn<decimal>(
                name: "vouchermonth",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "凭证月份");

            migrationBuilder.AddColumn<decimal>(
                name: "voucheryear",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "凭证年份");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "currentnumber",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "entrymonth",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "entryyear",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "vouchermonth",
                table: "bd_ticket_rail");

            migrationBuilder.DropColumn(
                name: "voucheryear",
                table: "bd_ticket_rail");

            migrationBuilder.AddColumn<decimal>(
                name: "initno",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "初始号");

            migrationBuilder.AddColumn<decimal>(
                name: "item",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "累计号");

            migrationBuilder.AddColumn<decimal>(
                name: "month",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "月份");

            migrationBuilder.AddColumn<string>(
                name: "sn",
                table: "bd_ticket_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                comment: "流水号");

            migrationBuilder.AddColumn<decimal>(
                name: "taxrate",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "税率");

            migrationBuilder.AddColumn<decimal>(
                name: "year",
                table: "bd_ticket_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "年份");
        }
    }
}
