using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateExpenseSenarioExtraStepsnameTo100 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "expense_senario_extra_steps",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "步驟名稱",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "步驟名稱");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "expense_senario_extra_steps",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "步驟名稱",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "步驟名稱");
        }
    }
}
