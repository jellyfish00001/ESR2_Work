using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addIndexFirst : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "rno_idx7",
                table: "invoice",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "emplid_idx1",
                table: "employee",
                column: "emplid");

            migrationBuilder.CreateIndex(
                name: "deptid_idx",
                table: "emp_org",
                column: "deptid");

            migrationBuilder.CreateIndex(
                name: "rno_idx6",
                table: "e_form_paper",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "company_idx",
                table: "company",
                column: "company");

            migrationBuilder.CreateIndex(
                name: "sysno_idx",
                table: "cash_paylist",
                column: "sysno");

            migrationBuilder.CreateIndex(
                name: "rno_idx5",
                table: "cash_head",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "rno_idx4",
                table: "cash_file",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "rno_idx3",
                table: "cash_detail_pst",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "rno_idx2",
                table: "cash_detail",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "carryno_idx1",
                table: "cash_carryhead",
                column: "carryno");

            migrationBuilder.CreateIndex(
                name: "carryno_idx",
                table: "cash_carrydetail",
                column: "carryno");

            migrationBuilder.CreateIndex(
                name: "rno_idx1",
                table: "cash_amount",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "emplid_idx",
                table: "cash_account",
                column: "emplid");

            migrationBuilder.CreateIndex(
                name: "company_expcode_idx",
                table: "bdexp",
                columns: new[] { "company", "expcode" });

            migrationBuilder.CreateIndex(
                name: "acctcode_idx",
                table: "bdaccount",
                column: "acctcode");

            migrationBuilder.CreateIndex(
                name: "invno_idx",
                table: "bd_invoice_folder",
                column: "invno");

            migrationBuilder.CreateIndex(
                name: "rno_idx",
                table: "bd_cash_return",
                column: "rno");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "rno_idx7",
                table: "invoice");

            migrationBuilder.DropIndex(
                name: "emplid_idx1",
                table: "employee");

            migrationBuilder.DropIndex(
                name: "deptid_idx",
                table: "emp_org");

            migrationBuilder.DropIndex(
                name: "rno_idx6",
                table: "e_form_paper");

            migrationBuilder.DropIndex(
                name: "company_idx",
                table: "company");

            migrationBuilder.DropIndex(
                name: "sysno_idx",
                table: "cash_paylist");

            migrationBuilder.DropIndex(
                name: "rno_idx5",
                table: "cash_head");

            migrationBuilder.DropIndex(
                name: "rno_idx4",
                table: "cash_file");

            migrationBuilder.DropIndex(
                name: "rno_idx3",
                table: "cash_detail_pst");

            migrationBuilder.DropIndex(
                name: "rno_idx2",
                table: "cash_detail");

            migrationBuilder.DropIndex(
                name: "carryno_idx1",
                table: "cash_carryhead");

            migrationBuilder.DropIndex(
                name: "carryno_idx",
                table: "cash_carrydetail");

            migrationBuilder.DropIndex(
                name: "rno_idx1",
                table: "cash_amount");

            migrationBuilder.DropIndex(
                name: "emplid_idx",
                table: "cash_account");

            migrationBuilder.DropIndex(
                name: "company_expcode_idx",
                table: "bdexp");

            migrationBuilder.DropIndex(
                name: "acctcode_idx",
                table: "bdaccount");

            migrationBuilder.DropIndex(
                name: "invno_idx",
                table: "bd_invoice_folder");

            migrationBuilder.DropIndex(
                name: "rno_idx",
                table: "bd_cash_return");
        }
    }
}
