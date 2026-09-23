using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_carryhead_deail_flow_step_4_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ar_approval_flow",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, comment: "單號"),
                    step = table.Column<decimal>(type: "numeric(8,0)", nullable: false, comment: "簽核步驟"),
                    step_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "步驟名稱"),
                    approver_emplid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "簽核人帳號"),
                    approver_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "簽核人姓名"),
                    approver_deptid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "簽核人部門"),
                    aassigned_emplid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "指派人帳號"),
                    assigned_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "指派人姓名"),
                    assigned_deptid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "指派部門"),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "簽核狀態"),
                    next_flowid = table.Column<Guid>(type: "uuid", nullable: false, comment: "下一流程ID"),
                    comment = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "備註"),
                    approve_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "簽核時間"),
                    count = table.Column<decimal>(type: "numeric(8,0)", nullable: false, comment: "計數"),
                    order = table.Column<decimal>(type: "numeric(8,0)", nullable: false, comment: "排序"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_approval_flow", x => x.Id);
                },
                comment: "繳款簽核流程主檔");

            migrationBuilder.CreateTable(
                name: "ar_cash_carrydetail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    carryno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "入賬編號"),
                    cashcarryheadid = table.Column<Guid>(type: "uuid", nullable: false, comment: "入賬頭ID"),
                    carritem = table.Column<int>(type: "integer", nullable: false, comment: "入賬項目"),
                    seq = table.Column<int>(type: "integer", nullable: false, comment: "序號"),
                    item = table.Column<int>(type: "integer", nullable: false, comment: "項目序號"),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "關聯繳款單號"),
                    docdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "憑證日期"),
                    postdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "過賬日期"),
                    company_sap = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "SAP公司代碼"),
                    basecurr = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "基準幣別"),
                    rate = table.Column<decimal>(type: "numeric(10,5)", nullable: false, comment: "匯率"),
                    @ref = table.Column<string>(name: "ref", type: "character varying(50)", maxLength: 50, nullable: true, comment: "參考號"),
                    ref1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "參考1"),
                    ref2 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "參考2"),
                    ref3 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "參考3"),
                    dochead = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "憑證抬頭"),
                    doctyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "憑證類型"),
                    postkey = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "過賬碼"),
                    acctcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "會計科目代碼"),
                    specgl = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "特別總賬標識"),
                    actamt1 = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "本幣金額"),
                    actamt2 = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "外幣金額"),
                    taxamt1 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "本幣稅額"),
                    taxamt2 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "外幣稅額"),
                    wtaxtyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "預扣稅類型"),
                    wtaxcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "預扣稅代碼"),
                    wtaxamt1 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "本幣預扣稅額"),
                    wtaxamt2 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "外幣預扣稅額"),
                    payterm = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "付款條件"),
                    paytyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "付款方式"),
                    baslindate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "基準日期"),
                    txtcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "文本代碼"),
                    linetext = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, comment: "行文本"),
                    costcenter = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "成本中心"),
                    order = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "訂單號"),
                    proficenter1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "利潤中心1"),
                    proficenter2 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "利潤中心2"),
                    plant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "工廠"),
                    busityp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "業務類型"),
                    mtrldiv = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "物料部門"),
                    salsdiv = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "銷售部門"),
                    custercode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "客戶代碼"),
                    ecuster = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "終端客戶"),
                    tradingpartner = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "貿易夥伴"),
                    asinmnt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "資產分配"),
                    formcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "表單代碼"),
                    pstitem = table.Column<int>(type: "integer", nullable: false, comment: "過賬項目"),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "狀態"),
                    excelline = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Excel行號"),
                    acctant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "會計人員"),
                    bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "銀行"),
                    unifycode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "統一編號"),
                    certificate = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "憑證號"),
                    docno = table.Column<string>(type: "text", nullable: true, comment: "憑證編號"),
                    sapmessage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "SAP消息"),
                    history_update = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "歷史更新"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_cash_carrydetail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_cash_carryhead",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    carryno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "入賬編號"),
                    postdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "入賬日期"),
                    acctant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "會計人員"),
                    company_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "公司代碼"),
                    bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "銀行"),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "狀態 A=有效 / I=無效"),
                    basecurr = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "基準幣別"),
                    company_sap = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "SAP公司代碼"),
                    docdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "憑證日期"),
                    doctyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "憑證類型"),
                    rate = table.Column<decimal>(type: "numeric(10,5)", nullable: true, comment: "匯率"),
                    reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "參考號"),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "關聯繳款單號"),
                    doc_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "憑證編號"),
                    post_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "過賬狀態"),
                    seq = table.Column<int>(type: "integer", nullable: false, comment: "序號"),
                    zmesgid = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: true, comment: "SAP消息ID"),
                    reverse_doc_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "沖銷憑證號"),
                    sysno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "系統編號"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_cash_carryhead", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_sys_payment_approval_step",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_subject_id = table.Column<Guid>(type: "uuid", nullable: false, comment: "關聯繳款事項"),
                    step = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, comment: "簽核步驟序號"),
                    step_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "簽核步驟名稱"),
                    approver_emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "簽核人工號"),
                    approver_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "簽核人姓名"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_sys_payment_approval_step", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "ar_approval_flow_rno_count_idx",
                table: "ar_approval_flow",
                columns: new[] { "rno", "count" });

            migrationBuilder.CreateIndex(
                name: "ar_approval_flow_rno_count_order_idx",
                table: "ar_approval_flow",
                columns: new[] { "rno", "count", "order" });

            migrationBuilder.CreateIndex(
                name: "ar_approval_flow_rno_idx",
                table: "ar_approval_flow",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "ar_cash_carrydetail_carryno_idx",
                table: "ar_cash_carrydetail",
                column: "carryno");

            migrationBuilder.CreateIndex(
                name: "ar_cash_carryhead_carryno_idx",
                table: "ar_cash_carryhead",
                column: "carryno",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ar_sys_payment_approval_step_idx",
                table: "ar_sys_payment_approval_step",
                columns: new[] { "payment_subject_id", "step" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_approval_flow");

            migrationBuilder.DropTable(
                name: "ar_cash_carrydetail");

            migrationBuilder.DropTable(
                name: "ar_cash_carryhead");

            migrationBuilder.DropTable(
                name: "ar_sys_payment_approval_step");
        }
    }
}
