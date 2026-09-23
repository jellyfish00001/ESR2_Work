using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateInvoiceTable0605 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invoice_type",
                table: "ocr_results",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票類型名稱",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "發票類型");

            migrationBuilder.AddColumn<string>(
                name: "invoice_type_code",
                table: "ocr_results",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票類型代碼");

            migrationBuilder.AlterColumn<string>(
                name: "invtype",
                table: "bd_invoice_folder",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票類型名稱",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "發票類型");

            migrationBuilder.AddColumn<string>(
                name: "invtypecode",
                table: "bd_invoice_folder",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票類型代碼");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invoice_type_code",
                table: "ocr_results");

            migrationBuilder.DropColumn(
                name: "invtypecode",
                table: "bd_invoice_folder");

            migrationBuilder.AlterColumn<string>(
                name: "invoice_type",
                table: "ocr_results",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票類型",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "發票類型名稱");

            migrationBuilder.AlterColumn<string>(
                name: "invtype",
                table: "bd_invoice_folder",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票類型",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "發票類型名稱");
        }
    }
}
