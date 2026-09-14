using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddColumnCashHeadPaymentWayAdvanceStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "advance_status",
                table: "cash_head",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "预支金状态");

            migrationBuilder.AddColumn<string>(
                name: "payment_way",
                table: "cash_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "付款方式");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "advance_status",
                table: "cash_head");

            migrationBuilder.DropColumn(
                name: "payment_way",
                table: "cash_head");
        }
    }
}
