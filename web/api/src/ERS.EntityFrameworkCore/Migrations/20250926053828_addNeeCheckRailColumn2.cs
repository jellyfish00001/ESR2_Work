using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addNeeCheckRailColumn2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "need_check_rail",
                table: "bd_invoice_type",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否需要檢核發票字軌");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "need_check_rail",
                table: "bd_invoice_type");
        }
    }
}
