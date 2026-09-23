using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_sys_payment_item_assignment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "assignment",
                table: "ar_sys_payment_item",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "任務");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "assignment",
                table: "ar_sys_payment_item");
        }
    }
}
