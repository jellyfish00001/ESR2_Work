using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class sub_vcf_customer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_sys_account");

            migrationBuilder.DropTable(
                name: "ar_sys_barcode");

            migrationBuilder.DropTable(
                name: "ar_sys_charity");

            migrationBuilder.DropTable(
                name: "ar_sys_payment_item");

            migrationBuilder.DropTable(
                name: "ar_sys_payment_type");

            migrationBuilder.DropIndex(
                name: "ar_sys_vcf_customer_idx_uk",
                table: "ar_sys_vcf_customer");

            migrationBuilder.DropColumn(
                name: "company",
                table: "ar_sys_vcf_customer");

            migrationBuilder.CreateTable(
                name: "sub_vcf_customer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    acct_group = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "帳戶群組"),
                    city = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true, comment: "城市"),
                    corp_group = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "企業集團"),
                    country_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "國家代碼"),
                    cty_key = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true, comment: "國家"),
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
                    lang_key = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true, comment: "語言"),
                    last_update = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "最後更新時間"),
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
                    vendor_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "供應商代碼"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sub_vcf_customer");

            migrationBuilder.DropIndex(
                name: "ar_sys_vcf_customer_idx_code",
                table: "ar_sys_vcf_customer");

            migrationBuilder.AddColumn<string>(
                name: "company",
                table: "ar_sys_vcf_customer",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ar_sys_account",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    acctcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "會計科目代碼"),
                    acctname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "會計科目名稱"),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "公司別"),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    seq = table.Column<int>(type: "integer", nullable: false, comment: "排序"),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "狀態")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_account", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_sys_barcode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    barcode_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "載具條碼／手機條碼"),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    charity_id = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false, comment: "愛心碼ID"),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    donate_indicator = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "捐贈標識 Y/N"),
                    emplid = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false, comment: "員工代號"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    print_indicator = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "打印標識 Y/N"),
                    reported_flag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "已申報標識 Y/N")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_barcode", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_sys_charity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    charity_id = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false, comment: "愛心捐贈碼ID"),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    descr = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "慈善機構名稱"),
                    effdt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "生效日期"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "狀態 A=有效 / I=無效")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_charity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_sys_payment_item",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    comments = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "備註（填單提示）"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cost_center = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "成本中心"),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    customer_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "客戶代碼"),
                    finance1_pic = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, comment: "財務1工號"),
                    finance2_pic = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, comment: "財務2工號"),
                    gl_account = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "會計科目"),
                    invoice_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "發票品名"),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    isdisable = table.Column<bool>(type: "boolean", nullable: false, comment: "是否失效"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    payment_subject = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款事項"),
                    payment_subject_module = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, comment: "維護事項客製模組：繳款事項在繳款單套用哪種額外的輸入項"),
                    payment_type_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款類別代碼"),
                    person_in_charge = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, comment: "承辦人工號"),
                    profit_center = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "利潤中心"),
                    sop_filename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "SOP檔案原始名稱"),
                    sop_path = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "SOP檔案 MinIO 存放路徑"),
                    tax_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "稅碼"),
                    tax_gl_account = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "稅金科目")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_payment_item", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_sys_payment_type",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    payment_type_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款類別代碼"),
                    payment_type_description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "繳款類別描述"),
                    payment_type_name_cz = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "繳款類別名稱-捷克語"),
                    payment_type_name_en = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false, comment: "繳款類別名稱-英語"),
                    payment_type_name_es = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "繳款類別名稱-西班牙語"),
                    payment_type_name_vn = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "繳款類別名稱-越南語"),
                    payment_type_name_zhcn = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false, comment: "繳款類別名稱-簡體中文"),
                    payment_type_name_zhtw = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false, comment: "繳款類別名稱-繁體中文")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_payment_type", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ar_sys_vcf_customer_idx_uk",
                table: "ar_sys_vcf_customer",
                columns: new[] { "company", "customer_code" });

            migrationBuilder.CreateIndex(
                name: "ar_acctcode_idx",
                table: "ar_sys_account",
                column: "acctcode");

            migrationBuilder.CreateIndex(
                name: "ar_sys_barcode_idx_emplid",
                table: "ar_sys_barcode",
                column: "emplid");

            migrationBuilder.CreateIndex(
                name: "ar_sys_charity_idx_charity_id",
                table: "ar_sys_charity",
                column: "charity_id");

            migrationBuilder.CreateIndex(
                name: "ar_sys_payment_item_idx_uk",
                table: "ar_sys_payment_item",
                columns: new[] { "company", "payment_type_code", "payment_subject" });

            migrationBuilder.CreateIndex(
                name: "ar_sys_payment_type_idx_code",
                table: "ar_sys_payment_type",
                column: "payment_type_code");
        }
    }
}
