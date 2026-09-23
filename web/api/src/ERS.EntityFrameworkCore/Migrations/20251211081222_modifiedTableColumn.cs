using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class modifiedTableColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cash_account");

            migrationBuilder.DropPrimaryKey(
                name: "PK_bd_vender_code",
                table: "bd_vender_code");

            migrationBuilder.RenameTable(
                name: "bd_vender_code",
                newName: "bd_bank_code");

            migrationBuilder.RenameColumn(
                name: "vendercode",
                table: "bd_bank_code",
                newName: "code");

            migrationBuilder.RenameColumn(
                name: "banid",
                table: "bd_bank_code",
                newName: "name");

            migrationBuilder.AddPrimaryKey(
                name: "PK_bd_bank_code",
                table: "bd_bank_code",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_bd_bank_code",
                table: "bd_bank_code");

            migrationBuilder.RenameTable(
                name: "bd_bank_code",
                newName: "bd_vender_code");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "bd_vender_code",
                newName: "banid");

            migrationBuilder.RenameColumn(
                name: "code",
                table: "bd_vender_code",
                newName: "vendercode");

            migrationBuilder.AddPrimaryKey(
                name: "PK_bd_vender_code",
                table: "bd_vender_code",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "cash_account",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    account = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    accountname = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: true, comment: "户名"),
                    bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    effdt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    udate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    uuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_account", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "emplid_idx",
                table: "cash_account",
                column: "emplid");
        }
    }
}
