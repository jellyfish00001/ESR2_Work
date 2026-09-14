using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class bdsitecompanychange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "rail_inv_type",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "發票字軌类型名稱",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "發票字軌的发票类型名稱");

            migrationBuilder.AlterColumn<string>(
                name: "company",
                table: "bd_company_site",
                type: "character varying(5)",
                maxLength: 5,
                nullable: false,
                comment: "公司",
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3,
                oldComment: "公司");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "rail_inv_type",
                table: "bd_invoice_type",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                comment: "發票字軌的发票类型名稱",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldComment: "發票字軌类型名稱");

            migrationBuilder.AlterColumn<string>(
                name: "company",
                table: "bd_company_site",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                comment: "公司",
                oldClrType: typeof(string),
                oldType: "character varying(5)",
                oldMaxLength: 5,
                oldComment: "公司");
        }
    }
}
