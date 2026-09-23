using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CashDetailCloumn_tariff : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "taxbaseamount",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅金本未幣",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "TAX BASE AMOUNT(稅基)");

            migrationBuilder.AddColumn<decimal>(
                name: "basetariffamount",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "本位幣稅基");

            migrationBuilder.AddColumn<decimal>(
                name: "tariffamount",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅基");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "basetariffamount",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "tariffamount",
                table: "cash_detail");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxbaseamount",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "TAX BASE AMOUNT(稅基)",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "稅金本未幣");
        }
    }
}
