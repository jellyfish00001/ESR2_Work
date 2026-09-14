using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyBDInvoiceTypeAdd_iselecinv : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "iselecinv",
                table: "bd_invoice_type",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否为电子发票");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "iselecinv",
                table: "bd_invoice_type");
        }
    }
}
