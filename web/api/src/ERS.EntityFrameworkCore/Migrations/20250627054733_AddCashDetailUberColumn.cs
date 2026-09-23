using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashDetailUberColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "destination",
                table: "cash_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "终点");

            migrationBuilder.AddColumn<string>(
                name: "origin",
                table: "cash_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "起点");

            migrationBuilder.AddColumn<string>(
                name: "passenger",
                table: "cash_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "乘车人");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "destination",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "origin",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "passenger",
                table: "cash_detail");
        }
    }
}
