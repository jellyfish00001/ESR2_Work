using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ExpenseScenarioExtraStepsOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "order",
                table: "expense_senario_extra_steps",
                type: "numeric(8,0)",
                nullable: false,
                defaultValue: 0m,
                comment: "加簽順序(可相同並行)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "order",
                table: "expense_senario_extra_steps");
        }
    }
}
