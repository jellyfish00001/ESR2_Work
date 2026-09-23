using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ArPayFile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ar_payment_file",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "繳款單號，FK → ar_payment_head.rno"),
                    seq = table.Column<int>(type: "integer", nullable: false, comment: "附件順序號"),
                    item = table.Column<int>(type: "integer", nullable: false, comment: "項目行序號"),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "附件分類"),
                    filetype = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "文件類型，如 pdf/jpg/png"),
                    path = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "文件路徑"),
                    filename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "原始文件名"),
                    tofn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "轉換後文件名／存儲文件名"),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "狀態 A=有效 / I=無效"),
                    ishead = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "是否 Head 附件 Y/N"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_payment_file", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ar_payment_file_rno_idx",
                table: "ar_payment_file",
                column: "rno");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_payment_file");
        }
    }
}
