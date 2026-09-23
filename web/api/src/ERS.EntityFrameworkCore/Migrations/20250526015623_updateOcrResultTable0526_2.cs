using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateOcrResultTable0526_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "invno_idx",
                table: "bd_invoice_folder",
                newName: "bd_invoice_folder_idx_invno_idx");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "bd_invoice_folder_idx_invno_idx",
                table: "bd_invoice_folder",
                newName: "invno_idx");
        }
    }
}
