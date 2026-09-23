using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ReviseApprovalFlowColumnName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "deptid",
                table: "approval_flow",
                newName: "assigneddeptid");

            migrationBuilder.RenameColumn(
                name: "cemplid",
                table: "approval_flow",
                newName: "assignedapprovername");

            migrationBuilder.AddColumn<string>(
                name: "aassignedemplid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "approverdeptid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "approveremplid",
                table: "approval_flow",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "aassignedemplid",
                table: "approval_flow");

            migrationBuilder.DropColumn(
                name: "approverdeptid",
                table: "approval_flow");

            migrationBuilder.DropColumn(
                name: "approveremplid",
                table: "approval_flow");

            migrationBuilder.RenameColumn(
                name: "assigneddeptid",
                table: "approval_flow",
                newName: "deptid");

            migrationBuilder.RenameColumn(
                name: "assignedapprovername",
                table: "approval_flow",
                newName: "cemplid");
        }
    }
}
