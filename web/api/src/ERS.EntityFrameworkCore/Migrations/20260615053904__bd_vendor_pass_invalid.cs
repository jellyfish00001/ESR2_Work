using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class _bd_vendor_pass_invalid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "pass_invalid",
                table: "bd_vender",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "跳過無效的不提醒");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "pass_invalid",
                table: "bd_vender");
        }
    }
}
