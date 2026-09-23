using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateErrorLog2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "request_content",
                table: "error_log",
                type: "text",
                nullable: true,
                comment: "请求体内容");

            migrationBuilder.AddColumn<string>(
                name: "stack_trace",
                table: "error_log",
                type: "text",
                nullable: true,
                comment: "堆栈跟踪");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "request_content",
                table: "error_log");

            migrationBuilder.DropColumn(
                name: "stack_trace",
                table: "error_log");
        }
    }
}
