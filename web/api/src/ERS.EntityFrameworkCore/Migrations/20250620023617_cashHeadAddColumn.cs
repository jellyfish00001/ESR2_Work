using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashHeadAddColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "apid",
                table: "cash_head",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "cash_head",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "状态");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "apid",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "status",
                table: "cash_head");
        }
    }
}
