using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateUberTransactionalDayAddFileName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "file_name",
                table: "uber_transactional_day",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "资料来源文件名");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "file_name",
                table: "uber_transactional_day");
        }
    }
}
