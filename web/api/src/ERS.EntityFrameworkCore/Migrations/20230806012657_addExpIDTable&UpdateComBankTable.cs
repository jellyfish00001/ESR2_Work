using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addExpIDTableUpdateComBankTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bankAbbr",
                table: "combank");

            migrationBuilder.AlterColumn<string>(
                name: "banid",
                table: "combank",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "銀行名稱",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bank_abbr",
                table: "combank",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "銀行簡稱");

            migrationBuilder.CreateTable(
                name: "bd_exp_identification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    expcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "費用代碼"),
                    acctcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "會計科目代碼"),
                    companycode = table.Column<string>(type: "text", nullable: true, comment: "公司別代碼"),
                    bank = table.Column<string>(type: "text", nullable: true, comment: "銀行別 （付款方式現金：Cash）"),
                    identification = table.Column<string>(type: "text", nullable: true, comment: "入賬 identification"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_exp_identification", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_exp_identification");

            migrationBuilder.DropColumn(
                name: "bank_abbr",
                table: "combank");

            migrationBuilder.AlterColumn<string>(
                name: "banid",
                table: "combank",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "銀行名稱");

            migrationBuilder.AddColumn<string>(
                name: "bankAbbr",
                table: "combank",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                comment: "银行简称");
        }
    }
}
