using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable1027_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invtypecodelist",
                table: "bd_expense_senario");

            migrationBuilder.AddColumn<string>(
                name: "invtypecode",
                table: "bd_expense_senario",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Invoice Type Code");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "invtypecode",
                table: "bd_expense_senario");

            migrationBuilder.AddColumn<string>(
                name: "invtypecodelist",
                table: "bd_expense_senario",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Invoice Type Code List");
        }
    }
}
