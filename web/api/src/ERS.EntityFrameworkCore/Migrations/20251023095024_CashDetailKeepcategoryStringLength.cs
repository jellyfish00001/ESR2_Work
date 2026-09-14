using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CashDetailKeepcategoryStringLength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "keepcategory",
                table: "cash_detail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "Supreme head of the category",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "Supreme head of the category");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "approval_flow",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                comment: "報銷單號",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldComment: "報銷單號");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "keepcategory",
                table: "cash_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "Supreme head of the category",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Supreme head of the category");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "approval_flow",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                comment: "報銷單號",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldComment: "報銷單號");
        }
    }
}
