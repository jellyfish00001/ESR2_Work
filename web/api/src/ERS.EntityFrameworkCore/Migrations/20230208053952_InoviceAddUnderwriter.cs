using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class InoviceAddUnderwriter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "abnormalreason",
                table: "invoice",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "异常原因",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "create user chinese name");

            migrationBuilder.AlterColumn<string>(
                name: "abnormalmsg",
                table: "invoice",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "异常信息",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "create user chinese name");

            migrationBuilder.AddColumn<string>(
                name: "underwriter",
                table: "invoice",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "承担人");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "underwriter",
                table: "invoice");

            migrationBuilder.AlterColumn<string>(
                name: "abnormalreason",
                table: "invoice",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "create user chinese name",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "异常原因");

            migrationBuilder.AlterColumn<string>(
                name: "abnormalmsg",
                table: "invoice",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "create user chinese name",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "异常信息");
        }
    }
}
