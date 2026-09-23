using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashheadisBypass : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "isbypass",
                table: "cash_head",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "是否bypass(Y/N)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isbypass",
                table: "cash_head");
        }
    }
}
