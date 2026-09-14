using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "vatrate",
                table: "bd_company_category",
                type: "numeric",
                nullable: true,
                comment: "增值税率",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldComment: "增值税率");

            migrationBuilder.AlterColumn<decimal>(
                name: "income_tax_rate",
                table: "bd_company_category",
                type: "numeric",
                nullable: true,
                comment: "所得税税率",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldComment: "所得税税率");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "vatrate",
                table: "bd_company_category",
                type: "numeric",
                nullable: false,
                defaultValue: 0m,
                comment: "增值税率",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true,
                oldComment: "增值税率");

            migrationBuilder.AlterColumn<decimal>(
                name: "income_tax_rate",
                table: "bd_company_category",
                type: "numeric",
                nullable: false,
                defaultValue: 0m,
                comment: "所得税税率",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true,
                oldComment: "所得税税率");
        }
    }
}
