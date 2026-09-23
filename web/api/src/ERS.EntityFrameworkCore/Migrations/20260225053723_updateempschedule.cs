using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateempschedule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "shift_start_datetime",
                table: "emp_schedule",
                type: "timestamp without time zone",
                nullable: true,
                comment: "shift_start_datetime",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "shift_start_datetime");

            migrationBuilder.AlterColumn<DateTime>(
                name: "shift_end_datetime",
                table: "emp_schedule",
                type: "timestamp without time zone",
                nullable: true,
                comment: "shift_end_datetime",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "shift_end_datetime");

            migrationBuilder.AlterColumn<decimal>(
                name: "scheduled_hours",
                table: "emp_schedule",
                type: "numeric(4,2)",
                nullable: true,
                comment: "scheduled_hours",
                oldClrType: typeof(decimal),
                oldType: "numeric(4,2)",
                oldComment: "scheduled_hours");

            migrationBuilder.AlterColumn<DateTime>(
                name: "meal_start_datetime",
                table: "emp_schedule",
                type: "timestamp without time zone",
                nullable: true,
                comment: "meal_start_datetime",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "meal_start_datetime");

            migrationBuilder.AlterColumn<decimal>(
                name: "meal_hours",
                table: "emp_schedule",
                type: "numeric(4,2)",
                nullable: true,
                comment: "meal_hours",
                oldClrType: typeof(decimal),
                oldType: "numeric(4,2)",
                oldComment: "meal_hours");

            migrationBuilder.AlterColumn<DateTime>(
                name: "meal_end_datetime",
                table: "emp_schedule",
                type: "timestamp without time zone",
                nullable: true,
                comment: "meal_end_datetime",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldComment: "meal_end_datetime");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "shift_start_datetime",
                table: "emp_schedule",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "shift_start_datetime",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "shift_start_datetime");

            migrationBuilder.AlterColumn<DateTime>(
                name: "shift_end_datetime",
                table: "emp_schedule",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "shift_end_datetime",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "shift_end_datetime");

            migrationBuilder.AlterColumn<decimal>(
                name: "scheduled_hours",
                table: "emp_schedule",
                type: "numeric(4,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "scheduled_hours",
                oldClrType: typeof(decimal),
                oldType: "numeric(4,2)",
                oldNullable: true,
                oldComment: "scheduled_hours");

            migrationBuilder.AlterColumn<DateTime>(
                name: "meal_start_datetime",
                table: "emp_schedule",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "meal_start_datetime",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "meal_start_datetime");

            migrationBuilder.AlterColumn<decimal>(
                name: "meal_hours",
                table: "emp_schedule",
                type: "numeric(4,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "meal_hours",
                oldClrType: typeof(decimal),
                oldType: "numeric(4,2)",
                oldNullable: true,
                oldComment: "meal_hours");

            migrationBuilder.AlterColumn<DateTime>(
                name: "meal_end_datetime",
                table: "emp_schedule",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "meal_end_datetime",
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true,
                oldComment: "meal_end_datetime");
        }
    }
}
