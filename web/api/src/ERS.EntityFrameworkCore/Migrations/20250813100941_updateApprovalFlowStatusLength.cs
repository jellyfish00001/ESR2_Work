using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateApprovalFlowStatusLength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "approval_flow",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                comment: "簽核狀態",
                oldClrType: typeof(string),
                oldType: "character varying(1)",
                oldMaxLength: 1,
                oldComment: "簽核狀態");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "approval_flow",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                comment: "簽核狀態",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldComment: "簽核狀態");
        }
    }
}
