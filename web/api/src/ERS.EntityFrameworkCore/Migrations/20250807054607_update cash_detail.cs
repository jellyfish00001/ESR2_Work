using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updatecash_detail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "treataddress",
                table: "cash_detail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "Treat Address",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Treat  Address");

            migrationBuilder.AddColumn<decimal>(
                name: "tax_loss",
                table: "cash_detail",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "Tax Loss");

            migrationBuilder.AlterColumn<string>(
                name: "company",
                table: "bd_expense_senario",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldComment: "公司別");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tax_loss",
                table: "cash_detail");

            migrationBuilder.AlterColumn<string>(
                name: "treataddress",
                table: "cash_detail",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "Treat  Address",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "Treat Address");

            migrationBuilder.AlterColumn<string>(
                name: "company",
                table: "bd_expense_senario",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                comment: "公司別",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);
        }
    }
}
