using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddColumnToCashDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "agentemplid",
                table: "cash_detail",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "承辦人工號");

            migrationBuilder.AddColumn<string>(
                name: "billnoandsummary",
                table: "cash_detail",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "提單號碼/費用摘要");

            migrationBuilder.AddColumn<decimal>(
                name: "importtax",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "進口稅/其他費用");

            migrationBuilder.AddColumn<decimal>(
                name: "totaltaxandfee",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅費合計");

            migrationBuilder.AddColumn<decimal>(
                name: "tradepromotionfee",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "推貿費");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "agentemplid",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "billnoandsummary",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "importtax",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "totaltaxandfee",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "tradepromotionfee",
                table: "cash_detail");
        }
    }
}
