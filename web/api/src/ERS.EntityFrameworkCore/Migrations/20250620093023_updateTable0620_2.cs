using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0620_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "expense_name_zhtw",
                table: "bd_expense",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "費用類別名稱(繁中)",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "費用類別名稱(繁中)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name_zhcn",
                table: "bd_expense",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "費用類別名稱(簡中)",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "費用類別名稱(簡中)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name_vn",
                table: "bd_expense",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "費用類別名稱(越文)",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "費用類別名稱(越文)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name_es",
                table: "bd_expense",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "費用類別名稱(西文)",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "費用類別名稱(西文)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name_cz",
                table: "bd_expense",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "費用類別名稱(捷克文)",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "費用類別名稱(捷克文)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name",
                table: "bd_expense",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                comment: "費用類別名稱",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldComment: "費用類別名稱");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "expense_name_zhtw",
                table: "bd_expense",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "費用類別名稱(繁中)",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "費用類別名稱(繁中)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name_zhcn",
                table: "bd_expense",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "費用類別名稱(簡中)",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "費用類別名稱(簡中)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name_vn",
                table: "bd_expense",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "費用類別名稱(越文)",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "費用類別名稱(越文)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name_es",
                table: "bd_expense",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "費用類別名稱(西文)",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "費用類別名稱(西文)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name_cz",
                table: "bd_expense",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "費用類別名稱(捷克文)",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "費用類別名稱(捷克文)");

            migrationBuilder.AlterColumn<string>(
                name: "expense_name",
                table: "bd_expense",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                comment: "費用類別名稱",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldComment: "費用類別名稱");
        }
    }
}
