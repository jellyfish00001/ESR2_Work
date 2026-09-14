using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCashPaylistToCashPaymentDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_paylist",
                table: "cash_paylist");

            migrationBuilder.RenameTable(
                name: "cash_paylist",
                newName: "cash_payment_detail");

            migrationBuilder.AddPrimaryKey(
                name: "PK_cash_payment_detail",
                table: "cash_payment_detail",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_cash_payment_detail",
                table: "cash_payment_detail");

            migrationBuilder.RenameTable(
                name: "cash_payment_detail",
                newName: "cash_paylist");

            migrationBuilder.AddPrimaryKey(
                name: "PK_cash_paylist",
                table: "cash_paylist",
                column: "Id");
        }
    }
}
