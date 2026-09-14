using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyHeadDetailTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "overduestatus",
                table: "cash_head",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "预支延期申请单号状态 status;T:temporary storage,P:process,A:approval,R:reject");

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "cash_detail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "advancerno",
                table: "cash_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "预支单号");

            migrationBuilder.AddColumn<int>(
                name: "calmethod",
                table: "bdexp",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "计算方式：（1：今天-预支付款日期，2：今天-预期冲账日期）");

            migrationBuilder.AddColumn<int>(
                name: "departday",
                table: "bdexp",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "部门逾期天数");

            migrationBuilder.AddColumn<int>(
                name: "sectionday",
                table: "bdexp",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "处级逾期天数");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "overduestatus",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "advancerno",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "calmethod",
                table: "bdexp");

            migrationBuilder.DropColumn(
                name: "departday",
                table: "bdexp");

            migrationBuilder.DropColumn(
                name: "sectionday",
                table: "bdexp");

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "cash_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);
        }
    }
}
