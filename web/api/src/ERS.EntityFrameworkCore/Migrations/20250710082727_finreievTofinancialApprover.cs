using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class finreievTofinancialApprover : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
                name: "item",
                table: "finreview");

            migrationBuilder.DropColumn(
                name: "rv1",
                table: "finreview");

            migrationBuilder.DropColumn(
                name: "rv2",
                table: "finreview");

            migrationBuilder.DropColumn(
                name: "rv3",
                table: "finreview");

            migrationBuilder.RenameTable(
                name: "finreview",
                newName: "financial_approver");

            migrationBuilder.RenameColumn(
                name: "company_code",
                table: "financial_approver",
                newName: "approver_emplid");

            migrationBuilder.AlterColumn<string>(
                name: "plant",
                table: "financial_approver",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "category",
                table: "financial_approver",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 20,
                oldComment: "单据类型，0：报销预支；1：薪资请款");

            migrationBuilder.AddColumn<string>(
                name: "company_category",
                table: "financial_approver",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "step_name",
                table: "financial_approver",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_financial_approver",
                table: "financial_approver");

            migrationBuilder.DropColumn(
                name: "company_category",
                table: "financial_approver");

            migrationBuilder.DropColumn(
                name: "step_name",
                table: "financial_approver");

            migrationBuilder.RenameTable(
                name: "financial_approver",
                newName: "finreview");

            migrationBuilder.RenameColumn(
                name: "approver_emplid",
                table: "finreview",
                newName: "company_code");

            migrationBuilder.AlterColumn<string>(
                name: "plant",
                table: "finreview",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "category",
                table: "finreview",
                type: "integer",
                maxLength: 20,
                nullable: false,
                defaultValue: 0,
                comment: "单据类型，0：报销预支；1：薪资请款",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "item",
                table: "finreview",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "rv1",
                table: "finreview",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rv2",
                table: "finreview",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "rv3",
                table: "finreview",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_finreview",
                table: "finreview",
                column: "Id");
        }
    }
}
