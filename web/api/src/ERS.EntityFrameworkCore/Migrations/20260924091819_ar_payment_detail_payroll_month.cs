using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_payment_detail_payroll_month : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "payroll_month",
                table: "ar_payment_detail",
                type: "character varying(6)",
                maxLength: 6,
                nullable: true,
                comment: "薪資歸屬年月，繳款類別=薪資繳回以 SA 分錄入帳");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "payroll_month",
                table: "ar_payment_detail");
        }
    }
}
