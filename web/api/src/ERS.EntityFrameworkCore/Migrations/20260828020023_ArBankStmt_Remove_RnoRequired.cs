using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ArBankStmt_Remove_RnoRequired : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "ar_bank_stmt_unified",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "單號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldComment: "單號");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "ar_bank_stmt_qr",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "單號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldComment: "單號");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "ar_bank_stmt_icbc",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "單號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldComment: "單號");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "ar_bank_stmt_ccb",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                comment: "單號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldComment: "單號");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "ar_bank_stmt_unified",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                comment: "單號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "單號");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "ar_bank_stmt_qr",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                comment: "單號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "單號");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "ar_bank_stmt_icbc",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                comment: "單號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "單號");

            migrationBuilder.AlterColumn<string>(
                name: "rno",
                table: "ar_bank_stmt_ccb",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                comment: "單號",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true,
                oldComment: "單號");
        }
    }
}
