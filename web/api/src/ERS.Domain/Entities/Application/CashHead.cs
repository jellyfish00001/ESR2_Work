using ERS.DTO;
using ERS.DTO.Employee;
using ERS.Entities.Approval;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
namespace ERS.Entities
{
    [Table("cash_head")]
    [Index(nameof(rno), Name = "rno_idx")]
    public class CashHead : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [StringLength(10)]
        [Comment("base currency")]
        public string formcode { get; set; }
        [StringLength(20)]
        public string rno { get; set; }
        [StringLength(200)]
        [Comment("create user chinese name")]
        public string cname { get; set; }
        [StringLength(10)]
        [Comment("部門代號")]
        public string deptid { get; set; }
        [StringLength(20)]
        [Comment("申請人分機")]
        public string ext { get; set; }
        [StringLength(50)]
        public string projectcode { get; set; }
        [StringLength(10)]
        [Comment("幣別")]
        public string currency { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? amount { get; set; }
        [StringLength(20)]
        [Comment("收款人ID")]
        public string payeeId { get; set; }
        [StringLength(200)]
        [Comment("收款人姓名")]
        public string payeename { get; set; }
        [StringLength(200)]
        public string payeeaccount { get; set; }
        [StringLength(1)]
        [Comment("welfare fund;Y/N")]
        public string welfare { get; set; }
        public string bank { get; set; }
        [Comment("payment date")]
        public DateTime? payment { get; set; }
        [StringLength(20)]
        [Comment("DOA type")]
        public string dtype { get; set; }
        [Comment("current sign sequence")]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal? l2l3seq { get; set; } = 1;
        [StringLength(20)]
        [Required]
        [Comment("SAP company code")]
        [Column("company_sap")]
        public string companysap { get; set; }
        [StringLength(1)]
        [Comment("Status; Y: available, N: Not available")]
        public string stat { get; set; }
        [StringLength(20)]
        [Comment("Original  CURRENCY")]
        public string originalcurrency { get; set; }
        [Comment("whether approve ")]
        [StringLength(20)]
        public string whetherapprove { get; set; }
        [StringLength(200)]
        [Comment("Approve Reason")]
        public string approvereason { get; set; }
        [StringLength(200)]
        [Comment("Cancel Reason")]
        public string cancelreason { get; set; }
        [StringLength(30)]
        [Comment("報銷類型 F01:週轉金報銷 or F02:廠商報銷")]
        public string expensetype { get; set; }
        [StringLength(20)]
        [Comment("廠商")]
        public string vendor { get; set; }
        [Comment("付款日")]
        public DateTime? paymentdate { get; set; }
        [StringLength(100)]
        [Comment("週轉金報銷 or 廠商報銷")]
        public string expensetypedesc { get; set; }
        [StringLength(100)]
        [Comment("廠商名稱")]
        public string vendordesc { get; set; }
        [StringLength(100)]
        [Comment("統一編碼")]
        public string unifycode { get; set; }
        [StringLength(1)]
        [Comment("是否是雲端電子發票")]
        public string iscloudinvoice { get; set; } = "N";
        [StringLength(1)]
        [Comment("是否暂存(Y/N)")]
        public string istemp { get; set; } = "N";
        [StringLength(1)]
        [Comment("是否為模板(Y/N)")]
        public string istemplate { get; set; } = "N";
        [Comment("预支延期申请单号")]
        [StringLength(50)]
        public string overduerno { get; set; }
        [Comment("预支延期申请单号状态 status;T:temporary storage,P:process,A:approval,R:reject")]
        [StringLength(1)]
        public string overduestatus { get; set; }
        [Comment("逾期天数")]
        public int overdueday { get; set; }
        [Comment("逾期次数")]
        public int overduesum { get; set; }
        [Comment("逾期原因")]
        [StringLength(500)]
        public string overduereason { get; set; }
        [NotMapped]
        public IList<CashDetail> CashDetailList { get; set; }
        [NotMapped]
        public IList<CashFile> CashFileList { get; set; }
        [NotMapped]
        public IList<Invoice> InvoiceList { get; set; }
        [NotMapped]
        public CashAmount CashAmount { get; set; }
        [NotMapped]
        public IList<ApprovalFlow> ApprovalFlowList { get; set; }
        [NotMapped]
        public int timeZone { get; set; } = 8;
        [NotMapped]
        public string clientType { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? actualamount { get; set; }
        [Comment("申請總計金額")]
        [Column("request_amount", TypeName = "decimal(18, 2)")]
        public decimal? requestamount { get; set; }
        [Comment("扣減金額(個人承擔稅金金額)")]
        [Column("deduction_amount", TypeName = "decimal(18, 2)")]
        public decimal? deductionamount { get; set; }
        [Comment("状态")]
        [StringLength(50)]
        public string? status { get; set; }

        [StringLength(50)]
        [Column("business_trip_no")]
        [Comment("出差单号")]
        public string BusinessTripNo { get; set; }

        [StringLength(20)]
        [Column("program")]
        [Comment("Uber出行方案")]
        public string Program { get; set; }
        [StringLength(20)]
        [Column("payment_way")]
        [Comment("付款方式")]
        public string PaymentWay { get; set; }

        [StringLength(10)]
        [Column("advance_status")]
        [Comment("预支金状态")]
        public string AdvanceStatus { get; set; }

        [StringLength(20)]
        [Column("client")]
        [Comment("客户端")]
        public string Client { get; set; }

        [StringLength(1)]
        [Column("archivestatus")]
        [Comment("拋 wishare 判斷依據 Y/N ")]
        public string Archivestatus { get; set; }

        [Column(TypeName = "text")]
        [Comment("Uber 申請原因 ")]
        public string? applicationReason { get; set; }
        [StringLength(1)]
        [Comment("是否需要缴交纸本(Y/N)")]
        public string needPaper { get; set; }
        [StringLength(1)]
        [Comment("是否bypass(Y/N)")]
        public string isbypass { get; set; } = "N";

        [StringLength(100)]
        [Comment("Uber 交通車路線 ID ")]
        public string? buslineid { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Comment("Uber 同車人數 ")]
        public decimal? passengers { get; set; }

        [StringLength(100)]
        [Comment("保存模板名稱")]
        public string? template_name { get; set; }

        public void SetCash1(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_1";
            this.iscloudinvoice = "N";
            this.unifycode = null;
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.paymentdate = null;
            this.vendor = null;
            this.expensetype = null;
            this.l2l3seq = 1;
            this.payment = null;
            this.istemp = "N";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;
        }
        public void SetCash2(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_2";
            this.dtype = "A1-1";
            this.iscloudinvoice = "N";
            this.unifycode = null;
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.paymentdate = null;
            this.vendor = null;
            this.expensetype = null;
            this.l2l3seq = 1;
            this.payment = null;
            this.istemp = "N";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;
        }
        public void SetCash2A(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_2A";
            this.dtype = "A1-2";
            this.iscloudinvoice = "N";
            this.unifycode = null;
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.paymentdate = null;
            this.vendor = null;
            this.expensetype = null;
            this.l2l3seq = 1;
            this.payment = null;
            this.istemp = "N";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;

        }
        public void SetCash3(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_3";
            this.iscloudinvoice = "N";
            this.unifycode = null;
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.paymentdate = null;
            this.vendor = null;
            this.expensetype = null;
            this.l2l3seq = 1;
            this.payment = null;
            this.istemp = "N";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;

        }
        public void SetCash3A(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_3A";
            this.unifycode = null;
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.paymentdate = null;
            this.vendor = null;
            this.expensetype = null;
            this.payment = null;
            this.istemp = "N";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;

        }
        public void SetCash4(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_4";
            this.iscloudinvoice = "N";
            this.unifycode = null;
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.paymentdate = null;
            this.vendor = null;
            this.expensetype = null;
            this.l2l3seq = 1;
            this.payment = null;
            this.istemp = "N";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;

        }
        public void SetCash5(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_5";
            this.iscloudinvoice = "N";
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.l2l3seq = 1;
            this.payment = null;
            this.istemp = "N";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;

        }
        public void SetCash6(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_6";
            this.iscloudinvoice = "N";
            this.unifycode = null;
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.paymentdate = null;
            this.vendor = null;
            this.expensetype = null;
            this.l2l3seq = 1;
            this.payment = null;
            this.istemp = "N";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;

        }
        public void SetCashX(CashHead data, string cuser, int timeZone = 8)
        {
            this.formcode = "CASH_X";
            this.iscloudinvoice = "N";
            this.unifycode = null;
            this.vendordesc = null;
            this.expensetypedesc = null;
            this.paymentdate = null;
            this.vendor = null;
            this.expensetype = null;
            this.l2l3seq = 1;
            this.payment = null;
            this.dtype = "B1";
            this.SetCUser(cuser);
            this.SetCDate();
            this.timeZone = timeZone;

        }
        public void AddCashFile(CashFile cashFile) => this.CashFileList.Add(cashFile);
        public void Setdtype(string dtype)
        {
            this.dtype = dtype;
        }
        public void SetOriginalFileNameAndSavePath(string key, string path, string fileName, string fileType)
        {
            var temp = this.CashFileList.Where(i => i.key == key).FirstOrDefault();
            if (temp != null) temp.SetSavePath(path);
            if (temp != null) temp.SetOriginalFileName(fileName);
            if (temp != null) temp.SetFileType(fileType);
        }
        public void SetOriginalFileNameAndSavePathByInvoiceFolder(Guid key, string path, string fileName)
        {
            var temp = this.CashFileList.Where(i => i.invoiceid == key).FirstOrDefault();
            if (temp != null) temp.SetSavePath(path);
            if (temp != null) temp.SetOriginalFileName(fileName);
        }
        public void SetRno(string rno)
        {
            this.rno = rno;
            foreach (CashDetail item in this.CashDetailList)
                item.SetRno(rno);
            if (this.InvoiceList != null)
            {
                foreach (Invoice item in this.InvoiceList)
                    item.SetRno(rno);
            }
            if (this.CashFileList != null)
            {
                foreach (CashFile item in this.CashFileList)
                    item.SetRno(rno);
            }
            if (this.CashAmount != null)
                this.CashAmount.SetRno(rno);

        }
        public void SetDeptId(string deptid)
        {
            this.deptid = deptid;
            foreach (CashDetail item in this.CashDetailList)
                item.SetDeptId(deptid);
        }
        public void SetKeepStatus(string apid)
        {
            this.istemp = "Y";
            foreach (CashDetail item in this.CashDetailList)
                item.SetKeepStatus();

        }
        public bool CheckIsExistRno() => !string.IsNullOrEmpty(this.rno);
        public void AddCash1Detail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCash1(item);
                item.SetCompany(this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddCash2Detail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCash2(item);
                item.SetCompany(this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddCash2ADetail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCash2A(item);
                item.SetCompany(this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddCash3Detail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCash3(item);
                item.SetCompany(this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddCash3ADetail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCash3A(item);
                item.SetCompany(this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
            }
        }
        public void AddCash4Detail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCash4(item);
                item.SetCompany(this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddCash5Detail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCash5(item);
                item.SetCompany(this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddCash6Detail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCash6(item);
                item.SetCompany(this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddCashXDetail(IList<CashDetail> data)
        {
            this.CashDetailList = data;
            foreach (CashDetail item in this.CashDetailList)
            {
                item.SetCashX(item);
                item.SetCompanyCode(item.companycode);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public bool CheckIsExistInvoice()
        {
            return this.formcode == "CASH_4" ? this.CashFileList.Where(i => i.ishead == "Y" && i.status == "I").Count() > 0 : this.CashFileList.Where(i => i.ishead == "N" && i.status != "F").Count() > 0;
        }
        public void AddFile(IList<CashFile> data)
        {
            this.CashFileList = data;
            foreach (CashFile item in this.CashFileList)
            {
                item.SetCompany(item.company ?? this.company);
                item.SetFormCode(this.formcode);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddInvoice(IList<Invoice> data)
        {
            this.InvoiceList = data;
            foreach (Invoice item in this.InvoiceList)
            {
                item.SetCompany(this.company);
                item.SetCUser(this.cuser);
                item.SetCDate();
            }
        }
        public void AddCashAmount(CashAmount data)
        {
            this.CashAmount = data;
            this.CashAmount.SetCompany(data.company ?? this.company);
            this.CashAmount.SetFormCode(this.formcode);
            this.CashAmount.SetPayState("N");
            this.CashAmount.SetCUser(this.cuser);
            this.CashAmount.SetCDate();
        }
        public void AddApprocalFlow(IList<ApprovalFlow> data)
        {
            this.ApprovalFlowList = data;
        }
        public void SetPayeeBank(BankInfoDto data)
        {
            if (data != null)
            {
                this.bank = data.bank;
            }
        }
        public void SetDetailExp(ExpAcctDto data)
        {
            foreach (CashDetail item in this.CashDetailList) item.SetExp(data);
        }
        public void SetPayment(DateTime data) => this.payment = data;

        public void ChangeStatus(string status) => this.status = status;

    }
}
