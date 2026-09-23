using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateCashFile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isForAccounting",
                table: "cash_file",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否作為入賬明細 (CASH_5)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isForAccounting",
                table: "cash_file");
        }
    }
}
