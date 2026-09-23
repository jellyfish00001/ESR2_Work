using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class refactorbdInvoiceType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invtype",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "发票类型名稱",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "发票类型");

            migrationBuilder.AlterColumn<string>(
                name: "category",
                table: "bd_invoice_type",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                comment: "分类",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "分类");

            migrationBuilder.AlterColumn<string>(
                name: "area",
                table: "bd_invoice_type",
                type: "character varying(5)",
                maxLength: 5,
                nullable: false,
                comment: "区域",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "区域");

            migrationBuilder.AddColumn<string>(
                name: "invtypecode",
                table: "bd_invoice_type",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                comment: "发票類型代码");

            migrationBuilder.AddColumn<bool>(
                name: "ispaper",
                table: "bd_invoice_type",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否为紙本");

            migrationBuilder.AddColumn<string>(
                name: "sellertaxid",
                table: "bd_invoice_type",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                comment: "賣方統編/稅號");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invtypecode",
                table: "bd_invoice_type");

            migrationBuilder.DropColumn(
                name: "ispaper",
                table: "bd_invoice_type");

            migrationBuilder.DropColumn(
                name: "sellertaxid",
                table: "bd_invoice_type");

            migrationBuilder.AlterColumn<string>(
                name: "invtype",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "发票类型",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "发票类型名稱");

            migrationBuilder.AlterColumn<string>(
                name: "category",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "分类",
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3,
                oldComment: "分类");

            migrationBuilder.AlterColumn<string>(
                name: "area",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "区域",
                oldClrType: typeof(string),
                oldType: "character varying(5)",
                oldMaxLength: 5,
                oldComment: "区域");
        }
    }
}
