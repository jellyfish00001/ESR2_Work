using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateExpAndCashHeadTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "overdueday",
                table: "cash_head",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "逾期天数");

            migrationBuilder.AddColumn<string>(
                name: "overduereason",
                table: "cash_head",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "逾期原因");

            migrationBuilder.AddColumn<int>(
                name: "overduesum",
                table: "cash_head",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "逾期次数");

            migrationBuilder.AlterColumn<string>(
                name: "addsign",
                table: "bdexp",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "加簽工号",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "加簽");

            migrationBuilder.AddColumn<string>(
                name: "addsignstep",
                table: "bdexp",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "加簽步骤");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "overdueday",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "overduereason",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "overduesum",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "addsignstep",
                table: "bdexp");

            migrationBuilder.AlterColumn<string>(
                name: "addsign",
                table: "bdexp",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "加簽",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "加簽工号");
        }
    }
}
