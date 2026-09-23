using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateUberTransactionalDay : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "request_time_utc",
                table: "uber_transactional_day",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "预约時間 （UTC）",
                oldClrType: typeof(TimeSpan),
                oldType: "interval",
                oldNullable: true,
                oldComment: "预约時間 （UTC）");

            migrationBuilder.AlterColumn<string>(
                name: "request_time",
                table: "uber_transactional_day",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "预约時間 （本地）",
                oldClrType: typeof(TimeSpan),
                oldType: "interval",
                oldNullable: true,
                oldComment: "预约時間 （本地）");

            migrationBuilder.AlterColumn<string>(
                name: "pickup_address",
                table: "uber_transactional_day",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "上车位址",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "上车位址");

            migrationBuilder.AlterColumn<string>(
                name: "drop_off_time_utc",
                table: "uber_transactional_day",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "下车時間 （UTC）",
                oldClrType: typeof(TimeSpan),
                oldType: "interval",
                oldNullable: true,
                oldComment: "下车時間 （UTC）");

            migrationBuilder.AlterColumn<string>(
                name: "drop_off_time",
                table: "uber_transactional_day",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "下车時間 （當地）",
                oldClrType: typeof(TimeSpan),
                oldType: "interval",
                oldNullable: true,
                oldComment: "下车時間 （當地）");

            migrationBuilder.AlterColumn<string>(
                name: "drop_off_address",
                table: "uber_transactional_day",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "下车位址",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "下车位址");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<TimeSpan>(
                name: "request_time_utc",
                table: "uber_transactional_day",
                type: "interval",
                nullable: true,
                comment: "预约時間 （UTC）",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "预约時間 （UTC）");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "request_time",
                table: "uber_transactional_day",
                type: "interval",
                nullable: true,
                comment: "预约時間 （本地）",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "预约時間 （本地）");

            migrationBuilder.AlterColumn<string>(
                name: "pickup_address",
                table: "uber_transactional_day",
                type: "text",
                nullable: true,
                comment: "上车位址",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "上车位址");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "drop_off_time_utc",
                table: "uber_transactional_day",
                type: "interval",
                nullable: true,
                comment: "下车時間 （UTC）",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "下车時間 （UTC）");

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "drop_off_time",
                table: "uber_transactional_day",
                type: "interval",
                nullable: true,
                comment: "下车時間 （當地）",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true,
                oldComment: "下车時間 （當地）");

            migrationBuilder.AlterColumn<string>(
                name: "drop_off_address",
                table: "uber_transactional_day",
                type: "text",
                nullable: true,
                comment: "下车位址",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "下车位址");
        }
    }
}
