using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifyinvoicecategorylength : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invoicecategory",
                table: "bdexp",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "發票類型",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "發票類型");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "invoicecategory",
                table: "bdexp",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "發票類型",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "發票類型");
        }
    }
}
