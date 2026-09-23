using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashhead_ApplicationReasonLength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "applicationReason",
                table: "cash_head",
                type: "text",
                nullable: true,
                comment: "Uber 申請原因 ",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "Uber 申請原因 ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "applicationReason",
                table: "cash_head",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Uber 申請原因 ",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "Uber 申請原因 ");
        }
    }
}
