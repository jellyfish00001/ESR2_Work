using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddCashAmount_taxloss : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "currency",
                table: "cash_amount",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "幣別",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: false,
                comment: "請款總計",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "actamt",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: false,
                comment: "實際總計",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "tax_loss",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "稅損");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tax_loss",
                table: "cash_amount");

            migrationBuilder.AlterColumn<string>(
                name: "currency",
                table: "cash_amount",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "幣別");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "請款總計");

            migrationBuilder.AlterColumn<decimal>(
                name: "actamt",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "實際總計");
        }
    }
}
