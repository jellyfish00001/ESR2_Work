using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateBDInvoiceType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invtype",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "发票类型",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "invcode",
                table: "bd_invoice_type",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "发票代码",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<string>(
                name: "area",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "区域");

            migrationBuilder.AddColumn<string>(
                name: "category",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "分类");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "area",
                table: "bd_invoice_type");

            migrationBuilder.DropColumn(
                name: "category",
                table: "bd_invoice_type");

            migrationBuilder.AlterColumn<string>(
                name: "invtype",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "发票类型");

            migrationBuilder.AlterColumn<string>(
                name: "invcode",
                table: "bd_invoice_type",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "发票代码");
        }
    }
}
