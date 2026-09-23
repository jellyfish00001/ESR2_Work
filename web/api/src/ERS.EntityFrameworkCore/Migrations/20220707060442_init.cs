using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERS.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "appconfig",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    value = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    remark = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_appconfig", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "bdaccount",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    acctcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    acctname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "Status; Y: available, N: Not available"),
                    companycode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bdaccount", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "bdexp",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    expcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    expname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    acctcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    keyword = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Status; Y: available, N: Not available"),
                    classno = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    invoiceflag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "0 NONE Generate Invoice , 1 System Generate Invoice"),
                    flag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "0: NON VaT 1 :VAT"),
                    companycode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    type = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "'0':除大量報銷外都可以見；‘1’：只有大量報銷可見；‘2’：所有類型都可見"),
                    invter = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "invited by user"),
                    description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "費用說明"),
                    wording = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    special = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Expense Type to Special control"),
                    iszerotaxinvter = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "The control invoice is zero tax rate and tax exemption rate. Check the box to indicate 'Y', no check to indicate 'N'."),
                    issendremindemail = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "是否发送提醒交件email"),
                    assignment = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    costcenter = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    pjcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    filecategory = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "附件类型"),
                    isupload = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "附件是否必须上传(Y/N)"),
                    filepoints = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "附件審核要點"),
                    isinvoice = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "是否有發票(Y/N)"),
                    invoicecategory = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "發票類型"),
                    isdeduction = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "稅金抵扣(Y/N)"),
                    addsign = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "加簽"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bdexp", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "bdpaytyp",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    paytyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    payname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "Status; Y: available, N: Not available"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bdpaytyp", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_account",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    account = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    uuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    udate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    effdt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_account", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_account_ps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    account = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    uuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    udate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    effdt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_account_ps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_carrydetail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    carryno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    carritem = table.Column<int>(type: "integer", nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    docdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "Document date,費用發生日期"),
                    postdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "Posting date, 生成入帳清單日期"),
                    companysap = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "SAP company code,公司別"),
                    basecurr = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "base currency, 本位幣"),
                    rate = table.Column<decimal>(type: "numeric(10,5)", nullable: false, comment: "exchange rate, 默認為1"),
                    @ref = table.Column<string>(name: "ref", type: "character varying(50)", maxLength: 50, nullable: true, comment: "Reference 3, ERS申請單號"),
                    dochead = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Document Header Text"),
                    doctyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Document Type, 默認為KR"),
                    postkey = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Posting key, vendor貸方默認為31，洽談借方默認為40，貸方默認為50"),
                    acctcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Acct. code (GL Acct), 默認vendor為Z800003"),
                    specgl = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Special G/L Indicator"),
                    actamt1 = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "Actual pay amount,Amount In Document Currency (include tax amount), 實際支付金額"),
                    actamt2 = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "Amount In Local Currency (include tax amount), 實際支付金額"),
                    payterm = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Payment Term"),
                    paytyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Pay type,Payment Method, 默認為T"),
                    baslindate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "Base line date, 生成入帳清單日期"),
                    txtcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Tax code"),
                    taxamt1 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "Tax Base Amount"),
                    taxamt2 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "LC Tax Base Amount"),
                    wtaxtyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Withholding tax type"),
                    wtaxcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Withholding tax code"),
                    wtaxamt1 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "Withholding tax base amount"),
                    wtaxamt2 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "Withholding tax amount"),
                    costcenter = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Cost center, ZS+掛賬部門"),
                    orer = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Order"),
                    lintext = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, comment: "Line Text, 摘要"),
                    asinmnt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Assignment number"),
                    proficenter1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Profit Center"),
                    proficenter2 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Partner Profit Center"),
                    custercode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Customer Code (ie. Bill-to Party)"),
                    plant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    busityp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Business Type"),
                    ecuster = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "End customer"),
                    mtrldiv = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Material Division"),
                    salsdiv = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Sales Division"),
                    ref1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Reference 1, 收款人工號"),
                    ref2 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Reference 2"),
                    ref3 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    formcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "Form code"),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    pstitem = table.Column<int>(type: "integer", nullable: false),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Status; Y: available, N: Not available"),
                    rnostatus = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "'Y': Edit , 'N': can not Edit"),
                    excelline = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Excel Line Item No"),
                    tradingpartner = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Trading Partner (at header level)"),
                    acctant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Accountant"),
                    bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Bank name"),
                    unifycode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "UnifyCode"),
                    certificate = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "certificate"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_carrydetail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_carryhead",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    carryno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    postdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    acctant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Accountant"),
                    companycode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Bank name"),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "Status; Y: available, N: Not available"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_carryhead", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_currency",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    currency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    currency_desc = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_currency", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_detail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    item = table.Column<int>(type: "integer", nullable: false),
                    rdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "Reimburse date"),
                    currency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    amount1 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "user key in amount"),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    summary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    @object = table.Column<string>(name: "object", type: "character varying(100)", maxLength: 100, nullable: true),
                    keep = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    amount2 = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "accountant key in amount"),
                    basecurr = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "base currency"),
                    baseamt = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "base amount"),
                    rate = table.Column<decimal>(type: "numeric(10,5)", nullable: true),
                    expcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    expname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    acctcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    acctname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    revsdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "Scheduled reversal date"),
                    paytyp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Pay type"),
                    payname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    payeeid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    payeename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    payeeaccount = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    bank = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Status; Y: available, N: Not available"),
                    payeedeptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    advanceamount = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "Batch Pay Advance Amount"),
                    advancecurrency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    advancebaseamount = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "ADVANCEBaseAMOUNT"),
                    invoice = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    pretaxamount = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "PreTaxAmount"),
                    taxexpense = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "Taxexpense"),
                    treataddress = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "Treat  Address"),
                    otherobject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "Treat other object"),
                    objectsum = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "customer  how many people join"),
                    keepcategory = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Supreme head of the category"),
                    otherkeep = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "Treat other keep"),
                    keepsum = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "wistron how many people  join"),
                    isaccordnumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Is not Accord number "),
                    notaccordreason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "Not Accord Reason"),
                    actualexpense = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "Actual Expense"),
                    isaccordcost = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "is accord cost"),
                    overbudget = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "Over Budget"),
                    processmethod = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "Process Method"),
                    custsuperme = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "customer superme"),
                    flag = table.Column<int>(type: "integer", nullable: false, comment: "0, other, 1.treat,2, treatcpbg"),
                    unifycode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    treattime = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "Treat  Time Bucket"),
                    taxbaseamount = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "TAX BASE AMOUNT(稅基)"),
                    requestrno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "報單號碼"),
                    assignment = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    hospdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "Hospitality Date"),
                    istemp = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "是否暂存(Y/N)"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_detail", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_detail_pst",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    detailitem = table.Column<int>(type: "integer", nullable: false),
                    basecurr = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Base currency (Local curr.)"),
                    baseamt = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "Base amount (Local)"),
                    postkey = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Posting key"),
                    acctcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Acct. code (GL Acct)"),
                    txtcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Tax code"),
                    costcenter = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Cost center"),
                    lintext = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "Line Text"),
                    asinmnt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Assignment"),
                    pstitem = table.Column<int>(type: "integer", nullable: false),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Status; Y: available, N: Not available"),
                    ddate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "Document date"),
                    payeeid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "payee employee id"),
                    taxbase = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: " tax base amount"),
                    lctaxbase = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: " LC tax base amount"),
                    invoice = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    rdate = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    unifycode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    certificate = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ref1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Reference UnifyCode"),
                    expcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Expense category code"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_detail_pst", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_file",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false, comment: "明细的item"),
                    item = table.Column<int>(type: "integer", nullable: false, comment: "明细item中的附件item"),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "attachment category"),
                    filetype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "attachment file type"),
                    path = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "path"),
                    filename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "attachment file name"),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tofn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "original filename"),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    ishead = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false, comment: "是否head附件"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_file", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_head",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "base currency"),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cname = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "create user chinese name"),
                    deptid = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    ext = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "company code; ref. Company.COMPANY_CODE"),
                    projectcode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    payeeId = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    payeename = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    payeeaccount = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    welfare = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "welfare fund;Y/N"),
                    bank = table.Column<string>(type: "text", nullable: true),
                    payment = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "payment date"),
                    dtype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "DOA type"),
                    l2l3seq = table.Column<decimal>(type: "numeric(10,2)", nullable: true, comment: "current sign sequence"),
                    companysap = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "SAP company code"),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Status; Y: available, N: Not available"),
                    originalcurrency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Original  CURRENCY"),
                    whetherapprove = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "whether approve "),
                    approvereason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "Approve Reason"),
                    expensetype = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true, comment: "報銷類型 F01:週轉金報銷 or F02:廠商報銷"),
                    vendor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "廠商"),
                    paymentdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "付款日"),
                    expensetypedesc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "週轉金報銷 or 廠商報銷"),
                    vendordesc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "廠商名稱"),
                    unifycode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "統一編碼"),
                    iscloudinvoice = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "是否是雲端電子發票"),
                    istemp = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "是否暂存(Y/N)"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_head", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_paylist",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    sysno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sysitem = table.Column<int>(type: "integer", nullable: false, comment: "base currency"),
                    seq = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    payeeid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    scname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    payeeaccount = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    bank = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    amt = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    usage = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    docno = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    postdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    formcode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    contnt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "Content"),
                    basecurr = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    payment = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "Payment Date"),
                    identification = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    paymentmethod = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "payment method.支付方式"),
                    temsign = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    paymentid = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "入賬會計"),
                    paymentcurr = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "付款幣別"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_paylist", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "company",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    companydesc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    companysap = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    companycode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    stwit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    basecurr = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    identificationcode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "納稅人識別號"),
                    taxcode = table.Column<decimal>(type: "numeric(10,2)", nullable: false, comment: "所得稅稅率"),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Status; Y: available, N: Not available"),
                    flag = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Calculate the pretax amount"),
                    unifycode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "買受人統編"),
                    skipfin = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Skip the financial sign-off ? Y or N"),
                    timezone = table.Column<int>(type: "integer", nullable: false, comment: "时区"),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "comtaxcode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    taxcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    taxexpense = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "稅金的Taxcode"),
                    taxcourse = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true, comment: "稅金的科目"),
                    paymentmethod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comtaxcode", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "customer_nickname",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    nickname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "客戶暱稱"),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, comment: "客戶名稱"),
                    iscarry = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "是否帶暱稱(Y/N)"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_nickname", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "doa",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    dtype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "DOA type"),
                    treeLevelnum = table.Column<int>(type: "integer", nullable: false, comment: "org tree level"),
                    currency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    samt = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "Start amount"),
                    eamt = table.Column<decimal>(type: "numeric(18,2)", nullable: true, comment: "End amount"),
                    effdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "effective date"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "doa_type",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    dtype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    dtypedesc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doa_type", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_autono",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    date = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_autono", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formname = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formrpt = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    syscode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    noformat = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    valid = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_alist",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    stepname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_alist", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_alist_history",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    stepname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_alist_history", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_audit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    auditid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    edate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_audit", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_auser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    used = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_auser", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_contact",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    location = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    chinesecontact = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    englisthcontact = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_contact", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_flow",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    formstart = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    stepname = table.Column<string>(type: "text", nullable: true),
                    role = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, comment: "supervisor role,L1:課級,L2:部級,L3:廠處級,A:?單人,B:接收人,C:移出人,SQL,ALL部?的全部人"),
                    roletype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "supervisor role type,DEPT:部門,EMPLID:工號,BD:BaseData"),
                    joint = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "joint signature,N:任一簽核人通過就到下一關,Y:所有人都要簽"),
                    addsuper = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "add supervisor"),
                    nstep = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true, comment: "next step"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_flow", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_head",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cname = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    apid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "approval link application"),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "status;T:temporary storage,P:process,A:approval,R:reject"),
                    nemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, comment: "Next approval emplid"),
                    adduser = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "add user approval,P:之前,N:之後"),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_head", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_proxy",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    proxy = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    edate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    userid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_proxy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "e_form_signlog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    aemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "approval emplid"),
                    astepname = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    adate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, comment: "approval date"),
                    aresult = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    aremark = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    step = table.Column<decimal>(type: "numeric(8,2)", nullable: false),
                    cemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    aname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    aename = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    isadduser = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true, comment: "Y:add user approval log"),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_e_form_signlog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emp_org",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    descr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    descr_d = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    manager_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tree_level_num = table.Column<int>(type: "integer", maxLength: 20, nullable: false),
                    uporg_code_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    plant_id_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    location = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    sal_location_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    flag = table.Column<int>(type: "integer", nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_org", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emp_org_cohead",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    manager_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    flag = table.Column<int>(type: "integer", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_org_cohead", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emp_org_cross",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    descr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    manager_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tree_level_num = table.Column<int>(type: "integer", nullable: false),
                    uporg_code_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    location = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    descr_a = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    plant_id_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    sal_location_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    flag = table.Column<int>(type: "integer", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_org_cross", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emp_org_cross_ps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    descr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    manager_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tree_level_num = table.Column<int>(type: "integer", nullable: false),
                    uporg_code_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    location = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    descr_a = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    plant_id_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    sal_location_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    flag = table.Column<int>(type: "integer", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_org_cross_ps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emp_org_lv",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    tree_level_num = table.Column<int>(type: "integer", nullable: false),
                    tree_level = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    descr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    descr_a = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    stat = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    officer_level = table.Column<string>(type: "text", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_org_lv", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emp_org_standard",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    descr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    descr_a = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    manager_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tree_level_num = table.Column<int>(type: "integer", nullable: false),
                    uporg_code_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    plant_id_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    location = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    sal_location_a = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    flag = table.Column<int>(type: "integer", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_org_standard", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "empchs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    scname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empchs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "employee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cname = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ename = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    plant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    mail = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    deptid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    upper_dept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    empl_category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    supervisor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    officer_level = table.Column<int>(type: "integer", nullable: false),
                    cardid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    proxy = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    l1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tdate = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    treason = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    udate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    userid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    deptn = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    hdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    calendar = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    atvalid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    descrshort = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    otlimit = table.Column<int>(type: "integer", nullable: false),
                    otvalid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    nxtapprove = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    rehire_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    proxytime = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ot_stime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ot_etime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    adult = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employee", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "finreview",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    plant = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    rv1 = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    rv2 = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    rv3 = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    item = table.Column<int>(type: "integer", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_finreview", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "maillog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    formcode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    emplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    mail = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    rno = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_maillog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "mailtemple",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    mailtype = table.Column<int>(type: "integer", nullable: false),
                    subject = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    mailmsg = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    stat = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    seq = table.Column<int>(type: "integer", nullable: false),
                    apid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mailtemple", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pmcs_pjcode",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ordertype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    classification = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    pm = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    am = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    lifecycle = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    chargedept = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    custnickname = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    profitcenter = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    budgetstartdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    budgetenddate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    remark = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    iscreatedbyprjpnl = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    lastupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pmcs_pjcode", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "proxy_cash",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    aemplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    remplid = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    item = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    upuser = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Updatetime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proxy_cash", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sap_exch_rate",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ccurtype = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ccurdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ratiofrom = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    ccurfrom = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ratioto = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    ccurto = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ccurrate = table.Column<decimal>(type: "numeric(10,5)", nullable: false),
                    timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sap_exch_rate", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "supercategory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    categoryid = table.Column<int>(type: "integer", nullable: false),
                    categoryname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    budget = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    isreimbursable = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    company = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cuser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    muser = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supercategory", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "appconfig");

            migrationBuilder.DropTable(
                name: "bdaccount");

            migrationBuilder.DropTable(
                name: "bdexp");

            migrationBuilder.DropTable(
                name: "bdpaytyp");

            migrationBuilder.DropTable(
                name: "cash_account");

            migrationBuilder.DropTable(
                name: "cash_account_ps");

            migrationBuilder.DropTable(
                name: "cash_carrydetail");

            migrationBuilder.DropTable(
                name: "cash_carryhead");

            migrationBuilder.DropTable(
                name: "cash_currency");

            migrationBuilder.DropTable(
                name: "cash_detail");

            migrationBuilder.DropTable(
                name: "cash_detail_pst");

            migrationBuilder.DropTable(
                name: "cash_file");

            migrationBuilder.DropTable(
                name: "cash_head");

            migrationBuilder.DropTable(
                name: "cash_paylist");

            migrationBuilder.DropTable(
                name: "company");

            migrationBuilder.DropTable(
                name: "comtaxcode");

            migrationBuilder.DropTable(
                name: "customer_nickname");

            migrationBuilder.DropTable(
                name: "doa");

            migrationBuilder.DropTable(
                name: "doa_type");

            migrationBuilder.DropTable(
                name: "e_autono");

            migrationBuilder.DropTable(
                name: "e_form");

            migrationBuilder.DropTable(
                name: "e_form_alist");

            migrationBuilder.DropTable(
                name: "e_form_alist_history");

            migrationBuilder.DropTable(
                name: "e_form_audit");

            migrationBuilder.DropTable(
                name: "e_form_auser");

            migrationBuilder.DropTable(
                name: "e_form_contact");

            migrationBuilder.DropTable(
                name: "e_form_flow");

            migrationBuilder.DropTable(
                name: "e_form_head");

            migrationBuilder.DropTable(
                name: "e_form_proxy");

            migrationBuilder.DropTable(
                name: "e_form_signlog");

            migrationBuilder.DropTable(
                name: "emp_org");

            migrationBuilder.DropTable(
                name: "emp_org_cohead");

            migrationBuilder.DropTable(
                name: "emp_org_cross");

            migrationBuilder.DropTable(
                name: "emp_org_cross_ps");

            migrationBuilder.DropTable(
                name: "emp_org_lv");

            migrationBuilder.DropTable(
                name: "emp_org_standard");

            migrationBuilder.DropTable(
                name: "empchs");

            migrationBuilder.DropTable(
                name: "employee");

            migrationBuilder.DropTable(
                name: "finreview");

            migrationBuilder.DropTable(
                name: "maillog");

            migrationBuilder.DropTable(
                name: "mailtemple");

            migrationBuilder.DropTable(
                name: "pmcs_pjcode");

            migrationBuilder.DropTable(
                name: "proxy_cash");

            migrationBuilder.DropTable(
                name: "sap_exch_rate");

            migrationBuilder.DropTable(
                name: "supercategory");
        }
    }
}
