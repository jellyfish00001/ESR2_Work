using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyFileColumnLength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "filetype",
                table: "cash_file",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "attachment file type",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "attachment file type");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "filetype",
                table: "cash_file",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "attachment file type",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "attachment file type");
        }
    }
}
