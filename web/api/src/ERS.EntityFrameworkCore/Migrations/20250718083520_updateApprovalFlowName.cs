using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateApprovalFlowName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "stepname",
                table: "approval_flow",
                newName: "step_name");

            migrationBuilder.RenameColumn(
                name: "nextflowid",
                table: "approval_flow",
                newName: "next_flowid");

            migrationBuilder.RenameColumn(
                name: "assigneddeptid",
                table: "approval_flow",
                newName: "assigned_deptid");

            migrationBuilder.RenameColumn(
                name: "approvername",
                table: "approval_flow",
                newName: "approver_name");

            migrationBuilder.RenameColumn(
                name: "approveremplid",
                table: "approval_flow",
                newName: "approver_emplid");

            migrationBuilder.RenameColumn(
                name: "approverdeptid",
                table: "approval_flow",
                newName: "approver_deptid");

            migrationBuilder.RenameColumn(
                name: "approvedate",
                table: "approval_flow",
                newName: "approve_date");

            migrationBuilder.RenameColumn(
                name: "aassignedemplid",
                table: "approval_flow",
                newName: "aassigned_emplid");

            migrationBuilder.RenameColumn(
                name: "assignedapprovername",
                table: "approval_flow",
                newName: "assigned_name");

            migrationBuilder.AddColumn<decimal>(
                name: "count",
                table: "approval_flow",
                type: "numeric(8,0)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "count",
                table: "approval_flow");

            migrationBuilder.RenameColumn(
                name: "step_name",
                table: "approval_flow",
                newName: "stepname");

            migrationBuilder.RenameColumn(
                name: "next_flowid",
                table: "approval_flow",
                newName: "nextflowid");

            migrationBuilder.RenameColumn(
                name: "assigned_deptid",
                table: "approval_flow",
                newName: "assigneddeptid");

            migrationBuilder.RenameColumn(
                name: "approver_name",
                table: "approval_flow",
                newName: "approvername");

            migrationBuilder.RenameColumn(
                name: "approver_emplid",
                table: "approval_flow",
                newName: "approveremplid");

            migrationBuilder.RenameColumn(
                name: "approver_deptid",
                table: "approval_flow",
                newName: "approverdeptid");

            migrationBuilder.RenameColumn(
                name: "approve_date",
                table: "approval_flow",
                newName: "approvedate");

            migrationBuilder.RenameColumn(
                name: "aassigned_emplid",
                table: "approval_flow",
                newName: "aassignedemplid");

            migrationBuilder.RenameColumn(
                name: "assigned_name",
                table: "approval_flow",
                newName: "assignedapprovername");
        }
    }
}
