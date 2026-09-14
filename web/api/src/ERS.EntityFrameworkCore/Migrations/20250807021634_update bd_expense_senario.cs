using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updatebd_expense_senario : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "kostl",
                table: "df_costcenter",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "senarioname",
                table: "bd_expense_senario",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "報銷情景名稱",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldComment: "報銷情景名稱");

            migrationBuilder.AlterColumn<string>(
                name: "keyword",
                table: "bd_expense_senario",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "關鍵字",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "關鍵字");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "kostl",
                table: "df_costcenter",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "senarioname",
                table: "bd_expense_senario",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                comment: "報銷情景名稱",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "報銷情景名稱");

            migrationBuilder.AlterColumn<string>(
                name: "keyword",
                table: "bd_expense_senario",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "關鍵字",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "關鍵字");
        }
    }
}
