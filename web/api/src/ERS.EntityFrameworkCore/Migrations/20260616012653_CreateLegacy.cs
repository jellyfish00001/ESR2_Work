using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class CreateLegacy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_invoice_folder_legacy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    invno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "發票號碼"),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "單據號碼"),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "發票歸屬人"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_invoice_folder_legacy", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "bd_invoice_folder_legacy_idx_invno_idx",
                table: "bd_invoice_folder_legacy",
                column: "invno");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_invoice_folder_legacy");
        }
    }
}
