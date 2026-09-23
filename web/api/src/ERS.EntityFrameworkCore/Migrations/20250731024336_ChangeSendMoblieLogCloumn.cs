using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ChangeSendMoblieLogCloumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "step",
                table: "send_mobile_log",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "步驟名稱",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "步驟名稱");

            migrationBuilder.AlterColumn<string>(
                name: "signstatus",
                table: "send_mobile_log",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "簽核狀態",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "簽核狀態");

            migrationBuilder.AlterColumn<string>(
                name: "sendstatus",
                table: "send_mobile_log",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "送出狀態",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "送出狀態");

            migrationBuilder.AlterColumn<string>(
                name: "sendreturnmessage",
                table: "send_mobile_log",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "回傳訊息",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "回傳訊息");

            migrationBuilder.AlterColumn<string>(
                name: "recallmessage",
                table: "send_mobile_log",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "抽單訊息",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "抽單訊息");

            migrationBuilder.AlterColumn<string>(
                name: "emplid",
                table: "send_mobile_log",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "可簽核人工號",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "可簽核人工號");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "step",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "步驟名稱",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "步驟名稱");

            migrationBuilder.AlterColumn<string>(
                name: "signstatus",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "簽核狀態",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "簽核狀態");

            migrationBuilder.AlterColumn<string>(
                name: "sendstatus",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "送出狀態",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "送出狀態");

            migrationBuilder.AlterColumn<string>(
                name: "sendreturnmessage",
                table: "send_mobile_log",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "回傳訊息",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "回傳訊息");

            migrationBuilder.AlterColumn<string>(
                name: "recallmessage",
                table: "send_mobile_log",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "抽單訊息",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "抽單訊息");

            migrationBuilder.AlterColumn<string>(
                name: "emplid",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "可簽核人工號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "可簽核人工號");
        }
    }
}
