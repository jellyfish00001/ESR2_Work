using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0618_3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "expense_senario_extra_steps_idx_senarioid",
                table: "expense_senario_extra_steps",
                column: "senario_id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "expense_senario_extra_steps_idx_senarioid",
                table: "expense_senario_extra_steps");
        }
    }
}
