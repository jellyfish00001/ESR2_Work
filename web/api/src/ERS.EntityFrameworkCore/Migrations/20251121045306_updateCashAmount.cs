using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashAmount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "forex",
                table: "cash_amount",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "外幣幣別");

            migrationBuilder.AddColumn<decimal>(
                name: "forexamount",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: true,
                defaultValue: 0m,
                comment: "外幣金額總計");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "forex",
                table: "cash_amount");

            migrationBuilder.DropColumn(
                name: "forexamount",
                table: "cash_amount");
        }
    }
}
