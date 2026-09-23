using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateInvoiceTable0604 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "region",
                table: "ocr_results",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "發票區域");

            migrationBuilder.AddColumn<string>(
                name: "region",
                table: "bd_invoice_folder",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "發票區域");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "region",
                table: "ocr_results");

            migrationBuilder.DropColumn(
                name: "region",
                table: "bd_invoice_folder");

        }
    }
}
