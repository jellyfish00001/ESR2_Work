using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyDBExpAddDatelevelColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "datelevel",
                table: "bdexp",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "预支冲账日期是否卡关（Y/N）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "datelevel",
                table: "bdexp");
        }
    }
}
