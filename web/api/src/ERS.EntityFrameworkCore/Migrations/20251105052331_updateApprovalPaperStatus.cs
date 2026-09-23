using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateApprovalPaperStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "approval_paper",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "狀態",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldNullable: true,
                oldComment: "A（同意）R（拒签）C（取消）P（待签）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "approval_paper",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true,
                comment: "A（同意）R（拒签）C（取消）P（待签）",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "狀態");
        }
    }
}
