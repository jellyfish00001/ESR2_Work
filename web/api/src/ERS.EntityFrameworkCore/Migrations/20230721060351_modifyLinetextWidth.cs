using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyLinetextWidth : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "lintext",
                table: "cash_carrydetail",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                comment: "Line Text, 摘要",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "Line Text, 摘要");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "lintext",
                table: "cash_carrydetail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "Line Text, 摘要",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldComment: "Line Text, 摘要");
        }
    }
}
