using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ChangeCashCarryDetailCloumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "rnostatus",
                table: "cash_carrydetail");

            migrationBuilder.AddColumn<string>(
                name: "post_status",
                table: "cash_carrydetail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "Posted: 已入帳 Reversed: 已迴轉 Unposted: 未入帳");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "post_status",
                table: "cash_carrydetail");

            migrationBuilder.AddColumn<string>(
                name: "rnostatus",
                table: "cash_carrydetail",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "'Y': Edit , 'N': can not Edit");
        }
    }
}
