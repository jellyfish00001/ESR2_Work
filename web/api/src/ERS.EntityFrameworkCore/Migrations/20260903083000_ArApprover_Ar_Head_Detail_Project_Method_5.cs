using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ArApprover_Ar_Head_Detail_Project_Method_5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ar_approver",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    plant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "廠區/據點代碼"),
                    approver_emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "簽核人工號"),
                    approver_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人姓名"),
                    category = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "類別代碼"),
                    step_name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "簽核步驟名稱"),
                    signlevel = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "簽核層級"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_approver", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_payment_detail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false, comment: "繳款單號，FK → ar_payment_head.rno"),
                    line_no = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "明細行號"),
                    item_desc = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true, comment: "項目說明"),
                    payee_dept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "收款部門"),
                    amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "未稅金額"),
                    tax_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "稅額"),
                    payer_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "繳款人/廠商名稱"),
                    advance_agent = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "預支金經辦人"),
                    advance_item = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "預支事項"),
                    advance_rno = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true, comment: "預支單號"),
                    social_agent = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "社保辦理人"),
                    social_agent_dept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "社保辦理人部門"),
                    vendor_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "廠商名稱"),
                    claim_person = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "理賠人"),
                    claim_person_dept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "理賠人部門"),
                    training_dept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "培訓費掛賬部門"),
                    material_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "料號"),
                    scrap_rno = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true, comment: "報廢單號"),
                    gov_unit = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "政府單位"),
                    subsidy_item = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "補助事項"),
                    order_no = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true, comment: "訂單編號"),
                    product_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "產品名稱"),
                    issue_receipt = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true, comment: "開立收據"),
                    payment_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "繳款日期"),
                    check_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "繳款狀態：Even/Over paid/Shortfall"),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "幣別"),
                    bank_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "銀行名稱"),
                    bank_account = table.Column<string>(type: "character varying(170)", maxLength: 170, nullable: true, comment: "虛擬帳號/收款帳號"),
                    project_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "專案代碼"),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "備註說明"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_payment_detail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_payment_head",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false, comment: "繳款單號"),
                    form_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "單據別"),
                    payment_method = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款方式，FK → ar_sys_payment_method"),
                    payment_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款類別，FK → ar_sys_payment_type"),
                    payment_subject = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款事項，FK → ar_sys_payment_item"),
                    category = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "繳款對象：員工/廠商"),
                    customer_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "客戶代碼"),
                    applicant_dept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "申請部門"),
                    applicant_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "申請人姓名"),
                    mobile_barcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "手機條碼（TW）"),
                    donate_invoice = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true, comment: "捐贈發票（TW）N/Y"),
                    print_invoice = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true, comment: "是否打印發票（TW）N/Y"),
                    total_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "繳款總金額"),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "狀態：待簽核/簽核中/已簽核/作廢"),
                    check_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "繳款狀態：Even/Over paid/Shortfall"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_payment_head", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_payment_project",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false, comment: "繳款單號，FK → ar_payment_head.rno"),
                    line_no = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "明細行號"),
                    project_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "專案代碼"),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "部門代碼"),
                    amount = table.Column<decimal>(type: "numeric(15,2)", nullable: false, comment: "分攤金額（含稅）"),
                    net_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "分攤金額（未稅）"),
                    tax_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "分攤稅金"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_payment_project", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_sys_payment_method",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    method_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "繳款方式代碼，如 CASH/REMIT/QR"),
                    method_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "繳款方式名稱，如 現金/銀行匯款/二維碼支付"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_payment_method", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ar_approver_idx",
                table: "ar_approver",
                columns: new[] { "company", "step_name", "approver_emplid" });

            migrationBuilder.CreateIndex(
                name: "ar_payment_detail_rno_line_idx",
                table: "ar_payment_detail",
                columns: new[] { "rno", "line_no" });

            migrationBuilder.CreateIndex(
                name: "ar_payment_head_rno_idx",
                table: "ar_payment_head",
                column: "rno",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ar_payment_project_idx",
                table: "ar_payment_project",
                columns: new[] { "rno", "line_no", "project_code" });

            migrationBuilder.CreateIndex(
                name: "ar_sys_payment_method_idx_uk",
                table: "ar_sys_payment_method",
                columns: new[] { "company", "method_code" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_approver");

            migrationBuilder.DropTable(
                name: "ar_payment_detail");

            migrationBuilder.DropTable(
                name: "ar_payment_head");

            migrationBuilder.DropTable(
                name: "ar_payment_project");

            migrationBuilder.DropTable(
                name: "ar_sys_payment_method");
        }
    }
}
