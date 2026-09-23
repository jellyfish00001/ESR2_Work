using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateOcrResultTable0526 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "bd_invoice_folder_idx_identificationno",
                table: "bd_invoice_folder",
                column: "identificationno");

            migrationBuilder.CreateIndex(
                name: "bd_invoice_folder_idx_ocrid",
                table: "bd_invoice_folder",
                column: "ocrid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "bd_invoice_folder_idx_identificationno",
                table: "bd_invoice_folder");

            migrationBuilder.DropIndex(
                name: "bd_invoice_folder_idx_ocrid",
                table: "bd_invoice_folder");
        }
    }
}
