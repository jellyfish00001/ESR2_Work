using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class RenameApprovalProxy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_proxy_configuration",
                table: "proxy_configuration");

            migrationBuilder.RenameTable(
                name: "proxy_configuration",
                newName: "approval_proxy");

            migrationBuilder.AddPrimaryKey(
                name: "PK_approval_proxy",
                table: "approval_proxy",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_approval_proxy",
                table: "approval_proxy");

            migrationBuilder.RenameTable(
                name: "approval_proxy",
                newName: "proxy_configuration");

            migrationBuilder.AddPrimaryKey(
                name: "PK_proxy_configuration",
                table: "proxy_configuration",
                column: "Id");
        }
    }
}
