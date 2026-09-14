using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CashDetailCloumn_Change : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "basetariffamount",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "tariffamount",
                table: "cash_detail");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxexpense",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅金",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "Taxexpense");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxbaseamount",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅基",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "稅金本未幣");

            migrationBuilder.AddColumn<decimal>(
                name: "taxbasebaseamount",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅基本未幣");

            migrationBuilder.AddColumn<decimal>(
                name: "taxexpensebaseamount",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅金本位幣");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "taxbasebaseamount",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "taxexpensebaseamount",
                table: "cash_detail");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxexpense",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "Taxexpense",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "稅金");

            migrationBuilder.AlterColumn<decimal>(
                name: "taxbaseamount",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "稅金本未幣",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "稅基");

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
    }
}
