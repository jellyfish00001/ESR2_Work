using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddSendMoblieLogCloumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "step",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "步驟名稱",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "signstatus",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "簽核狀態",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "seq",
                table: "send_mobile_log",
                type: "numeric",
                maxLength: 20,
                nullable: false,
                comment: "步驟順序",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "sendstatus",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "送出狀態",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "sendreturnmessage",
                table: "send_mobile_log",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "回傳訊息",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "sendreturncode",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "是否成功 1成功 0失敗",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "報銷單號",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "recallstatus",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "是否抽單 N: 未抽單 Y: 已抽單",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "recallmessage",
                table: "send_mobile_log",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "抽單訊息",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "recallcode",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "抽單是否成功",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "messageid",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "MCP 回傳唯一ID",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "formcode",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "單據類型",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "emplid",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "可簽核人工號",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "可簽核人部門代碼",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "flow_id",
                table: "send_mobile_log",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "簽核流程對應Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "flow_id",
                table: "send_mobile_log");

            migrationBuilder.AlterColumn<string>(
                name: "step",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "步驟名稱");

            migrationBuilder.AlterColumn<string>(
                name: "signstatus",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "簽核狀態");

            migrationBuilder.AlterColumn<decimal>(
                name: "seq",
                table: "send_mobile_log",
                type: "numeric",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldMaxLength: 20,
                oldComment: "步驟順序");

            migrationBuilder.AlterColumn<string>(
                name: "sendstatus",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "送出狀態");

            migrationBuilder.AlterColumn<string>(
                name: "sendreturnmessage",
                table: "send_mobile_log",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "回傳訊息");

            migrationBuilder.AlterColumn<string>(
                name: "sendreturncode",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "是否成功 1成功 0失敗");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "報銷單號");

            migrationBuilder.AlterColumn<string>(
                name: "recallstatus",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "是否抽單 N: 未抽單 Y: 已抽單");

            migrationBuilder.AlterColumn<string>(
                name: "recallmessage",
                table: "send_mobile_log",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "抽單訊息");

            migrationBuilder.AlterColumn<string>(
                name: "recallcode",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "抽單是否成功");

            migrationBuilder.AlterColumn<string>(
                name: "messageid",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "MCP 回傳唯一ID");

            migrationBuilder.AlterColumn<string>(
                name: "formcode",
                table: "send_mobile_log",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "單據類型");

            migrationBuilder.AlterColumn<string>(
                name: "emplid",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "可簽核人工號");

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "send_mobile_log",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "可簽核人部門代碼");
        }
    }
}
