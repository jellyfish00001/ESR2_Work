using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class contntlength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "contnt",
                table: "cash_payment_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "摘要",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "摘要");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "contnt",
                table: "cash_payment_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "摘要",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "摘要");
        }
    }
}
