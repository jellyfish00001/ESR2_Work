using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashFileisDeanWay : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isDeanWay",
                table: "cash_file",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否已拋過 Way2");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isDeanWay",
                table: "cash_file");
        }
    }
}
