using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateCompanyCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Vatrate",
                table: "bd_company_category",
                newName: "vatrate");

            migrationBuilder.RenameColumn(
                name: "Stwit",
                table: "bd_company_category",
                newName: "stwit");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "bd_company_category",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Area",
                table: "bd_company_category",
                newName: "area");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "vatrate",
                table: "bd_company_category",
                newName: "Vatrate");

            migrationBuilder.RenameColumn(
                name: "stwit",
                table: "bd_company_category",
                newName: "Stwit");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "bd_company_category",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "area",
                table: "bd_company_category",
                newName: "Area");
        }
    }
}
