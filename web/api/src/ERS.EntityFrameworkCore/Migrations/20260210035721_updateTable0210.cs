using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0210 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "file_name",
                table: "ocr_results",
                type: "text",
                nullable: true,
                comment: "檔名",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "檔名");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "file_name",
                table: "ocr_results",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "檔名",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "檔名");
        }
    }
}
