using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class removeBankQrAndIcbcCurry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "currency",
                table: "ar_bank_stmt_qr");

            migrationBuilder.DropColumn(
                name: "currency",
                table: "ar_bank_stmt_icbc");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "currency",
                table: "ar_bank_stmt_qr",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "幣種");

            migrationBuilder.AddColumn<string>(
                name: "currency",
                table: "ar_bank_stmt_icbc",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                comment: "幣種");
        }
    }
}
