using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0929 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "usesInvoice",
                table: "transportation_corp",
                newName: "uses_invoice");

            migrationBuilder.RenameColumn(
                name: "updateTime",
                table: "transportation_corp",
                newName: "update_time");

            migrationBuilder.RenameColumn(
                name: "unifiedNo",
                table: "transportation_corp",
                newName: "unified_no");

            migrationBuilder.AddColumn<string>(
                name: "inv_type",
                table: "transportation_corp",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "資料更新時間");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "inv_type",
                table: "transportation_corp");

            migrationBuilder.RenameColumn(
                name: "uses_invoice",
                table: "transportation_corp",
                newName: "usesInvoice");

            migrationBuilder.RenameColumn(
                name: "update_time",
                table: "transportation_corp",
                newName: "updateTime");

            migrationBuilder.RenameColumn(
                name: "unified_no",
                table: "transportation_corp",
                newName: "unifiedNo");
        }
    }
}
