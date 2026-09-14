using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddSendMobileLogCloumnrdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "send_mobile_log",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "可簽核人姓名");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "name",
                table: "send_mobile_log");
        }
    }
}
