using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class pub_airflow_barcode : Migration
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

            migrationBuilder.CreateTable(
                name: "ar_sys_charity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    charity_id = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false, comment: "愛心捐贈碼ID"),
                    effdt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "生效日期"),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "狀態 A=有效 / I=無效"),
                    descr = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "慈善機構名稱"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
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
                    payment_type_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款類別代碼"),
                    payment_subject = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款事項"),
                    payment_subject_module = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, comment: "維護事項客製模組：繳款事項在繳款單套用哪種額外的輸入項"),
                    customer_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "客戶代碼"),
                    invoice_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "發票品名"),
                    gl_account = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "會計科目"),
                    tax_gl_account = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "稅金科目"),
                    tax_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "稅碼"),
                    finance1_pic = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, comment: "財務1工號"),
                    finance2_pic = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, comment: "財務2工號"),
                    person_in_charge = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, comment: "承辦人工號"),
                    comments = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "備註（填單提示）"),
                    isdisable = table.Column<bool>(type: "boolean", nullable: false, comment: "是否失效"),
                    cost_center = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "成本中心"),
                    profit_center = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "利潤中心"),
                    sop_path = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "SOP檔案 MinIO 存放路徑"),
                    sop_filename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "SOP檔案原始名稱"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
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
                    payment_type_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款類別代碼"),
                    payment_type_name_zhcn = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false, comment: "繳款類別名稱-簡體中文"),
                    payment_type_name_zhtw = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false, comment: "繳款類別名稱-繁體中文"),
                    payment_type_name_en = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false, comment: "繳款類別名稱-英語"),
                    payment_type_name_vn = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "繳款類別名稱-越南語"),
                    payment_type_name_es = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "繳款類別名稱-西班牙語"),
                    payment_type_name_cz = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "繳款類別名稱-捷克語"),
                    payment_type_description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "繳款類別描述"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_payment_type", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pub_airflow_barcode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "員工代號（來自 ar_sys_barcode.emplid）"),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "員工姓名"),
                    deptid = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "部門代號"),
                    barcodeid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "載具條碼（來自 ar_sys_barcode.barcode_id）"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pub_airflow_barcode", x => x.Id);
                });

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

            migrationBuilder.CreateIndex(
                name: "pub_airflow_barcode_idx_emplid",
                table: "pub_airflow_barcode",
                column: "emplid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_sys_barcode");

            migrationBuilder.DropTable(
                name: "ar_sys_charity");

            migrationBuilder.DropTable(
                name: "ar_sys_payment_item");

            migrationBuilder.DropTable(
                name: "ar_sys_payment_type");

            migrationBuilder.DropTable(
                name: "pub_airflow_barcode");
        }
    }
}
