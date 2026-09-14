using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashDetailAndInvoiceColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<string>(
                name: "inv_type_code",
                table: "invoice",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "发票类型代码");

            migrationBuilder.AddColumn<string>(
                name: "doc_no",
                table: "cash_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "传票号");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "inv_type_code",
                table: "invoice");

            migrationBuilder.DropColumn(
                name: "doc_no",
                table: "cash_detail");

        }
    }
}

