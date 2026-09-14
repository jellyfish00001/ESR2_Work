using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addArsysAccount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ar_sys_account",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    acctcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "會計科目代碼"),
                    acctname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "會計科目名稱"),
                    seq = table.Column<int>(type: "integer", nullable: false, comment: "排序"),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "狀態"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "公司別"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_account", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ar_acctcode_idx",
                table: "ar_sys_account",
                column: "acctcode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_sys_account");
        }
    }
}
