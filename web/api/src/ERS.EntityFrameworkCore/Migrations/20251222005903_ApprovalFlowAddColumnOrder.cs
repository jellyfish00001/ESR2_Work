using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ApprovalFlowAddColumnOrder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "order",
                table: "approval_flow",
                type: "numeric(8,0)",
                nullable: false,
                defaultValue: 0m,
                comment: "顯示順序");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "order",
                table: "approval_flow");
        }
    }
}
