using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ApprovalFlowAddIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "rno_count_idx",
                table: "approval_flow",
                columns: new[] { "rno", "count" });

            migrationBuilder.CreateIndex(
                name: "rno_count_order_idx",
                table: "approval_flow",
                columns: new[] { "rno", "count", "order" });

            migrationBuilder.CreateIndex(
                name: "rno_idx",
                table: "approval_flow",
                column: "rno");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "rno_count_idx",
                table: "approval_flow");

            migrationBuilder.DropIndex(
                name: "rno_count_order_idx",
                table: "approval_flow");

            migrationBuilder.DropIndex(
                name: "rno_idx",
                table: "approval_flow");
        }
    }
}
