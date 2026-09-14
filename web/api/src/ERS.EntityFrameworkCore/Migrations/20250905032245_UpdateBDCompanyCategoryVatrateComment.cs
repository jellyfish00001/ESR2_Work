using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class UpdateBDCompanyCategoryVatrateComment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "vatrate",
                table: "bd_company_category",
                type: "numeric",
                nullable: true,
                comment: "增值税率/TW营业税",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true,
                oldComment: "增值税率");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "vatrate",
                table: "bd_company_category",
                type: "numeric",
                nullable: true,
                comment: "增值税率",
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true,
                oldComment: "增值税率/TW营业税");
        }
    }
}
