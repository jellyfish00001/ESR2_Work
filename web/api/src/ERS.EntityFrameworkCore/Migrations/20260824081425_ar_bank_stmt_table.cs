using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class ar_bank_stmt_table : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ar_bank_stmt_ccb",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    txn_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "交易時間"),
                    debit_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "借方發生額(支取)"),
                    credit_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "貸方發生額(收入)"),
                    balance = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "餘額"),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "幣種"),
                    counter_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "對方戶名"),
                    counter_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "對方帳號"),
                    counter_bank = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "對方開戶機構"),
                    post_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "記賬日期"),
                    summary = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "摘要"),
                    remark = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "備註"),
                    detail_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "明細編號-交易流水號"),
                    corp_seq_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "企業流水號"),
                    voucher_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "憑證種類"),
                    voucher_no = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "憑證號"),
                    medium_no = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "交易介質編號"),
                    rno = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "單號"),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "狀態"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_bank_stmt_ccb", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_bank_stmt_icbc",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    voucher_no = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "憑證號"),
                    our_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "本方帳號"),
                    counter_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "對方帳號"),
                    txn_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "交易時間"),
                    dc_flag = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "借貸標誌"),
                    debit_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "借方發生額"),
                    credit_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "貸方發生額"),
                    counter_bank_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "對方行號"),
                    summary = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "摘要"),
                    purpose = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "用途"),
                    counter_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "對方單位名稱"),
                    balance = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "餘額"),
                    extra_info = table.Column<string>(type: "text", nullable: true, comment: "個性化訊息"),
                    rno = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "單號"),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "狀態"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_bank_stmt_icbc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_bank_stmt_qr",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    stmt_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "對賬單日期"),
                    txn_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "交易時間"),
                    terminal_id = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "終端編號"),
                    icbc_order_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "工行訂單號"),
                    third_party_order_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "第三方訂單號"),
                    merchant_order_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "商戶訂單號"),
                    txn_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "交易類型"),
                    pay_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "支付類型"),
                    pay_method = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "支付方式"),
                    merchant_extra = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "商戶附加訊息"),
                    payer_bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "付款銀行"),
                    dc_flag = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "借貸記標誌"),
                    card_no = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "卡號"),
                    merchant_custom_data = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "商戶自定義數據包"),
                    total_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "訂單總金額"),
                    paid_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "客戶實付金額"),
                    fee_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "手續費金額"),
                    installment_fee = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "分期貼息手續費"),
                    credit_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "入賬金額"),
                    bonus_income = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "紅利收入"),
                    bonus_expense = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "紅利支出"),
                    coupon_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "代金券或立減優惠金額"),
                    rno = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "單號"),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "狀態"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_bank_stmt_qr", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ar_bank_stmt_unified",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    txn_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "交易時間"),
                    our_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "本方帳號"),
                    counter_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true, comment: "對方帳號"),
                    payer_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "繳款姓名/廠商"),
                    pay_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "支付類型"),
                    payer_bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "付款銀行"),
                    dc_flag = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true, comment: "借貸記標誌"),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "幣別"),
                    amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true, comment: "入賬金額"),
                    summary = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "摘要"),
                    remark = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "備註"),
                    rno = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, comment: "單號"),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "狀態"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ar_bank_stmt_unified", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_ccb_detail_no",
                table: "ar_bank_stmt_ccb",
                column: "detail_no");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_ccb_rno",
                table: "ar_bank_stmt_ccb",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_ccb_status",
                table: "ar_bank_stmt_ccb",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_ccb_txn_time",
                table: "ar_bank_stmt_ccb",
                column: "txn_time");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_icbc_our_account",
                table: "ar_bank_stmt_icbc",
                column: "our_account");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_icbc_rno",
                table: "ar_bank_stmt_icbc",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_icbc_status",
                table: "ar_bank_stmt_icbc",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_icbc_txn_time",
                table: "ar_bank_stmt_icbc",
                column: "txn_time");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_qr_rno",
                table: "ar_bank_stmt_qr",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_qr_status",
                table: "ar_bank_stmt_qr",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_qr_stmt_date",
                table: "ar_bank_stmt_qr",
                column: "stmt_date");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_qr_terminal_id",
                table: "ar_bank_stmt_qr",
                column: "terminal_id");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_unified_our_account",
                table: "ar_bank_stmt_unified",
                column: "our_account");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_unified_rno",
                table: "ar_bank_stmt_unified",
                column: "rno");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_unified_status",
                table: "ar_bank_stmt_unified",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_ar_bank_stmt_unified_txn_time",
                table: "ar_bank_stmt_unified",
                column: "txn_time");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ar_bank_stmt_ccb");

            migrationBuilder.DropTable(
                name: "ar_bank_stmt_icbc");

            migrationBuilder.DropTable(
                name: "ar_bank_stmt_qr");

            migrationBuilder.DropTable(
                name: "ar_bank_stmt_unified");
        }
    }
}
