using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class NewScheduleClock : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "emp_clockevent",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    bu = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true, comment: "bu(例wsd/wt)"),
                    bg = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "bg(例cpbg/ebg)"),
                    site = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "site id(例whc/wks/wzs)"),
                    plant = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "廠別代碼"),
                    location = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "上班地代碼"),
                    emplid = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "員工工號"),
                    deptid = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "部門代碼"),
                    baseline_date = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "基準日期"),
                    f_punch_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "刷進日期"),
                    f_punch_time = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "刷進時間"),
                    l_punch_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "刷出日期"),
                    l_punch_time = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "刷出時間"),
                    shift_start_time = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "班別定義上班時間"),
                    shift_end_time = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "班別定義下班時間"),
                    duration = table.Column<decimal>(type: "numeric(3,1)", nullable: false, comment: "刷卡區間時數"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_clockevent", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emp_schedule",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    bu = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true, comment: "bu(例wsd/wt)"),
                    bg = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "bg(例cpbg/ebg)"),
                    site = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "site id(例whc/wks/wzs)"),
                    plant = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "廠別代碼"),
                    location = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "上班地代碼"),
                    emplid = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "員工工號"),
                    deptid = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "部門代碼"),
                    baseline_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "基準日期"),
                    schedule_id = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true, comment: "schedule_id"),
                    shift_id = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "shift_id"),
                    shift_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "shift_type"),
                    shift_start_datetime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "shift_start_datetime"),
                    shift_end_datetime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "shift_end_datetime"),
                    scheduled_hours = table.Column<decimal>(type: "numeric(4,2)", nullable: false, comment: "scheduled_hours"),
                    meal_start_datetime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "meal_start_datetime"),
                    meal_end_datetime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "meal_end_datetime"),
                    meal_hours = table.Column<decimal>(type: "numeric(4,2)", nullable: false, comment: "meal_hours"),
                    shift_descr = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "shift_descr"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_schedule", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "emp_clockevent");

            migrationBuilder.DropTable(
                name: "emp_schedule");
        }
    }
}
