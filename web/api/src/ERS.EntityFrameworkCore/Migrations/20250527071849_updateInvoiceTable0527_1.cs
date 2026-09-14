using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateInvoiceTable0527_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "business_tax",
                table: "ocr_results",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "營業稅");

            migrationBuilder.AddColumn<decimal>(
                name: "business_tax_base",
                table: "ocr_results",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "營業稅稅基");

            migrationBuilder.AddColumn<decimal>(
                name: "businesstax",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "營業稅​");

            migrationBuilder.AddColumn<decimal>(
                name: "businesstaxbase",
                table: "bd_invoice_folder",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "營業稅稅基​");

            migrationBuilder.AddColumn<string>(
                name: "taxtype",
                table: "bd_invoice_folder",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "課稅別");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "business_tax",
                table: "ocr_results");

            migrationBuilder.DropColumn(
                name: "business_tax_base",
                table: "ocr_results");

            migrationBuilder.DropColumn(
                name: "businesstax",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "businesstaxbase",
                table: "bd_invoice_folder");

            migrationBuilder.DropColumn(
                name: "taxtype",
                table: "bd_invoice_folder");
        }
    }
}
