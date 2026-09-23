using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashcarrydetail_Column_ExclusiveTaxAmt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "exclusiveTaxAmt",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "不含稅金額");

            migrationBuilder.AddColumn<decimal>(
                name: "exclusiveTaxBaseAmt",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "不含稅金額本位幣");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "exclusiveTaxAmt",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "exclusiveTaxBaseAmt",
                table: "cash_detail");
        }
    }
}
