using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class invoiceFloderAddCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "invoiceid",
                table: "cash_file",
                type: "uuid",
                nullable: true,
                comment: "票夹发票id");

            migrationBuilder.AddColumn<string>(
                name: "category",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "attachment category");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invoiceid",
                table: "cash_file");

            migrationBuilder.DropColumn(
                name: "category",
                table: "bd_invoice_folder");
        }
    }
}
