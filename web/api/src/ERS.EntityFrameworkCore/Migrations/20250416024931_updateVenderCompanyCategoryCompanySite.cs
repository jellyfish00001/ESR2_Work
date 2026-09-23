using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateVenderCompanyCategoryCompanySite : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "venderName",
                table: "bd_vender",
                newName: "vender_name");

            migrationBuilder.RenameColumn(
                name: "venderCode",
                table: "bd_vender",
                newName: "vender_code");

            migrationBuilder.RenameColumn(
                name: "unifyCode",
                table: "bd_vender",
                newName: "unify_code");

            migrationBuilder.RenameIndex(
                name: "unifyCode_idx",
                table: "bd_vender",
                newName: "bd_vender_idx_unifyCode");

            migrationBuilder.RenameIndex(
                name: "companyCategory_idx1",
                table: "bd_company_site",
                newName: "bd_company_site_idx_companyCategory");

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

            migrationBuilder.RenameIndex(
                name: "companyCategory_idx",
                table: "bd_company_category",
                newName: "bd_company_category_idx_companyCategory");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "vender_name",
                table: "bd_vender",
                newName: "venderName");

            migrationBuilder.RenameColumn(
                name: "vender_code",
                table: "bd_vender",
                newName: "venderCode");

            migrationBuilder.RenameColumn(
                name: "unify_code",
                table: "bd_vender",
                newName: "unifyCode");

            migrationBuilder.RenameIndex(
                name: "bd_vender_idx_unifyCode",
                table: "bd_vender",
                newName: "unifyCode_idx");

            migrationBuilder.RenameIndex(
                name: "bd_company_site_idx_companyCategory",
                table: "bd_company_site",
                newName: "companyCategory_idx1");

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

            migrationBuilder.RenameIndex(
                name: "bd_company_category_idx_companyCategory",
                table: "bd_company_category",
                newName: "companyCategory_idx");
        }
    }
}
