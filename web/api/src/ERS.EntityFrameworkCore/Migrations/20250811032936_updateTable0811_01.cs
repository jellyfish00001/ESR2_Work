using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class updateTable0811_01 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "invoice_type_mapping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    invoice_type_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "我方發票類型代碼"),
                    external_system_id = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "他方系統ID"),
                    external_invoice_type_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "他方發票類型代碼"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoice_type_mapping", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "invoice_type_mapping_type_code_idx",
                table: "invoice_type_mapping",
                column: "invoice_type_code");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "invoice_type_mapping");
        }
    }
}
