using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashHeadUberColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "business_trip_no",
                table: "cash_head",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "出差单号");

            migrationBuilder.AddColumn<string>(
                name: "program",
                table: "cash_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "Uber出行方案");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "business_trip_no",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "program",
                table: "cash_head");
        }
    }
}
