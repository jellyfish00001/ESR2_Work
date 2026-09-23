using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class addBDInvoiceFolderTableAndBDInvoiceTypeTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bd_invoice_folder",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    buyername = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "購貨方名稱"),
                    sellername = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "銷售方名稱"),
                    buyertaxid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "購買方稅號"),
                    sellertaxid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "銷售方稅號"),
                    invno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票號碼"),
                    invcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票代碼"),
                    invtype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票類型"),
                    invdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "發票日期"),
                    untaxamount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "不含稅金額"),
                    taxamount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "稅額"),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "含稅總金額"),
                    verifytype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票核驗狀態"),
                    paytype = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票請款狀態"),
                    abnormalreason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "異常原因"),
                    remark = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "備註"),
                    filepath = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "發票路徑"),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isfill = table.Column<bool>(type: "boolean", nullable: false, comment: "是否填補發票信息"),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "發票歸屬人"),
                    uploadmethod = table.Column<int>(type: "integer", nullable: false, comment: "1.全電票 2.鏈接 3.上傳檔案 4.手動輸入"),
                    docno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "付款清單號"),
                    postingdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "付款時間"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_invoice_folder", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "bd_invoice_type",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    invcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    invtype = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bd_invoice_type", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bd_invoice_folder");

            migrationBuilder.DropTable(
                name: "bd_invoice_type");
        }
    }
}
