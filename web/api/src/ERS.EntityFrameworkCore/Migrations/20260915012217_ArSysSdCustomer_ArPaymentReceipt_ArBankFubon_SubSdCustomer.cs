using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ArSysSdCustomer_ArPaymentReceipt_ArBankFubon_SubSdCustomer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_sys_vcf_customer");

            migrationBuilder.DropTable(
                name: "sub_vcf_customer");

            migrationBuilder.DropColumn(
                name: "deptid",
                table: "pub_airflow_barcode");

            migrationBuilder.DropColumn(
                name: "name",
                table: "pub_airflow_barcode");

            migrationBuilder.AlterColumn<string>(
                name: "icbc_order_no",
                table: "ar_bank_stmt_qr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "工行訂單號／個人支付編碼",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "工行訂單號");

            migrationBuilder.CreateTable(
                name: "ar_bank_fubon",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false, comment: "FTP檔名"),
                    txn_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "交易時間"),
                    bank_account = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "虛擬帳號"),
                    amount = table.Column<decimal>(type: "numeric(13,2)", nullable: false, comment: "入賬金額"),
                    ar_payment_detail = table.Column<Guid>(type: "uuid", nullable: true, comment: "對應 detail，比對成功後才會壓上，初始為 null"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_bank_fubon", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_payment_receipt",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "繳款單號，FK → ar_payment_head.rno"),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "附件分類"),
                    filetype = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "文件類型，如 pdf/jpg/png"),
                    path = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "文件路徑"),
                    filename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "原始文件名"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_payment_receipt", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_sys_sd_customer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "客戶代碼"),
                    customer_name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶名稱"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_sd_customer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sub_sd_customer",
                columns: table => new
                {
                    KUNNR = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "客戶代碼"),
                    NAME1 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶名稱"),
                    KTOKD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "account group")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sub_sd_customer", x => x.KUNNR);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_fubon_bank_account",
                table: "ar_bank_fubon",
                column: "bank_account");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_fubon_txn_time",
                table: "ar_bank_fubon",
                column: "txn_time");

            migrationBuilder.CreateIndex(
                name: "ar_payment_receipt_rno_idx",
                table: "ar_payment_receipt",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "ar_sys_sd_customer_idx_code",
                table: "ar_sys_sd_customer",
                column: "customer_code");

            migrationBuilder.CreateIndex(
                name: "sub_sd_customer_idx_kunnr",
                table: "sub_sd_customer",
                column: "KUNNR");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_bank_fubon");

            migrationBuilder.DropTable(
                name: "ar_payment_receipt");

            migrationBuilder.DropTable(
                name: "ar_sys_sd_customer");

            migrationBuilder.DropTable(
                name: "sub_sd_customer");

            migrationBuilder.AddColumn<string>(
                name: "deptid",
                table: "pub_airflow_barcode",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                comment: "部門代號");

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "pub_airflow_barcode",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                comment: "員工姓名");

            migrationBuilder.AlterColumn<string>(
                name: "icbc_order_no",
                table: "ar_bank_stmt_qr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                comment: "工行訂單號",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true,
                oldComment: "工行訂單號／個人支付編碼");

            migrationBuilder.CreateTable(
                name: "ar_sys_vcf_customer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    customer_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "客戶代碼"),
                    customer_name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶名稱"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_vcf_customer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sub_vcf_customer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    acct_group = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "帳戶群組"),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    city = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "城市"),
                    corp_group = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "企業集團"),
                    country_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "國家代碼"),
                    cty_key = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "國家"),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    customer_add1 = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true, comment: "客戶地址1"),
                    customer_add2 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶地址2"),
                    customer_add3 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶地址3"),
                    customer_add4 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶地址4"),
                    customer_add5 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶地址5"),
                    customer_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "客戶代碼"),
                    customer_name1 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶名稱1"),
                    customer_name2 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶名稱2"),
                    customer_name3 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶名稱3"),
                    customer_name4 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "客戶名稱4"),
                    e_invoice_type = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "電子發票類型"),
                    email = table.Column<string>(type: "character varying(241)", maxLength: 241, nullable: true, comment: "電子信箱"),
                    house_number = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "門牌號碼"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    lang_key = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true, comment: "語言"),
                    last_update = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "最後更新時間"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    phone1 = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "電話1"),
                    phone2 = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "電話2"),
                    post_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "郵遞區號"),
                    pre_customer_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "預客戶代碼"),
                    region = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "區域"),
                    search_term1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "搜尋詞1"),
                    search_term2 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "搜尋詞2"),
                    time_zone = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "時區"),
                    trade_partner = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true, comment: "貿易夥伴"),
                    undeliverable = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "無法投遞標記"),
                    vat_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "增值稅號碼"),
                    vendor_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "供應商代碼")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sub_vcf_customer", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ar_sys_vcf_customer_idx_code",
                table: "ar_sys_vcf_customer",
                column: "customer_code");

            migrationBuilder.CreateIndex(
                name: "sub_vcf_customer_idx_code",
                table: "sub_vcf_customer",
                column: "customer_code");
        }
    }
}
