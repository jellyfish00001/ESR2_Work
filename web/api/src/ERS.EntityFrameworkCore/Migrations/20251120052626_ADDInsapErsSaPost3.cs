using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ADDInsapErsSaPost3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "insap_ers_sa_post",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    zsource = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "固定ERS"),
                    bukrs = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false, comment: "company_sap"),
                    zzimpn = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false, comment: "rno"),
                    zgroup = table.Column<decimal>(type: "numeric", maxLength: 2, nullable: false, comment: "zgroup默认1"),
                    bldat = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "docdate：Document Date"),
                    budat = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "postdate抛送时间"),
                    blart = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true, comment: "doc Type"),
                    waers = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true, comment: "basecurr货币"),
                    kursf = table.Column<decimal>(type: "numeric(9,5)", nullable: true, comment: "汇率"),
                    xblnr = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true, comment: "Reference"),
                    bktxt = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true, comment: "Document Header Text： Rno"),
                    buzei = table.Column<decimal>(type: "numeric", nullable: false, comment: "Item No."),
                    bschl = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true, comment: "Posting Key"),
                    hkont = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "Account会计科目"),
                    wrbtr = table.Column<decimal>(type: "numeric(23,2)", nullable: true, comment: "Document Amount"),
                    dmbtr = table.Column<decimal>(type: "numeric(23,2)", nullable: true, comment: "Local Amount"),
                    kostl = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "Cost Center"),
                    prctr = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "Profit Center：proficenter1"),
                    zuonr = table.Column<string>(type: "character varying(18)", maxLength: 18, nullable: true, comment: "Assignment"),
                    mwskz = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true, comment: "Tax Code"),
                    sgtxt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Item Text"),
                    aufnr = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "Order Number"),
                    kunre = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "Customer Code"),
                    werks = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "Plant"),
                    ww010 = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "Bussiness Type"),
                    xref1 = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "参考1"),
                    xref2 = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "参考2"),
                    xref3 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "参考3"),
                    zusrid = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true, comment: "負責財務的工號"),
                    ztotal = table.Column<decimal>(type: "numeric", nullable: false, comment: "Detail的总数"),
                    zidat = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "抛送日期"),
                    zitim = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "抛送时间"),
                    zrdat = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true, comment: "Return Date"),
                    zrtim = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "Return Time"),
                    zstat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "状态S/E"),
                    zflag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    belnr = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "Document Number"),
                    zmesg = table.Column<string>(type: "character varying(220)", maxLength: 220, nullable: true, comment: "消息"),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "该数据是否被处理过Y/N"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insap_ers_sa_post", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "insap_ers_sa_post");
        }
    }
}
