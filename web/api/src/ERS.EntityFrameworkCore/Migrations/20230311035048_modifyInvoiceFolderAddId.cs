using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyInvoiceFolderAddId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "invoiceid",
                table: "invoice",
                type: "uuid",
                nullable: true,
                comment: "票夹发票id");

            migrationBuilder.AddColumn<bool>(
                name: "isedit",
                table: "bd_invoice_folder",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "申请过单据后是否再次编辑过");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invoiceid",
                table: "invoice");

            migrationBuilder.DropColumn(
                name: "isedit",
                table: "bd_invoice_folder");
        }
    }
}
