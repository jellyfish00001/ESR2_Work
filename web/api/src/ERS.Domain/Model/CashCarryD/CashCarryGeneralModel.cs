using System.Collections.Generic;
using ERS.DTO;
using ERS.Entities;

namespace ERS.Model.CashCarry
{
  /// <summary>
  /// 入帳清單資料模型，共用資訊與 Default 分錄模板
  /// </summary>
  public class CashCarryGeneralModel
  {
    /// <summary>
    /// 單據明細項次
    /// </summary>
    public string Item { get; set; }
    /// <summary>
    /// 單據號碼
    /// </summary>
    public string Rno { get; set; }
    /// <summary>
    /// 產生user Id
    /// </summary>
    public string UserId { get; set; }
    /// <summary>
    /// 公司地區 / site
    /// </summary>
    public string Area { get; set; }
    /// <summary>
    /// 費用類別
    /// </summary>
    public string Category { get; set; }
    /// <summary>
    /// 目前產生的 CarryNo
    /// </summary>
    public string CarryNo { get; set; }
    /// <summary>
    /// 單據頭部資料
    /// </summary>
    public CashHead Head { get; set; }
    /// <summary>
    /// 公司資訊代碼
    /// </summary>
    public BDCompanyCategory CompanyInfo { get; set; }
    /// <summary>
    /// 單據明細資料
    /// </summary>
    public List<CashDetail> Details { get; set; } = new();
    /// <summary>
    /// 發票資料
    /// </summary>
    public List<Invoice> Invoices { get; set; } = new();
    /// <summary>
    /// 發票字軌清單
    /// </summary>
    public List<BDInvoiceRail> BDInvoiceRails { get; set; } = new();
    /// <summary>
    /// 發票類型清單
    /// </summary>
    public List<BDInvoiceType> InvoiceTypes { get; set; } = new();
    /// <summary>
    /// 報銷情景清單
    /// </summary>
    public List<BDExpenseSenario> ExpenseSenarios { get; set; } = new();
    /// <summary>
    /// 銀行SAP編號清單
    /// </summary>
    public List<BDExpID> BDExpIDs { get; set; } = new();
    /// <summary>
    /// 申請人資訊
    /// </summary>
    public EmployeeInfo ApplicantInfo { get; set; }
    /// <summary>
    /// VCF Code 清單
    /// </summary>
    public List<VCFCode> VcfCodes { get; set; } = new();
    /// <summary>
    /// 供應商清單
    /// </summary>
    public List<BDVender> BdVenders { get; set; } = new();
    /// <summary>
    /// 31 付款對象代碼
    /// </summary>
    public string VendorCode { get; set; }
    /// <summary>
    /// Default 階段產生的分錄模板
    /// </summary>
    public List<CashCarrydetail> DefaultCarryDetails { get; set; } = new();
    /// <summary>
    /// 資料檢核是否通過
    /// </summary>
    public bool IsValid { get; set; }
    /// <summary>
    /// 檢核失敗時的結果
    /// </summary>
    public Result<string> FailResult { get; set; } = new();
  }

}

