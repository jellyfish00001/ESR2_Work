using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class bd_expense_departmentRename : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_bd_expense_dept",
                table: "bd_expense_dept");

            migrationBuilder.RenameTable(
                name: "bd_expense_dept",
                newName: "bd_expense_department");

            migrationBuilder.AddPrimaryKey(
                name: "PK_bd_expense_department",
                table: "bd_expense_department",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_bd_expense_department",
                table: "bd_expense_department");

            migrationBuilder.RenameTable(
                name: "bd_expense_department",
                newName: "bd_expense_dept");

            migrationBuilder.AddPrimaryKey(
                name: "PK_bd_expense_dept",
                table: "bd_expense_dept",
                column: "Id");
        }
    }
}
