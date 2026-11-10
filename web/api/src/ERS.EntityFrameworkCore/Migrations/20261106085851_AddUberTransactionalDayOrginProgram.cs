using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddUberTransactionalDayOrginProgram : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OrginProgram",
                table: "uber_transactional_day",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "原方案");

            migrationBuilder.AlterColumn<string>(
                name: "check_status",
                table: "ar_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "繳款狀態：Unpaid／Even／Overpaid／Shortfall",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "繳款狀態：Even/Over paid/Shortfall");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrginProgram",
                table: "uber_transactional_day");

            migrationBuilder.AlterColumn<string>(
                name: "check_status",
                table: "ar_payment_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "繳款狀態：Even/Over paid/Shortfall",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "繳款狀態：Unpaid／Even／Overpaid／Shortfall");
        }
    }
}
