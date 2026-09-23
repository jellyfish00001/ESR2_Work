using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateBDInvoiceTypeName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invcode",
                table: "bd_invoice_type");

            migrationBuilder.DropColumn(
                name: "iselecinv",
                table: "bd_invoice_type");

            migrationBuilder.DropColumn(
                name: "ispaper",
                table: "bd_invoice_type");

            migrationBuilder.RenameColumn(
                name: "sellertaxid",
                table: "bd_invoice_type",
                newName: "seller_tax_id");

            migrationBuilder.RenameColumn(
                name: "invtypecode",
                table: "bd_invoice_type",
                newName: "inv_type_code");

            migrationBuilder.RenameColumn(
                name: "invtype",
                table: "bd_invoice_type",
                newName: "inv_type");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "seller_tax_id",
                table: "bd_invoice_type",
                newName: "sellertaxid");

            migrationBuilder.RenameColumn(
                name: "inv_type_code",
                table: "bd_invoice_type",
                newName: "invtypecode");

            migrationBuilder.RenameColumn(
                name: "inv_type",
                table: "bd_invoice_type",
                newName: "invtype");

            migrationBuilder.AddColumn<string>(
                name: "invcode",
                table: "bd_invoice_type",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                comment: "发票代码");

            migrationBuilder.AddColumn<bool>(
                name: "iselecinv",
                table: "bd_invoice_type",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否为电子发票");

            migrationBuilder.AddColumn<bool>(
                name: "ispaper",
                table: "bd_invoice_type",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否为紙本");
        }
    }
}
