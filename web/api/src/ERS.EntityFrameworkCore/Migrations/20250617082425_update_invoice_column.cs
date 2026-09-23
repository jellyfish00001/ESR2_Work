using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class update_invoice_column : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "seller_tax_id",
                table: "invoice",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "销售方税号");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "seller_tax_id",
                table: "invoice");
        }
    }
}
