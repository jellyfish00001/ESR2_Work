using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0918 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isvat",
                table: "bd_expense_senario",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否為VAT");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isvat",
                table: "bd_expense_senario");
        }
    }
}
