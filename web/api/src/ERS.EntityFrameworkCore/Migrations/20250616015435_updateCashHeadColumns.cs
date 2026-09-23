using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashHeadColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "deduction_amount",
                table: "cash_head",
                type: "numeric(18,2)",
                nullable: true,
                comment: "扣減金額(個人承擔稅金金額)");

            migrationBuilder.AddColumn<decimal>(
                name: "request_amount",
                table: "cash_head",
                type: "numeric(18,2)",
                nullable: true,
                comment: "申請總計金額");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "deduction_amount",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "request_amount",
                table: "cash_head");
        }
    }
}
