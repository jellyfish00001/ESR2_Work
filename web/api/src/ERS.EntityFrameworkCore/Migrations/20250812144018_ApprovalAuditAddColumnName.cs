using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ApprovalAuditAddColumnName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "audit_name",
                table: "approval_audit",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Audit姓名");

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "approval_audit",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "姓名");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "audit_name",
                table: "approval_audit");

            migrationBuilder.DropColumn(
                name: "name",
                table: "approval_audit");
        }
    }
}
