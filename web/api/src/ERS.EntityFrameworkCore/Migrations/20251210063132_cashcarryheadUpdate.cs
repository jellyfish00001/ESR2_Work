using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashcarryheadUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "reverse_doc_no",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "回转时备份上一次的傳票號碼");

            migrationBuilder.AddColumn<string>(
                name: "sysno",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "付款流水号");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "reverse_doc_no",
                table: "cash_carryhead");

            migrationBuilder.DropColumn(
                name: "sysno",
                table: "cash_carryhead");
        }
    }
}
