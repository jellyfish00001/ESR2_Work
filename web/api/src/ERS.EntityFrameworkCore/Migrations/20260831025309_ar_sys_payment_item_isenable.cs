using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_sys_payment_item_isenable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isdisable",
                table: "ar_sys_payment_item");

            migrationBuilder.AddColumn<string>(
                name: "isenable",
                table: "ar_sys_payment_item",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "",
                comment: "是否生效");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isenable",
                table: "ar_sys_payment_item");

            migrationBuilder.AddColumn<bool>(
                name: "isdisable",
                table: "ar_sys_payment_item",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                comment: "是否失效");
        }
    }
}
