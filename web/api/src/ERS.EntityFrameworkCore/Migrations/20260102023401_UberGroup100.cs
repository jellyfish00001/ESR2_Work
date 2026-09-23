using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UberGroup100 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "group",
                table: "uber_month_raw",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "群",
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldComment: "群");

            migrationBuilder.AlterColumn<string>(
                name: "group",
                table: "uber_day_raw",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "群",
                oldClrType: typeof(string),
                oldType: "character varying(6)",
                oldMaxLength: 6,
                oldComment: "群");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "group",
                table: "uber_month_raw",
                type: "character varying(6)",
                maxLength: 6,
                nullable: false,
                comment: "群",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "群");

            migrationBuilder.AlterColumn<string>(
                name: "group",
                table: "uber_day_raw",
                type: "character varying(6)",
                maxLength: 6,
                nullable: false,
                comment: "群",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "群");
        }
    }
}
