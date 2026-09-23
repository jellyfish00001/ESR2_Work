using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddTableCorporateRegistration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "corporate_registration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    unifiedNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "統一編號"),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "營業人名稱"),
                    usesInvoice = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "使用統一發票"),
                    updateTime = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "資料更新時間"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_corporate_registration", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "unifiedNo_idx",
                table: "corporate_registration",
                column: "unifiedNo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "corporate_registration");
        }
    }
}
