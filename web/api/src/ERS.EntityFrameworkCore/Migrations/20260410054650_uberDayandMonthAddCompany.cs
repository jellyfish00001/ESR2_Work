using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class uberDayandMonthAddCompany : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "company",
                table: "uber_month_raw",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "公司別");

            migrationBuilder.AddColumn<string>(
                name: "company",
                table: "uber_day_raw",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "公司別");

            migrationBuilder.AlterColumn<string>(
                name: "site",
                table: "emp_schedule",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true,
                comment: "site id(例whc/wks/wzs)",
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldComment: "site id(例whc/wks/wzs)");

            migrationBuilder.AlterColumn<string>(
                name: "shift_type",
                table: "emp_schedule",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "shift_type",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "shift_type");

            migrationBuilder.AlterColumn<string>(
                name: "shift_id",
                table: "emp_schedule",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "shift_id",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "shift_id");

            migrationBuilder.AlterColumn<string>(
                name: "schedule_id",
                table: "emp_schedule",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true,
                comment: "schedule_id",
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldComment: "schedule_id");

            migrationBuilder.AlterColumn<string>(
                name: "plant",
                table: "emp_schedule",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "廠別代碼",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldComment: "廠別代碼");

            migrationBuilder.AlterColumn<string>(
                name: "location",
                table: "emp_schedule",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "上班地代碼",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "上班地代碼");

            migrationBuilder.AlterColumn<string>(
                name: "emplid",
                table: "emp_schedule",
                type: "character varying(12)",
                maxLength: 12,
                nullable: true,
                comment: "員工工號",
                oldClrType: typeof(string),
                oldType: "character varying(12)",
                oldMaxLength: 12,
                oldComment: "員工工號");

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "emp_schedule",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true,
                comment: "部門代碼",
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldComment: "部門代碼");

            migrationBuilder.AlterColumn<string>(
                name: "bu",
                table: "emp_schedule",
                type: "character varying(5)",
                maxLength: 5,
                nullable: true,
                comment: "bu(例wsd/wt)",
                oldClrType: typeof(string),
                oldType: "character varying(5)",
                oldMaxLength: 5,
                oldComment: "bu(例wsd/wt)");

            migrationBuilder.AlterColumn<string>(
                name: "bg",
                table: "emp_schedule",
                type: "character varying(4)",
                maxLength: 4,
                nullable: true,
                comment: "bg(例cpbg/ebg)",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldComment: "bg(例cpbg/ebg)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company",
                table: "uber_month_raw");

            migrationBuilder.DropColumn(
                name: "company",
                table: "uber_day_raw");

            migrationBuilder.AlterColumn<string>(
                name: "site",
                table: "emp_schedule",
                type: "character varying(6)",
                maxLength: 6,
                nullable: false,
                defaultValue: "",
                comment: "site id(例whc/wks/wzs)",
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldNullable: true,
                oldComment: "site id(例whc/wks/wzs)");

            migrationBuilder.AlterColumn<string>(
                name: "shift_type",
                table: "emp_schedule",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                comment: "shift_type",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "shift_type");

            migrationBuilder.AlterColumn<string>(
                name: "shift_id",
                table: "emp_schedule",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                comment: "shift_id",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "shift_id");

            migrationBuilder.AlterColumn<string>(
                name: "schedule_id",
                table: "emp_schedule",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "",
                comment: "schedule_id",
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16,
                oldNullable: true,
                oldComment: "schedule_id");

            migrationBuilder.AlterColumn<string>(
                name: "plant",
                table: "emp_schedule",
                type: "character varying(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "",
                comment: "廠別代碼",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true,
                oldComment: "廠別代碼");

            migrationBuilder.AlterColumn<string>(
                name: "location",
                table: "emp_schedule",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                comment: "上班地代碼",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "上班地代碼");

            migrationBuilder.AlterColumn<string>(
                name: "emplid",
                table: "emp_schedule",
                type: "character varying(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "",
                comment: "員工工號",
                oldClrType: typeof(string),
                oldType: "character varying(12)",
                oldMaxLength: 12,
                oldNullable: true,
                oldComment: "員工工號");

            migrationBuilder.AlterColumn<string>(
                name: "deptid",
                table: "emp_schedule",
                type: "character varying(6)",
                maxLength: 6,
                nullable: false,
                defaultValue: "",
                comment: "部門代碼",
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldNullable: true,
                oldComment: "部門代碼");

            migrationBuilder.AlterColumn<string>(
                name: "bu",
                table: "emp_schedule",
                type: "character varying(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "",
                comment: "bu(例wsd/wt)",
                oldClrType: typeof(string),
                oldType: "character varying(5)",
                oldMaxLength: 5,
                oldNullable: true,
                oldComment: "bu(例wsd/wt)");

            migrationBuilder.AlterColumn<string>(
                name: "bg",
                table: "emp_schedule",
                type: "character varying(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "",
                comment: "bg(例cpbg/ebg)",
                oldClrType: typeof(string),
                oldType: "character varying(4)",
                oldMaxLength: 4,
                oldNullable: true,
                oldComment: "bg(例cpbg/ebg)");
        }
    }
}
