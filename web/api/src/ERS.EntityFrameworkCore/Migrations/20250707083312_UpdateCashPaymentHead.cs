using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateCashPaymentHead : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "seq",
                table: "cash_payment_head");

            migrationBuilder.AddColumn<int>(
                name: "sysitem",
                table: "cash_payment_head",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                comment: "sysitem");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "sysitem",
                table: "cash_payment_head");

            migrationBuilder.AddColumn<string>(
                name: "seq",
                table: "cash_payment_head",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                comment: "seq");
        }
    }
}
