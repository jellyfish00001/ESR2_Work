using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class FinancialApproverAddColumnApproverName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "approver_name",
                table: "financial_approver",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "簽核人姓名");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "approver_name",
                table: "financial_approver");
        }
    }
}
