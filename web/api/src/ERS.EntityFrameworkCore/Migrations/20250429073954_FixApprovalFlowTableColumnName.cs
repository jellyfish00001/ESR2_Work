using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class FixApprovalFlowTableColumnName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Stepname",
                table: "approval_flow",
                newName: "stepname");

            migrationBuilder.RenameColumn(
                name: "Step",
                table: "approval_flow",
                newName: "step");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "approval_flow",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Rno",
                table: "approval_flow",
                newName: "rno");

            migrationBuilder.RenameColumn(
                name: "NextFlowId",
                table: "approval_flow",
                newName: "nextflowid");

            migrationBuilder.RenameColumn(
                name: "Deptid",
                table: "approval_flow",
                newName: "deptid");

            migrationBuilder.RenameColumn(
                name: "Cemplid",
                table: "approval_flow",
                newName: "cemplid");

            migrationBuilder.RenameColumn(
                name: "ApproverName",
                table: "approval_flow",
                newName: "approverName");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "stepname",
                table: "approval_flow",
                newName: "Stepname");

            migrationBuilder.RenameColumn(
                name: "step",
                table: "approval_flow",
                newName: "Step");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "approval_flow",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "rno",
                table: "approval_flow",
                newName: "Rno");

            migrationBuilder.RenameColumn(
                name: "nextflowid",
                table: "approval_flow",
                newName: "NextFlowId");

            migrationBuilder.RenameColumn(
                name: "deptid",
                table: "approval_flow",
                newName: "Deptid");

            migrationBuilder.RenameColumn(
                name: "cemplid",
                table: "approval_flow",
                newName: "Cemplid");

            migrationBuilder.RenameColumn(
                name: "approverName",
                table: "approval_flow",
                newName: "ApproverName");
        }
    }
}
