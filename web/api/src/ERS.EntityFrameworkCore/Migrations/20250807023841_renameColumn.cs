using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class renameColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "company_category",
                table: "financial_approver");

            migrationBuilder.RenameColumn(
                name: "companysap",
                table: "cash_head",
                newName: "company_sap");

            migrationBuilder.RenameColumn(
                name: "companycode",
                table: "cash_detail",
                newName: "company_code");

            migrationBuilder.RenameColumn(
                name: "companysap",
                table: "cash_carryhead",
                newName: "company_sap");

            migrationBuilder.RenameColumn(
                name: "companycode",
                table: "cash_carryhead",
                newName: "company_code");

            migrationBuilder.RenameColumn(
                name: "companysap",
                table: "cash_carrydetail",
                newName: "company_sap");

            migrationBuilder.RenameColumn(
                name: "companycategory",
                table: "bd_expense_senario",
                newName: "company");

            migrationBuilder.RenameColumn(
                name: "companycode",
                table: "bd_exp_identification",
                newName: "company_code");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "company_sap",
                table: "cash_head",
                newName: "companysap");

            migrationBuilder.RenameColumn(
                name: "company_code",
                table: "cash_detail",
                newName: "companycode");

            migrationBuilder.RenameColumn(
                name: "company_sap",
                table: "cash_carryhead",
                newName: "companysap");

            migrationBuilder.RenameColumn(
                name: "company_code",
                table: "cash_carryhead",
                newName: "companycode");

            migrationBuilder.RenameColumn(
                name: "company_sap",
                table: "cash_carrydetail",
                newName: "companysap");

            migrationBuilder.RenameColumn(
                name: "company",
                table: "bd_expense_senario",
                newName: "companycategory");

            migrationBuilder.RenameColumn(
                name: "company_code",
                table: "bd_exp_identification",
                newName: "companycode");

            migrationBuilder.AddColumn<string>(
                name: "company_category",
                table: "financial_approver",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);
        }
    }
}
