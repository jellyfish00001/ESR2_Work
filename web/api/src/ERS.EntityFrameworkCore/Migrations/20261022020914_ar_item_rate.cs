using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_item_rate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "tax_rate",
                table: "ar_sys_payment_item",
                type: "numeric(15,2)",
                nullable: true,
                comment: "稅率");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "ar_payment_detail",
                type: "numeric(15,2)",
                nullable: true,
                comment: "繳款金額",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldNullable: true,
                oldComment: "未稅金額");

            migrationBuilder.AlterColumn<int>(
                name: "item",
                table: "ar_cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "所屬入賬頭內分錄流水號",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "項目序號");

            migrationBuilder.AlterColumn<int>(
                name: "carritem",
                table: "ar_cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "區分不同 ar_payment_detail",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "入賬項目");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tax_rate",
                table: "ar_sys_payment_item");

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "ar_payment_detail",
                type: "numeric(15,2)",
                nullable: true,
                comment: "未稅金額",
                oldClrType: typeof(decimal),
                oldType: "numeric(15,2)",
                oldNullable: true,
                oldComment: "繳款金額");

            migrationBuilder.AlterColumn<int>(
                name: "item",
                table: "ar_cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "項目序號",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "所屬入賬頭內分錄流水號");

            migrationBuilder.AlterColumn<int>(
                name: "carritem",
                table: "ar_cash_carrydetail",
                type: "integer",
                nullable: false,
                comment: "入賬項目",
                oldClrType: typeof(int),
                oldType: "integer",
                oldComment: "區分不同 ar_payment_detail");
        }
    }
}
