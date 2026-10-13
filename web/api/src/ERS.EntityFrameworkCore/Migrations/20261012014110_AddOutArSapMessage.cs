using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class AddOutArSapMessage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "outsap_ers_ar_post_message",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    zmesgid = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false, comment: "每送一次到SAP產生一個唯一的號碼"),
                    zzstatus = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "数据状态S:success,E:Error"),
                    sendflag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: " Not sent X Sent"),
                    zsource = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "固定ERS"),
                    belnr = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    xblnr = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true, comment: "發票號碼"),
                    zmes = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    zfield = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    bukrs = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    zsite = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    zfieldval = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    zzcrdt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    zzcrtm = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    sedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    setim = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    buzei = table.Column<decimal>(type: "numeric", maxLength: 3, nullable: false, comment: "同一個message id 用流水號編碼"),
                    zline = table.Column<decimal>(type: "numeric", maxLength: 3, nullable: false, comment: "當檢查立帳資料有錯誤, 系統會記錄沒每一條error message, 這個欄位是Error message的行數."),
                    gjahr = table.Column<decimal>(type: "numeric", maxLength: 4, nullable: true),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "该数据是否被处理过Y/N"),
                    rno = table.Column<string>(type: "text", nullable: true),
                    accountId = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "入帐会计"),
                    reference = table.Column<string>(type: "text", nullable: true, comment: "發票/單據 號碼"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_outsap_ers_ar_post_message", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "out_ar_zmesgid_idx",
                table: "outsap_ers_ar_post_message",
                column: "zmesgid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "outsap_ers_ar_post_message");
        }
    }
}
