using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateBDExpenseSenarioauditlevelcodeLength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "auditlevelcode",
                table: "bd_expense_senario",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "核決權限代碼",
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3,
                oldComment: "核決權限代碼");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "auditlevelcode",
                table: "bd_expense_senario",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                comment: "核決權限代碼",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "核決權限代碼");
        }
    }
}
