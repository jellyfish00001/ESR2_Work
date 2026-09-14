using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updatebd_company_categoryindex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "company_category_idx",
                table: "bd_company_category");

            migrationBuilder.CreateIndex(
                name: "bd_company_category_idx",
                table: "bd_company_category",
                column: "company_category");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "bd_company_category_idx",
                table: "bd_company_category");

            migrationBuilder.CreateIndex(
                name: "company_category_idx",
                table: "bd_company_category",
                column: "company");
        }
    }
}
