using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_sys_barcode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ar_sys_barcode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false, comment: "員工代號"),
                    barcode_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "載具條碼／手機條碼"),
                    donate_indicator = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "捐贈標識 Y/N"),
                    charity_id = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false, comment: "愛心碼ID"),
                    print_indicator = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "打印標識 Y/N"),
                    reported_flag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "已申報標識 Y/N"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_barcode", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ar_sys_barcode_idx_emplid",
                table: "ar_sys_barcode",
                column: "emplid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_sys_barcode");
        }
    }
}
