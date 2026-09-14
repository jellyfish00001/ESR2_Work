using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashCarryDetailColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "taxamount",
                table: "invoice",
                type: "numeric(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "oamount",
                table: "invoice",
                type: "numeric(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "invoice",
                type: "numeric(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "item",
                table: "cash_carrydetail",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "相同傳票seq流水號");

            migrationBuilder.AddColumn<string>(
                name: "sapmessage",
                table: "cash_carrydetail",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "SAP入帳對接回傳錯誤訊息");

            migrationBuilder.AlterColumn<decimal>(
                name: "untaxamount",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: true,
                comment: "不含稅金額",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "不含稅金額");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxamount",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅額",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "稅額");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "item",
                table: "cash_carrydetail");

            migrationBuilder.DropColumn(
                name: "sapmessage",
                table: "cash_carrydetail");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxamount",
                table: "invoice",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "oamount",
                table: "invoice",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "invoice",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "untaxamount",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "不含稅金額",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "不含稅金額");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxamount",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "稅額",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "稅額");
        }
    }
}
