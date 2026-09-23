using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0310_1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "remarks",
                table: "bd_invoice_folder",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "摘要",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "備註");

            migrationBuilder.AlterColumn<string>(
                name: "remark",
                table: "bd_invoice_folder",
                type: "text",
                nullable: true,
                comment: "發票里的備註",
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true,
                oldComment: "備註");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "remarks",
                table: "bd_invoice_folder",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                comment: "備註",
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "摘要");

            migrationBuilder.AlterColumn<string>(
                name: "remark",
                table: "bd_invoice_folder",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                comment: "備註",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true,
                oldComment: "發票里的備註");
        }
    }
}
