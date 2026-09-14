using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateUberTransactionalDayAddFileName50 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "file_name",
                table: "uber_transactional_day",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "资料来源文件名",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "资料来源文件名");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "file_name",
                table: "uber_transactional_day",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "资料来源文件名",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "资料来源文件名");
        }
    }
}
