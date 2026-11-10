using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model.CashCarry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.International.Converters.TraditionalChineseToSimplifiedConverter;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ERS.DomainServices
{
  public class CashCarryHeadDetailDomainService : CommonDomainService, ICashCarryHeadDetailDomainService
  {
    private readonly ICashHeadRepository _CashHeadRepository;
    private readonly ICashDetailRepository _CashDetailRepository;
    private readonly IAutoNoRepository _AutoNoRepository;
    private readonly ICashCarrydetailRepository _CashCarrydetailRepository;
    private readonly ICashCarryheadRepository _CashCarryheadRepository;
    private readonly IBDVenderCodeRepository _BdVenderCodeRepository;
    private readonly ICompanyRepository _CompanyRepository;
    private readonly IInvoiceRepository _InvoiceRepository;
    private readonly IBDExpenseSenarioRepository _BdExpenseSenarioRepository;
    private readonly IEmployeeInfoRepository _EmployeeInfoRepository;
    private readonly IBDInvoiceTypeRepository _BdInvoiceTypeRepository;
    private readonly IBDTaxRateRepository _BdTaxRateRepository;
    private readonly IAppConfigRepository _AppConfigRepository;
    private readonly IVCFCodeRepository _VcfCodeRepository;
    private readonly IBDInvoiceRailRepository _BdInvoiceRailRepository;
    private readonly IBDVenderRepository _BdVenderRepository;
    private readonly IBDInvoiceTypeRepository _BDInvoiceTypeRepository;
    private readonly ICurrencyDomainService _currencyDomainService;
    private readonly IBDExpIDRepository _bdExpIDRepository;
    private readonly IBDExpenseRepository _bdExpenseRepository;
    private readonly IBDTaxCategoryRepository _bdTaxCategoryRepository;
    private readonly IApprovalFlowRepository _ApprovalFlowRepository;
    private readonly ILogger<CashCarryHeadDetailDomainService> _Logger;

    /// <summary>
    /// 建構子
    /// </summary>
    public CashCarryHeadDetailDomainService(
      ICashHeadRepository CashHeadRepository,
      ICashDetailRepository CashDetailRepository,
      IAutoNoRepository AutoNoRepository,
      ICashCarrydetailRepository CashCarrydetailRepository,
      ICashCarryheadRepository CashCarryheadRepository,
      IBDVenderCodeRepository BdVenderCodeRepository,
      ICompanyRepository CompanyRepository,
      IInvoiceRepository InvoiceRepository,
      IBDExpenseSenarioRepository BdExpenseSenarioRepository,
      IEmployeeInfoRepository EmployeeInfoRepository,
      IBDInvoiceTypeRepository BdInvoiceTypeRepository,
      IBDTaxRateRepository BdTaxRateRepository,
      IAppConfigRepository AppConfigRepository,
      IVCFCodeRepository VcfCodeRepository,
      IBDInvoiceRailRepository BdInvoiceRailRepository,
      IBDVenderRepository BdVenderRepository,
      IBDInvoiceTypeRepository BDInvoiceTypeRepository,
      ICurrencyDomainService currencyDomainService,
      IBDExpIDRepository BdXPIDRepository,
      IBDExpenseRepository BdExpense,
      IBDTaxCategoryRepository bdTaxCategoryRepository,
      IApprovalFlowRepository ApprovalFlowRepository,
      ILogger<CashCarryHeadDetailDomainService> Logger
    )
    {
      _CashHeadRepository = CashHeadRepository;
      _CashDetailRepository = CashDetailRepository;
      _AutoNoRepository = AutoNoRepository;
      _CashCarrydetailRepository = CashCarrydetailRepository;
      _CashCarryheadRepository = CashCarryheadRepository;
      _BdVenderCodeRepository = BdVenderCodeRepository;
      _CompanyRepository = CompanyRepository;
      _InvoiceRepository = InvoiceRepository;
      _BdExpenseSenarioRepository = BdExpenseSenarioRepository;
      _EmployeeInfoRepository = EmployeeInfoRepository;
      _BdInvoiceTypeRepository = BdInvoiceTypeRepository;
      _BdTaxRateRepository = BdTaxRateRepository;
      _AppConfigRepository = AppConfigRepository;
      _VcfCodeRepository = VcfCodeRepository;
      _BdInvoiceRailRepository = BdInvoiceRailRepository;
      _BdVenderRepository = BdVenderRepository;
      _BDInvoiceTypeRepository = BDInvoiceTypeRepository;
      _currencyDomainService = currencyDomainService;
      _bdExpIDRepository = BdXPIDRepository;
      _bdExpenseRepository = BdExpense;
      _bdTaxCategoryRepository = bdTaxCategoryRepository;
      _ApprovalFlowRepository = ApprovalFlowRepository;
      _Logger = Logger;
    }

    /// <summary>
    /// 依公司別地區取得對應的語系名稱（與 ERS Host 註冊的 LanguageInfo / JSON culture 一致）
    /// </summary>
    private static string AreaToCultureName(string area)
    {
      if (string.IsNullOrWhiteSpace(area)) return "en";
      switch (area.ToUpperInvariant())
      {
        case "TW": return "zh-TW";
        case "CN": return "zh-CN";
        case "MX": return "en";
        case "VN": return "zh-TW";
        case "SG":
        case "MY":
        case "US":
        default: return "en";
      }
    }
    /// <summary>
    /// 依公司別地區設定目前執行緒的 Culture，使後續 L[] 多語取詞依公司地區取得
    /// </summary>
    private static void SetCurrentCultureByArea(string area)
    {
      string cultureName = AreaToCultureName(area);
      try
      {
        var culture = CultureInfo.GetCultureInfo(cultureName);
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
      }
      catch
      {
        // 若語系不存在則維持目前設定
      }
    }

    /// <summary>
    /// 入帳清單產生（重構版）
    /// 核心流程：
    /// 1. 刪除未拋帳資料
    /// 2. 建立資料集（讀取資料、基本檢核、不含地區判斷的預處理）
    /// 3. 產生通用 Default 模板（40 費用/稅金、50 預支金，完全不含地區判斷）
    /// 4. 各地區調整模板並產生 Header/31（設定 Reference、合併/拆分、補充欄位、產生 Header/31）
    /// 5. 寫入資料庫
    /// </summary>
    public async Task<Result<string>> SaveCashCarryHeadAndDetail(string rno, string userId)
    {
      Result<string> result = new Result<string>();
      try
      {
        // 若該單據有 Reversed 狀態
        bool hadReversed = await ReversedAddRef(rno, userId);
        if (hadReversed)
        {
          result.status = 1;
          result.data = rno;
          result.message = L["RequestSuccess"];
          return result;
        }

        // 刪除未拋帳資料
        await DeleteUnpostedCarryData(rno);

        // 建立所需資料集
        CashCarryGeneralModel generalModel = await PrepareCashCarryGeneralData(rno, userId);

        // 有檢核錯誤回傳
        if (!generalModel.IsValid)
          return generalModel.FailResult;

        // 後續多語依公司別地區取得
        SetCurrentCultureByArea(generalModel.Area);

        // 產生通用 Default 模板
        await DefaultCarryDetails(generalModel);

        // 各地區欄位處理並產生 Header/31
        CashCarryHeadDetailResult siteResult = await SiteHeadsAndDetails(generalModel);

        // 檢查並調整為 SA，並重新排序 SA 的 item
        CheckChangeToSA(siteResult, generalModel);

        // 檢查明細是否有需要移除的欄位（依 bd_tax_category 比對 AcctCode，相符則清空 TxtCode）
        await RemoveDetailTaxCodeAsync(siteResult);

        // 寫入DB
        await SaveCarryHeadAndDetailResult(siteResult, generalModel);

        result.status = 1;
        result.data = rno;
        result.message = L["RequestSuccess"];
      }
      catch (Exception ex)
      {
        result.status = 2;
        result.message = $"{L["AddFail"]}";
      }

      return result;
    }
    /// <summary>
    /// 若該單據的 carryHead 有 Reversed 狀態：先刪除所有 carryHead、carryDetail，
    /// 將對應 CashDetail 的 Reference 加上 "." 並寫回，再新增對應的 CashCarryhead & CashCarrydetail（新 Head 狀態為 Unposted）。
    /// </summary>
    private async Task<bool> ReversedAddRef(string rno, string userId)
    {
      List<CashCarryhead> reversedHeads = await (await _CashCarryheadRepository.WithDetailsAsync())
        .Where(c => c.Rno == rno && c.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString())
        .ToListAsync();

      if (!reversedHeads.Any())
        return false;

      // 如果是迴轉後又退回重新送出要重新產生入帳
      List<ApprovalFlow> finance1FutureFlows = await _ApprovalFlowRepository.GetApprovalFlowByRnoAndStepNameAndStatus(
        rno,
        ERSConsts.FinanceSignType.Finance1.ToValue(),
        ERSConsts.FormStatus.FutureApproval.ToValue());
      if (finance1FutureFlows.Any())
        return false;

      // 針對查詢出的 cashCarryHead 調整
      return await SetReversedWithRefAsync(rno, userId, reversedHeads, ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString());
    }

    /// <summary>
    /// 對指定 Head 清單先刪除再新增，Reference/ref 加 "."
    /// 並更新對應 CashDetail 的 Reference
    /// 新 Head 的 PostStatus 由參數指定
    /// </summary>
    public async Task<bool> SetReversedWithRefAsync(string rno, string userId, List<CashCarryhead> heads, string newPostStatus)
    {
      if (heads == null || !heads.Any())
        return false;

      Func<string, string> normalizeRef = s => string.IsNullOrWhiteSpace(s) ? string.Empty : s.Trim().TrimEnd('.');
      List<string> reversedReferences = heads
        .Select(h => normalizeRef(h.Reference))
        .Where(r => !string.IsNullOrEmpty(r))
        .Distinct()
        .ToList();

      List<Guid> headIds = heads.Select(h => h.Id).ToList();
      List<CashCarrydetail> detailsToCopy = await (await _CashCarrydetailRepository.WithDetailsAsync())
        .Where(d => headIds.Contains(d.CashCarryHeadID))
        .ToListAsync();

      List<CashCarryhead> newHeads = new List<CashCarryhead>();
      List<CashCarrydetail> newDetails = new List<CashCarrydetail>();
      foreach (CashCarryhead oldHead in heads.OrderBy(h => h.Seq))
      {
        string originalRef = normalizeRef(oldHead.Reference);
        string updatedReference = string.IsNullOrEmpty(originalRef) ? "." : (originalRef + ".").ToUpperInvariant();
        updatedReference = TakeLastChars(updatedReference, 16);
        Guid newHeadId = Guid.NewGuid();

        CashCarryhead newHead = (CashCarryhead)oldHead.Clone();
        newHead.SetId(newHeadId);
        newHead.CarryNo = oldHead.CarryNo;
        newHead.PostStatus = newPostStatus;
        newHead.Reference = updatedReference;
        newHead.cuser = userId;
        newHead.cdate = DateTime.Now;
        newHeads.Add(newHead);

        List<CashCarrydetail> oldDetailsForHead = detailsToCopy
          .Where(d => d.CashCarryHeadID == oldHead.Id)
          .OrderBy(d => d.item)
          .ToList();
        foreach (CashCarrydetail oldDetail in oldDetailsForHead)
        {
          CashCarrydetail newDetail = (CashCarrydetail)oldDetail.Clone();
          newDetail.SetId(Guid.NewGuid());
          newDetail.CarryNo = oldHead.CarryNo;
          newDetail.CashCarryHeadID = newHeadId;
          newDetail.@ref = updatedReference;
          newDetail.cuser = userId;
          newDetail.cdate = DateTime.Now;
          newDetails.Add(newDetail);
        }
      }

      if (detailsToCopy.Any())
        await _CashCarrydetailRepository.DeleteManyAsync(detailsToCopy);
      await _CashCarryheadRepository.DeleteManyAsync(headIds);

      if (reversedReferences.Any())
      {
        List<CashDetail> cashDetails = await _CashDetailRepository.GetCashDetailsByNo(rno);
        List<CashDetail> toUpdate = cashDetails
          .Where(d => reversedReferences.Contains(normalizeRef(d.Reference)))
          .ToList();
        foreach (CashDetail d in toUpdate)
        {
          string orig = normalizeRef(d.Reference);
          string updatedRef = string.IsNullOrEmpty(orig) ? "." : (orig + ".").ToUpperInvariant();
          d.Reference = TakeLastChars(updatedRef, 16);
        }
        if (toUpdate.Any())
          await _CashDetailRepository.UpdateManyAsync(toUpdate, autoSave: true);
      }

      if (newHeads.Any())
        await _CashCarryheadRepository.InsertManyAsync(newHeads, true);
      if (newDetails.Any())
        await _CashCarrydetailRepository.InsertManyAsync(newDetails, true);

      return true;
    }

    /// <summary>
    /// 刪除同 rno 的未拋帳資料
    /// </summary>
    private async Task DeleteUnpostedCarryData(string rno)
    {
      // 找到所有尚未拋帳的 Head
      List<Guid> unpostedCarryHeadIds = await (await _CashCarryheadRepository.WithDetailsAsync())
        .Where(c =>c.Rno == rno)
        .Select(c => c.Id)
        .ToListAsync();

      if (unpostedCarryHeadIds.Any())
      {
        // 先抓出對應 Detail 再一併刪除，確保資料乾淨
        List<CashCarrydetail> detailsToDelete = await (await _CashCarrydetailRepository.WithDetailsAsync())
          .Where(c => unpostedCarryHeadIds.Contains(c.CashCarryHeadID))
          .ToListAsync();
        await _CashCarrydetailRepository.DeleteManyAsync(detailsToDelete);
        await _CashCarryheadRepository.DeleteManyAsync(unpostedCarryHeadIds);
      }
    }
    /// <summary>
    /// 建立資料集 & 基本檢核 (無地區差異)
    /// </summary>
    private async Task<CashCarryGeneralModel> PrepareCashCarryGeneralData(string rno, string userId)
    {
      CashCarryGeneralModel generalModel = new CashCarryGeneralModel
      {
        Rno = rno,
        UserId = userId
      };

      // 取基本單據資料
      CashHead cashHead = await _CashHeadRepository.ReadCashHeadsByNo(rno);
      List<CashDetail> cashDetails = await _CashDetailRepository.GetCashDetailsByNo(rno);
      List<Invoice> invoices = (await _InvoiceRepository.ReadDetailsByNo(rno))?.ToList() ?? new List<Invoice>();

      // 確認是否有單據資訊
      if (cashHead == null || cashDetails == null || !cashDetails.Any())
      {
        generalModel.IsValid = false;
        generalModel.FailResult.status = 2;
        generalModel.FailResult.message = L["RnoHaveNoData"];
        return generalModel;
      }

      // 人員資訊
      List<EmployeeInfo> userInfo = await (await _EmployeeInfoRepository.WithDetailsAsync())
          .AsNoTracking()
          .ToListAsync();

      // 取公司與地區資訊，後續決定地區邏輯
      BDCompanyCategory companyInfo = await (await _CompanyRepository.WithDetailsAsync())
        .Where(c => c.CompanyCategory == cashHead.company)
        .FirstOrDefaultAsync();
      string area = companyInfo?.Area ?? string.Empty;
      // 如果有缺補上
      cashHead.companysap = !string.IsNullOrEmpty(cashHead.companysap) ? cashHead.companysap : companyInfo.CompanySap;
      cashHead.companysap ??= companyInfo.CompanySap;

      // 費用類別
      string category = await GetCategoryByFormCode(cashHead.formcode);

      // 是否為批量報銷
      bool isBatchReimbursement = cashHead.formcode == ERSConsts.FormCode.CASH_4.ToString();

      // 取費用情境
      List<BDExpenseSenario> bdExpenseSenarios = await (await _BdExpenseSenarioRepository.WithDetailsAsync())
        .Where(b => b.company == cashHead.company && b.category == category)
        .ToListAsync();

      // 取 Vendor Code 付款人代碼
      string vendorCode = await _BdVenderCodeRepository.GetVenderCode(cashHead.company, cashHead.bank);
      bool isByVcfCode = await GetValueBycompany("getVendorCodeByVcf", cashHead.company);
      // 取 vcf 清單 linetext 使用
      List<VCFCode> vcfCodeList = (await _VcfCodeRepository.WithDetailsAsync()).Where(w => w.AccountGroup == "Z201" || w.AccountGroup == "Z202").ToList();
      // 特定公司 VendorCode 從 vcf 取得
      if (isByVcfCode)
      {
        string vatNum = "EM_" + cashHead.payeeId;
        VCFCode vcfCode = vcfCodeList.FirstOrDefault(w => w.VatNumber == vatNum);
        if (vcfCode != null)
        {
          vendorCode = vcfCode.AccountNumber;
        }
      }
      generalModel.VendorCode = vendorCode;

      // 預處理各明細資訊（不含地區判斷的部分）
      foreach (CashDetail detail in cashDetails)
      {
        // 明細上沒有 paytyp 用 head 補齊支付方式與付款對象
        detail.paytyp = string.IsNullOrEmpty(detail.paytyp) ? cashHead.PaymentWay : detail.paytyp;
        detail.payeeid = string.IsNullOrEmpty(detail.payeeid) ? cashHead.payeeId : detail.payeeid;
        detail.payeedeptid = userInfo.FirstOrDefault(s => s.emplid.ToUpper() == detail.payeeid.ToUpper()).deptid;
        // 明細上沒有vendor補上vendor
        detail.vendorCode = string.IsNullOrEmpty(detail.vendorCode) ? cashHead.vendor : detail.vendorCode;
        // 明細上沒有本未幣補上
        detail.baseamt ??= (detail.amount1 ?? 0m) * (detail.rate ?? 1m);
        // 明細本位幣補齊
        detail.taxexpensebaseamount ??= (detail.taxexpense ?? 0m) * (detail.rate ?? 1m);
        // 明細稅基本位幣補齊
        detail.taxbasebaseamount ??= (detail.taxbaseamount ?? 0m) * (detail.rate ?? 1m);
        // 明細公司代碼補齊
        detail.companycode ??= cashHead.companysap;
        // 明細projectCode補齊
        detail.projectcode ??= cashHead.projectcode;
        // 明細 summary 避免空
        detail.summary ??= string.Empty;

        // 如果只有對應一張發票且有發票號碼放入 invoice
        List<Invoice> detailInvoices = invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
        if (detailInvoices != null && detailInvoices.Count == 1)
        {
          Invoice invoice = detailInvoices.First();
          // 明細放入發票號碼 & 稅金
          if (!string.IsNullOrEmpty(invoice.invno) && string.IsNullOrEmpty(detail.invoice))
            detail.invoice = invoice.invno;
          // 廠商沒稅金 其他的如果明細已經有則放入 如果空或是0則去發票取
          detail.taxexpense = isBatchReimbursement ? 0 : detail.taxexpense == 0 ? invoice.taxamount : detail.taxexpense;
          // 稅損計算 個人承擔才需計算
          detail.TaxLoss = invoice.undertaker == "self" ? invoice.taxloss : 0;
        }

        // 如果有多張發票稅金加總寫入明細
        if (detailInvoices != null && detailInvoices.Count > 0)
        {
          // 廠商沒稅金 其他的如果明細已經有則放入 如果空或是0則去發票取
          detail.taxexpense = isBatchReimbursement ? 0 : detail.taxexpense == 0 ? detailInvoices.Sum(i => i.taxamount ?? 0) : detail.taxexpense;
          // 稅損計算 個人承擔才需計算
          decimal TaxLoss = detailInvoices.Where(i => i.undertaker == "self").Sum(i => i.taxloss);
          detail.TaxLoss = detailInvoices.Where(i => i.undertaker == "self").Sum(i => i.taxloss);
          // 批量 如果稅損大於明細金額
          if (TaxLoss > detail.amount1 && isBatchReimbursement)
          {
            // 將所有發票對應明細往後移一張
            foreach (var invoice in detailInvoices)
            {
              invoice.seq += 1;
            }
            // 並移除該明細上的稅損
            detail.TaxLoss = 0;
          }
        }

        // 調整該明細發票之金額
        if (detailInvoices != null)
        {
          foreach (var invoice in detailInvoices)
          {
            // 扣除個人承擔稅損
            invoice.oamount = invoice.undertaker == "self" ? invoice.oamount - invoice.taxloss : invoice.oamount;
          }
        }

        // 調整各明細之金額 (扣除個人承擔稅金 tax_loss)
        if (detail.TaxLoss > 0)
        {
          decimal rate = detail.rate.HasValue && detail.rate.Value != 0m ? detail.rate.Value : 1m;
          detail.amount1 = (detail.amount1 ?? 0m) - Math.Round(detail.TaxLoss / rate, 2, MidpointRounding.AwayFromZero);
          detail.baseamt = (detail.baseamt ?? 0m) - detail.TaxLoss;
        }

        // 將確保稅金部分不會有 null
        detail.taxexpense ??= 0;
        detail.taxexpensebaseamount = detail.taxexpense * (detail.rate ?? 1m);
      }

      // 完成資料準備回填 model
      generalModel.Head = cashHead;
      generalModel.Details = cashDetails;
      generalModel.Invoices = invoices;
      generalModel.Area = area;
      generalModel.Category = category;
      generalModel.ExpenseSenarios = bdExpenseSenarios;
      generalModel.VcfCodes = vcfCodeList;
      // 申請人資訊
      generalModel.ApplicantInfo = userInfo.FirstOrDefault(s => s.emplid.ToUpper() == cashHead.cuser.ToUpper());
      generalModel.CompanyInfo = companyInfo;
      generalModel.IsValid = true;
      return generalModel;
    }
    /// <summary>
    /// 產生 Default 模板分錄 (40/50/稅務)
    /// 此階段產生的分錄為「通用模板」，包含：
    /// 1. 依部門拆分的 40 費用分錄（未稅）
    /// 2. 依部門拆分的 40 稅金分錄
    /// 3. 50 預支金/保留款分錄
    /// 後續由各地區方法決定是否合併、調整或補充欄位
    /// </summary>
    private async Task DefaultCarryDetails(CashCarryGeneralModel generalModel)
    {
      // 清空 Default 模板
      generalModel.DefaultCarryDetails.Clear();

      // 跟著單據的流水號
      generalModel.CarryNo = await _AutoNoRepository.CreateAccountNo();

      foreach (CashDetail detail in generalModel.Details)
      {
        // 是否為薪資請款
        bool isSalary = detail.formcode == ERSConsts.FormCode.CASH_X.ToString();
        // 是否為廠商與總務報銷
        bool isMassReimbursement = detail.formcode == ERSConsts.FormCode.CASH_5.ToString();
        // 是否為批量
        bool isBatchReimbursement = detail.formcode == ERSConsts.FormCode.CASH_4.ToString();
        // 是廠商與總務報銷
        bool isVendor = generalModel.Head.expensetype == "Vendor";
        // 找出明細對應的發票
        List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
        // 報銷情景
        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios.FirstOrDefault(e => e.Id == detail.senarioid);
        // 確認部門是否為 Json 樣式並做解析
        List<departCost> departmentCosts = ParseDepartmentCosts(
            detail.deptid, detail.amount1, detail.baseamt, detail.taxexpense, detail.taxexpensebaseamount, detail.rate
        );

        // 明細原始金額準備 加上絕對值處理(廠商會有負數情況調帳)
        decimal lineAmt = Math.Abs(detail.amount1 ?? 0m);
        decimal lineBaseAmt = Math.Abs(detail.baseamt ?? 0m);
        decimal lineTaxAmt = Math.Abs(detail.taxexpense ?? 0m);
        decimal lineTaxExpBaseAmt = Math.Abs(detail.taxexpensebaseamount ?? 0m);
        // 稅基
        decimal lineTaxBaseAmt = detail.taxbaseamount ?? 0m;
        decimal lineTaxBaseBaseAmt = detail.taxbasebaseamount ?? 0m;

        // 根據發票數量分三種情況處理
        // 對應一張發票以下
        // 有費用分攤
        // 廠商
        if (detailInvoices.Count <= 1 || departmentCosts.Count > 1 || isBatchReimbursement)
        {
          // 明細預設Reference，後續可被地區調整
          detail.Reference = SetReferenceDefault(generalModel.Head, detail, generalModel.Details);

          // 多個部門產生額外稅前費用分錄
          foreach (departCost dept in departmentCosts)
          {
            decimal pct = dept.percent / 100m;
            if (pct <= 0)
              continue;

            // 分攤後金額（含稅）
            decimal deptAmt = dept.amount;
            decimal deptBaseAmt = (decimal)(dept.baseamount);
            decimal deptTaxExpAmt = dept.DeductableTaxAmount;
            decimal deptTaxExpBaseAmt = dept.BasedeductableTaxAmount >= 0
              ? dept.BasedeductableTaxAmount
              : Math.Round((decimal)(dept.DeductableTaxAmount * detail.rate), 2);
            // 稅基
            decimal deptTaxBaseAmt = Math.Round(lineTaxBaseAmt * pct, 2);
            decimal deptTaxBaseBaseAmt = Math.Round(lineTaxBaseBaseAmt * pct, 2);

            // Default 模板不做「稅金四捨五入到整數」判斷；是否合併/四捨五入由各地區方法決定
            bool hasTax = deptTaxExpAmt != 0m || deptTaxExpBaseAmt != 0m || deptTaxBaseAmt != 0m || deptTaxBaseBaseAmt != 0m;

            // 40費用（未稅）
            decimal amount1 = deptAmt - deptTaxExpAmt;
            decimal amount2 = deptBaseAmt - deptTaxExpBaseAmt;

            if (amount1 > 0 || amount2 > 0)
            {
              // 40 借方分錄（未稅）
              CashCarrydetail expenseLine40 = new CashCarrydetail
              {
                docdate = detail.rdate ?? DateTime.Now,
                BasLinDate = DateTime.Now,
                basecurr = generalModel.CompanyInfo.BaseCurrency,
                rate = detail.rate ?? 1,
                @ref = detail.Reference,
                // 先使用 Enum.ToString() 避免Value相同判斷錯誤
                PostKey = ERSConsts.SAPPostingKeyEnum.Debit.ToString(),
                AcctCode = detail.acctcode,
                Actamt1 = deptAmt - deptTaxExpAmt,
                Actamt2 = deptBaseAmt - deptTaxExpBaseAmt,
                // 只壓31但必填所以放空
                ref1 = "",
                ref3 = generalModel.Rno,
                CarryItem = detail.seq,
                // 成本部門
                costcenter = await GetCostcenter(generalModel.Head, detail, bdExpSenario, dept.deptId),
                order = detail.projectcode?.ToUpperInvariant(),
                formcode = detail.formcode,
                bank = detail.bank,
                rno = generalModel.Rno,
                company = generalModel.Head.company
              };
              generalModel.DefaultCarryDetails.Add(expenseLine40);
            }

            // 產生 40 稅金分錄(非廠商與總務報銷)
            if (hasTax && !isMassReimbursement)
            {
              // 產生稅金借方分錄，保留與費用一致的參考資訊
              CashCarrydetail expenseLine40Tax = new CashCarrydetail
              {
                docdate = detail.rdate ?? DateTime.Now,
                BasLinDate = DateTime.Now,
                basecurr = generalModel.CompanyInfo.BaseCurrency,
                rate = detail.rate ?? 1,
                @ref = detail.Reference,
                // 先使用 Enum.ToString() 避免Value相同判斷錯誤
                PostKey = ERSConsts.SAPPostingKeyEnum.DebitTax.ToString(),
                AcctCode = "15033100",
                // 金額欄位（稅金）
                Actamt1 = deptTaxExpAmt,
                Actamt2 = deptTaxExpBaseAmt,
                // 稅前金額
                TaxAmt1 = deptAmt - deptTaxExpAmt,
                TaxAmt2 = deptBaseAmt - deptTaxExpBaseAmt,
                // 只壓31但必填所以放空
                ref1 = "",
                ref3 = generalModel.Rno,
                CarryItem = detail.seq,
                // 其他通用欄位
                formcode = detail.formcode,
                bank = detail.bank,
                rno = generalModel.Rno,
                company = generalModel.Head.company
              };
              generalModel.DefaultCarryDetails.Add(expenseLine40Tax);
            }
            else if (hasTax && isMassReimbursement)
            {
              decimal taxBaseAmountSum = 0m;
              decimal taxBaseBaseAmountSum = 0m;
              // 如果有 invoice 不為空
              if (!string.IsNullOrEmpty(detail.invoice))
              {
                // 若同一個 ref 已經有任一筆稅金分錄帶入 TaxAmt1(稅基)，則不要再自動產生稅基
                // 避免多筆稅金分錄時，稅基被重複帶入造成加總兩次
                bool hasTaxBaseAlready = generalModel.DefaultCarryDetails.Any(c =>
                  c.@ref == detail.Reference && (c.TaxAmt1 ?? 0m) != 0m);
                // 總稅基只計算一次
                if (!hasTaxBaseAlready)
                {
                  // 取所有相同 invoice 的明細將 amount1 加總（僅取未填稅金者）作為稅前金額
                  taxBaseAmountSum = generalModel.Details
                    .Where(d => d.invoice == detail.invoice)
                    .Sum(d => d.amount1 ?? 0m);
                  // 減去所有稅金
                  decimal totalTax = generalModel.Details
                    .Where(d => d.invoice == detail.invoice)
                    .Sum(d => d.taxexpense ?? 0m);
                  taxBaseAmountSum = taxBaseAmountSum - totalTax;
                  taxBaseBaseAmountSum = taxBaseAmountSum * (detail.rate ?? 1m);
                }
              }

              // 廠商與總務報銷"稅基"欄位共用"本位幣稅金"因此拉出來獨立調整
              CashCarrydetail expenseLine40Tax = new CashCarrydetail
              {
                docdate = detail.rdate ?? DateTime.Now,
                BasLinDate = DateTime.Now,
                basecurr = generalModel.CompanyInfo.BaseCurrency,
                rate = detail.rate ?? 1,
                @ref = detail.Reference,
                // 先使用 Enum.ToString() 避免Value相同判斷錯誤
                PostKey = ERSConsts.SAPPostingKeyEnum.DebitTax.ToString(),
                AcctCode = "15033100",
                // 金額欄位（稅金）
                Actamt1 = deptTaxExpAmt,
                Actamt2 = deptTaxExpBaseAmt,
                // 稅前金額(有用戶填入稅基用稅基，沒有則用加總)
                TaxAmt1 = deptTaxBaseAmt == 0 ? taxBaseAmountSum : deptTaxBaseAmt,
                TaxAmt2 = deptTaxBaseBaseAmt == 0 ? taxBaseBaseAmountSum : deptTaxBaseBaseAmt,
                // 只壓31但必填所以放空
                ref1 = "",
                ref3 = generalModel.Rno,
                CarryItem = detail.seq,
                // 其他通用欄位
                formcode = detail.formcode,
                bank = detail.bank,
                rno = generalModel.Rno,
                company = generalModel.Head.company,
                // 廠商與總務報銷 原本廠商無稅基(非關稅)則放統一編號
                unifycode = deptTaxBaseAmt == 0 && lineAmt > 0 && isVendor ? detail.unifycode : "",
              };
              generalModel.DefaultCarryDetails.Add(expenseLine40Tax);
            }
          }
        }
        // 對應多張發票
        else if (lineAmt >= 0m)
        {
          for (int invoiceIndex = 0; invoiceIndex < detailInvoices.Count; invoiceIndex++)
          {
            Invoice invoice = detailInvoices[invoiceIndex];

            // 此發票分配到的金額
            decimal invoiceAmt = Math.Round(invoice.oamount ?? 0, 2);
            decimal invoiceBaseAmt = Math.Round((invoice.oamount ?? 0) * (detail.rate ?? 1), 2);
            decimal invoiceTaxExpAmt = Math.Round(invoice.taxamount ?? 0, 2);
            decimal invoiceTaxExpBaseAmt = Math.Round((invoice.taxamount ?? 0) * (detail.rate ?? 1), 2);

            // 發票明細的 Reference
            string invoiceReference = SetReferenceDefault(
              generalModel.Head,
              detail,
              generalModel.Details,
              string.IsNullOrEmpty(invoice.invno) ? detail.rno : TakeLastChars(invoice.invno, 16));

            // 對每一張發票進行部門切分
            foreach (departCost dept in departmentCosts)
            {
              decimal pct = dept.percent / 100m;
              if (pct <= 0)
                continue;

              // 分攤後金額（含稅）- 基於此發票的金額
              decimal deptAmt = Math.Round(invoiceAmt * pct, 2);
              decimal deptBaseAmt = Math.Round(invoiceBaseAmt * pct, 2);
              decimal deptTaxExpAmt = Math.Round(invoiceTaxExpAmt * pct, 2);
              decimal deptTaxExpBaseAmt = Math.Round(invoiceTaxExpBaseAmt * pct, 2);

              // Default 模板不做「稅金四捨五入到整數」判斷；是否合併/四捨五入由各地區方法決定
              bool hasTax = deptTaxExpAmt != 0m && deptTaxExpBaseAmt != 0m && !string.IsNullOrEmpty(invoice.invno);

              // 40 借方分錄（未稅）
              CashCarrydetail expenseLine40 = new CashCarrydetail
              {
                docdate = detail.rdate ?? DateTime.Now,
                BasLinDate = DateTime.Now,
                basecurr = generalModel.CompanyInfo.BaseCurrency,
                rate = detail.rate ?? 1,
                @ref = invoiceReference,
                // 先使用 Enum.ToString() 避免Value相同判斷錯誤
                PostKey = ERSConsts.SAPPostingKeyEnum.Debit.ToString(),
                AcctCode = detail.acctcode,
                Actamt1 = deptAmt - deptTaxExpAmt,
                Actamt2 = deptBaseAmt - deptTaxExpBaseAmt,
                // 只壓31但必填所以放空
                ref1 = "",
                ref3 = generalModel.Rno,
                CarryItem = detail.seq,
                // 成本部門
                costcenter = await GetCostcenter(generalModel.Head, detail, bdExpSenario, dept.deptId),
                order = generalModel.Head.projectcode?.ToUpperInvariant(),
                formcode = detail.formcode,
                bank = detail.bank,
                rno = generalModel.Rno,
                company = generalModel.Head.company
              };
              generalModel.DefaultCarryDetails.Add(expenseLine40);

              // 產生稅金分錄（40 稅金）
              if (hasTax)
              {
                // 產生稅金借方分錄，保留與費用一致的參考資訊
                CashCarrydetail expenseLine40Tax = new CashCarrydetail
                {
                  docdate = detail.rdate ?? DateTime.Now,
                  BasLinDate = DateTime.Now,
                  basecurr = generalModel.CompanyInfo.BaseCurrency,
                  rate = detail.rate ?? 1,
                  @ref = invoiceReference,
                  // 先使用 Enum.ToString() 避免Value相同判斷錯誤
                  PostKey = ERSConsts.SAPPostingKeyEnum.DebitTax.ToString(),
                  AcctCode = "15033100",
                  // 金額欄位（稅金）
                  Actamt1 = deptTaxExpAmt,
                  Actamt2 = deptTaxExpBaseAmt,
                  // 稅前金額
                  TaxAmt1 = deptAmt - deptTaxExpAmt,
                  TaxAmt2 = deptBaseAmt - deptTaxExpBaseAmt,
                  // 只壓31但必填所以放空
                  ref1 = "",
                  ref3 = generalModel.Rno,
                  CarryItem = detail.seq,
                  // 其他通用欄位
                  formcode = detail.formcode,
                  bank = detail.bank,
                  rno = generalModel.Rno,
                  company = generalModel.Head.company
                };
                generalModel.DefaultCarryDetails.Add(expenseLine40Tax);
              }
            }
          }
        }

        decimal retentionAmt = 0m;
        decimal retentionBaseAmt = 0m;
        // 這三個欄位只要有資料都必須產生 50 line
        if (detail.advanceamount > 0m)
        {
          // 預支金
          retentionAmt = detail.advanceamount ?? 0m;
          retentionBaseAmt = detail.advanceamount ?? 0m;
          string deptIdForCost = departmentCosts.Any() ? departmentCosts.First().deptId : (detail.costdeptid ?? detail.deptid ?? "");
          List<CashCarrydetail> expenseLines50 = await GenerateAdvanceCarryDetails(generalModel.Head, detail, bdExpSenario, deptIdForCost, generalModel.CompanyInfo, retentionAmt, retentionBaseAmt, generalModel.DefaultCarryDetails);
          if (expenseLines50.Count > 0)
          {
            generalModel.DefaultCarryDetails.AddRange(expenseLines50);
          }
        }
        // OCR 辨識 ISR 保留款
        if (detail.retentionISR > 0m)
        {
          retentionAmt = detail.retentionISR ?? 0m;
          retentionBaseAmt = detail.retentionISR ?? 0m;
          string deptIdForCost = departmentCosts.Any() ? departmentCosts.First().deptId : (detail.costdeptid ?? detail.deptid ?? "");
          List<CashCarrydetail> expenseLines50 = await GenerateAdvanceCarryDetails(generalModel.Head, detail, bdExpSenario, deptIdForCost, generalModel.CompanyInfo, retentionAmt, retentionBaseAmt, generalModel.DefaultCarryDetails);
          if (expenseLines50.Count > 0)
          {
            generalModel.DefaultCarryDetails.AddRange(expenseLines50);
          }
        }
        // OCR 辨識 IVA 保留款
        if (detail.retentionIVA > 0m)
        {
          retentionAmt = detail.retentionIVA ?? 0m;
          retentionBaseAmt = detail.retentionIVA ?? 0m;
          string deptIdForCost = departmentCosts.Any() ? departmentCosts.First().deptId : (detail.costdeptid ?? detail.deptid ?? "");
          List<CashCarrydetail> expenseLines50 = await GenerateAdvanceCarryDetails(generalModel.Head, detail, bdExpSenario, deptIdForCost, generalModel.CompanyInfo, retentionAmt, retentionBaseAmt, generalModel.DefaultCarryDetails);
          if (expenseLines50.Count > 0)
          {
            generalModel.DefaultCarryDetails.AddRange(expenseLines50);
          }
        }
      }
    }
    /// <summary>
    /// 產生 50 分錄（預支金／保留款）；明細 Reference 為空時，依同 seq 的 40 費用加稅金按發票彙總後沖銷，含稅發票先沖滿
    /// </summary>
    private async Task<List<CashCarrydetail>> GenerateAdvanceCarryDetails(CashHead head, CashDetail detail, BDExpenseSenario bdExpSenario, string deptId, BDCompanyCategory company, decimal retentionAmt, decimal retentionBaseAmt, List<CashCarrydetail> defaultCarryDetails, bool isNegativeAmount = false)
    {
      List<CashCarrydetail> lines = new List<CashCarrydetail>();
      if (retentionAmt <= 0m)
      {
        return lines;
      }

      if (!string.IsNullOrWhiteSpace(detail.Reference))
      {
        lines.Add(await CreateAdvanceCarryLine50Async(head, detail, bdExpSenario, deptId, company, retentionAmt, retentionBaseAmt, detail.Reference, isNegativeAmount));
        return lines;
      }

      string debitPostKey = ERSConsts.SAPPostingKeyEnum.Debit.ToString();
      string debitTaxPostKey = ERSConsts.SAPPostingKeyEnum.DebitTax.ToString();
      // 預支金須沖銷整張發票含稅金額，稅金分錄需與費用分錄一併計入同 ref 的可沖銷額度
      List<CashCarrydetail> scopedLines = defaultCarryDetails
        .Where(c => c.CarryItem == detail.seq && (c.PostKey == debitPostKey || c.PostKey == debitTaxPostKey))
        .ToList();
      // 含稅發票先沖滿，差額留在無稅金的發票，避免拆開可抵扣稅額；同類型維持原本產生順序
      List<(string Ref, decimal Amt1, decimal Amt2)> refAmounts = scopedLines
        .GroupBy(c => c.@ref ?? "")
        .OrderByDescending(g => g.Any(c => c.PostKey == debitTaxPostKey && c.Actamt1 != 0m))
        .ThenBy(g => scopedLines.FindIndex(c => (c.@ref ?? "") == g.Key))
        .Select(g => (Ref: g.Key, Amt1: g.Sum(c => c.Actamt1), Amt2: g.Sum(c => c.Actamt2)))
        .ToList();

      if (refAmounts.Count == 0)
      {
        lines.Add(await CreateAdvanceCarryLine50Async(head, detail, bdExpSenario, deptId, company, retentionAmt, retentionBaseAmt, detail.Reference ?? "", isNegativeAmount));
        return lines;
      }

      decimal remainingAmt = retentionAmt;
      decimal remainingBase = retentionBaseAmt;

      foreach ((string lineRef, decimal lineAmt1, decimal lineAmt2) in refAmounts)
      {
        if (remainingAmt <= 0m)
        {
          break;
        }

        if (lineAmt1 <= 0m)
        {
          continue;
        }

        decimal takeAmt1 = Math.Min(remainingAmt, lineAmt1);
        decimal takeAmt2 = Math.Round(lineAmt2 * (takeAmt1 / lineAmt1), 2);
        takeAmt2 = Math.Min(Math.Max(takeAmt2, 0m), remainingBase);

        lines.Add(await CreateAdvanceCarryLine50Async(head, detail, bdExpSenario, deptId, company, takeAmt1, takeAmt2, lineRef, isNegativeAmount));

        remainingAmt -= takeAmt1;
        remainingBase -= takeAmt2;
      }

      if (remainingAmt > 0m)
      {
        string trailingRef = refAmounts.Last().Ref;
        lines.Add(await CreateAdvanceCarryLine50Async(head, detail, bdExpSenario, deptId, company, remainingAmt, Math.Max(remainingBase, 0m), trailingRef, isNegativeAmount));
      }

      return lines;
    }

    /// <summary>
    /// 建立單筆 50（預支金／保留款）分錄。
    /// </summary>
    private async Task<CashCarrydetail> CreateAdvanceCarryLine50Async(CashHead head, CashDetail detail, BDExpenseSenario bdExpSenario, string deptId, BDCompanyCategory company, decimal actAmt1, decimal actAmt2, string reference, bool isNegativeAmount)
    {
      return new CashCarrydetail
      {
        docdate = detail.rdate ?? DateTime.Now,
        BasLinDate = DateTime.Now,
        basecurr = company.BaseCurrency,
        rate = detail.rate ?? 1,
        @ref = reference ?? "",
        PostKey = ERSConsts.SAPPostingKeyEnum.Advance.ToString(),
        AcctCode = isNegativeAmount ? detail.acctcode : "15039000",
        Actamt1 = actAmt1,
        Actamt2 = actAmt2,
        costcenter = isNegativeAmount ? await GetCostcenter(head, detail, bdExpSenario, deptId) : "",
        ref1 = "",
        ref3 = detail.rno,
        CarryItem = detail.seq,
        formcode = detail.formcode,
        bank = detail.bank,
        rno = detail.rno,
        company = company.company,
      };
    }
    /// <summary>
    /// 依 Site 規則調整欄位並產生最終 Header 與 Detail
    /// </summary>
    private async Task<CashCarryHeadDetailResult> SiteHeadsAndDetails(CashCarryGeneralModel generalModel)
    {
      // 依地區調整模板並產生 Header/31
      switch (generalModel.Area)
      {
        case "TW":
          return await AdjustTWHeadsAndDetails(generalModel);
        case "CN":
          return await AdjustCNHeadsAndDetails(generalModel);
        case "US":
          return await AdjustUSHeadsAndDetails(generalModel);
        case "MX":
          return await AdjustMXHeadsAndDetails(generalModel);
        case "MY":
          return await AdjustMYHeadsAndDetails(generalModel);
        case "VN":
          return await AdjustVNHeadsAndDetails(generalModel);
        case "SG":
          return await AdjustSGHeadsAndDetails(generalModel);
        case "PH":
          return await AdjustPHHeadsAndDetails(generalModel);
        case "CZ":
        case "JP":
        default:
          return await AdjustTWHeadsAndDetails(generalModel);
      }
    }

    /// <summary>
    /// TW：調整 Default 模板並使用共用方法產生 Header 與 31 分錄
    /// </summary>
    private async Task<CashCarryHeadDetailResult> AdjustTWHeadsAndDetails(CashCarryGeneralModel generalModel)
    {
      List<CashCarrydetail> allDetails = new List<CashCarrydetail>();
      CashCarryHeadDetailResult result = new CashCarryHeadDetailResult();
      // 單據類型判斷
      bool isSalary = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString();
      bool isMassReimburse = generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString();
      bool isEntertainment = generalModel.Head.formcode == ERSConsts.FormCode.CASH_2A.ToString();
      // 取發票字軌
      generalModel.BDInvoiceRails = await _BdInvoiceRailRepository.GetBDInvoiceRailList();
      // 發票類型
      generalModel.InvoiceTypes = await _BDInvoiceTypeRepository.GetInvoiceTypesByArea(generalModel.Area);
      // 取供應商資訊
      generalModel.BdVenders = await (await _BdVenderRepository.WithDetailsAsync()).AsNoTracking().ToListAsync();

      // 處理每個 CashDetail，設定 Reference 並調整對應的 Default 分錄
      foreach (CashDetail detail in generalModel.Details)
      {
        // 取報銷情景
        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios?.FirstOrDefault(e => e.Id == detail.senarioid);
        // 取報銷情景-費用類別（依 expenseCode + area 取對應名稱）
        string bDExpense = "";
        if (!string.IsNullOrWhiteSpace(bdExpSenario?.expensecode))
        {
          bDExpense = await _bdExpenseRepository.GetExpenseNameByCodeAndArea(bdExpSenario.expensecode, generalModel.Area);
        }
        // 判斷是否可抵扣稅金
        bool isVatDeductable;
        if (isMassReimburse)
          // 廠商與總務報銷固定可以抵扣
          isVatDeductable = true;
        else
          // 其餘則根據報銷情景
          isVatDeductable = bdExpSenario?.isvatdeductable ?? false;
        // 找出明細對應的發票
        List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
        // 給予發票TaxCode
        SetInvoiceTaxCodeForTw(detailInvoices, generalModel.BDInvoiceRails, generalModel.InvoiceTypes);
        // 取唯一發票（或無發票）
        Invoice invoice = detailInvoices.Count == 1 ? detailInvoices.First() : new Invoice();

        // 取此明細對應的所有 Default 分錄
        List<CashCarrydetail> detailCarries = generalModel.DefaultCarryDetails
          .Where(c => c.CarryItem == detail.seq)
          .ToList();

        // 提前取得 TaxCode 以判斷是否需要合併稅金
        string taxCode = GetTaxCodeForTW(detail, bdExpSenario, invoice, generalModel);
        if (isSalary)
        {
          taxCode = "RN";
        }
        // NTD 稅金四捨五入後 < 0 無條件合併
        bool enableNegativeRoundedTaxMerge = string.Equals(detail.currency, "NTD", StringComparison.OrdinalIgnoreCase);
        bool hasNegativeRoundedTax = false;
        if (enableNegativeRoundedTaxMerge)
        {
          hasNegativeRoundedTax = detailCarries
            .Where(c => c.PostKey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString())
            .Any(c => Math.Round(c.Actamt2, 0, MidpointRounding.AwayFromZero) < 0m);
        }

        if (enableNegativeRoundedTaxMerge && hasNegativeRoundedTax)
        {
          MergeExpenseAndTaxLines(detailCarries);
        }
        else
        {
          // 如果不可抵扣或 TaxCode 為 RN，使用共用方法合併未稅和稅金分錄
          if (!isVatDeductable || taxCode == "RN")
            MergeExpenseAndTaxLines(detailCarries);
        }

        // 調整每個 Default 分錄的欄位
        foreach (CashCarrydetail carry in detailCarries)
        {
          bool is50Line = carry.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString();
          // 根據 PostKey 類型設定欄位
          switch (carry.PostKey)
          {
            // 損益分錄(費用)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Debit.ToString():
              carry.TxtCode = taxCode;
              carry.linetext = GetLineText(generalModel, bDExpense, detail, is50Line);
              carry.unifycode = GetUnifyCodeForTW(taxCode, invoice?.sellerTaxId, detail.unifycode, generalModel.Details);
              carry.certificate = taxCode == "21" ? "1" : "";
              break;
            // 資產負債(稅金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString():
              carry.TxtCode = taxCode;
              carry.linetext = taxCode;
              carry.unifycode = GetUnifyCodeForTW(taxCode, invoice?.sellerTaxId, detail.unifycode, generalModel.Details);
              carry.certificate = taxCode == "21" ? "1" : "";
              break;
            // 資產負債(預支金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Advance.ToString():
              carry.linetext = GetLineText(generalModel, bDExpense, detail, is50Line);
              break;
          }
          // 其餘共同欄位處裡
          carry.asinmnt = GetAssignment(generalModel.Head, detail, bdExpSenario, is50Line);
          // TW：所有金額欄位四捨五入到整數位
          carry.Actamt2 = Math.Round(carry.Actamt2, 0, MidpointRounding.AwayFromZero);
          if (carry.TaxAmt2.HasValue)
            carry.TaxAmt2 = Math.Round(carry.TaxAmt2.Value, 0, MidpointRounding.AwayFromZero);
          // 薪資放需款日期，其餘放入帳日期
          carry.BasLinDate = isSalary ? carry.docdate : DateTime.Now;
          // 除了廠商與總務報銷外幣以外，其他 formcode 貨幣欄位皆等於 basecurr
          if (!isMassReimburse)
          {
            carry.Actamt1 = carry.Actamt2;
            carry.TaxAmt1 = carry.TaxAmt2;
            carry.rate = 1m;
          }
          // 交際可能多發票拆分
          if (isEntertainment)
          {
            foreach (Invoice detailInvoice in detailInvoices)
            {
              // 判斷 doc date
              if (IsSimilarRno(carry.@ref, detailInvoice.invno))
              {
                carry.docdate = detailInvoice.invdate;
              }
            }
          }
          else
          {
            // 有發票號碼放發票日期，其餘放入帳日期
            carry.docdate = !string.IsNullOrWhiteSpace(detail.invoice) ? detail.rdate ?? DateTime.Now : DateTime.Now;
          }
        }
        allDetails.AddRange(detailCarries);
      }

      // 相同 ref 的所有 DebitTax 合併為一筆
      MergeDebitTaxByRef(allDetails, generalModel.Details);
      // 若該 ref 僅有一筆 DebitTax，重新產生 linetext
      await RefreshSingleDebitTaxLinetextForTW(allDetails, generalModel);

      // 使用共用方法產生 Header 與 31 分錄改回 postkey 值
      result = GenerateHeadersAnd31Details(allDetails, generalModel);

      // 特定供應商31改39並在Special GL放上O
      List<string> vendorCodes = await GetValueByVendor("NeedUse39VendorCode");

      // 調整 31 分錄與 Header 欄位
      foreach (CashCarrydetail detail in result.Details.Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()))
      {
        CashDetail refCashDetail = generalModel.Details.FirstOrDefault(d => d.Reference == detail.@ref);
        // 31 付款對象 AcctCode
        detail.AcctCode = await Get31AcctCodeForTW(generalModel.Head, refCashDetail, generalModel.VendorCode);

        // 判斷有無50分錄
        bool is50 = allDetails
          .Where(d => d.@ref == detail.@ref)
          .Any(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString());
        // 設定 PayTerm 支付類型
        detail.PayTerm = is50 ? "YTTP" : "";
        // 設定 PayTyp 支付方式
        detail.PayTyp = GetPayTypForTW(refCashDetail, generalModel.Details);

        // 廠商與總務 私車公用 ref1 加上供應商稅號
        if (isMassReimburse && refCashDetail != null)
        {
            if (refCashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP49.ToString() && refCashDetail.company == "WMT-HQ")
            {
                detail.ref1 = refCashDetail.unifycode;
            }
            if (refCashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP24.ToString() && refCashDetail.company == "WIH")
            {
                detail.ref1 = refCashDetail.unifycode;
            }
            if (refCashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP38.ToString() && refCashDetail.company != "WMT-HQ" && refCashDetail.company != "WIH")
            {
                detail.ref1 = refCashDetail.unifycode;
            }
        }
        //廠商與總務報銷有包含的話就改成39
        if (vendorCodes.Contains(detail.AcctCode) && isMassReimburse)
        {
            detail.PostKey = "39";
            detail.SpecGl = "O";
        }
      }

      // 找明細是負數的，將對應的入帳明細改為50
      foreach (CashDetail detail in generalModel.Details.Where(d => d.amount1 < 0m))
      {
        string refKey = (detail.Reference ?? string.Empty).ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(refKey))
          continue;

        // 1) 將此 seq(=CarryItem) 的入帳明細改為 50
        List<CashCarrydetail> carryLines = result.Details
          .Where(c => c.@ref == refKey && c.CarryItem == detail.seq)
          .ToList();
        foreach (CashCarrydetail carryDetail in carryLines)
        {
          carryDetail.PostKey = ERSConsts.SAPPostingKeyEnum.Advance.ToValue();
        }

        // 2) 40 分錄改為 50，需重新計算並回寫該 ref 的 31/39 金額
        decimal totalDebitAmt1 = result.Details
          .Where(x => x.@ref == refKey && (x.PostKey == ERSConsts.SAPPostingKeyEnum.Debit.ToValue() || x.PostKey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToValue()))
          .Sum(x => x.Actamt1);
        decimal totalDebitAmt2 = result.Details
          .Where(x => x.@ref == refKey && (x.PostKey == ERSConsts.SAPPostingKeyEnum.Debit.ToValue() || x.PostKey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToValue()))
          .Sum(x => x.Actamt2);

        decimal totalAdvanceAmt1 = result.Details
          .Where(x => x.@ref == refKey && x.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToValue())
          .Sum(x => x.Actamt1);
        decimal totalAdvanceAmt2 = result.Details
          .Where(x => x.@ref == refKey && x.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToValue())
          .Sum(x => x.Actamt2);

        decimal creditAmt1 = totalDebitAmt1 - totalAdvanceAmt1;
        decimal creditAmt2 = totalDebitAmt2 - totalAdvanceAmt2;

        // 31 可能已被改成 39，因此同時處理 31/39
        CashCarrydetail creditLine = result.Details.FirstOrDefault(x =>
          x.@ref == refKey &&
          (x.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue() || x.PostKey == "39"));

        if (creditLine != null)
        {
          // 若回算後貸方金額不應存在，移除該分錄（後續若需要改 SA，會由其他流程處理）
          if (creditAmt1 <= 0m && creditAmt2 <= 0m)
          {
            result.Details.Remove(creditLine);
          }
          else
          {
            creditLine.Actamt1 = creditAmt1;
            creditLine.Actamt2 = creditAmt2;
          }
        }
      }

      // 折讓單處理
      FinalizeTwCreditNoteCarry(result, generalModel);
      // 同 Ref 下 (40-50) actamt2 為負：補 21 分錄（金額為 50 合計），Document Type 改 KG
      await FinalizeTwNegativeNetCarryAsync(result, generalModel, isMassReimburse, isSalary);

      return result;
    }
    /// <summary>
    /// TW：折讓單處理
    /// 移除 Ref 後綴 KG、40→50、31→21
    /// 並自同 Ref 之 31 分錄帶入 21 會計科目。
    /// </summary>
    private void FinalizeTwCreditNoteCarry(CashCarryHeadDetailResult result, CashCarryGeneralModel generalModel)
    {
      if (result?.Details == null || !result.Details.Any() || generalModel?.Details == null)
        return;

      // 找出折讓單（EXP56）對應的報銷明細 seq
      HashSet<int> creditNoteCashSeqs = generalModel.Details
        .Where(d => d.expcode == ERSConsts.ExpenseCodeEnum.EXP56.ToString())
        .Select(d => d.seq)
        .ToHashSet();
      if (creditNoteCashSeqs.Count == 0)
        return;

      string creditNoteRefSuffix = ERSConsts.SAPDocumentTypeEnum.KG.ToString();

      // 依 CarryItem 對應到折讓單傳票 seq
      HashSet<int> creditNoteVoucherSeqs = result.Details
        .Where(d => creditNoteCashSeqs.Contains(d.CarryItem))
        .Select(d => d.seq)
        .ToHashSet();

      // Stage 1：移除折讓單傳票下所有入帳 Ref 的 KG 後綴（含 31/21）
      foreach (CashCarrydetail carry in result.Details.Where(d => creditNoteVoucherSeqs.Contains(d.seq)))
      {
        string trimmed = (carry.@ref ?? string.Empty).Trim();
        if (trimmed.EndsWith(creditNoteRefSuffix, StringComparison.OrdinalIgnoreCase)
            && trimmed.Length > creditNoteRefSuffix.Length)
        {
          carry.@ref = trimmed.Substring(0, trimmed.Length - creditNoteRefSuffix.Length);
        }
      }

      // Stage 2：同步移除 Header Ref 的 KG 後綴
      foreach (CashCarryhead head in result.Heads.Where(h => creditNoteVoucherSeqs.Contains(h.Seq)))
      {
        string trimmed = (head.Reference ?? string.Empty).Trim();
        if (trimmed.EndsWith(creditNoteRefSuffix, StringComparison.OrdinalIgnoreCase)
            && trimmed.Length > creditNoteRefSuffix.Length)
        {
          head.Reference = trimmed.Substring(0, trimmed.Length - creditNoteRefSuffix.Length);
        }
      }

      // Stage 2.1：折讓單傳票的文件類型改為 KG（Header 與 Detail）
      foreach (CashCarryhead head in result.Heads.Where(h => creditNoteVoucherSeqs.Contains(h.Seq)))
        head.Doctyp = ERSConsts.SAPDocumentTypeEnum.KG.ToString();
      foreach (CashCarrydetail carry in result.Details.Where(d => creditNoteVoucherSeqs.Contains(d.seq)))
        carry.DocTyp = ERSConsts.SAPDocumentTypeEnum.KG.ToString();

      string debitPostKey = ERSConsts.SAPPostingKeyEnum.Debit.ToValue();
      string creditPostKey = ERSConsts.SAPPostingKeyEnum.Credit.ToValue();
      string credit2PostKey = ERSConsts.SAPPostingKeyEnum.Credit2.ToValue();

      // Stage 3：40→50、31/39→21，並以同 Ref 的借方分錄會計科目覆蓋折讓單借方行
      foreach (int voucherSeq in creditNoteVoucherSeqs)
      {
        List<CashCarrydetail> voucherLines = result.Details.Where(d => d.seq == voucherSeq).ToList();
        CashCarrydetail creditLine = voucherLines.FirstOrDefault(d =>
          d.PostKey == creditPostKey || d.PostKey == credit2PostKey);
        if (creditLine == null)
          continue;

        string refKey = creditLine.@ref ?? string.Empty;
        // 取同 Ref 的 carryitem
        CashCarrydetail sourceDebitLine = result.Details.FirstOrDefault(d =>
          d.seq != voucherSeq
          && string.Equals(d.@ref, refKey, StringComparison.OrdinalIgnoreCase)
          && d.PostKey == debitPostKey
          && !string.IsNullOrWhiteSpace(d.AcctCode));

        // 在找對應的明細
        CashDetail detail = generalModel.Details.FirstOrDefault(d => d.seq == sourceDebitLine?.CarryItem);
        //明細的會計科目
        string acctCodeFromSourceDebit = detail?.acctcode ?? string.Empty;

        //折讓單處理
        foreach (CashCarrydetail line in voucherLines)
        {
          if (line.PostKey == debitPostKey)
          {
            line.PostKey = ERSConsts.SAPPostingKeyEnum.CreditNoteDebit.ToValue();
            if (!string.IsNullOrWhiteSpace(acctCodeFromSourceDebit) && line.AcctCode != "15033100")
              line.AcctCode = acctCodeFromSourceDebit;
          }
          else if (line.PostKey == creditPostKey || line.PostKey == credit2PostKey)
          {
            line.PostKey = ERSConsts.SAPPostingKeyEnum.CreditNoteCredit.ToValue();
          }
        }
      }

      // Stage 4：同步更新明細 Reference（避免後續用 Reference 對應時不一致）
      foreach (CashDetail detail in generalModel.Details.Where(d => creditNoteCashSeqs.Contains(d.seq)))
      {
        string trimmed = (detail.Reference ?? string.Empty).Trim();
        if (trimmed.EndsWith(creditNoteRefSuffix, StringComparison.OrdinalIgnoreCase)
            && trimmed.Length > creditNoteRefSuffix.Length)
        {
          detail.Reference = trimmed.Substring(0, trimmed.Length - creditNoteRefSuffix.Length);
        }
      }
    }

    /// <summary>
    /// TW：同 Ref 下 Σ(40) actamt2 − Σ(50) actamt2 為負時，補一筆 21 分錄。
    /// 21 金額為該 Ref 50 合計；AcctCode / PayTerm / PayTyp 比照 31 的 TW 規則。
    /// 40／50 維持不變（負數明細已於前段轉 50）；Document Type 改 KG。
    /// </summary>
    private async Task FinalizeTwNegativeNetCarryAsync(
      CashCarryHeadDetailResult result,
      CashCarryGeneralModel generalModel,
      bool isMassReimburse,
      bool isSalary)
    {
      if (result?.Heads == null || !result.Heads.Any() || result.Details == null || generalModel?.Details == null)
        return;

      string debitPostKey = ERSConsts.SAPPostingKeyEnum.Debit.ToValue();
      string advancePostKey = ERSConsts.SAPPostingKeyEnum.Advance.ToValue();
      string creditPostKey = ERSConsts.SAPPostingKeyEnum.Credit.ToValue();
      string credit2PostKey = ERSConsts.SAPPostingKeyEnum.Credit2.ToValue();
      string creditNoteCreditPostKey = ERSConsts.SAPPostingKeyEnum.CreditNoteCredit.ToValue();
      string kgDocTyp = ERSConsts.SAPDocumentTypeEnum.KG.ToString();

      HashSet<int> creditNoteCashSeqs = generalModel.Details
        .Where(d => d.expcode == ERSConsts.ExpenseCodeEnum.EXP56.ToString())
        .Select(d => d.seq)
        .ToHashSet();

      foreach (CashCarryhead head in result.Heads)
      {
        int voucherSeq = head.Seq;
        List<CashCarrydetail> voucherLines = result.Details.Where(d => d.seq == voucherSeq).ToList();
        if (!voucherLines.Any())
          continue;

        if (voucherLines.Any(d => d.PostKey == creditNoteCreditPostKey))
          continue;

        if (voucherLines.Any(d => creditNoteCashSeqs.Contains(d.CarryItem)))
          continue;

        if (voucherLines.Any(d => d.PostKey == creditPostKey || d.PostKey == credit2PostKey))
          continue;

        string refKey = (head.Reference ?? voucherLines.First().@ref ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(refKey))
          continue;

        decimal totalDebitAmt2 = voucherLines
          .Where(x => x.PostKey == debitPostKey)
          .Sum(x => x.Actamt2);
        decimal totalAdvanceAmt2 = voucherLines
          .Where(x => x.PostKey == advancePostKey)
          .Sum(x => x.Actamt2);
        decimal netAmt2 = totalDebitAmt2 - totalAdvanceAmt2;
        if (netAmt2 >= 0m)
          continue;

        decimal totalAdvanceAmt1 = voucherLines
          .Where(x => x.PostKey == advancePostKey)
          .Sum(x => x.Actamt1);
        if (totalAdvanceAmt1 <= 0m && totalAdvanceAmt2 <= 0m)
          continue;

        CashCarrydetail template = voucherLines.OrderByDescending(d => d.AcctCode).First();
        CashDetail refCashDetail = generalModel.Details.FirstOrDefault(d =>
          string.Equals((d.Reference ?? string.Empty).Trim(), refKey, StringComparison.OrdinalIgnoreCase));

        bool is50 = voucherLines.Any(d => d.PostKey == advancePostKey);
        string acctCode = await Get31AcctCodeForTW(generalModel.Head, refCashDetail, generalModel.VendorCode);
        string payTerm = is50 ? "YTTP" : "";
        string payTyp = GetPayTypForTW(refCashDetail, generalModel.Details);

        int nextItem = voucherLines.Max(d => d.item) + 1;
        CashCarrydetail line21 = new CashCarrydetail
        {
          CarryNo = template.CarryNo,
          docdate = template.docdate,
          postdate = template.postdate,
          seq = voucherSeq,
          companysap = template.companysap,
          basecurr = template.basecurr,
          rate = template.rate,
          @ref = refKey.ToUpperInvariant(),
          DocTyp = kgDocTyp,
          PostKey = creditNoteCreditPostKey,
          BasLinDate = template.BasLinDate,
          AcctCode = acctCode,
          Actamt1 = totalAdvanceAmt1,
          Actamt2 = totalAdvanceAmt2,
          ref1 = isSalary ? refCashDetail?.cuser : refCashDetail?.payeeid ?? generalModel.Head.payeeId,
          ref3 = generalModel.Rno,
          formcode = template.formcode,
          bank = template.bank,
          PayTerm = payTerm,
          PayTyp = payTyp,
          linetext = template.linetext,
          asinmnt = "",
          rno = template.rno,
          company = template.company,
          unifycode = template.unifycode,
          certificate = template.certificate,
          cuser = generalModel.UserId,
          cdate = DateTime.Now,
          CashCarryHeadID = head.Id,
          item = nextItem,
        };

        if (isMassReimburse && refCashDetail != null)
        {
          if (refCashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP49.ToString() && refCashDetail.company == "WMT-HQ")
            line21.ref1 = refCashDetail.unifycode;
          if (refCashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP24.ToString() && refCashDetail.company == "WIH")
            line21.ref1 = refCashDetail.unifycode;
          if (refCashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP38.ToString()
              && refCashDetail.company != "WMT-HQ"
              && refCashDetail.company != "WIH")
            line21.ref1 = refCashDetail.unifycode;
        }

        head.Doctyp = kgDocTyp;
        foreach (CashCarrydetail line in voucherLines)
          line.DocTyp = kgDocTyp;

        result.Details.Add(line21);
      }
    }

    /// <summary>
    /// TW：取 UnifyCode
    /// </summary>
    private string GetUnifyCodeForTW(string taxCode, string invoiceSellerTaxId, string TaxUnifycode, List<CashDetail> details)
    {
      // 如果有統一編號的明細稅金皆為0則不帶統一編號
      if (!string.IsNullOrEmpty(TaxUnifycode))
      {
        var relatedDetails = details.Where(d => d.unifycode == TaxUnifycode).ToList();
        if (relatedDetails.All(d => d.taxexpense == 0 || d.taxexpense == null))
          return string.Empty;
      }
      // RN或81不帶統一編號
      if (taxCode == "RN" || taxCode == "81")
        return string.Empty;

      // 如果原本有TaxUnifycode則直接帶入
      if (!string.IsNullOrEmpty(TaxUnifycode))
        return TaxUnifycode;

      // 其餘放發票統編
      return invoiceSellerTaxId ?? string.Empty;

    }
    /// <summary>
    /// TW：取 TaxCode
    /// </summary>
    private string GetTaxCodeForTW(CashDetail detail, BDExpenseSenario BdExpSenario, Invoice invoice, CashCarryGeneralModel generalModel)
    {
      // 薪資請款沒有發票
      if (detail.formcode == ERSConsts.FormCode.CASH_X.ToString())
        return "";

      // 廠商與總務報銷 台幣 照以下順序判斷稅碼
      if (detail.formcode == ERSConsts.FormCode.CASH_5.ToString() && detail.currency == "NTD")
      {
        // 1. 相同ref有稅基且有營業稅放入81
        if (generalModel.Details.Where(d => d.Reference == detail.Reference).Any(d => d.taxbaseamount > 0 && d.taxexpense > 0))
        {
          return "81";
        }
        // 2. 沒稅基且沒營業稅的放RN
        if (generalModel.Details.Where(d => d.Reference == detail.Reference).All(d => d.taxbaseamount == 0 && d.taxexpense == 0))
        {
          return "RN";
        }
        // 3. 取供應商資料, 有設定稅碼則使用供應商稅碼
        BDVender bdVender = generalModel.BdVenders.FirstOrDefault(v => v.VenderCode == detail.vendorCode);
        if (bdVender != null && !string.IsNullOrEmpty(bdVender.VendorTax))
        {
          return bdVender.VendorTax;
        }
        // 4.根據發票字軌查詢
        if (detail.invoice != null)
        {
          string taxCode = GetInvoiceTaxCodeForTw(detail.invoice, detail.rdate ?? DateTime.Now, generalModel.BDInvoiceRails, generalModel.InvoiceTypes);
          return taxCode;
        }
      }
      // 廠商與總務報銷 外幣 照以下順序判斷稅碼
      if (detail.formcode == ERSConsts.FormCode.CASH_5.ToString() && detail.currency != "NTD")
      {
        if (detail.currency == "SGD")
          return "WS";
        else if (detail.currency == "PLN")
          return "WO";
        else
          return "IN";
      }
      // 稅金不超過1當作不可抵扣
      if (detail.taxexpensebaseamount < 1)
        return "RN";

      // 如果沒有報銷情景則直接帶發票稅碼
      if (BdExpSenario == null)
        return invoice?.TaxCode ?? string.Empty;

      // 不可抵扣放 RN
      if (!BdExpSenario.isvatdeductable)
        return "RN";

      // 大眾運輸/高鐵放 21
      if (detail.expcode == ERSConsts.ExpenseCodeEnum.EXP01.ToString()
          || detail.expcode == ERSConsts.ExpenseCodeEnum.EXP03.ToString())
        return "21";

      // 其餘根據發票字軌設定
      return invoice?.TaxCode ?? string.Empty;
    }
    /// <summary>
    /// TW：取 31 付款對象 AcctCode
    /// </summary>
    private async Task<string> Get31AcctCodeForTW(CashHead head, CashDetail refCashDetail, string VendorCode)
    {
      // 薪資請款使用員工代碼對應供應商代碼
      if (head.formcode == ERSConsts.FormCode.CASH_X.ToString())
        return refCashDetail?.vendorCode;
      // 廠商與總務報銷 廠商使用供應商代碼，週轉金使用帶出 VendorCode
      if (head.formcode == ERSConsts.FormCode.CASH_5.ToString())
            // WIH 和 WIBH 使用週轉金帶出固定vendor
        if ((head.company == "WIH" || head.company == "WIHB") && head?.expensetype == "working_capital")
            return "W000000501";
        else
            // 廠商使用明細 VendorCode
            return head?.expensetype == "vendor" ? refCashDetail?.vendorCode : VendorCode;
      // 批量報銷使用供應商代碼
      if (head.formcode == ERSConsts.FormCode.CASH_4.ToString())
        return await _BdVenderCodeRepository.GetVenderCode(refCashDetail.company, refCashDetail.bank);
      // 其餘使用收款人公司銀行帶出 VendorCode
      return VendorCode;
    }
    /// <summary>
    /// TW：支付方式 匯款是 8 現金是 T
    /// </summary>
    private string GetPayTypForTW(CashDetail refCashDetail, List<CashDetail> details)
    {
      if (refCashDetail != null)
      {
        // 廠商與總務報銷 匯款 8(台幣) 9(外幣) 現金(T)
        if (refCashDetail.formcode == ERSConsts.FormCode.CASH_5.ToString() && refCashDetail?.paytyp == "T")
          return refCashDetail?.currency == refCashDetail?.basecurr ? "8" : "9";
        else
          return refCashDetail?.paytyp == "T" ? "8" : "T";
      }
      else
      {
        return details.FirstOrDefault()?.paytyp == "T" ? "8" : "T";
      }
    }
    /// <summary>
    /// TW：放每張發票字軌對應taxCode
    /// </summary>
    private void SetInvoiceTaxCodeForTw(List<Invoice> invoices, List<BDInvoiceRail> BDInvoiceRails, List<BDInvoiceType> invoiceTypes)
    {
      foreach (Invoice invoice in invoices)
      {
        // 已有 taxCode 不處理
        if (!string.IsNullOrEmpty(invoice.TaxCode))
          continue;
        string taxCode = GetInvoiceTaxCodeForTw(invoice.invno, invoice.invdate ?? DateTime.Now, BDInvoiceRails, invoiceTypes);
        // 設定發票稅碼
        invoice.TaxCode = taxCode;
      }
    }
    /// <summary>
    /// TW：一張發票字軌對應taxCode
    /// </summary>
    public string GetInvoiceTaxCodeForTw(string invoiceNo, DateTime invoiceDate, List<BDInvoiceRail> BDInvoiceRails, List<BDInvoiceType> invoiceTypes)
    {
      string TaxCode = string.Empty;
      // 將發票年月轉為數字格式
      decimal invYear = invoiceDate.Year;
      decimal invMonth = invoiceDate.Month;

      // 取發票前兩碼字軌
      string invRail = string.Empty;
      if (!string.IsNullOrEmpty(invoiceNo) && invoiceNo.Length >= 2)
        invRail = invoiceNo.Substring(0, 2);

      // 取發票字軌對應的 TaxCode 取相對時間最近的一筆
      BDInvoiceRail bdInvoiceRail = BDInvoiceRails
          .Where(b => b.invoicerail == invRail)
          .OrderBy(b => Math.Abs(b.year - invYear))
          .ThenBy(b => Math.Abs(b.month - invMonth))
          .FirstOrDefault();

      // 用對應發票字軌名稱取發票類型
      BDInvoiceType bdInvoiceType = invoiceTypes
          .FirstOrDefault(b => b.InvType == bdInvoiceRail?.invoicetype);
      // 設定發票稅碼
      TaxCode = bdInvoiceType?.TaxCode.ToString() ?? string.Empty;
      return TaxCode;
    }
    /// <summary>
    /// TW：若該 ref 整個只會查到一筆資料且這筆資料是 DebitTax，才依對應 Detail 重新產生 linetext。
    /// </summary>
    private async Task RefreshSingleDebitTaxLinetextForTW(List<CashCarrydetail> details, CashCarryGeneralModel generalModel)
    {
      string debitTaxKey = ERSConsts.SAPPostingKeyEnum.DebitTax.ToString();
      // 依 ref 分組（整個 ref 的所有列）
      var allByRef = details
        .Where(c => !string.IsNullOrWhiteSpace(c.@ref))
        .GroupBy(c => c.@ref.Trim())
        .ToList();

      foreach (var refGroup in allByRef)
      {
        // 整個 ref 只有一筆且該筆為 DebitTax 才處理
        if (refGroup.Count() != 1) continue;
        CashCarrydetail carry = refGroup.First();
        if (carry.PostKey != debitTaxKey) continue;

        CashDetail detail = generalModel.Details?.FirstOrDefault(d => d.Reference == carry.@ref);
        if (detail == null) continue;

        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios?.FirstOrDefault(e => e.Id == detail.senarioid);
        string bDExpense = "";
        if (!string.IsNullOrWhiteSpace(bdExpSenario?.expensecode))
          bDExpense = await _bdExpenseRepository.GetExpenseNameByCodeAndArea(bdExpSenario.expensecode, generalModel.Area);

        carry.linetext = GetLineText(generalModel, bDExpense, detail, isAdvance: false);
      }
    }

    /// <summary>
    /// CN：調整 Default 模板並使用共用方法產生 Header 與 31 分錄
    /// </summary>
    private async Task<CashCarryHeadDetailResult> AdjustCNHeadsAndDetails(CashCarryGeneralModel generalModel)
    {
      List<CashCarrydetail> allDetails = new List<CashCarrydetail>();

      // 取發票類型對照資料與稅率資料
      IQueryable<BDInvoiceType> bdInvoices = await _BdInvoiceTypeRepository.WithDetailsAsync();
      List<BDTaxRate> taxCodeInfo = (await _BdTaxRateRepository.WithDetailsAsync()).AsNoTracking().ToList();
      // 取該公司的銀行SAP編號清單
      generalModel.BDExpIDs = await _bdExpIDRepository.GetBDExpIDList(generalModel.Head.company);

      // 處理每個 CashDetail
      foreach (CashDetail detail in generalModel.Details)
      {
        // 取報銷情景
        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios.FirstOrDefault(e => e.Id == detail.senarioid);
        // 取報銷情景-費用類別（依 expenseCode + area 取對應名稱）
        string bDExpense = "";
        if (!string.IsNullOrWhiteSpace(bdExpSenario?.expensecode))
        {
          bDExpense = await _bdExpenseRepository.GetExpenseNameByCodeAndArea(bdExpSenario.expensecode, generalModel.Area);
        }

        // 取此明細對應的所有 Default 分錄
        List<CashCarrydetail> detailCarries = generalModel.DefaultCarryDetails
          .Where(c => c.CarryItem == detail.seq)
          .ToList();

        // 讀取入帳明細的 Ref，用 Ref 抓取發票並判斷是否為可抵扣類型
        List<string> deductibleRefs = new List<string>();
        bool isVatDeductable = bdExpSenario?.isvatdeductable ?? false;

        // WCQ/WSCQ/WMCQ/WCD/WCCD/WSKS 是否為保稅區公司別
        bool isBondedSite = detail.company == "WCQ" ||
                    detail.company == "WSCQ" ||
                    detail.company == "WMCQ" ||
                    detail.company == "WCD" ||
                    detail.company == "WCCD" ||
                    detail.company == "WSKS";

        if (isVatDeductable)
        {
          // 取得此明細所有不同的 Ref
          List<string> distinctRefs = detailCarries.Select(c => c.@ref).Distinct().ToList();

          foreach (string refValue in distinctRefs)
          {
            // 根據 Ref 找出對應的發票
            // Ref 可能是發票號碼（截斷後）或 rno
            Invoice matchedInvoice = null;
            // 嘗試用發票號碼匹配（可能是截斷後的）
            matchedInvoice = generalModel.Invoices
              .Where(i => i.rno == detail.rno && i.seq == detail.seq && !string.IsNullOrEmpty(i.invno))
              .FirstOrDefault(i => TakeLastChars(i.invno, 16) == refValue);

            // 取發票taxCode
            if (matchedInvoice != null && !string.IsNullOrEmpty(matchedInvoice.invno))
            {
              // 先確認發票是否為可抵扣類型
              BDInvoiceType invoiceType = bdInvoices.FirstOrDefault(b => b.InvTypeCode == matchedInvoice.invTypeCode && b.Area == "CN");
              if (invoiceType != null && !isBondedSite)
              {
                // 只有專票可抵扣（INV040, INV043, INV044）
                bool isDeductible = invoiceType.InvTypeCode == "INV040" ||
                                    invoiceType.InvTypeCode == "INV043" ||
                                    invoiceType.InvTypeCode == "INV044" ||
                                    invoiceType.InvTypeCode == "INV046" ||
                                    invoiceType.InvTypeCode == "INV047" ||
                                    invoiceType.InvTypeCode == "INV050" ||
                                    invoiceType.InvTypeCode == "INV051"
                                    ;
                if (isDeductible)
                {
                  // 如果是可抵扣的，再查找他的 taxCode
                  if (matchedInvoice.amount > 0)
                  {
                    decimal taxRate = Math.Round(Convert.ToDecimal(matchedInvoice.taxamount) / Convert.ToDecimal(matchedInvoice.amount), 2, MidpointRounding.AwayFromZero);
                    string closestTaxCode = taxCodeInfo
                        // 取專票稅碼
                        .Where(t => t.taxtype == "F")
                        .OrderBy(t => Math.Abs((t.taxrate ?? 0m) - taxRate))
                        .FirstOrDefault()?.sapcode;
                    matchedInvoice.TaxCode = closestTaxCode;
                    deductibleRefs.Add(refValue);
                  }
                }
                else
                {
                  matchedInvoice.TaxCode = "MN";
                }
              }
            }
          }
        }
        // 保稅區不管專票普票統一使用普票稅率
        else if (isBondedSite)
        {
          // 取得此明細所有不同的 Ref
          List<string> distinctRefs = detailCarries.Select(c => c.@ref).Distinct().ToList();

          foreach (string refValue in distinctRefs)
          {
            // 根據 Ref 找出對應的發票
            // Ref 可能是發票號碼（截斷後）或 rno
            Invoice matchedInvoice = null;
            // 嘗試用發票號碼匹配（可能是截斷後的）
            matchedInvoice = generalModel.Invoices
              .Where(i => i.rno == detail.rno && i.seq == detail.seq && !string.IsNullOrEmpty(i.invno))
              .FirstOrDefault(i => TakeLastChars(i.invno, 16) == refValue);
            if (matchedInvoice != null && matchedInvoice.amount > 0)
            {
              decimal taxRate = Math.Round(Convert.ToDecimal(matchedInvoice.taxamount) / Convert.ToDecimal(matchedInvoice.amount), 2, MidpointRounding.AwayFromZero);
              string closestTaxCode = taxCodeInfo
                // 取普票稅碼
                .Where(t => t.taxtype == "N")
                .OrderBy(t => Math.Abs((t.taxrate ?? 0m) - taxRate))
                .FirstOrDefault()?.sapcode;
              matchedInvoice.TaxCode = taxRate == 0 ? "MN" : closestTaxCode;
            }
          }
        }
        // 其餘不可抵扣也不是保稅區放MN
        else
        {
          // 取得此明細所有不同的 Ref
          List<string> distinctRefs = detailCarries.Select(c => c.@ref).Distinct().ToList();

          foreach (string refValue in distinctRefs)
          {
            // 根據 Ref 找出對應的發票
            // Ref 可能是發票號碼（截斷後）或 rno
            Invoice matchedInvoice = null;
            if (refValue != detail.rno && !string.IsNullOrEmpty(refValue))
            {
              // 嘗試用發票號碼匹配（可能是截斷後的）
              matchedInvoice = generalModel.Invoices
                .Where(i => i.rno == detail.rno && i.seq == detail.seq && !string.IsNullOrEmpty(i.invno))
                .FirstOrDefault(i => TakeLastChars(i.invno, 16) == refValue);
            }
            if (matchedInvoice != null)
            {
              matchedInvoice.TaxCode = "MN";
            }
          }
        }

        // 如果報銷情景是可抵扣，將可抵扣的 Ref 的 List 傳入合併方法，做排除的動作
        // 合併那些不符合條件的發票（即不在 deductibleRefs 中的 Ref）
        if (isVatDeductable)
        {
          MergeExpenseAndTaxLines(detailCarries, deductibleRefs);
        }
        else
        {
          // 如果不可抵扣，合併所有分錄
          MergeExpenseAndTaxLines(detailCarries);
        }

        // 開始調整每個分錄
        foreach (CashCarrydetail carry in detailCarries)
        {
          // 根據 Ref 找出對應的發票以取得 TaxCode
          Invoice matchedInvoice = null;
          if (carry.@ref != detail.rno)
          {
            // 嘗試用發票號碼匹配（可能是截斷後的）
            matchedInvoice = generalModel.Invoices
              .Where(i => i.rno == detail.rno && i.seq == detail.seq && !string.IsNullOrEmpty(i.invno))
              .FirstOrDefault(i => TakeLastChars(i.invno, 16) == carry.@ref);
          }
          else
          {
            // Ref 是 rno，找對應的發票（可能沒有發票號碼）
            List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
            matchedInvoice = detailInvoices.FirstOrDefault(i => string.IsNullOrEmpty(i.invno));
          }

          // TaxCode 邏輯
          string taxCode = "MN";
          // 有發票放發票稅碼
          if (matchedInvoice != null)
            taxCode = matchedInvoice.TaxCode;
          bool isAdvance = generalModel.Head.formcode == ERSConsts.FormCode.CASH_3.ToString();
          bool is50Line = carry.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString();
          bool isSalary = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString();
          // 根據 PostKey 類型設定欄位
          switch (carry.PostKey)
          {
            // 損益分錄(費用)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Debit.ToString():
              // 除了薪資 & 預知金，若沒有帶出可抵扣稅金，taxCode 應該是 MN
              carry.TxtCode = isSalary || isAdvance ? "" : taxCode;
              carry.linetext = GetLineTextForCN(generalModel, bDExpense, detail, matchedInvoice, is50Line);
              break;
            // 資產負債(稅金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString():
              // 除了薪資 & 預知金，若沒有帶出可抵扣稅金，taxCode 應該是 MN
              carry.TxtCode = isSalary || isAdvance ? "" : taxCode;
              // 放發票號碼(不是單據號碼代表是發票號碼)
              carry.linetext = matchedInvoice?.invno ?? carry.@ref;
              break;
            // 資產負債(預支金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Advance.ToString():
              carry.linetext = GetLineTextForCN(generalModel, bDExpense, detail, matchedInvoice, is50Line);
              break;
          }
          // 其餘共同欄位處理
          carry.asinmnt = GetAssignmentForCN(generalModel.Head, detail, bdExpSenario, is50Line);
          carry.docdate = DateTime.Now;
          carry.Actamt1 = carry.Actamt2;
          carry.TaxAmt1 = carry.TaxAmt2;
          carry.rate = 1m;
        }

        allDetails.AddRange(detailCarries);

        // 調整完後才更改 Reference 避免多發票無法判別合併
        UpdateReferenceAfterAdjustment(detail, generalModel);
      }

      // By明細合併普通發票分錄
      MergeNomalExpense(allDetails, taxCodeInfo);

      // 若某筆 CashDetail 只對應到一筆 CashCarrydetail，則以 detail.amount1 回填 Actamt1 並重算 Actamt2
      RestoreAmount1FromDetailWhenSingleCarry(generalModel.Details, allDetails, generalModel.Invoices);

      // 使用共用方法產生 Header 與 31 分錄
      CashCarryHeadDetailResult result = GenerateHeadersAnd31Details(allDetails, generalModel);

      // 調整 31 分錄欄位
      foreach (CashCarrydetail detail in result.Details.Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()))
      {
        // 取對應 CashDetail
        CashDetail refCashDetail = generalModel.Details.FirstOrDefault(d => d.Reference == detail.@ref);

        // 31 AP貸方科目
        detail.AcctCode = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString() ? "Z800001" : "Z90001";

        // 對應明細銀行SAP代碼
        string identification = generalModel.BDExpIDs
                    .Where(b => b.bank == refCashDetail.bank && b.companycode == refCashDetail.companycode && b.expcode == refCashDetail.senarioname)
                    .Select(b => b.identification).FirstOrDefault();
        // 有值增加"-" + 銀行SAP編號
        if (!string.IsNullOrEmpty(identification))
          identification = "-" + identification;
        // 31 linetext 加上 identification
        detail.linetext += identification;
        // 設定 PayTerm 支付類型
        detail.PayTerm = detail.company == "WSKS" || detail.company == "WSCQ" ? "" : "YTTP";
        // 設定 PayTyp 付款方式
        detail.PayTyp = "T";
      }

      return result;
    }
    /// <summary>
    /// CN：合併普通發票分錄
    /// 根據對應明細合併發票，合併條件：如果該條明細對應的多條 40 line，
    /// 該line的taxCode無法對應到taxCodeInfo內的taxtype是"F"的資料，就將它合併
    /// </summary>
    private void MergeNomalExpense(List<CashCarrydetail> allDetails, List<BDTaxRate> taxCodeInfo)
    {
      // 取得所有專票稅碼（taxtype == "F"）
      HashSet<string> specialTaxCodes = new HashSet<string>(
      taxCodeInfo
          .Where(t => t.taxtype == "F")
          .Select(t => t.sapcode)
          .Where(s => !string.IsNullOrEmpty(s))
      );

      // 明細分組處理 分條和部門分攤
      var itemGroups = allDetails
        .GroupBy(d => (d.CarryItem, d.costcenter))
        .ToList();

      foreach (var itemGroup in itemGroups)
      {
        // 找出該明細所有 PostKey 為 Debit（40分錄）的分錄
        // 注意：此時 PostKey 還是 ToString() 格式（"Debit"），尚未轉換為 ToValue()
        List<CashCarrydetail> debitLines = itemGroup
            .Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Debit.ToString())
            .ToList();

        // 如果該明細只有一條或沒有40分錄，跳過
        if (debitLines.Count <= 1)
          continue;

        // 找出所有無法對應到專票稅碼的分錄（需要合併的分錄）
        List<CashCarrydetail> linesToMerge = debitLines
            .Where(d => string.IsNullOrEmpty(d.TxtCode) ||
                        !specialTaxCodes.Contains(d.TxtCode))
            .ToList();

        // 如果沒有需要合併的分錄，跳過
        if (linesToMerge.Count <= 1)
          continue;

        // 使用第一筆作為合併後的基礎
        CashCarrydetail mergedLine = linesToMerge.First();
        List<CashCarrydetail> otherLines = linesToMerge.Skip(1).ToList();

        // 合併金額欄位
        foreach (CashCarrydetail otherLine in otherLines)
        {
          mergedLine.Actamt1 += otherLine.Actamt1;
          mergedLine.Actamt2 += otherLine.Actamt2;
          // TaxAmt 可能為 null，需要處理
          if (mergedLine.TaxAmt1.HasValue || otherLine.TaxAmt1.HasValue)
          {
            mergedLine.TaxAmt1 = (mergedLine.TaxAmt1 ?? 0m) + (otherLine.TaxAmt1 ?? 0m);
          }
          if (mergedLine.TaxAmt2.HasValue || otherLine.TaxAmt2.HasValue)
          {
            mergedLine.TaxAmt2 = (mergedLine.TaxAmt2 ?? 0m) + (otherLine.TaxAmt2 ?? 0m);
          }
        }

        // 放當中金額最大的分錄的 TaxCode
        mergedLine.TxtCode = linesToMerge
            .OrderByDescending(d => d.Actamt2)
            .First()
            .TxtCode;

        // 從 allDetails 中移除已合併的其他分錄
        foreach (CashCarrydetail otherLine in otherLines)
        {
          allDetails.Remove(otherLine);
        }
      }
    }
    /// <summary>
    /// CN：將40用發票計算的模式，回比對明細金額再次確認
    /// </summary>
    private void RestoreAmount1FromDetailWhenSingleCarry(List<CashDetail> details, List<CashCarrydetail> allDetails, List<Invoice> Invoices)
    {
      foreach (CashDetail cashDetail in details)
      {
        List<CashCarrydetail> relatedCarries = allDetails
          .Where(c => c.CarryItem == cashDetail.seq && c.PostKey == ERSConsts.SAPPostingKeyEnum.Debit.ToString())
          .ToList();

        if (relatedCarries.Count != 1)
          continue;

        // 對應明細發票超過1筆才需要重新帶回
        bool haveInvoices = Invoices.Where(i => i.seq == relatedCarries[0].CarryItem).ToList().Count > 1;
        if (!haveInvoices)
          continue;

        CashCarrydetail onlyCarry = relatedCarries[0];

        decimal rate = cashDetail.rate.HasValue && cashDetail.rate.Value != 0m ? cashDetail.rate.Value : 1m;
        decimal amount2 = cashDetail.baseamt ?? cashDetail.amount1 * rate ?? 0m;

        // 一樣保持本未幣匯率 1 拋 SAP
        onlyCarry.Actamt1 = amount2;
        onlyCarry.rate = 1;
        onlyCarry.Actamt2 = amount2;
      }
    }
    /// <summary>
    /// CN：取 Assignment
    /// </summary>
    private string GetAssignmentForCN(CashHead cashHead, CashDetail cashDetail, BDExpenseSenario bdExpSenario, bool isAdvence)
    {
      // 解析部門 將 List<departCost> 所有的 deptId 用逗號連接起來
      List<departCost> departCosts = ParseDepartmentCosts(cashDetail.deptid, 0, 0, 0, 0);
      string deptid = string.Join(",", departCosts
        .Select(dc => dc.deptId)
        .Distinct());
      switch (cashHead.formcode)
      {
        case string code when code == ERSConsts.FormCode.CASH_3.ToString() || isAdvence:
          // 預知金: 部門id + 申請人
          return $"{deptid}-{cashHead.cuser}";

        case string code when code == ERSConsts.FormCode.CASH_X.ToString():
          // 薪資: "XINZI" + 薪資所屬期 + 公司別
          return $"XINZI{cashDetail.summary}-{cashDetail.companycode}";

        default:
          // 一般報銷帶入預設設定
          return bdExpSenario?.assignment ?? cashDetail.assignment;
      }
    }
    /// <summary>
    /// CN：取 LineText
    /// </summary>
    private string GetLineTextForCN(CashCarryGeneralModel generalModel, string bDExpense, CashDetail detail, Invoice invoice, bool isAdvence)
    {
      string ymth = DateTime.Now.ToString("yy/MM");
      string cash3YMTH = DateTime.Now.ToString("yyyyMM");
      string payeeId = !string.IsNullOrEmpty(detail.payeeid) ? detail.payeeid : generalModel.Head.payeeId;
      string payeeName = !string.IsNullOrEmpty(detail.payeename) ? detail.payeename : generalModel.Head.payeename;
      // 解析申請部門 將 List<departCost> 所有的 deptId 用逗號連接起來
      List<departCost> departCosts = ParseDepartmentCosts(detail.deptid, 0, 0, 0, 0);

      // 收款人部門
      string payeedeptid = detail.payeedeptid;

      // 每個單據說明
      switch (generalModel.Head.formcode)
      {
        // 交際: YY/MM + 姓名 + "報銷招待" + 招待對象 + 摘要 +"費用"
        case string code when code == ERSConsts.FormCode.CASH_2.ToString():
          return $"{ymth}{payeeName}{L["EntertainmentReimbursement"]}{detail.@object}{detail.summary}{L["expense"]}";

        // 宴客: YY/MM + 姓名 + "報銷招待" + 宴客客戶 +"餐飲宴客費用"
        case string code when code == ERSConsts.FormCode.CASH_2A.ToString():
          return $"{ymth}{payeeName}{L["EntertainmentReimbursement"]}{detail.@object}{L["reimbursement_entertainment"]}";

        // 預知金: yyyyMM + 部門 + 工號 + 姓名 + "預支" + 摘要 + "費用"
        case string code when code == ERSConsts.FormCode.CASH_3.ToString() || isAdvence:
          // WCQ/WSCQ/WMCQ/WCD/WCCD 不要年月且要加上"-"
          if (generalModel.Head.company == "WCQ" ||
              generalModel.Head.company == "WSCQ" ||
              generalModel.Head.company == "WMCQ" ||
              generalModel.Head.company == "WCD" ||
              generalModel.Head.company == "WCCD")
            return $"{payeedeptid}-{payeeId}-{payeeName}-{L["BDExp-Excel-Category-Advance"]}{detail.summary}{L["expense"]}";
          else
            return $"{cash3YMTH}-{payeedeptid}-{payeeId}-{payeeName}-{L["BDExp-Excel-Category-Advance"]}{detail.summary}{L["expense"]}";

        // 返台會議: yy/MM + 姓名 + "報銷" + 對象 + 摘要 + "費用"若有"返台車資"則替換摘要部分
        case string code when code == ERSConsts.FormCode.CASH_6.ToString():
          string convertedSenario = ChineseConverter.Convert(detail.senarioname, ChineseConversionDirection.TraditionalToSimplified);
          detail.senarioname = convertedSenario;
          return detail.expcode == ERSConsts.ExpenseCodeEnum.EXP35.ToString()
            ? $"{ymth}{payeeName}{L["Usage"]}{detail.@object}{bDExpense}{L["expense"]}"
            : $"{ymth}{payeeName}{L["Usage"]}{detail.@object}{detail.summary}{L["expense"]}";

        // 薪資: 支付年月/月"支付"-薪资所属年月-报销情景-银行-公司别 (31處理才加上-identification)
        case string code when code == ERSConsts.FormCode.CASH_X.ToString():
          return $"{ymth}{L["pay"]}-{detail.summary}-{detail.senarioname}-{detail.bank}-{detail.companycode}";

        // 預設: YY/MM + 姓名+ "報銷" + 摘要  + "費用"
        default:
          return $"{ymth}{payeeName}{L["Usage"]}{detail.summary}{L["expense"]}";
      }
    }

    /// <summary>
    /// US：調整 Default 模板並產生 Header 與 31 分錄
    /// </summary>
    private async Task<CashCarryHeadDetailResult> AdjustUSHeadsAndDetails(CashCarryGeneralModel generalModel)
    {
      List<CashCarrydetail> allDetails = new List<CashCarrydetail>();

      // US 預支金超額需要額外處理的分錄
      List<CashCarrydetail> extraAdvanceDetails = new List<CashCarrydetail>();

      foreach (CashDetail detail in generalModel.Details)
      {
        // 取報銷情景
        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios.FirstOrDefault(e => e.Id == detail.senarioid);
        // 找出明細對應的發票
        List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
        // 如果只有對應一張發票就取出來，否則給空的 Invoice 物件
        Invoice invoice = detailInvoices.Count == 1 ? detailInvoices.First() : new Invoice();

        // 取此明細對應的所有 Default 分錄
        List<CashCarrydetail> detailCarries = generalModel.DefaultCarryDetails
          .Where(c => c.CarryItem == detail.seq)
          .ToList();
        // US：一律不可抵扣稅金，使用共用方法合併未稅和稅金分錄
        MergeExpenseAndTaxLines(detailCarries);

        foreach (CashCarrydetail carry in detailCarries)
        {
          // US TaxCode 固定 MN（不可抵扣），但 AcctCode 1或2開頭不需要 TaxCode
          string taxCode = null;
          if (detail.formcode != ERSConsts.FormCode.CASH_X.ToString())
          {
            if (!carry.AcctCode.StartsWith("1") && !carry.AcctCode.StartsWith("2"))
              taxCode = "MN";
          }

          // 根據 PostKey 類型設定欄位
          switch (carry.PostKey)
          {
            // 損益分錄(費用)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Debit.ToString():
            // 資產負債(稅金)
            case string postkey2 when postkey2 == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString():
              carry.TxtCode = taxCode;
              // US：非7開頭不需要 costcenter
              if (!carry.AcctCode.StartsWith("7"))
                carry.costcenter = "";
              carry.linetext = GetLineTextForUS(generalModel, detail, invoice);
              carry.asinmnt = GetAssignmentForUS(generalModel.Head, carry.AcctCode);
              // 如果會科1或2開頭放空
              if (carry.AcctCode.StartsWith("1") || carry.AcctCode.StartsWith("2"))
                carry.order = "";
              break;
            // 資產負債(預支金)
            case string postkey3 when postkey3 == ERSConsts.SAPPostingKeyEnum.Advance.ToString():
              carry.linetext = GetLineTextForUS(generalModel, detail, invoice);
              carry.asinmnt = GetAssignmentForUS(generalModel.Head, carry.AcctCode);

              // US：預支金超額產生額外40分錄
              if ((detail.advancebaseamount ?? 0m) > (detail.baseamt ?? 0m))
              {
                decimal diffAmt = (detail.advanceamount ?? 0m) - (detail.amount1 ?? 0m);
                decimal diffBaseAmt = (detail.advancebaseamount ?? 0m) - (detail.baseamt ?? 0m);

                CashCarrydetail expenseLine40Adv = new CashCarrydetail
                {
                  docdate = detail.rdate ?? DateTime.Now,
                  basecurr = detail.basecurr,
                  rate = detail.rate ?? 1,
                  @ref = detail.Reference,
                  PostKey = ERSConsts.SAPPostingKeyEnum.Debit.ToString(),
                  AcctCode = "1129900000",
                  Actamt1 = diffAmt,
                  Actamt2 = diffBaseAmt,
                  linetext = GetLineTextForUS(generalModel, detail, invoice),
                  asinmnt = GetAssignmentForUS(generalModel.Head, generalModel.VendorCode),
                  ref1 = detail.payeeid,
                  CarryItem = detail.seq,
                  formcode = detail.formcode,
                  rno = generalModel.Rno,
                  company = generalModel.Head.company
                };
                extraAdvanceDetails.Add(expenseLine40Adv);
              }
              break;
          }
          carry.rate = 1;
          carry.basecurr = "USD";
          // 固定使用 USD 入賬
          carry.Actamt1 = carry.Actamt2;
          carry.TaxAmt1 = carry.TaxAmt2;
        }
        allDetails.AddRange(detailCarries);

        // 調整完後才更改 Reference 避免多發票無法判別合併
        UpdateReferenceAfterAdjustment(detail, generalModel);
      }

      // 加入超額預支金分錄
      allDetails.AddRange(extraAdvanceDetails);

      // 使用共用方法產生 Header 與 31 分錄
      CashCarryHeadDetailResult result = GenerateHeadersAnd31Details(allDetails, generalModel);

      // US 專屬：調整 31 分錄欄位
      foreach (CashCarrydetail detail in result.Details.Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()))
      {
        string vendorCode = generalModel.VendorCode;
        string vatNum = "EM_" + detail.ref1;
        // 批量改根據明細設定貸方科目
        if (detail.formcode == ERSConsts.FormCode.CASH_4.ToString())
        {
          VCFCode vcfCode = generalModel.VcfCodes.FirstOrDefault(w => w.VatNumber == vatNum);
          if (vcfCode != null)
          {
            vendorCode = vcfCode.AccountNumber;
          }
        }
        // 設定 31 貸方科目
        detail.AcctCode = generalModel.Head.PaymentWay == "8" ? "TX279P007" : vendorCode;
        // US PayTerm 和 PayTyp 都放空
        detail.PayTerm = "";
        detail.PayTyp = "";
      }

      return result;
    }
    /// <summary>
    /// US：取 Assignment
    /// </summary>
    private string GetAssignmentForUS(CashHead cashHead, string acctCode)
    {
      // 非7開頭放員工名稱
      if (!acctCode.StartsWith("7"))
        return cashHead.payeeId;
      else
        return "";
    }
    /// <summary>
    /// US：取 LineText
    /// </summary>
    private string GetLineTextForUS(CashCarryGeneralModel generalModel, CashDetail detail, Invoice invoice)
    {
      // 英文名+摘要
      string aName = generalModel.ApplicantInfo?.name_a ?? "";
      // 沒有中文名才用付款人英文名
      string name = string.IsNullOrEmpty(aName) ? generalModel.Head.payeename : aName;
      return $"{name}-{detail.summary}";
    }

    /// <summary>
    /// MX：調整 Default 模板並使用共用方法產生 Header 與 31 分錄
    /// </summary>
    private async Task<CashCarryHeadDetailResult> AdjustMXHeadsAndDetails(CashCarryGeneralModel generalModel)
    {
      List<CashCarrydetail> allDetails = new List<CashCarrydetail>();

      foreach (CashDetail detail in generalModel.Details)
      {
        // 取對應發票
        List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
        // 如果只有對應一張發票就取出來，否則給空的 Invoice 物件
        Invoice invoice = detailInvoices.Count == 1 ? detailInvoices.First() : new Invoice();
        // 取 detail 明細 curry 轉 MXN 的匯率（MX 使用 MXN 入帳；改為 CurrencyService 回傳確切匯率）
        var (actualRateMx, rawRateMx, _) = await _currencyDomainService.queryRate3(detail.basecurr, "MXN");
        // MX TaxCode 計算（根據明細稅率）
        string taxCodeMX = "";

        if (detail.taxexpensebaseamount.HasValue && detail.taxexpensebaseamount.Value > 0 && detail.baseamt.HasValue && detail.baseamt.Value > detail.taxexpensebaseamount.Value)
        {
          decimal taxRate = Math.Round(
            Convert.ToDecimal(detail.taxexpensebaseamount.Value) / Convert.ToDecimal(detail.baseamt.Value - detail.taxexpensebaseamount.Value),
            2,
            MidpointRounding.AwayFromZero);

          decimal rate08 = Math.Abs(taxRate - 0.08m);
          decimal rate16 = Math.Abs(taxRate - 0.16m);
          taxCodeMX = rate08 < rate16 ? "V3" : "V2";
        }

        // 取此明細對應的所有 Default 分錄
        List<CashCarrydetail> detailCarries = generalModel.DefaultCarryDetails
          .Where(c => c.CarryItem == detail.seq)
          .ToList();

        foreach (CashCarrydetail carry in detailCarries)
        {
          // 根據 PostKey 類型設定欄位
          switch (carry.PostKey)
          {
            // 損益分錄(費用)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Debit.ToString():
              // 費用分錄：不放 TaxCode
              carry.TxtCode = "";
              // CASH_4 批量報銷摘要為 invoice-summary
              if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_4.ToString())
                carry.linetext = $"{detail.invoice}-{detail.summary}";
              else
                carry.linetext = detail.summary;

              carry.asinmnt = detail.payeeid;
              break;
            // 資產負債(稅金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString():
              // 稅金分錄：才放 TaxCode，AcctCode 根據 taxCode 決定
              carry.TxtCode = taxCodeMX;
              carry.AcctCode = taxCodeMX == "V2" ? "15033160" : "15033162";
              carry.linetext = invoice?.sellerTaxId ?? "";
              carry.asinmnt = DateTime.Now.ToString("yyyyMM");
              break;
            // 資產負債(預支金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Advance.ToString():
              carry.linetext = detail.summary;
              carry.asinmnt = detail.payeeid;
              break;
          }
          // 共同蘭為處裡
          // 一般用WMX入帳
          // 特定公司要使用 WMX 入帳
          if (carry.company == "WMXUSD")
          {
            carry.basecurr = "MXN";
            carry.rate = rawRateMx;
            // 報表計算使用 actualRate，rate 欄位放 rawRate
            carry.Actamt2 = Math.Round(carry.Actamt2 * actualRateMx, 2, MidpointRounding.AwayFromZero);
            carry.TaxAmt2 = Math.Round((carry.TaxAmt2 ?? 0m) * actualRateMx, 2, MidpointRounding.AwayFromZero);
          }
        }

        allDetails.AddRange(detailCarries);

        // 調整完後才更改 Reference 避免多發票無法判別合併
        UpdateReferenceAfterAdjustment(detail, generalModel);
      }

      // 使用共用方法產生 Header 與 31 分錄
      CashCarryHeadDetailResult result = GenerateHeadersAnd31Details(allDetails, generalModel);

      // MX 專屬：調整 31 分錄欄位
      List<CashCarrydetail> creditDetails = result.Details.Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()).ToList();
      List<CashCarrydetail> detailsToRemove = new List<CashCarrydetail>();

      foreach (CashCarrydetail detail in creditDetails)
      {
        // 設定固定 31 貸方科目
        string acctCode = "MX1000000";
        // MX 特殊邏輯：預支金 <2000 則不產生 31
        if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_3.ToString())
        {
          if (generalModel.Head.currency == "MXN" && detail.Actamt2 <= 2000)
          {
            acctCode = "";
            continue;
          }
          else if (generalModel.Head.currency == "USD" && detail.Actamt2 * 100 <= 10872)
          {
            acctCode = "";
            continue;
          }
        }

        detail.AcctCode = acctCode;
        // 支付型和付款方式都放空
        detail.PayTerm = "";
        detail.PayTyp = "";
      }

      // 移除不需要的 31 分錄
      foreach (CashCarrydetail detail in detailsToRemove)
      {
        result.Details.Remove(detail);
      }

      return result;
    }

    /// <summary>
    /// MY：調整 Default 模板並使用共用方法產生 Header 與 31 分錄
    /// </summary>
    private async Task<CashCarryHeadDetailResult> AdjustMYHeadsAndDetails(CashCarryGeneralModel generalModel)
    {
      List<CashCarrydetail> allDetails = new List<CashCarrydetail>();

      // 特定供應商31改39並在Special GL放上O
      List<string> vendorCodes = await GetValueByVendor("NeedUse39VendorCode");

      // MY LineText：英文名 + 摘要
      string aName = generalModel.ApplicantInfo?.name_a ?? "";
      string name = string.IsNullOrEmpty(aName) ? generalModel.Head.payeename : aName;
      bool isAdvance = generalModel.Head.formcode == ERSConsts.FormCode.CASH_3.ToString();
      bool isSalary = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString();
      bool isMassReimburse = generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString();

      // MY 邏輯與 TW 類似，也需要依發票切分
      foreach (CashDetail detail in generalModel.Details)
      {
        // 取報銷情景
        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios.FirstOrDefault(e => e.Id == detail.senarioid);
        // 取報銷情景-費用類別（避免 bdExpSenario/expensecode 為空造成例外）
        string bDExpense = "";
        if (!string.IsNullOrWhiteSpace(bdExpSenario?.expensecode))
        {
          bDExpense = await _bdExpenseRepository.GetExpenseNameByCodeAndArea(bdExpSenario.expensecode, generalModel.Area);
        }
        // 找出明細對應的發票
        List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
        // 取 detail 明細 currency 轉 USD 的匯率（MY 固定用 USD 入帳；改為 CurrencyService 回傳確切匯率）
        var (actualRateMy, rawRateMy, _) = await _currencyDomainService.queryRate3(detail.basecurr, "USD");

        // 取此明細對應的所有 Default 分錄
        List<CashCarrydetail> detailCarries = generalModel.DefaultCarryDetails
        .Where(c => c.CarryItem == detail.seq)
        .ToList();

        // 調整每個 Default 分錄
        foreach (CashCarrydetail carry in detailCarries)
        {
          bool is50Line = carry.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString();
          // 對應發票
          Invoice invoice = detailInvoices.FirstOrDefault(c => TakeLastChars(c.invno, 16) == carry.@ref);
          // 根據 PostKey 類型設定欄位
          switch (carry.PostKey)
          {
            // 損益分錄(費用)
            case string postkey1 when postkey1 == ERSConsts.SAPPostingKeyEnum.Debit.ToString():
              // 廠商與總務報銷 CASH_4 且為費用分錄時，科目帶發票 vendorCode
              if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString())
                carry.AcctCode = string.IsNullOrWhiteSpace(generalModel.Head.vendor) ? carry.AcctCode : generalModel.Head.vendor;
              // 固定不會有可抵扣稅金
              carry.TxtCode = "MN";
              break;
            // 資產負債(稅金)
            case string postkey2 when postkey2 == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString():
              // 廠商與總務報銷 CASH_4 且為費用分錄時，科目帶發票 vendorCode
              if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString())
                carry.AcctCode = string.IsNullOrWhiteSpace(generalModel.Head.vendor) ? carry.AcctCode : generalModel.Head.vendor;
              // 固定不會有可抵扣稅金
              carry.TxtCode = "MN";
              break;
            // 資產負債(預支金)
            case string postkey3 when postkey3 == ERSConsts.SAPPostingKeyEnum.Advance.ToString():
              break;
          }
          // 其餘共同欄位處理
          carry.linetext = GetLineText(generalModel, bDExpense, detail, is50Line);
          carry.asinmnt = GetAssignment(generalModel.Head, detail, bdExpSenario, is50Line);
          // MYR -> USD 匯率
          carry.rate = rawRateMy;
          carry.basecurr = "USD";
          // 報銷使用公司本未幣MRY
          carry.Actamt1 = carry.Actamt2;
          carry.TaxAmt1 = carry.TaxAmt2;
          // SAP入帳使用USD MRY -> USD匯率
          carry.Actamt2 = Math.Round(carry.Actamt2 * actualRateMy, 2, MidpointRounding.AwayFromZero);
          carry.TaxAmt2 = Math.Round((carry.TaxAmt2 ?? 0m) * actualRateMy, 2, MidpointRounding.AwayFromZero);
          // 有發票號碼放發票日期，其餘放入帳日期
          carry.docdate = !string.IsNullOrWhiteSpace(invoice?.invno) ? invoice?.invdate ?? DateTime.Now : DateTime.Now;
          // 薪資放需款日期，其餘放入帳日期
          carry.BasLinDate = isSalary ? detail.rdate : DateTime.Now;
        }

        allDetails.AddRange(detailCarries);
      }

      // 使用共用方法產生 Header 與 31 分錄
      CashCarryHeadDetailResult result = GenerateHeadersAnd31Details(allDetails, generalModel);

      // 調整 31 分錄欄位
      foreach (CashCarrydetail detail in result.Details.Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()))
      {
        // 31 AP貸方科目
        CashDetail refDetail = generalModel.Details.FirstOrDefault(d => d.Reference == detail.@ref);

        // 根據是否為薪資使用不同科目
        if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString())
          detail.AcctCode = refDetail?.vendorCode;
        else
          detail.AcctCode = generalModel.VendorCode == "631321" ? "631321" : "W000001811";

        // 支付類型
        detail.PayTerm = "YTTP";
        // 付款方式
        detail.PayTyp = "T";

        // 薪資有包含特定廠商改 39
        if (vendorCodes.Contains(detail.AcctCode) && isSalary)
        {
            detail.PostKey = "39";
            detail.SpecGl = "O";
            // 付款方式
            detail.PayTyp = "";
            // 支付類型
            detail.PayTerm = "";
        }
      }

      // 將 31 分錄的 ref1 帶回同一 Reference 的所有分錄
      var creditLinesWithRef1 = result.Details
        .Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()
                    && !string.IsNullOrWhiteSpace(d.ref1)
                    && !string.IsNullOrWhiteSpace(d.@ref))
        .ToList();

      // ref1放
      foreach (var creditLine in creditLinesWithRef1)
      {
        string reference = creditLine.@ref;
        string ref1Value = creditLine.ref1;

        foreach (var line in result.Details.Where(d => d.@ref == reference))
        {
          line.ref1 = ref1Value;
        }
      }

      return result;
    }

    /// <summary>
    /// VN：調整 Default 模板並使用共用方法產生 Header 與 31 分錄
    /// </summary>
    private async Task<CashCarryHeadDetailResult> AdjustVNHeadsAndDetails(CashCarryGeneralModel generalModel)
    {
      List<CashCarrydetail> allDetails = new List<CashCarrydetail>();

      bool isUseUSD = await GetValueBycompany("LocalCurryUseUSDSendSap", generalModel.Head.company);
      // 取 currency 轉 USD 的匯率（VN 固定用 USD 入帳；改為 CurrencyService 回傳確切匯率）
      var (actualRateVn, rawRateVn, _) = await _currencyDomainService.queryRate3(generalModel.Details?.FirstOrDefault()?.basecurr, "USD");

      foreach (CashDetail detail in generalModel.Details)
      {
        // 取報銷情景
        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios.FirstOrDefault(e => e.Id == detail.senarioid);
        // 取報銷情景-費用類別（依 expenseCode + area 取對應名稱）
        string bDExpense = "";
        if (!string.IsNullOrWhiteSpace(bdExpSenario?.expensecode))
        {
          bDExpense = await _bdExpenseRepository.GetExpenseNameByCodeAndArea(bdExpSenario.expensecode, generalModel.Area);
        }
        // 取對應明細
        List<CashCarrydetail> detailCarries = generalModel.DefaultCarryDetails.Where(c => c.CarryItem == detail.seq).ToList();
        // 明細申請幣別
        string detailCurr = detail.currency;
        // 是否為批量報銷
        bool isMassReimburse = generalModel.Head.formcode == ERSConsts.FormCode.CASH_4.ToString();
        // 是否為薪資
        bool isSalary = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString();
        // 找出明細對應的發票
        List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno).ToList();
        // 如果不是批量報銷，再用seq篩選一次
        if (!isMassReimburse)
        {
          detailInvoices = detailInvoices?.Where(i => i.seq == detail.seq).ToList() ?? new List<Invoice>();
        }

        foreach (CashCarrydetail carry in detailCarries)
        {
          bool is50Line = carry.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString();
          // 根據 PostKey 類型設定欄位
          switch (carry.PostKey)
          {
            // 損益分錄(費用)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Debit.ToString():
              break;
            // 資產負債(稅金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString():
              break;
            // 資產負債(預支金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Advance.ToString():
              break;
          }
          // 共同欄位處裡
          carry.linetext = GetLineText(generalModel, bDExpense, detail, is50Line);
          carry.asinmnt = GetAssignment(generalModel.Head, detail, bdExpSenario, is50Line);
          // 特定公司要使用 USD 入帳
          if (isUseUSD)
          {
            carry.basecurr = "USD";
            // 薪資使用 USD 申請的明細也要使用USD入帳
            carry.rate = detailCurr == "USD" & isSalary ? 1 : rawRateVn;
            carry.Actamt1 = detailCurr == "USD" & isSalary ? carry.Actamt1 : Math.Round(carry.Actamt2, 0, MidpointRounding.AwayFromZero);
            carry.TaxAmt1 = detailCurr == "USD" & isSalary ? carry.TaxAmt1 : Math.Round((carry.TaxAmt2 ?? 0m), 0, MidpointRounding.AwayFromZero);
            // SAP入帳使用USD VND -> USD匯率
            carry.Actamt2 = detailCurr == "USD" & isSalary ? carry.Actamt1 : Math.Round(carry.Actamt1 * actualRateVn, 2, MidpointRounding.AwayFromZero);
            carry.TaxAmt2 = detailCurr == "USD" & isSalary ? carry.Actamt1 : Math.Round((carry.TaxAmt1 ?? 0m) * actualRateVn, 2, MidpointRounding.AwayFromZero);
          }
          else
          {
            // 報銷使用公司本未幣 VND
            carry.rate = 1;
            carry.Actamt1 = Math.Round(carry.Actamt2, 0, MidpointRounding.AwayFromZero);
            carry.TaxAmt1 = Math.Round((carry.TaxAmt2 ?? 0m), 0, MidpointRounding.AwayFromZero);
          }
          // 固定用入帳日期，入帳時會與postingDate同步
          carry.docdate = DateTime.Now;
          // 薪資放需款日期，其餘放入帳日期
          carry.BasLinDate = isSalary ? detail.rdate : DateTime.Now;

          // 在原有 ref3 基礎上加上發票清單的 sellerTaxId（供應商稅號）
          if (detailInvoices.Any() && detailInvoices.Count > 0)
          {
            // VN只會有一張發票 用carry.amount1金額尋找對應發票，如果找不到則取第一筆
            Invoice invoiceRef = detailInvoices
                .Where(i => (i.amount ?? 0m) == carry.Actamt1)
                .FirstOrDefault();
            if (invoiceRef == null)
            {
              invoiceRef = detailInvoices.FirstOrDefault();
            }

            if (invoiceRef != null)
            {
                // 發票號碼+代碼
                carry.ref3 = invoiceRef.invcode + invoiceRef.invno;

                // 加上供應商稅號 sellerTaxId DB 欄位限制 varchar(20)：移除換行並截斷
                string sellerTaxId = invoiceRef.sellerTaxId?.Replace("\n", "").Replace("\r", "");
                carry.ref1 = sellerTaxId?.Length > 20 ? sellerTaxId?.Substring(0, 20) : sellerTaxId??"";
            }
          }
        }

        // 幣別 VND 稅金四捨五入後 < 0 無條件合併
        if (string.Equals(detailCurr, "VND", StringComparison.OrdinalIgnoreCase))
        {
            bool hasNegativeRoundedTax = detailCarries
                .Where(c => c.PostKey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString())
                .Any(c => Math.Round(c.Actamt2, 0, MidpointRounding.AwayFromZero) < 0m);
            if (hasNegativeRoundedTax)
            {
                MergeExpenseAndTaxLines(detailCarries);
            }
        }

        // 僅 WPVN 拆分稅金；其他公司別合併稅金
        string company = generalModel.Head?.company?.Trim() ?? "";
        if (!string.Equals(company, "WPVN", StringComparison.OrdinalIgnoreCase))
          MergeExpenseAndTaxLines(detailCarries);

        allDetails.AddRange(detailCarries);

        // 調整完後才更改 Reference 避免多發票無法判別合併
        UpdateReferenceAfterAdjustment(detail, generalModel);
      }

      // 明細報銷與發票有差額，處裡分攤邏輯
      AdjustVNCarryDetailsAmountToMatchDetailAmount(generalModel.Details, allDetails, isUseUSD, actualRateVn, rawRateVn);

      // 使用共用方法產生 Header 與 31 分錄
      CashCarryHeadDetailResult result = GenerateHeadersAnd31Details(allDetails, generalModel);

      // VN：調整 31 分錄欄位
      foreach (CashCarrydetail detail in result.Details.Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()))
      {
        // 設定 31 貸方科目
        detail.AcctCode = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString() ? "Z90003" : "Z90001";
        // 支付類型
        detail.PayTerm = "YTTP";
        // 付款方式
        detail.PayTyp = "T";
      }
      // VN：調整薪資carryHead清單所有欄位currency為明細申請幣別
      if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString())
      {
        foreach (CashCarryhead carryhead in result.Heads)
        {
          var carryDetail = result.Details.FirstOrDefault(d => d.CashCarryHeadID == carryhead.Id);
          carryhead.BaseCurr = generalModel.Details.FirstOrDefault(d => d.seq == carryDetail?.CarryItem)?.currency;
        }
      }
      return result;
    }
    /// <summary>
    /// VN 明細報銷與發票的差額，扣除在足夠金額的發票上做入帳
    /// </summary>
    private void AdjustVNCarryDetailsAmountToMatchDetailAmount(List<CashDetail> details, List<CashCarrydetail> allCarryDetails, bool isUseUSD, decimal actualRateVn, decimal rawRateVn)
    {
      if (details == null || details.Count == 0 || allCarryDetails == null || allCarryDetails.Count == 0)
        return;

      // 用明細找出對應的入帳明細
      foreach (CashDetail detail in details)
      {
        int seq = detail.seq;
        List<CashCarrydetail> related = allCarryDetails
          .Where(c => c.CarryItem == seq)
          .OrderBy(c => c.item)
          .ThenBy(c => c.seq)
          .ToList();

        if (related.Count == 0)
          continue;

        // 明細報銷金額
        decimal targetAmt = detail.baseamt ?? 0m;
        if (targetAmt <= 0m)
          continue;
        // 入帳明細總和
        decimal currentSum = related.Where(c=>c.PostKey != ERSConsts.SAPPostingKeyEnum.Advance.ToString()).Sum(c => c.Actamt1);
        // 差額
        decimal diff = currentSum - targetAmt;
        // 僅處理加總小於目標的情況
        if (diff <= 0m)
          continue;
        // 找出同一明細內第一筆入帳明細金額大於差額的分錄
        CashCarrydetail adjustLine = related.FirstOrDefault(c => c.Actamt1 > diff);
        if (adjustLine == null)
          continue;
        // 扣回差額
        adjustLine.Actamt1 = adjustLine.Actamt1 - diff;

        if (isUseUSD)
        {
          decimal Actamt2 = Math.Round(adjustLine.Actamt1 * actualRateVn, 2, MidpointRounding.AwayFromZero);
          adjustLine.Actamt2 = Actamt2;
        }
        else
        {
          // 非 USD 入帳時，Actamt2 與 Actamt1 同幣別，保持一致
          adjustLine.Actamt2 = adjustLine.Actamt2 - diff;
        }
      }
    }

    /// <summary>
    /// SG：調整 Default 模板並使用共用方法產生 Header 與 31 分錄
    /// </summary>
    private async Task<CashCarryHeadDetailResult> AdjustSGHeadsAndDetails(CashCarryGeneralModel generalModel)
    {
      List<CashCarrydetail> allDetails = new List<CashCarrydetail>();

      // SG 邏輯與 TW 類似，也需要依發票切分
      foreach (CashDetail detail in generalModel.Details)
      {
        // 取報銷情景
        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios.FirstOrDefault(e => e.Id == detail.senarioid);
        // 找出明細對應的發票
        List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
        // 取 detail 明細 currency 轉 USD 的匯率（SG 固定用 USD 入帳；改為 CurrencyService 回傳確切匯率）
        var (actualRateSg, rawRateSg, _) = await _currencyDomainService.queryRate3(detail.basecurr, "USD");
        // INV330 依發票各自使用 I1 並保留稅金分錄；一明細多張發票時不能整批當成 MN
        List<string> gstRefs = detailInvoices
          .Where(i => i.invTypeCode == "INV330")
          .Select(i => TakeLastChars(string.IsNullOrEmpty(i.invno) ? detail.rno : i.invno, 16))
          .Where(r => !string.IsNullOrWhiteSpace(r))
          .Distinct()
          .ToList();

        // 取此明細對應的所有 Default 分錄
        List<CashCarrydetail> detailCarries = generalModel.DefaultCarryDetails
        .Where(c => c.CarryItem == detail.seq)
        .ToList();

        // 非 INV330 才合併未稅與稅金；INV330 排除在外
        MergeExpenseAndTaxLines(detailCarries, gstRefs);

        // 調整每個 Default 分錄
        foreach (CashCarrydetail carry in detailCarries)
        {
          // MY LineText：英文名+摘要
          string aName = generalModel.ApplicantInfo?.name_a ?? "";
          bool isAdvance = generalModel.Head.formcode == ERSConsts.FormCode.CASH_3.ToString();
          bool isSalary = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString();
          bool is50Line = carry.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString();
          string taxCodeSG = gstRefs.Contains(carry.@ref) ? "I1" : "MN";

          // 根據 PostKey 類型設定欄位
          switch (carry.PostKey)
          {
            // 損益分錄(費用)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Debit.ToString():
              // 廠商與總務報銷 CASH_4 且為費用分錄時，科目帶發票 vendorCode
              if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString())
                carry.AcctCode = string.IsNullOrWhiteSpace(generalModel.Head.vendor) ? carry.AcctCode : generalModel.Head.vendor;
              carry.TxtCode = isAdvance || isSalary ? "" : taxCodeSG;
              break;
            // 資產負債(稅金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString():
              // 廠商與總務報銷 CASH_4 且為費用分錄時，科目帶發票 vendorCode
              if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString())
                carry.AcctCode = string.IsNullOrWhiteSpace(generalModel.Head.vendor) ? carry.AcctCode : generalModel.Head.vendor;
              carry.TxtCode = isAdvance || isSalary ? "" : taxCodeSG;
              break;
            // 資產負債(預支金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Advance.ToString():
              // WSG 與其他不同固定為 11619000
              carry.AcctCode = "11619000";
              break;
          }
          // 其餘共同欄位處理
          carry.asinmnt = GetAssignment(generalModel.Head, detail, bdExpSenario, is50Line);
          // SG 固定只放摘要
          carry.linetext = detail.summary ?? string.Empty;
          // SGD -> USD 匯率
          carry.rate = rawRateSg;
          // 幣別顯示本未幣入帳
          carry.basecurr = "USD";
          // 報銷使用公司本未幣 MRY
          carry.Actamt1 = carry.Actamt2;
          carry.TaxAmt1 = carry.TaxAmt2;
          // SAP 用 USD 入帳
          carry.Actamt2 = Math.Round(carry.Actamt2 * actualRateSg, 2, MidpointRounding.AwayFromZero);
          carry.TaxAmt2 = string.IsNullOrEmpty(carry.TaxAmt2.ToString())
          ? carry.TaxAmt2 : Math.Round((carry.TaxAmt2 ?? 0m) * actualRateSg, 2, MidpointRounding.AwayFromZero);
          // SG固定放入費用歸屬日期
          carry.docdate = detail.rdate ?? DateTime.Now;
          // 薪資放需款日期，其餘放入帳日期
          carry.BasLinDate = isSalary ? detail.rdate : DateTime.Now;
        }

        allDetails.AddRange(detailCarries);
      }

      // 使用共用方法產生 Header 與 31 分錄
      CashCarryHeadDetailResult result = GenerateHeadersAnd31Details(allDetails, generalModel);

      // 調整 31 分錄欄位
      foreach (CashCarrydetail detail in result.Details.Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()))
      {
        // 31 AP貸方科目
        CashDetail refDetail = generalModel.Details.FirstOrDefault(d => d.Reference == detail.@ref);

        // 根據是否為薪資使用不同科目
        if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString())
          detail.AcctCode = "W000000427";
        else
          detail.AcctCode = "SG000002";

        // 支付類型
        detail.PayTerm = "";
        // 付款方式
        detail.PayTyp = "T";

      }

      return result;
    }

    /// <summary>
    /// PH：調整 Default 模板並使用共用方法產生 Header 與 31 分錄
    /// </summary>
    private async Task<CashCarryHeadDetailResult> AdjustPHHeadsAndDetails(CashCarryGeneralModel generalModel)
    {

      List<CashCarrydetail> allDetails = new List<CashCarrydetail>();

      // PH 邏輯與 TW 類似，也需要依發票切分
      foreach (CashDetail detail in generalModel.Details)
      {
        // 取報銷情景
        BDExpenseSenario bdExpSenario = generalModel.ExpenseSenarios.FirstOrDefault(e => e.Id == detail.senarioid);
        // 找出明細對應的發票
        List<Invoice> detailInvoices = generalModel.Invoices.Where(i => i.rno == detail.rno && i.seq == detail.seq).ToList();
        // 如果只有對應一張發票就取出來，否則給空的 Invoice 物件
        Invoice invoice = detailInvoices.Count == 1 ? detailInvoices.First() : new Invoice();
        // 取 detail 明細 currency 轉 USD 的匯率（PH 固定用 USD 入帳；改為 CurrencyService 回傳確切匯率）
        var (actualRatePh, rawRatePh, _) = await _currencyDomainService.queryRate3(detail.basecurr, "USD");
        // PH 固定 TaxCode 放空
        string taxCodePH = "";

        // 取此明細對應的所有 Default 分錄
        List<CashCarrydetail> detailCarries = generalModel.DefaultCarryDetails
        .Where(c => c.CarryItem == detail.seq)
        .ToList();

        // PH 固定不可抵扣 共用方法合併未稅和稅金分錄
        MergeExpenseAndTaxLines(detailCarries);

        // 調整每個 Default 分錄
        foreach (CashCarrydetail carry in detailCarries)
        {
          // MY LineText：英文名+摘要
          string aName = generalModel.ApplicantInfo?.name_a ?? "";
          string name = string.IsNullOrEmpty(aName) ? generalModel.Head.payeename : aName;
          bool isAdvance = generalModel.Head.formcode == ERSConsts.FormCode.CASH_3.ToString();
          bool isSalary = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString();
          bool isMassReimburse = generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString();
          bool is50Line = carry.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString();

          // 根據 PostKey 類型設定欄位
          switch (carry.PostKey)
          {
            // 損益分錄(費用)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Debit.ToString():
              // 廠商與總務報銷 CASH_4 且為費用分錄時，科目帶發票 vendorCode
              if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString())
                carry.AcctCode = string.IsNullOrWhiteSpace(generalModel.Head.vendor) ? carry.AcctCode : generalModel.Head.vendor;
              carry.TxtCode = "";
              break;
            // 資產負債(稅金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString():
              // 廠商與總務報銷 CASH_4 且為費用分錄時，科目帶發票 vendorCode
              if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString())
                carry.AcctCode = string.IsNullOrWhiteSpace(generalModel.Head.vendor) ? carry.AcctCode : generalModel.Head.vendor;
              carry.TxtCode = "";
              break;
            // 資產負債(預支金)
            case string postkey when postkey == ERSConsts.SAPPostingKeyEnum.Advance.ToString():
              // WPH 與其他不同固定為 11619000
              carry.AcctCode = "11619000";
              break;
          }
          // 其餘共同欄位處理
          carry.asinmnt = GetAssignment(generalModel.Head, detail, bdExpSenario, is50Line);
          // PH 固定只放摘要
          carry.linetext = detail.summary ?? string.Empty;
          // PH -> USD 匯率
          carry.rate = rawRatePh;
          // 顯示SAP入帳本位幣
          carry.basecurr = "USD";
          // 報銷使用公司本未幣MRY
          carry.Actamt1 = carry.Actamt2;
          carry.TaxAmt1 = carry.TaxAmt2;
          // SAP 用 USD 入帳
          carry.Actamt2 = Math.Round(carry.Actamt2 * actualRatePh, 2, MidpointRounding.AwayFromZero);
          carry.TaxAmt2 = string.IsNullOrEmpty(carry.TaxAmt2.ToString())
          ? carry.TaxAmt2 : Math.Round((carry.TaxAmt2 ?? 0m) * actualRatePh, 2, MidpointRounding.AwayFromZero);
          // 有發票號碼放發票日期，其餘放入帳日期
          carry.docdate = !string.IsNullOrWhiteSpace(detail.invoice) ? detail.rdate ?? DateTime.Now : DateTime.Now;
          // 薪資放需款日期，其餘放入帳日期
          carry.BasLinDate = isSalary ? detail.rdate : DateTime.Now;
        }
        allDetails.AddRange(detailCarries);
      }

      // 使用共用方法產生 Header 與 31 分錄
      CashCarryHeadDetailResult result = GenerateHeadersAnd31Details(allDetails, generalModel);

      // 調整 31 分錄欄位
      foreach (CashCarrydetail detail in result.Details.Where(d => d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()))
      {
        // 31 AP貸方科目
        CashDetail refDetail = generalModel.Details.FirstOrDefault(d => d.Reference == detail.@ref);

        // 根據是否為薪資使用不同科目
        if (generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString())
          detail.AcctCode = "W000002412";
        else
          detail.AcctCode = "W000002425";

        // 支付類型
        detail.PayTerm = "";
        // 付款方式
        detail.PayTyp = "T";

      }

      return result;
    }

    /// <summary>
    /// 根據 ref 分組產生 Header 與 31 分錄
    /// （通用方法）
    /// 各地區後續自己調整欄位
    /// </summary>
    private CashCarryHeadDetailResult GenerateHeadersAnd31Details(List<CashCarrydetail> allDetails, CashCarryGeneralModel generalModel)
    {
      // 一張傳票（同 ref）只保留一筆 50 分錄，避免多筆預支金分錄分散
      MergeAdvanceByRef(allDetails);

      CashCarryHeadDetailResult result = new CashCarryHeadDetailResult();
      int seq = 1;

      // 依 Reference 分組產生 Header 與 31
      foreach (IGrouping<string, CashCarrydetail> refGroup in allDetails.OrderBy(d => d.CarryItem).GroupBy(d => d.@ref).ToList())
      {
        // 產生 Header ID
        Guid headerId = Guid.NewGuid();
        // 取得分組中的第一筆分錄（用於 Header 基本欄位）
        CashCarrydetail fstDetail = refGroup.OrderByDescending(d => d.AcctCode).FirstOrDefault();
        // 取得對應的 CashDetail
        CashDetail refCashDetail = generalModel.Details.FirstOrDefault(d => d.Reference == fstDetail.@ref) ?? new CashDetail();
        // 是否為CASH_X薪資請款
        bool isSalary = generalModel.Head.formcode == ERSConsts.FormCode.CASH_X.ToString();
        // 是否為廠商與總務報銷
        bool isMassReimbursement = generalModel.Head.formcode == ERSConsts.FormCode.CASH_5.ToString();
        // 判斷是否有 50 分錄（供各地區方法使用，在轉換前判斷）
        bool is50Posting = refGroup.Any(x => x.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString());

        // 建立 CashCarryhead（基本欄位，各地區後續可調整）
        CashCarryhead carryHead = new CashCarryhead
        {
          CarryNo = generalModel.CarryNo,
          PostDate = null,
          company = generalModel.Head.company,
          CompanyCode = generalModel.Head.company,
          Bank = generalModel.Head.bank,
          cuser = generalModel.UserId,
          cdate = DateTime.Now,
          Stat = "Y",
          DocDate = generalModel.Head.cdate,
          Reference = (fstDetail.@ref ?? string.Empty).ToUpperInvariant(),
          Rno = generalModel.Rno,
          Doctyp = ERSConsts.SAPDocumentTypeEnum.KR.ToString(),
          BaseCurr = generalModel.Head.currency,
          Rate = fstDetail.rate,
          CompanySap = generalModel.CompanyInfo.CompanySap,
          PostStatus = ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString(),
          Seq = seq
        };
        carryHead.SetId(headerId);
        result.Heads.Add(carryHead);

        // 設定明細基本欄位並轉換 PostKey 為數字
        int itemNo = 1;
        foreach (CashCarrydetail d in refGroup)
        {
          d.CarryNo = generalModel.CarryNo;
          d.seq = seq;
          d.postdate = null;
          d.companysap = generalModel.CompanyInfo.CompanySap ?? "";
          d.DocTyp = ERSConsts.SAPDocumentTypeEnum.KR.ToString();
          // 再次檢查會計科目1或2不放成本中心
          d.costcenter = (d.AcctCode.StartsWith("1") || d.AcctCode.StartsWith("2")) ? "" : d.costcenter;
          d.rno = generalModel.Rno;
          d.ref3 = string.IsNullOrEmpty(d.ref3) ? generalModel.Rno : d.ref3;
          d.formcode = generalModel.Head.formcode;
          d.PayTyp = null;
          d.company = generalModel.Head.company;
          d.cuser = generalModel.UserId;
          d.cdate = DateTime.Now;
          d.CashCarryHeadID = headerId;
          d.item = itemNo++;

          // 轉換 PostKey 從 Enum.ToString() 轉為 ToValue() 準備存入 DB
          if (d.PostKey == ERSConsts.SAPPostingKeyEnum.Debit.ToString() || d.PostKey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToString())
          {
            d.PostKey = ERSConsts.SAPPostingKeyEnum.Debit.ToValue();
          }
          else if (d.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToString())
          {
            d.PostKey = ERSConsts.SAPPostingKeyEnum.Advance.ToValue();
          }
        }

        // 計算借方合計（在轉換前計算，因為轉換後 Debit 和 DebitTax 都是相同的值）
        decimal totalDebitAmt1 = refGroup.Where(x => x.PostKey == ERSConsts.SAPPostingKeyEnum.Debit.ToValue() || x.PostKey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToValue()).Sum(x => x.Actamt1);
        decimal totalDebitAmt2 = refGroup.Where(x => x.PostKey == ERSConsts.SAPPostingKeyEnum.Debit.ToValue() || x.PostKey == ERSConsts.SAPPostingKeyEnum.DebitTax.ToValue()).Sum(x => x.Actamt2);
        // 計算預支金合計（在轉換前計算）
        decimal totalAdvanceAmt1 = refGroup.Where(x => x.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToValue()).Sum(x => x.Actamt1);
        decimal totalAdvanceAmt2 = refGroup.Where(x => x.PostKey == ERSConsts.SAPPostingKeyEnum.Advance.ToValue()).Sum(x => x.Actamt2);
        // 31 貸方金額
        decimal creditAmt1 = totalDebitAmt1 - totalAdvanceAmt1;
        decimal creditAmt2 = totalDebitAmt2 - totalAdvanceAmt2;

        // 產生基本的 31 分錄（欄位由各地區方法後續調整）
        if (creditAmt1 > 0)
        {
          CashCarrydetail paymentLine31 = new CashCarrydetail
          {
            CarryNo = generalModel.CarryNo,
            docdate = fstDetail.docdate,
            postdate = null,
            seq = seq,
            companysap = generalModel.CompanyInfo.CompanySap ?? "",
            basecurr = fstDetail.basecurr,
            rate = fstDetail.rate,
            @ref = (fstDetail.@ref ?? string.Empty).ToUpperInvariant(),
            PostKey = ERSConsts.SAPPostingKeyEnum.Credit.ToValue(),
            BasLinDate = fstDetail.BasLinDate,
            AcctCode = "", // 由各地區方法設定
            Actamt1 = creditAmt1,
            Actamt2 = creditAmt2,
            // 薪資放申請人其餘放收款人
            ref1 = isSalary ? refCashDetail.cuser : refCashDetail.payeeid ?? generalModel.Head.payeeId,
            ref3 = generalModel.Rno,
            formcode = generalModel.Head.formcode,
            bank = fstDetail.bank,
            PayTerm = "", // 由各地區方法設定
            PayTyp = "", // 由各地區方法設定
            linetext = fstDetail.linetext,
            // 會計一押上後再押
            asinmnt = "",
            rno = generalModel.Rno,
            company = generalModel.Head.company,
            unifycode = fstDetail.unifycode,
            certificate = fstDetail.certificate,
            cuser = generalModel.UserId,
            cdate = DateTime.Now,
            CashCarryHeadID = headerId,
            item = itemNo++,
          };
          // 加入 31 分錄
          List<CashCarrydetail> tempList = refGroup.ToList();
          tempList.Add(paymentLine31);
          result.Details.AddRange(tempList);
        }
        else
        {
          result.Details.AddRange(refGroup);
        }

        seq++;
      }

      return result;
    }
    /// <summary>
    /// 查詢需放空的會計科目
    /// </summary>
    private async Task RemoveDetailTaxCodeAsync(CashCarryHeadDetailResult siteResult)
    {
      if (siteResult?.Heads == null || !siteResult.Heads.Any() || siteResult.Details == null || !siteResult.Details.Any())
        return;

      // 一個單據一個公司別
      string companySaps = siteResult.Heads.Select(h => h.CompanySap).FirstOrDefault();

      // 取需要放空的快科
      List<BDTaxCategory> list = await _bdTaxCategoryRepository.GetByCompanySapAsync(companySaps);
      List<string> codes = list.Select(x => x.tax_code).ToList();

      foreach (CashCarrydetail detail in siteResult.Details)
      {
        // 如果入帳明細會計科目包含在清單中則稅碼放空
        if (codes != null && !string.IsNullOrWhiteSpace(detail.TxtCode) && codes.Contains(detail.AcctCode))
        {
          detail.TxtCode = string.Empty;
        }
      }
    }
    /// <summary>
    /// 檢查並調整為 SA：判斷 ref 分組是否有 31 分錄，沒有則改為 SA
    /// 並重新排序 SA 的 item（rno 下所有的 SA 統一重新排序一組 item 流水號，根據 rno 排序）
    /// </summary>
    private void CheckChangeToSA(CashCarryHeadDetailResult result, CashCarryGeneralModel generalModel)
    {
      // 找出所有沒有 31 分錄的 ref 分組（根據 seq 分組）
      List<int> seqsWithout31 = new List<int>();

      foreach (CashCarryhead head in result.Heads)
      {
        // 檢查此 seq 是否有 31 分錄（Credit）
        bool has31 = result.Details.Any(d =>
        d.seq == head.Seq &&
        (d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue() ||
        d.PostKey == ERSConsts.SAPPostingKeyEnum.Credit2.ToValue() ||
        d.PostKey == ERSConsts.SAPPostingKeyEnum.CreditNoteCredit.ToValue()
        )
        );

        // 如果沒有 31 分錄則標記為需要改為 SA
        if (!has31)
        {
          seqsWithout31.Add(head.Seq);

          // 將 Header 改為 SA
          head.Doctyp = ERSConsts.SAPDocumentTypeEnum.SA.ToString();

          // 將對應的 Detail 改為 SA
          foreach (CashCarrydetail detail in result.Details.Where(d => d.seq == head.Seq))
          {
            detail.DocTyp = ERSConsts.SAPDocumentTypeEnum.SA.ToString();
          }
        }
      }


    }
    /// <summary>
    /// 寫入 Head/Detail 並更新 CashDetail 參考欄位
    /// </summary>
    private async Task SaveCarryHeadAndDetailResult(CashCarryHeadDetailResult result, CashCarryGeneralModel generalModel)
    {
      // 加回調整的個人承擔稅金
      foreach (CashDetail detail in generalModel.Details)
      {
        if (detail.TaxLoss > 0)
        {
          decimal rate = detail.rate.HasValue && detail.rate.Value != 0m ? detail.rate.Value : 1m;
          detail.amount1 = (detail.amount1 ?? 0m) + Math.Round(detail.TaxLoss / rate, 2, MidpointRounding.AwayFromZero);
          detail.baseamt = (detail.baseamt ?? 0m) + detail.TaxLoss;
        }
      }
      // 寫入 carryHead
      if (result.Heads.Any())
        await _CashCarryheadRepository.InsertManyAsync(result.Heads, true);
      // 寫入 carryDetail
      if (result.Details.Any())
        await _CashCarrydetailRepository.InsertManyAsync(result.Details, true);
      // 更新單據明細
      await _CashDetailRepository.UpdateManyAsync(generalModel.Details, autoSave: true);
    }
    /// <summary>
    /// 合併未稅分錄和稅金分錄
    ///（通用方法）
    /// </summary>
    private void MergeExpenseAndTaxLines(List<CashCarrydetail> detailCarries, List<string> excludeRefs = null)
    {
      string debitKey = ERSConsts.SAPPostingKeyEnum.Debit.ToString();
      string debitTaxKey = ERSConsts.SAPPostingKeyEnum.DebitTax.ToString();

      // 按 Ref 分組；部門分攤同 ref 會有多筆 Debit / DebitTax，需依金額排序後再配對合併
      List<IGrouping<string, CashCarrydetail>> refGroups = detailCarries.GroupBy(c => c.@ref).ToList();

      // 部門分攤時 Debit / DebitTax 成對拆分，依金額排序後順序一致
      static List<CashCarrydetail> OrderByAmountThenLine(IEnumerable<CashCarrydetail> lines) =>
        lines.OrderBy(c => c.seq).ThenBy(c => c.Actamt1).ToList();

      foreach (IGrouping<string, CashCarrydetail> refGroup in refGroups)
      {
        // 如果有排除清單且此 Ref 在排除清單中（可抵扣），則不處理
        if (excludeRefs != null && excludeRefs.Count > 0 && excludeRefs.Contains(refGroup.Key))
          continue;

        List<CashCarrydetail> groupList = refGroup.ToList();
        List<CashCarrydetail> debitLines = OrderByAmountThenLine(groupList.Where(c => c.PostKey == debitKey));
        List<CashCarrydetail> taxLines = OrderByAmountThenLine(groupList.Where(c => c.PostKey == debitTaxKey));

        int pairCount = Math.Min(debitLines.Count, taxLines.Count);
        for (int i = 0; i < pairCount; i++)
        {
          CashCarrydetail expenseLine = debitLines[i];
          CashCarrydetail taxLine = taxLines[i];

          // 合併金額（含稅）
          expenseLine.Actamt1 = expenseLine.Actamt1 + taxLine.Actamt1;
          expenseLine.Actamt2 = expenseLine.Actamt2 + taxLine.Actamt2;

          // 清空稅金分錄特有的欄位（合併後不需要稅前金額）
          expenseLine.TaxAmt1 = null;
          expenseLine.TaxAmt2 = null;

          detailCarries.Remove(taxLine);
        }
      }
    }
    /// <summary>
    /// 設定 Reference 預設規則
    ///（通用方法）
    /// </summary>
    private string SetReferenceDefault(CashHead cashHead, CashDetail cashDetail, List<CashDetail> allDetails, string prefilledRefNo = null)
    {
      string refNo;
      if (!string.IsNullOrEmpty(prefilledRefNo))
        refNo = prefilledRefNo;
      else if (cashDetail.formcode == ERSConsts.FormCode.CASH_X.ToString())
      {
        // No 為明細的第幾個 seq
        string No = (allDetails.Where(d => d.rno == cashDetail.rno).OrderBy(d => d.seq).ToList().FindIndex(d => d.seq == cashDetail.seq) + 1).ToString();
        // 薪資用 rno-seq 用SEQ的大小排序給值從1開始
        refNo = $"{cashDetail.rno}-{No}";
      }
      // CASH_4 批量報銷：根據 payeeid 不重複數量給予編號
      else if (cashDetail.formcode == ERSConsts.FormCode.CASH_4.ToString())
      {
        // 找出同一個 rno 的所有明細
        var sameRnoDetails = allDetails.Where(d => d.rno == cashDetail.rno).ToList();
        // 取得所有不重複的 payeeid，將空值統一為空字串
        var uniquePayeeIds = sameRnoDetails
            // 依 detail 的 seq 排序，使 ref 編號對應原先排序順序
            .OrderBy(d => d.seq)
            .Select(d => string.IsNullOrEmpty(d.payeeid) ? string.Empty : d.payeeid)
            .Distinct()
            .ToList();

        // 取得當前 cashDetail 的 payeeid（空值統一為空字串）
        string currentPayeeId = string.IsNullOrEmpty(cashDetail.payeeid) ? string.Empty : cashDetail.payeeid;

        // 找出當前 payeeid 在 uniquePayeeIds 中的索引（從 1 開始）
        int payeeIndex = uniquePayeeIds.IndexOf(currentPayeeId) + 1;
        // 預設為 1
        if (payeeIndex <= 0)
        {
          payeeIndex = 1;
        }

        refNo = $"{cashDetail.rno}-{payeeIndex}";
      }
      // 廠商與總務報
      else if (cashDetail.formcode == ERSConsts.FormCode.CASH_5.ToString())
      {
        // 週轉金 且 非關稅(無稅基) 直接使用 rno
        if (cashHead.expensetype == ERSConsts.CASH5_working_capital && cashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP20.ToString())
        {
          refNo = cashDetail.rno;
        }
        // 統編等於發票號碼（invoice=unifycode）時：同一張單據依不同 invoice 編號為 rno-1 / rno-2
        else if (!string.IsNullOrEmpty(cashDetail.invoice) &&  cashDetail.invoice == cashDetail.unifycode)
        {
            if (
            (cashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP49.ToString() && cashDetail.company == "WMT-HQ") ||
            (cashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP24.ToString() && cashDetail.company == "WIH") ||
            (cashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP38.ToString() && (cashDetail.company != "WMT-HQ" || cashDetail.company != "WIH"))
            )
            {
                var sameRnoDetails = (allDetails ?? new List<CashDetail>())
                .Where(d => d != null
                    && d.rno == cashDetail.rno
                    && d.formcode == cashDetail.formcode)
                .OrderBy(d => d.seq)
                .ToList();

                var uniqueInvoices = sameRnoDetails
                .Select(d => d.invoice ?? string.Empty)
                .Where(v => !string.IsNullOrEmpty(v))
                .Distinct()
                .ToList();

                var currentInvoice = cashDetail.invoice ?? string.Empty;
                int invoiceIndex = uniqueInvoices.IndexOf(currentInvoice) + 1;
                if (invoiceIndex <= 0)
                {
                    invoiceIndex = 1;
                }

                refNo = $"{cashDetail.rno}-{invoiceIndex}";
            }
            else
            {
                refNo = cashDetail.rno;
            }

        }
        else
        {
          refNo = TakeLastChars(cashDetail?.invoice, 16);
        }
      }
      else
      {
        // 其他用 invoice，若無 invoice 則用 rno（發票過長問題16字元截斷）
        refNo = string.IsNullOrEmpty(cashDetail.invoice)
            ? cashDetail.rno
            : TakeLastChars(cashDetail.invoice, 16);
      }

      // 折讓單：Ref 加 KG 後綴以拆分獨立傳票（FinalizeTwCreditNoteCarry 產出前會移除）
      if (cashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP56.ToString())
      {
        string creditNoteRefSuffix = ERSConsts.SAPDocumentTypeEnum.KG.ToString();
        refNo = TakeLastChars(refNo + creditNoteRefSuffix, 16);
      }
      return refNo;
    }
    /// <summary>
    /// 調整完後才更改 Reference 避免多發票無法判別合併
    /// CASH_X（薪資）和 CASH_4（批量報銷）不需要合併，保持原有的 Reference
    /// 其他一般單據將預設的 Reference 改為統一 rno
    /// （通用方法）
    /// </summary>
    private void UpdateReferenceAfterAdjustment(CashDetail detail, CashCarryGeneralModel generalModel)
    {
      // CASH_X（薪資）和 CASH_4（批量報銷）不需要合併，保持原有的 Reference
      if (detail.formcode == ERSConsts.FormCode.CASH_X.ToString() ||
          detail.formcode == ERSConsts.FormCode.CASH_4.ToString())
      {
        return;
      }

      // 其他一般單據將預設的 Reference 改為統一 rno
      detail.Reference = detail.rno.ToUpperInvariant();
      // 同步更新 DefaultCarryDetails 中對應的 ref
      generalModel.DefaultCarryDetails
        .Where(c => c.CarryItem == detail.seq)
        .ToList()
        .ForEach(c => c.@ref = detail.Reference);
    }
    /// <summary>
    /// 取字串最後最多 N 個字元（不過濾字母或符號）
    /// 發票過長問題16字元截斷
    /// </summary>
    private static string TakeLastChars(string input, int maxLength = 16)
    {
      if (string.IsNullOrWhiteSpace(input)) return input;
      input = input.Trim();
      return input.Length <= maxLength ? input : input.Substring(input.Length - maxLength, maxLength);
    }

    /// <summary>
    /// 根據不同單據取 category 費用類別
    ///（通用方法）
    /// </summary>
    private Task<string> GetCategoryByFormCode(string formcode)
    {
      if (!Enum.TryParse(formcode, true, out ERSConsts.FormCode code))
        return Task.FromResult(ERSConsts.SenarioCategoryEnum.Reimbursement.ToValue());

      string category = code switch
      {
        ERSConsts.FormCode.CASH_1 => ERSConsts.SenarioCategoryEnum.Reimbursement.ToValue(),
        ERSConsts.FormCode.CASH_2 => ERSConsts.SenarioCategoryEnum.DefaultEntertainment1.ToValue(),
        ERSConsts.FormCode.CASH_2A => ERSConsts.SenarioCategoryEnum.DefaultEntertainment2.ToValue(),
        ERSConsts.FormCode.CASH_3 => ERSConsts.SenarioCategoryEnum.Advance.ToValue(),
        ERSConsts.FormCode.CASH_4 => ERSConsts.SenarioCategoryEnum.Reimbursement.ToValue(),
        ERSConsts.FormCode.CASH_5 => ERSConsts.SenarioCategoryEnum.MassReimbersement.ToValue(),
        ERSConsts.FormCode.CASH_X => ERSConsts.SenarioCategoryEnum.Payroll.ToValue(),
        _ => ERSConsts.SenarioCategoryEnum.Reimbursement.ToValue()
      };
      return Task.FromResult(category);
    }
    /// <summary>
    /// 解析部門成本
    ///（通用方法）
    /// </summary>
    private List<departCost> ParseDepartmentCosts(string deptId, decimal? amount1, decimal? baseAmount, decimal? taxexpense, decimal? taxexpensebaseamount, decimal? rate = 1)
    {
      List<departCost> res = new List<departCost>();
      int index1 = deptId.IndexOf("[", StringComparison.Ordinal);
      if (index1 < 0)
      {
        res.Add(new departCost
        {
          deptId = deptId,
          percent = 100,
          amount = Math.Abs(amount1 ?? 0),
          baseamount = Math.Abs(baseAmount ?? 0),
          DeductableTaxAmount = Math.Abs(taxexpense ?? 0),
          BasedeductableTaxAmount = Math.Abs(taxexpensebaseamount ?? 0)
        });
      }
      else
      {
        int arr = deptId.IndexOf("]", StringComparison.Ordinal) + 1 - deptId.IndexOf("[", StringComparison.Ordinal);
        res = JsonConvert.DeserializeObject<List<departCost>>(deptId.Substring(index1, arr));
        if (res != null)
        {
          foreach (departCost dept in res)
          {
            // 費用分攤的 taxloss 已經拆在部門 JSON，這裡直接回寫到分攤金額，沿用既有後續入帳流程
            dept.amount -= dept.TaxLoss;
            dept.baseamount = (dept.baseamount ?? 0m) - dept.BaseTaxLoss;
          }
        }
      }

      return res;
    }
    /// <summary>
    /// 成本部門
    ///（通用方法）
    /// </summary>
    private async Task<string> GetCostcenter(CashHead cashHead, CashDetail detail, BDExpenseSenario bDExpenseSenario, string deptId)
    {
      string costcenter;
      // 取前綴 + 部門代號
      string applicantPrefix = await _CompanyRepository.GetStarwith(cashHead.company);
      costcenter = applicantPrefix + deptId;
      // 報銷情景部門
      string bDExpenseCostcenter = string.IsNullOrWhiteSpace(bDExpenseSenario?.costcenter) ? "" : bDExpenseSenario?.costcenter;
      // 特殊單據處裡
      bool isAdvance = cashHead.formcode == ERSConsts.FormCode.CASH_3.ToString();
      bool isSalary = cashHead.formcode == ERSConsts.FormCode.CASH_X.ToString();

      // 預知金不需要成本部門
      if (isAdvance)
        costcenter = "";
      // 薪資根據報銷情景是否有維護部門，放上明細費用歸屬部門
      else if (isSalary)
        costcenter = string.IsNullOrWhiteSpace(bDExpenseCostcenter) ? "" : applicantPrefix + detail.costdeptid;
      // 報銷情景有維護要放報銷情景維護部門
      else
        costcenter = string.IsNullOrWhiteSpace(bDExpenseCostcenter) ? costcenter : bDExpenseCostcenter;

      return costcenter;
    }
    /// <summary>
    /// 取 LineText
    /// （通用方法）
    /// </summary>
    private string GetLineText(CashCarryGeneralModel generalModel, string bDExpense, CashDetail detail, bool isAdvance = false)
    {
      string ymth = DateTime.Now.ToString("yy/MM");
      string cash3YMTH = DateTime.Now.ToString("yyyyMM");
      string payeeId = !string.IsNullOrEmpty(detail.payeeid) ? detail.payeeid : generalModel.Head.payeeId;
      string payeeName = !string.IsNullOrEmpty(detail.payeename) ? detail.payeename : generalModel.Head.payeename;

      // 折讓單：{折讓單}{YY/MM}{申請人}{報銷情景}{費用}
      if (detail.expcode == ERSConsts.ExpenseCodeEnum.EXP56.ToString())
        return $"{L["CreditNote"]}{ymth}{payeeName}{detail.senarioname}{bDExpense}{L["expense"]}";
      // VN 地區：payeeName 改由 payeeId 查詢 employeeinfo 的 name_a，不直接使用 detail/Head 的 payeename
      if (generalModel.Area == ERSConsts.InvoiceArea.VN.ToString() && !string.IsNullOrEmpty(payeeId))
      {
        var empInfo = _EmployeeInfoRepository.QueryByEmplid(payeeId).GetAwaiter().GetResult();
        if (empInfo != null && !string.IsNullOrEmpty(empInfo.name_a))
          payeeName = empInfo.name_a;
      }
      // 解析部門 將 List<departCost> 所有的 deptId 用逗號連接起來
      List<departCost> departCosts = ParseDepartmentCosts(detail.deptid, 0, 0, 0, 0);
      string deptid = string.Join(",", departCosts
        .Select(dc => dc.deptId)
        .Distinct());
      // 有寫備註再加上備註內容，沒有則不帶備註
      string remarks = string.IsNullOrEmpty(detail.remarks) ? "" : $"-{detail.remarks}";

      // 每個單據說明
      switch (generalModel.Head.formcode)
      {
        // 交際: YY/MM + 姓名+ "報銷招待" + 招待對象 + 摘要 +"費用"
        case string code when code == ERSConsts.FormCode.CASH_2.ToString():
          return $"{ymth}{payeeName}{L["EntertainmentReimbursement"]}{detail.@object}{detail.summary}{L["expense"]}";

        // 宴客: YY/MM + 姓名 + "報銷招待" + 宴客客戶 +"餐飲宴客費用"
        case string code when code == ERSConsts.FormCode.CASH_2A.ToString():
          return $"{ymth}{payeeName}{L["EntertainmentReimbursement"]}{detail.@object}{L["reimbursement_entertainment"]}";

        // 預知金: yyyyMM + 部門 + 工號 + 姓名 + "預知" + 摘要 + "費用"
        case string code when code == ERSConsts.FormCode.CASH_3.ToString() || isAdvance:
          return $"{cash3YMTH}{deptid}{payeeId}{payeeName}{L["BDExp-Excel-Category-Advance"]}{detail.summary}{L["expense"]}";

        // 返台會議: yy/MM + 姓名 + "報銷" + 對象 + 摘要 + "費用"若有"返台車資"則替換摘要部分
        case string code when code == ERSConsts.FormCode.CASH_6.ToString():
          string convertedSenario = ChineseConverter.Convert(detail.senarioname, ChineseConversionDirection.TraditionalToSimplified);
          detail.senarioname = convertedSenario;
          return detail.expcode == ERSConsts.ExpenseCodeEnum.EXP35.ToString()
            ? $"{ymth}{payeeName}{L["Usage"]}{detail.@object}{bDExpense}{L["expense"]}"
            : $"{ymth}{payeeName}{L["Usage"]}{detail.@object}{detail.summary}{L["expense"]}";

        // 廠商與總務: YY/MM + 申請人+ "報銷"+ 報銷情景 + 摘要(C(承辦人)+E(提單號碼/費用摘要))  + "費用"
        case string code when code == ERSConsts.FormCode.CASH_5.ToString():
          return $"{ymth}{payeeName}{L["Usage"]}{detail.senarioname}{detail.summary}{L["expense"]}";

        // 薪資:
        case string code when code == ERSConsts.FormCode.CASH_X.ToString():
          // 如果是TW
          if (generalModel.Area == ERSConsts.InvoiceArea.TW.ToString())
            // 薪资所属年月-报销情景-備註
            return $"{detail.summary}-{detail.senarioname}{remarks}";
          else
            // 支付年月/月支付-薪资所属年月-报销情景-備註
            return $"{ymth}{L["pay"]}-{detail.summary}-{detail.senarioname}{remarks}";

        // 預設: YY/MM + 姓名+ "報銷" + 摘要 + "費用"
        default:
          return $"{ymth}{payeeName}{L["Usage"]}{detail.summary}{L["expense"]}";
      }
    }
    /// <summary>
    /// 取 Assignment
    /// （通用方法）
    /// </summary>
    private string GetAssignment(CashHead cashHead, CashDetail cashDetail, BDExpenseSenario bdExpSenario, bool isAdvance = false)
    {
      // 解析部門 將 List<departCost> 所有的 deptId 用逗號連接起來
      List<departCost> departCosts = ParseDepartmentCosts(cashDetail.deptid, 0, 0, 0, 0);
      string deptid = string.Join(",", departCosts
        .Select(dc => dc.deptId)
        .Distinct());
      switch (cashHead.formcode)
      {
        // 預知金: 部門id + 申請人
        case string code when code == ERSConsts.FormCode.CASH_3.ToString() || isAdvance:
          return $"{deptid}-{cashHead.cuser}";

        // 薪資: "薪資所屬期"年月份
        case string code when code == ERSConsts.FormCode.CASH_X.ToString():
          return $"{cashDetail.summary}";

        // 廠商與總務報銷: 公司交通車費(廠商) 固定放 付款年月/廠商編號
        case string code when code == ERSConsts.FormCode.CASH_5.ToString():
        if(cashDetail.assignment.StartsWith("U"))
            return cashDetail.assignment;
        if (
            (cashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP49.ToString() && cashDetail.company == "WMT-HQ") ||
            (cashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP24.ToString() && cashDetail.company == "WIH") ||
            (cashDetail.expcode == ERSConsts.ExpenseCodeEnum.EXP38.ToString() && (cashDetail.company != "WMT-HQ" || cashDetail.company != "WIH")
            )
        )
            return $"{cashDetail.rdate.Value.ToString("yyyyMM")}/{cashDetail.unifycode}";
          else
            return bdExpSenario?.assignment ?? cashDetail.assignment;

        // 一般報銷帶入預設設定
        default:
          return bdExpSenario?.assignment ?? cashDetail.assignment;
      }

    }
    /// <summary>
    /// 取設定值 決定是否從vcf取得vendor
    /// 決定是否用USD入帳
    /// </summary>
    private async Task<bool> GetValueBycompany(string key, string company)
    {
      AppConfig companyList = await _AppConfigRepository.GetValue(key);
      string value = companyList?.value;

      if (!string.IsNullOrEmpty(value))
      {
        string[] valuesArray = value.Split(',');
        if (valuesArray.Contains(company))
          return true;
      }
      return false;
    }
    /// <summary>
    /// 取設定值 決定特定vendor貸方31改用39
    /// </summary>
    private async Task<List<string>> GetValueByVendor(string key)
    {
      AppConfig vendorCodeList = await _AppConfigRepository.GetValue(key);
      string value = vendorCodeList?.value;

      if (!string.IsNullOrEmpty(value))
      {
        string[] valuesArray = value.Split(',');
        return valuesArray.ToList();
      }
      return new List<string>();
    }
    /// <summary>
    /// 相同 ref 的所有 50 分錄合併為一筆（金額加總）
    /// </summary>
    private void MergeAdvanceByRef(List<CashCarrydetail> details)
    {
      string advanceKey = ERSConsts.SAPPostingKeyEnum.Advance.ToString();
      var advanceByRef = details
        .Where(c => (c.PostKey == advanceKey) && !string.IsNullOrWhiteSpace(c.@ref))
        .GroupBy(c => c.@ref.Trim())
        .ToList();

      foreach (var refGroup in advanceByRef)
      {
        List<CashCarrydetail> groupList = refGroup.ToList();
        if (groupList.Count <= 1) continue;

        // 50 合併後保留 CarryItem 最大的那筆，避免排序時落在中間
        CashCarrydetail mergedAdvance = groupList
          .OrderByDescending(c => c.CarryItem)
          .First();
        mergedAdvance.Actamt1 = groupList.Sum(c => c.Actamt1);
        mergedAdvance.Actamt2 = groupList.Sum(c => c.Actamt2);

        foreach (CashCarrydetail advanceLine in groupList.Where(c => c != mergedAdvance))
          details.Remove(advanceLine);
      }
    }
    /// <summary>
    /// 相同 ref 的所有 DebitTax 分錄合併為一筆（金額加總）
    /// </summary>
    private void MergeDebitTaxByRef(List<CashCarrydetail> carryDetails, List<CashDetail> Details)
    {
      string debitTaxKey = ERSConsts.SAPPostingKeyEnum.DebitTax.ToString();
      var debitTaxByRef = carryDetails
        .Where(c => c.PostKey == debitTaxKey && !string.IsNullOrWhiteSpace(c.@ref))
        .GroupBy(c => c.@ref.Trim())
        .ToList();

      // 依明細 seq 建索引，供 carryItem 對應 taxexpense 判斷正負
      var detailBySeq = (Details ?? new List<CashDetail>())
        .GroupBy(d => d.seq)
        .ToDictionary(g => g.Key, g => g.First());

      foreach (var refGroup in debitTaxByRef)
      {
        List<CashCarrydetail> groupList = refGroup.ToList();
        if (groupList.Count <= 1) continue;

        CashCarrydetail first = groupList[0];
        // 若該 carryItem 對應的明細 taxexpense < 0，則合併時改用扣除（以負號併入）
        decimal GetSigned(decimal value, CashCarrydetail c)
        {
          if (c == null) return value;
          if (detailBySeq.TryGetValue(c.CarryItem, out var detail) && (detail?.taxexpense ?? 0m) < 0m)
          {
            return -value;
          }
          return value;
        }

        first.Actamt1 = groupList.Sum(c => GetSigned(c.Actamt1, c));
        first.Actamt2 = groupList.Sum(c => GetSigned(c.Actamt2, c));
        first.TaxAmt1 = groupList.Sum(c => GetSigned(c.TaxAmt1 ?? 0m, c));
        first.TaxAmt2 = groupList.Sum(c => GetSigned(c.TaxAmt2 ?? 0m, c));

        for (int i = 1; i < groupList.Count; i++)
            carryDetails.Remove(groupList[i]);
      }
    }
    /// <summary>
    /// 判斷兩個單號/參考號是否「相似」：忽略迴轉常見的尾碼（例如 ".1"、"-1"、"-1-2"）。
    /// </summary>
    private static bool IsSimilarRno(string a, string b)
    {
      if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
        return false;

      static string Normalize(string s)
      {
        var t = s.Trim();

        // e.g. AABBCCDD.1 -> AABBCCDD
        var dotIdx = t.IndexOf('.');
        if (dotIdx >= 0)
          t = t.Substring(0, dotIdx);

        // e.g. AABBCCDD-1-2 -> AABBCCDD
        var dashIdx = t.IndexOf('-');
        if (dashIdx >= 0)
          t = t.Substring(0, dashIdx);

        return t;
      }

      return string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);
    }
  }
}

