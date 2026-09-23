using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class dbVendorCloumn_vendorTax_Change : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "vender_tax",
                table: "bd_vender",
                newName: "vendor_tax");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "vendor_tax",
                table: "bd_vender",
                newName: "vender_tax");
        }
    }
}
