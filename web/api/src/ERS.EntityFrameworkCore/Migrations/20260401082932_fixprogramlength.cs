using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class fixprogramlength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "program",
                table: "uber_transactional_day",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "方案",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "方案");

            migrationBuilder.AlterColumn<string>(
                name: "program",
                table: "uber_day_raw",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "方案",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "方案");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "program",
                table: "uber_transactional_day",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "方案",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "方案");

            migrationBuilder.AlterColumn<string>(
                name: "program",
                table: "uber_day_raw",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "方案",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "方案");
        }
    }
}
