using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CashCarryHeadCloumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "seq",
                table: "cash_head");

            migrationBuilder.AddColumn<string>(
                name: "seq",
                table: "cash_carryhead",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "入帳傳票號");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "seq",
                table: "cash_carryhead");

            migrationBuilder.AddColumn<string>(
                name: "seq",
                table: "cash_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "傳票號");
        }
    }
}
