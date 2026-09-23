using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class invoiceTableAddInvoiceMsg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "abnormalmsg",
                table: "invoice",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "create user chinese name");

            migrationBuilder.AddColumn<string>(
                name: "abnormalreason",
                table: "invoice",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "create user chinese name");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "abnormalmsg",
                table: "invoice");

            migrationBuilder.DropColumn(
                name: "abnormalreason",
                table: "invoice");
        }
    }
}
