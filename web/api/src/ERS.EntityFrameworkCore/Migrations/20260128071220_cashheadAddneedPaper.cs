using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashheadAddneedPaper : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "needPaper",
                table: "cash_head",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "是否需要缴交纸本(Y/N)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "needPaper",
                table: "cash_head");
        }
    }
}
