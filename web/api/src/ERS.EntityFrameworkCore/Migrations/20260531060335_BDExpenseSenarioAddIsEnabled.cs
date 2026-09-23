using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class BDExpenseSenarioAddIsEnabled : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<bool>(
                name: "is_enabled",
                table: "bd_expense_senario",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否啟用");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_enabled",
                table: "bd_expense_senario");
        }
    }
}
