using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_cash_head_status : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE ar_bank_fubon DROP COLUMN IF EXISTS file_name;");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "ar_payment_head",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                comment: "狀態：FormStatus Description（temporary／pending_approval／approved／rejected…）",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "狀態：FormStatus Description（temporary／pending_approval／approved／rejected…）");

            migrationBuilder.Sql("ALTER TABLE ar_bank_fubon ADD COLUMN IF NOT EXISTS line_content text NOT NULL DEFAULT '';");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE ar_bank_fubon DROP COLUMN IF EXISTS line_content;");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "ar_payment_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "狀態：FormStatus Description（temporary／pending_approval／approved／rejected…）",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldComment: "狀態：FormStatus Description（temporary／pending_approval／approved／rejected…）");

            migrationBuilder.AddColumn<string>(
                name: "file_name",
                table: "ar_bank_fubon",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "",
                comment: "FTP檔名");
        }
    }
}
