using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updatedetail2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "datediffreason",
                table: "cash_detail",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "时间差异原因");

            migrationBuilder.AddColumn<decimal>(
                name: "paymentexpense",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: true,
                comment: "实际报销");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "datediffreason",
                table: "cash_detail");

            migrationBuilder.DropColumn(
                name: "paymentexpense",
                table: "cash_detail");
        }
    }
}
