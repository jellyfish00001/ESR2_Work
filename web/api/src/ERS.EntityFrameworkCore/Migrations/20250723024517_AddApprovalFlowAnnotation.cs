using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddApprovalFlowAnnotation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "step_name",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "步驟名稱",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "step",
                table: "approval_flow",
                type: "numeric(8,0)",
                nullable: false,
                comment: "步驟順序",
                oldClrType: typeof(decimal),
                oldType: "numeric(8,0)");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "approval_flow",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                comment: "簽核狀態",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1);

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "approval_flow",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "報銷單號",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<Guid>(
                name: "next_flowid",
                table: "approval_flow",
                type: "uuid",
                nullable: false,
                comment: "下一步驟簽核流程ID",
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<decimal>(
                name: "count",
                table: "approval_flow",
                type: "numeric(8,0)",
                nullable: false,
                comment: "生成签核次数",
                oldClrType: typeof(decimal),
                oldType: "numeric(8,0)");

            migrationBuilder.AlterColumn<string>(
                name: "comment",
                table: "approval_flow",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "簽核意見",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "assigned_name",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "可簽核人姓名",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "assigned_deptid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "可簽核人部門代碼",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "approver_name",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "實際簽核人姓名",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "approver_emplid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "實際簽核人工號",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "approver_deptid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "實際簽核人部門代碼",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "approve_date",
                table: "approval_flow",
                type: "timestamp without time zone",
                nullable: true,
                comment: "簽核時間",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "aassigned_emplid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "可簽核人工號",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "step_name",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "步驟名稱");

            migrationBuilder.AlterColumn<decimal>(
                name: "step",
                table: "approval_flow",
                type: "numeric(8,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(8,0)",
                oldComment: "步驟順序");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "approval_flow",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldComment: "簽核狀態");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "approval_flow",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "報銷單號");

            migrationBuilder.AlterColumn<Guid>(
                name: "next_flowid",
                table: "approval_flow",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldComment: "下一步驟簽核流程ID");

            migrationBuilder.AlterColumn<decimal>(
                name: "count",
                table: "approval_flow",
                type: "numeric(8,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(8,0)",
                oldComment: "生成签核次数");

            migrationBuilder.AlterColumn<string>(
                name: "comment",
                table: "approval_flow",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "簽核意見");

            migrationBuilder.AlterColumn<string>(
                name: "assigned_name",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "可簽核人姓名");

            migrationBuilder.AlterColumn<string>(
                name: "assigned_deptid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "可簽核人部門代碼");

            migrationBuilder.AlterColumn<string>(
                name: "approver_name",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "實際簽核人姓名");

            migrationBuilder.AlterColumn<string>(
                name: "approver_emplid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "實際簽核人工號");

            migrationBuilder.AlterColumn<string>(
                name: "approver_deptid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "實際簽核人部門代碼");

            migrationBuilder.AlterColumn<DateTime>(
                name: "approve_date",
                table: "approval_flow",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "簽核時間");

            migrationBuilder.AlterColumn<string>(
                name: "aassigned_emplid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "可簽核人工號");
        }
    }
}
