using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class cashamount_forexactamt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "forexamount",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: false,
                comment: "外幣申請金額總計",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "外幣金額總計");

            migrationBuilder.AddColumn<decimal>(
                name: "forexactamt",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "外幣實際金額總計");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "forexactamt",
                table: "cash_amount");

            migrationBuilder.AlterColumn<decimal>(
                name: "forexamount",
                table: "cash_amount",
                type: "numeric(18,2)",
                nullable: false,
                comment: "外幣金額總計",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "外幣申請金額總計");
        }
    }
}
