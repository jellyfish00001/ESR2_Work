using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class BDInvoiceFolderAdd_existautopa : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "existautopa",
                table: "bd_invoice_folder",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否存在发票池");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "existautopa",
                table: "bd_invoice_folder");
        }
    }
}
