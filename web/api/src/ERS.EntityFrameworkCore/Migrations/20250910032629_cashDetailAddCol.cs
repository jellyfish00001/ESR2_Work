using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashDetailAddCol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "exp_digest",
                table: "cash_detail",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "重复报销摘要");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "exp_digest",
                table: "cash_detail");
        }
    }
}
