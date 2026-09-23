using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateBDInvoiceRail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company",
                table: "bd_invoice_rail");

            migrationBuilder.DropColumn(
                name: "initno",
                table: "bd_invoice_rail");

            migrationBuilder.DropColumn(
                name: "item",
                table: "bd_invoice_rail");

            migrationBuilder.DropColumn(
                name: "sn",
                table: "bd_invoice_rail");

            migrationBuilder.DropColumn(
                name: "taxrate",
                table: "bd_invoice_rail");

            migrationBuilder.DropColumn(
                name: "year",
                table: "bd_invoice_rail");

            migrationBuilder.AlterColumn<decimal>(
                name: "month",
                table: "bd_invoice_rail",
                type: "decimal",
                nullable: false,
                comment: "月份",
                oldClrType: typeof(decimal),
                oldType: "decimal");

            migrationBuilder.AlterColumn<string>(
                name: "invoicerail",
                table: "bd_invoice_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "发票字轨",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<decimal>(
                name: "formatcode",
                table: "bd_invoice_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "格式代码");

            migrationBuilder.AddColumn<string>(
                name: "invoicetype",
                table: "bd_invoice_rail",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "发票类型");

            migrationBuilder.AddColumn<string>(
                name: "qi",
                table: "bd_invoice_rail",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "期");

            migrationBuilder.AddColumn<decimal>(
                name: "ryear",
                table: "bd_invoice_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m,
                comment: "年份");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "formatcode",
                table: "bd_invoice_rail");

            migrationBuilder.DropColumn(
                name: "invoicetype",
                table: "bd_invoice_rail");

            migrationBuilder.DropColumn(
                name: "qi",
                table: "bd_invoice_rail");

            migrationBuilder.DropColumn(
                name: "ryear",
                table: "bd_invoice_rail");

            migrationBuilder.AlterColumn<decimal>(
                name: "month",
                table: "bd_invoice_rail",
                type: "decimal",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal",
                oldComment: "月份");

            migrationBuilder.AlterColumn<string>(
                name: "invoicerail",
                table: "bd_invoice_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "发票字轨");

            migrationBuilder.AddColumn<string>(
                name: "company",
                table: "bd_invoice_rail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "initno",
                table: "bd_invoice_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "item",
                table: "bd_invoice_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "sn",
                table: "bd_invoice_rail",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "taxrate",
                table: "bd_invoice_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "year",
                table: "bd_invoice_rail",
                type: "decimal",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
