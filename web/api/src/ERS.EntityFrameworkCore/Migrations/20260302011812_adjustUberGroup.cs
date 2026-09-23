using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class adjustUberGroup : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "group_name",
                table: "uber_group",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "群組名稱",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "群組名稱");

            migrationBuilder.AddColumn<string>(
                name: "group_name",
                table: "uber_emp_group",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "群組名稱");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "group_name",
                table: "uber_emp_group");

            migrationBuilder.AlterColumn<string>(
                name: "group_name",
                table: "uber_group",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "群組名稱",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "群組名稱");
        }
    }
}
