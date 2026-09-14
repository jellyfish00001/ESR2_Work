using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updatebd_expense_senqrio : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "flag",
                table: "emp_org",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "keyword",
                table: "bd_expense_senario",
                type: "character varying(3000)",
                maxLength: 3000,
                nullable: true,
                comment: "關鍵字",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "關鍵字");

            migrationBuilder.AlterColumn<string>(
                name: "descriptionnotice",
                table: "bd_expense_senario",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "摘要提示",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "摘要提示");

            migrationBuilder.AlterColumn<string>(
                name: "attachmentnotice",
                table: "bd_expense_senario",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                comment: "上傳附件提示",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "上傳附件提示");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "flag",
                table: "emp_org",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "keyword",
                table: "bd_expense_senario",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "關鍵字",
                oldClrType: typeof(string),
                oldType: "character varying(3000)",
                oldMaxLength: 3000,
                oldNullable: true,
                oldComment: "關鍵字");

            migrationBuilder.AlterColumn<string>(
                name: "descriptionnotice",
                table: "bd_expense_senario",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "摘要提示",
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true,
                oldComment: "摘要提示");

            migrationBuilder.AlterColumn<string>(
                name: "attachmentnotice",
                table: "bd_expense_senario",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "上傳附件提示",
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true,
                oldComment: "上傳附件提示");
        }
    }
}
