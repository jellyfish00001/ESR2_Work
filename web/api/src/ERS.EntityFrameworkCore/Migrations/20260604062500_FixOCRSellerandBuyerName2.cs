using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class FixOCRSellerandBuyerName2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "sellername",
                table: "bd_invoice_folder",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "銷售方名稱",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "銷售方名稱");

            migrationBuilder.AlterColumn<string>(
                name: "buyername",
                table: "bd_invoice_folder",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                comment: "購貨方名稱",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true,
                oldComment: "購貨方名稱");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "sellername",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "銷售方名稱",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "銷售方名稱");

            migrationBuilder.AlterColumn<string>(
                name: "buyername",
                table: "bd_invoice_folder",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                comment: "購貨方名稱",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true,
                oldComment: "購貨方名稱");
        }
    }
}
