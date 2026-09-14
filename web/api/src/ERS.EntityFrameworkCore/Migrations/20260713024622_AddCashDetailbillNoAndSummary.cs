using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashDetailbillNoAndSummary : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "billnoandsummary",
                table: "cash_detail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "提單號碼/費用摘要",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "提單號碼/費用摘要");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "billnoandsummary",
                table: "cash_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "提單號碼/費用摘要",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "提單號碼/費用摘要");
        }
    }
}
