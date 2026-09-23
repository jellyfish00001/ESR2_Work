using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class carryheadAddMmessageid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "zmesgid",
                table: "cash_carryhead",
                type: "character varying(24)",
                maxLength: 24,
                nullable: true,
                comment: "每送一次到SAP產生一個唯一的號碼");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "zmesgid",
                table: "cash_carryhead");
        }
    }
}
