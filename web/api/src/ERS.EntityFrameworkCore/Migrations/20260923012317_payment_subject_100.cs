using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class payment_subject_100 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "payment_subject",
                table: "ar_sys_payment_item",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "繳款事項",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "繳款事項");

            migrationBuilder.AlterColumn<string>(
                name: "payment_subject",
                table: "ar_payment_head",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "繳款事項，FK → ar_sys_payment_item.payment_subject",
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "繳款事項，FK → ar_sys_payment_item");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "payment_subject",
                table: "ar_sys_payment_item",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "繳款事項",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "繳款事項");

            migrationBuilder.AlterColumn<string>(
                name: "payment_subject",
                table: "ar_payment_head",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "繳款事項，FK → ar_sys_payment_item",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "繳款事項，FK → ar_sys_payment_item.payment_subject");
        }
    }
}
