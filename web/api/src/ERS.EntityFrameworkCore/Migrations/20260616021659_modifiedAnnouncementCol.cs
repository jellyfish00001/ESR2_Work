using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifiedAnnouncementCol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "content",
                table: "announcement");

            migrationBuilder.AddColumn<string>(
                name: "link",
                table: "announcement",
                type: "text",
                nullable: false,
                defaultValue: "",
                comment: "链接");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "link",
                table: "announcement");

            migrationBuilder.AddColumn<string>(
                name: "content",
                table: "announcement",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                comment: "内容");
        }
    }
}
