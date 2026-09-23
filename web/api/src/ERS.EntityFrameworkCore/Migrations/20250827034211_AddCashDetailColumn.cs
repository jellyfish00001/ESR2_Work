using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashDetailColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "vendor_code",
                table: "cash_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "付款對象代碼");

            migrationBuilder.AddColumn<string>(
                name: "vendor_code_name",
                table: "cash_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "付款對象");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "vendor_code",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "vendor_code_name",
                table: "cash_detail");
        }
    }
}
