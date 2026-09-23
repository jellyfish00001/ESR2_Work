using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateUberMonthlyStatusDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "uber_monthly_status_detail",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "乘客Email",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "乘客Email");

            migrationBuilder.AlterColumn<decimal>(
                name: "Month_TransactionAmountInHomeCurrency",
                table: "uber_monthly_status_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "月結 交易金額（本位幣）",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "月結 交易金額（本位幣）");

            migrationBuilder.AlterColumn<decimal>(
                name: "Day_TransactionAmountInHomeCurrency",
                table: "uber_monthly_status_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "日結 交易金額（本位幣）",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldComment: "日結 交易金額（本位幣）");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "uber_monthly_status_detail",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "乘客Email",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "乘客Email");

            migrationBuilder.AlterColumn<decimal>(
                name: "Month_TransactionAmountInHomeCurrency",
                table: "uber_monthly_status_detail",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "月結 交易金額（本位幣）",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "月結 交易金額（本位幣）");

            migrationBuilder.AlterColumn<decimal>(
                name: "Day_TransactionAmountInHomeCurrency",
                table: "uber_monthly_status_detail",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "日結 交易金額（本位幣）",
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true,
                oldComment: "日結 交易金額（本位幣）");
        }
    }
}
