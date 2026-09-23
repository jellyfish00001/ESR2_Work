using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_sys_payment_item_payment_subject_module : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "uber_form_apply_date",
                table: "uber_witravel_signlist",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AddColumn<string>(
                name: "payment_subject_module",
                table: "ar_sys_payment_item",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "",
                comment: "維護事項客製模組：繳款事項在繳款單套用哪種額外的輸入項");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "payment_subject_module",
                table: "ar_sys_payment_item");

            migrationBuilder.AlterColumn<DateTime>(
                name: "uber_form_apply_date",
                table: "uber_witravel_signlist",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);
        }
    }
}
