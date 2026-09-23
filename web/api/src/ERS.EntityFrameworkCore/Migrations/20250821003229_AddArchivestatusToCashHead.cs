using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddArchivestatusToCashHead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "archivestatus",
                table: "cash_head",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "拋 wishare 判斷依據 Y/N ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "archivestatus",
                table: "cash_head");
        }
    }
}
