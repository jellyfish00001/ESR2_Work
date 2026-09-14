using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashHead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "applicationReason",
                table: "cash_head",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Uber 申請原因 ");

            migrationBuilder.AddColumn<string>(
                name: "buslineid",
                table: "cash_head",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "Uber 交通車路線 ID ");

            migrationBuilder.AddColumn<decimal>(
                name: "passengers",
                table: "cash_head",
                type: "numeric(18,2)",
                nullable: true,
                comment: "Uber 同車人數 ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "applicationReason",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "buslineid",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "passengers",
                table: "cash_head");
        }
    }
}
