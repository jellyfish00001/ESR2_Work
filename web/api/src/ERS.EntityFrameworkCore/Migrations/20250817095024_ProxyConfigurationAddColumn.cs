using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ApprovalProxyAddColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "proxy_name",
                table: "proxy_configuration",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "代理人姓名");

            migrationBuilder.AddColumn<string>(
                name: "reques_name",
                table: "proxy_configuration",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "被代理人姓名");

            migrationBuilder.AlterColumn<decimal>(
                name: "income_tax_rate",
                table: "bd_company_category",
                type: "numeric",
                nullable: true,
                comment: "所得税税率/税损计算税率",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true,
                oldComment: "所得税税率");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "proxy_name",
                table: "proxy_configuration");

            migrationBuilder.DropColumn(
                name: "reques_name",
                table: "proxy_configuration");

            migrationBuilder.AlterColumn<decimal>(
                name: "income_tax_rate",
                table: "bd_company_category",
                type: "numeric",
                nullable: true,
                comment: "所得税税率",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true,
                oldComment: "所得税税率/税损计算税率");
        }
    }
}
