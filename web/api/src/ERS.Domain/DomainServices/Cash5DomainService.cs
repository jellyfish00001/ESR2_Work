using ERS.Application.Contracts.DTO.Application;
using ERS.Application.Contracts.DTO.Emporg;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.Employee;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class Cash5DomainService : CommonDomainService, ICash5DomainService
    {
        private IObjectMapper _ObjectMapper;
        private IAutoNoRepository _AutoNoRepository;
        private IBDExpenseSenarioRepository _BDExpenseSenarioRepository;
        private ICashHeadRepository _CashHeadRepository;
        private ICashDetailRepository _CashDetailRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private ICashFileRepository _CashFileRepository;
        private IInvoiceRepository _InvoiceRepository;
        private IMinioDomainService _minioDomainService;
        private ICashAmountRepository _CashAmountRepository;
        private IApprovalPaperRepository _EFormPaperRepository;
        private IApprovalPaperDomainService _EFormPaperDomainService;
        private IApprovalFlowDomainService _iApprovalFlowDomainService;
        private IConfiguration _configuration;
        private IBDVirtualDeptRepository _bDVirtualDeptRepository;
        private IBDAllowedDeptRepository _bDAllowedDeptRepository;
        private IEmpOrgRepository _EmpOrgRepository;
        private ICurrencyDomainService _CurrencyDomainService;
        private IBDInvoiceTypeRepository _BDInvoiceTypeRepository;
        private IAppConfigRepository _appConfigRepository;
        private IPmcsPjcodeRepository _PmcsPjcodeRepository;
        private ISubBankinfoRepository _SubBankInfoRepository;
        private IBankinfoRepository _bankinfoRepository;
        private ICompanyRepository _CompanyRepository;
        private IBDExpenseRepository _bdExpenseRepository;
        private IInvoiceDomainService _InvoiceDomainService;
        private IBDExpenseSenarioDomainService _bDExpenseSenarioDomainService;
        private IEmployeeDomainService _employeeDomainService;
        private IBDInvoiceTypeRepository _bDInvoiceTypeRepository;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;
        private ICashCarryHeadDetailDomainService _cashCarryHeadDetailDomainService;
        private IBDInvoiceRailRepository _BdInvoiceRailRepository;
        private IEmporgService _emporgService;

        public Cash5DomainService(
            IObjectMapper objectMapper,
            IAutoNoRepository autoNoRepository,
            IBDExpenseSenarioRepository bdExpenseSenarioRepository,
            ICashHeadRepository cashHeadRepository,
            ICashDetailRepository cashDetailRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDInvoiceFolderRepository BDInvoiceFolderRepository,
            ICashFileRepository CashFileRepository,
            IInvoiceRepository InvoiceRepository,
            IMinioDomainService MinioDomainService,
            ICashAmountRepository CashAmountRepository,
            IApprovalPaperRepository EFormPaperRepository,
            IInvoiceDomainService InvoiceDomainService,
            IApprovalPaperDomainService EFormPaperDomainService,
            IApprovalFlowDomainService iApprovalFlowDomainService,
            IConfiguration configuration,
            IBDAllowedDeptRepository bDAllowedDeptRepository,
            IBDVirtualDeptRepository bDVirtualDeptRepository,
            IEmpOrgRepository empOrgRepository,
            IEmporgService emporgService,
            ICurrencyDomainService currencyDomainService,
            IBDInvoiceTypeRepository bdInvoiceTypeRepository,
            IAppConfigRepository appConfigRepository,
            IPmcsPjcodeRepository PmcsPjcodeRepository,
            ISubBankinfoRepository SubBankInfoRepository,
            IBankinfoRepository bankinfoRepository,
            ICompanyRepository companyRepository,
            IBDExpenseRepository bdExpenseRepository,
            IBDExpenseSenarioDomainService bDExpenseSenarioDomainService,
            IEmployeeDomainService employeeDomainService,
            IBDInvoiceTypeRepository bDInvoiceTypeRepository,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository,
            ICashCarryHeadDetailDomainService cashCarryHeadDetailDomainService,
            IBDInvoiceRailRepository BdInvoiceRailRepository
         )
        {
            _ObjectMapper = objectMapper;
            _AutoNoRepository = autoNoRepository;
            _BDExpenseSenarioRepository = bdExpenseSenarioRepository;
            _CashHeadRepository = cashHeadRepository;
            _CashDetailRepository = cashDetailRepository;
            _EmployeeInfoRepository = employeeInfoRepository;
            _BDInvoiceFolderRepository = BDInvoiceFolderRepository;
            _CashFileRepository = CashFileRepository;
            _InvoiceRepository = InvoiceRepository;
            _minioDomainService = MinioDomainService;
            _CashAmountRepository = CashAmountRepository;
            _EFormPaperRepository = EFormPaperRepository;
            _EFormPaperDomainService = EFormPaperDomainService;
            _iApprovalFlowDomainService = iApprovalFlowDomainService;
            _configuration = configuration;
            _bDAllowedDeptRepository = bDAllowedDeptRepository;
            _bDVirtualDeptRepository = bDVirtualDeptRepository;
            _EmpOrgRepository = empOrgRepository;
            _emporgService = emporgService;
            _CurrencyDomainService = currencyDomainService;
            _BDInvoiceTypeRepository = bdInvoiceTypeRepository;
            _appConfigRepository = appConfigRepository;
            _PmcsPjcodeRepository = PmcsPjcodeRepository;
            _SubBankInfoRepository = SubBankInfoRepository;
            _bankinfoRepository = bankinfoRepository;
            _CompanyRepository = companyRepository;
            _bdExpenseRepository = bdExpenseRepository;
            _InvoiceDomainService = InvoiceDomainService;
            _bDExpenseSenarioDomainService = bDExpenseSenarioDomainService;
            _employeeDomainService = employeeDomainService;
            _bDInvoiceTypeRepository = bDInvoiceTypeRepository;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
            _cashCarryHeadDetailDomainService = cashCarryHeadDetailDomainService;
            _BdInvoiceRailRepository = BdInvoiceRailRepository;
        }

        public async Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status)
        {
            Result<CashResult> result = new();
            CashResult cash = new();
            result.status = 2;
            CashHead list = await TransformAndSetData(formCollection, user);
            string Applicationstatus = list.status;
            if (!string.IsNullOrEmpty(list.rno))
            {
                //判断单据是否在签核中
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(list.rno);
                if (cashHead != null)
                {

                    if (!new string[] { ERSConsts.FormStatus.Temporary.ToValue(), ERSConsts.FormStatus.Rejected.ToValue(), ERSConsts.FormStatus.Returned.ToValue(), ERSConsts.FormStatus.Canceled.ToValue() }.Contains(cashHead.status))
                    {
                        result.message = string.Format(L["008"], L[cashHead.status]);
                        return result;
                    }
                }
                if (await _CashHeadRepository.IsSelfCreate(list.rno, user)) // payid
                {
                    result.message = L["009"];
                    return result;
                }
            }
            //check
            string noNeedCheckBankCompanyInfo = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == ERSConsts.AppconfigKeyEnum.no_needBankInfo.ToString()).FirstOrDefault().value;
            if (!noNeedCheckBankCompanyInfo.Contains(list.company))
            {
                BankInfoDto data = await _employeeDomainService.GetBankByEmpIdAndCompany(list.payeeId, list.company);
                list.SetPayeeBank(data);
            }
            if (status == "T")
                list.SetKeepStatus("RQ804");
            if (!list.CheckIsExistRno())
            {
                string rno = await _AutoNoRepository.CreateCash5No();
                list.SetRno(rno);
            }
            else
            {
                await DeleteData(list);
                list.SetRno(list.rno);
            }

            // 检查发票是否可请款,针对CN区域
            // 廠商報銷本身未針對發票檢測先暫時註解
            Result<bool> invoviceResult = new Result<bool>();
            if (!string.IsNullOrEmpty(list.company))
            {
                invoviceResult.data = false;
            }

            // 費用簽核項目
            List<string> codes = list.CashDetailList.Select(i => i.expcode).Distinct().ToList();
            List<string> acctcodes = list.CashDetailList.Select(w => w.acctcode).Distinct().ToList();
            List<Guid?> senarioIds = list.CashDetailList.Select(w => w.senarioid).Distinct().ToList();
            string type = await _bDExpenseSenarioDomainService.GetSignDType(list.company, senarioIds);
            list.Setdtype(type);

            // file
            await SaveFile(formCollection, list);
            cash.Stat = false;
            list.needPaper = "N";
            if (status.Equals("P") && invoviceResult.data && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                cash.Stat = true;
            }

            //如果报销情景需要纸本签核,厂商与总务报销需要判断一張單Tax code皆為51(即電子發票)就不發信通知申請人要繳件
            string area = await _CompanyRepository.GetArea(list.company);
            if ("MY".Equals(area))
            {
                list.needPaper = "Y";
            }
            if (new string[] {"VN", "CN", "TW" }.Contains(area))
            {
                bool anyNeedPaper = false;
                foreach (CashDetail detailItem in list.CashDetailList)
                {
                    var senariIds = detailItem.senarioid;

                    BDExpenseSenario bdExpenseSenario = await _bDExpenseSenarioRepository.GetBDExpById(senariIds);
                    if (bdExpenseSenario != null && bdExpenseSenario.requirespaperattachment)
                    {
                        // 新增判断：如果需要纸本附件且当前明细没有发票，则needPaper为Y
                        if (detailItem.invoice == null)
                        {
                            anyNeedPaper = true;
                        }
                        else
                        {
                            string areData = (await _CompanyRepository.WithDetailsAsync())
                                    .Where(w => w.company == detailItem.company).Select(w => w.Area).FirstOrDefault();
                            // 取發票字軌
                            var BDInvoiceRails = await _BdInvoiceRailRepository.GetBDInvoiceRailList();
                            // 發票類型
                            var InvoiceTypes = await _BDInvoiceTypeRepository.GetInvoiceTypesByArea(areData);

                            // 检查当前发票的 taxcode 是否为 "51"，是则needpaper为N，否则为Y
                            string taxCode = _cashCarryHeadDetailDomainService.GetInvoiceTaxCodeForTw(
                                detailItem.invoice, detailItem.rdate ?? DateTime.Now, BDInvoiceRails, InvoiceTypes);
                            if (detailItem.taxbaseamount > 0 && detailItem.taxexpense > 0)
                            {
                                taxCode = "81";
                            }
                            if (taxCode != "51")
                            {
                                anyNeedPaper = true;
                            }
                        }
                    }
                }
                list.needPaper = anyNeedPaper ? "Y" : "N";
            }

            // 新增 Status 狀態
            if (status.Equals("P"))
            {
                list.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            }
            else
            {
                list.status = ERSConsts.FormStatus.Temporary.ToValue();
            }

            // 正式送出：僅補空值（不覆寫已有 expname），避免前端未帶費用類別名稱時被欄位驗證擋下
            if (status.Equals("P"))
            {
                await FillMissingExpenseNamesAsync(list);
            }

            // 資料存取
            if (status.Equals("P") && !CashDetailExpenseFieldValidator.TryValidate(list.CashDetailList, result, L))
            {
                return result;
            }

            bool saveFlag = await InsertData(list);

            //新签核flow
            if (saveFlag)
            {
                if (status.Equals("P"))
                {
                    if (Applicationstatus == ERSConsts.FormStatus.Returned.ToValue())
                    {
                        Result<string> signFlowResult = await _iApprovalFlowDomainService.ApplicantSupplementApprove(list.rno, user, list);
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }
                    }
                    else
                    {
                        Result<List<ApprovalFlowDto>> signFlowResult = new Result<List<ApprovalFlowDto>>();
                        if (list.ApprovalFlowList.ToList().Any())
                        {
                            signFlowResult = await _iApprovalFlowDomainService.SaveApprovalFlow(list, list.ApprovalFlowList.ToList());
                        }
                        else
                        {
                            signFlowResult = await _iApprovalFlowDomainService.ApplyApprovalFlow(list, list.CashDetailList.ToList(), list.CashAmount);
                        }
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }
                    }
                }
            }

            cash.rno = list.rno;
            result.data = cash;
            result.status = 1;
            return result;
        }

        /// <summary>
        /// 檢測廠商報銷上傳 Excel
        /// 判定哪種類型幣別 currencySelection ? 台幣 : 外幣
        /// </summary>
        public async Task<Result<List<Cash5ExcelDto>>> CheckExcel(IFormFile excelFile, string company, decimal totalAmount, string userId, string currency, bool currencySelection)
        {
            Result<List<Cash5ExcelDto>> result = new();
            List<Cash5ExcelDto> excelList = new();

            // 1. 檢查申請者是否存在
            if (!await _EmployeeInfoRepository.EmpIsExist(userId))
                return ResultHelper.Error(result, String.Format(L["PayeeNotExist"], userId));

            // 2. 檢查檔案格式是否正確
            if (excelFile.ContentType != "application/vnd.ms-excel" && excelFile.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                return ResultHelper.Error(result, L["OnlyUploadExcel"]);
            }

            // 3. 依據欄位數初步判斷Excel 格式是否正確
            // dt.Columns.Count == 15 (TW Uber 需求報銷原本沒有 Assignment)
            var dt = NPOIHelper.GetDataTableFromExcel(excelFile, 0);
            if (((dt.Columns.Count == 14 || dt.Columns.Count == 15) && currencySelection) ||
                ((dt.Columns.Count == 17) && !currencySelection))
            {
                // 轉成 DTO (資料轉換)
                excelList = dt.Rows.Cast<DataRow>().Select(row => new Cash5ExcelDto
                {
                    senarioname = row[0]?.ToString().Trim(), // 費用類別
                    deptid = row[1]?.ToString().Trim() ?? string.Empty, // 費用歸屬部門
                    agentemplid = row[2]?.ToString().Trim(), // 承辦人
                    unifycode = row[3]?.ToString().Trim(), // 廠商統一編號
                    summary = (row[2]?.ToString().Trim() ?? string.Empty) + "-" + (row[4]?.ToString().Trim() ?? string.Empty), // 摘要
                    requestrno = row[5]?.ToString().Trim(), // 報單號碼
                    invoice = row[6]?.ToString().Trim(), // 稅單號碼/發票號碼/憑證號碼
                    rdate = DateTime.TryParse(row[7]?.ToString(), out var date) // 稅單付訖日期/發票日期/憑證日期
                        ? (DateTime?)Convert.ToDateTime(Convert.ToDateTime(date).ToString("yyyy/MM/dd"))
                        : (double.TryParse(row[7]?.ToString(), out var excelDate) ? (DateTime?)DateTime.FromOADate(excelDate) : null),
                    importtax = decimal.TryParse(row[8]?.ToString(), out var importTax) ? importTax : null, // 進口稅/其它費用
                    tradePromotionFee = decimal.TryParse(row[9]?.ToString(), out var tradeFee) ? (decimal?)tradeFee : 0, // 推貿費
                    taxexpense = decimal.TryParse(row[10]?.ToString(), out var tax) ? (decimal?)tax : null, // 營業稅
                    amount1 = decimal.TryParse(row[11]?.ToString(), out var totalTax) ? (decimal?)totalTax : null, // 稅費合計
                    taxbaseamount = decimal.TryParse(row[12]?.ToString(), out var taxBase) ? (decimal?)taxBase : null, // 稅基

                    // 依據台幣 & 外幣 Excel 會有所不同，所對應的欄也會變更
                    pjcode = currencySelection ? row[13]?.ToString().Trim() : row[16]?.ToString().Trim() ?? string.Empty, // projectCode
                    currency = currencySelection ? currency : row[13]?.ToString().Trim() ?? currency, // 幣別
                    rate = currencySelection ? 1 : (decimal.TryParse(row[14]?.ToString(), out var rate) ? (decimal?)rate : null), // 匯率
                    assignment = currencySelection
                        ? (dt.Columns.Count == 15 ? row[14]?.ToString().Trim() ?? string.Empty : string.Empty)
                        : (dt.Columns.Count > 15 ? row[15]?.ToString().Trim() ?? string.Empty : string.Empty)  // Assignment
                }).ToList();
            }
            else
            {
                return ResultHelper.Error(result, L["BDExp-UploadErrorFile"]);
            }

            // 4. 檢查是否有資料
            if (!excelList.Any())
                return ResultHelper.Error(result, L["ExcelEmpty"]);

            // 5. 請款金額檢測（依是否外幣比對到相同小數位數：外幣 2 位、台幣 0 位，皆四捨五入）
            decimal excelTotal = excelList.Sum(x => x.amount1 ?? 0);
            int decimalPlaces = currencySelection ? 0 : 2;
            decimal excelRounded = Math.Round(excelTotal, decimalPlaces, MidpointRounding.AwayFromZero);
            decimal totalRounded = Math.Round(totalAmount, decimalPlaces, MidpointRounding.AwayFromZero);
            // 5.1 單據明細金額與單據填寫金額要相等
            if (excelRounded != totalRounded)
                return ResultHelper.Error(result, L["ExcelRequestAmountNotEqualToTotalAmount"]);
            // 5.2 單據整體金額不可為負數（明細加總後）
            if (excelRounded < 0)
                return ResultHelper.Error(result, L["Cash5-ExcelTotalCannotBeNegative"]);

            // 6. 檢查幣別一致性
            var distinctCurrencies = excelList.Select(x => x.currency).Distinct().ToList();
            if (distinctCurrencies.Count > 1)
                return ResultHelper.Error(result, L["currency-need-same"]);

            // 費用類型清單 (廠商與總務報銷類型 : mass)
            List<BDExpenseSenario> senario = await _BDExpenseSenarioRepository.GetBDExpenseSenarioList("mass", company);
            string area = await _CompanyRepository.GetArea(company);
            var expenseNameCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // 快取：避免同一 deptid 重複查詢資料庫
            var deptExistCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

            // 起始行數
            int lineNumber = 1;

            // 字典用於記錄發票號碼與稅單付訖日期
            Dictionary<string, DateTime> invoiceDateDictionary = new();
            //check
            string noNeedCheckDeptidSenario = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == "noNeedCheckDeptidExpense").FirstOrDefault().value;

            // 細項資料補充 & 檢測
            foreach (var item in excelList)
            {
                bool isNoNeedCheckDeptid = false;
                BDExpenseSenario senarioDetail = null;
                // 費用類型
                if (!string.IsNullOrEmpty(item.senarioname))
                {
                    senarioDetail = senario.FirstOrDefault(s => s.senarioname == item.senarioname);

                    if (senarioDetail != null)
                    {
                        item.expcode = senarioDetail.expensecode;
                        item.acctcode = senarioDetail.accountcode;
                        item.senarioid = senarioDetail.Id;
                        item.senarioname = senarioDetail.senarioname;
                        if (!string.IsNullOrWhiteSpace(item.expcode))
                        {
                            if (!expenseNameCache.TryGetValue(item.expcode, out string expenseName))
                            {
                                expenseName = await _bdExpenseRepository.GetExpenseNameByCodeAndArea(item.expcode, area);
                                expenseNameCache[item.expcode] = expenseName ?? string.Empty;
                            }
                            item.expname = expenseName;
                        }
                        item.requiresinvoice = senarioDetail.requiresinvoice;
                        item.requiresattachment = senarioDetail.requiresattachment;
                        item.requirespaperattachment = senarioDetail.requirespaperattachment;
                        item.attachmentname = senarioDetail.attachmentname;
                        item.attachmentnotice = senarioDetail.attachmentnotice;
                        if (senarioDetail.expensecode.Equals(noNeedCheckDeptidSenario))
                        {
                            isNoNeedCheckDeptid = true;
                        }
                    }
                    else
                    {
                        return ResultHelper.Error(result, String.Format(L["BDSenarioNotFound"], lineNumber));
                    }
                }
                else
                {
                    return ResultHelper.Error(result, String.Format(L["cash5-excel-senarioname"], lineNumber));
                }

                var deptid = item.deptid?.Trim();
                if (string.IsNullOrWhiteSpace(deptid))
                {
                    return ResultHelper.Error(result, String.Format(L["cash5-excel-deptid"], lineNumber));
                }
                if (!isNoNeedCheckDeptid)
                {
                    if (!deptExistCache.TryGetValue(deptid, out var exists))
                    {
                        //deptid不是6位不合法
                        if (!string.IsNullOrEmpty(deptid) && deptid.Length < 6)
                        {
                            return ResultHelper.Error(result, String.Format(L["cash5-excel-deptid"], lineNumber));
                        };
                        var empOrgs = await _emporgService.QueryVagues(deptid, company);
                        if (empOrgs != null && empOrgs.Any())
                        {
                            deptExistCache[deptid] = exists;
                        }
                        else
                        {
                            return ResultHelper.Error(result, String.Format(L["cash5-excel-deptid"], lineNumber));
                        }
                    }
                }

                // 廠商統一編號
                if (string.IsNullOrEmpty(item.unifycode))
                {
                    return ResultHelper.Error(result, String.Format(L["cash5-excel-unifycode"], lineNumber));
                }

                // 提單編號費用摘要
                if (string.IsNullOrEmpty(item.summary))
                {
                    return ResultHelper.Error(result, String.Format(L["cash5-excel-summary"], lineNumber));
                }

                // 稅單號碼/發票號碼/憑證號碼
                if (string.IsNullOrEmpty(item.invoice))
                {
                    return ResultHelper.Error(result, String.Format(L["cash5-excel-invoice"], lineNumber));
                }

                // 稅單付訖日期/發票日期/憑證日期
                if (!item.rdate.HasValue || item.rdate.Value == default(DateTime))
                {
                    return ResultHelper.Error(result, String.Format(L["cash5-excel-rdate"], lineNumber));
                }

                // 進口稅/其它費用
                if (!item.importtax.HasValue)
                {
                    return ResultHelper.Error(result, string.Format(L["cash5-excel-importtax"], lineNumber));
                }

                // 稅費合計
                if (!item.amount1.HasValue && item.amount1 != 0)
                {
                    return ResultHelper.Error(result, string.Format(L["cash5-excel-amount1"], lineNumber));
                }

                // 承辦人、報銷情景相加不超過37碼
                if ((item.senarioname + item.summary).Length > 37)
                {
                    return ResultHelper.Error(result, string.Format(L["SapLengthLimint"], lineNumber, (item.senarioname + item.summary).Length));
                }

                // 外幣 & 台幣 特別檢測
                if (!currencySelection)
                {
                    // 驗證發票日期是否一致
                    if (invoiceDateDictionary.ContainsKey(item.invoice))
                    {
                        // 檢驗是否有重複的發票號碼但日期不同
                        if (invoiceDateDictionary[item.invoice] != item.rdate)
                        {
                            return ResultHelper.Error(result, String.Format(L["cash5-excel-invoice-rdate-mismatch"], item.invoice));
                        }
                    }
                    else
                    {
                        // 記錄新發票號碼與日期
                        if (item.rdate.HasValue)
                        {
                            invoiceDateDictionary.Add(item.invoice, item.rdate.Value);
                        }
                    }
                }
                // 若匯率為空，填入預設匯率
                if (item.rate is null)
                {
                    item.rate = await _CurrencyDomainService.queryRate2(item.currency, currency);
                }

                // 進口稅/其它費用 + 推貿費 + 營業稅的總和
                decimal sum = (item.importtax ?? 0) + (item.tradePromotionFee ?? 0) + (item.taxexpense ?? 0);
                if (item.amount1.Value != sum)
                {
                    return ResultHelper.Error(result, String.Format(L["cash5-excel-amount1-check"], lineNumber, sum, item.amount1));
                }

                // 設定發票稅前金額
                item.pretaxamount = (item.importtax ?? 0) + (item.tradePromotionFee ?? 0);

                // 本位幣
                item.basecurr = currency;
                item.baseamt = item.amount1 * item.rate;

                // 設定 projectcode
                if (!string.IsNullOrEmpty(item.pjcode))
                {
                    var pjCode = await _PmcsPjcodeRepository.QueryPjcodeForDto(item.pjcode);
                    item.pjcode = pjCode?.code ?? string.Empty;
                    item.pjDescription = pjCode?.description ?? string.Empty;
                }

                lineNumber++;
            }

            return ResultHelper.Success(excelList);
        }

        private DateTime? ParseExcelDate(object cellValue)
        {
            if (DateTime.TryParse(cellValue?.ToString(), out var date))
                return Convert.ToDateTime(date.ToString("yyyy/MM/dd"));

            if (double.TryParse(cellValue?.ToString(), out var excelDate))
                return DateTime.FromOADate(excelDate);

            return null;
        }

        /// <summary>
        /// 以 expcode + 公司 area 補齊明細空白的 expname（不覆寫已有值）。
        /// </summary>
        private async Task FillMissingExpenseNamesAsync(CashHead list)
        {
            if (list?.CashDetailList == null || list.CashDetailList.Count == 0)
            {
                return;
            }

            string area = await _CompanyRepository.GetArea(list.company);
            var expenseNameCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (CashDetail detail in list.CashDetailList)
            {
                if (!string.IsNullOrWhiteSpace(detail.expname) || string.IsNullOrWhiteSpace(detail.expcode))
                {
                    continue;
                }

                if (!expenseNameCache.TryGetValue(detail.expcode, out string expenseName))
                {
                    expenseName = await _bdExpenseRepository.GetExpenseNameByCodeAndArea(detail.expcode, area);
                    expenseNameCache[detail.expcode] = expenseName ?? string.Empty;
                }

                if (!string.IsNullOrWhiteSpace(expenseName))
                {
                    detail.expname = expenseName;
                }
            }
        }

        public async Task<CashHead> TransformAndSetData(IFormCollection formCollection, string user)
        {

            string head = formCollection["head"];
            string detail = formCollection["data"];
            string file = formCollection["file"];
            string amount = formCollection["amount"];
            string sign = formCollection["sign"];
            IList<ApprovalFlow> approvalFlow = new List<ApprovalFlow>();
            if (!string.IsNullOrEmpty(sign))
            {
                IList<ApprovalFlowDto> approvalFolwData = JsonConvert.DeserializeObject<IList<ApprovalFlowDto>>(sign);
                approvalFlow = _ObjectMapper.Map<IList<ApprovalFlowDto>, IList<ApprovalFlow>>(approvalFolwData);
            }

            // Model Class
            CashHeadDto hData = JsonConvert.DeserializeObject<CashHeadDto>(head);
            IList<CashDetailDto> dData = JsonConvert.DeserializeObject<IList<CashDetailDto>>(detail);
            IList<CashFileDto> fData = JsonConvert.DeserializeObject<IList<CashFileDto>>(file);
            CashAmountDto aData = JsonConvert.DeserializeObject<CashAmountDto>(amount);

            // AutoMapper
            CashHead list = _ObjectMapper.Map<CashHeadDto, CashHead>(hData);
            IList<CashDetail> detailData = _ObjectMapper.Map<IList<CashDetailDto>, IList<CashDetail>>(dData);
            IList<CashFile> fileData = _ObjectMapper.Map<IList<CashFileDto>, IList<CashFile>>(fData);
            CashAmount amountData = _ObjectMapper.Map<CashAmountDto, CashAmount>(aData);

            // RNO 用來暫時帶入 pjCode
            foreach (var detailTmp in detailData)
            {
                var pjcode = dData
                    .Where(w => w.pjcodeDto.code == detailTmp.rno)
                    .Select(w => w.pjcodeDto.code)
                    .FirstOrDefault();

                if (!string.IsNullOrEmpty(pjcode))
                {
                    detailTmp.projectcode = pjcode;
                }
                detailTmp.rno = "";
                detailTmp.amount = hData.requestAmount;
            }

            list.SetCash5(list, user);
            list.AddCash5Detail(detailData);
            list.AddFile(fileData);
            list.AddCashAmount(amountData);
            list.AddApprocalFlow(approvalFlow);
            return list;
        }

        async Task<bool> InsertData(CashHead list)
        {
            try
            {
                await _CashHeadRepository.InsertAsync(list);
                await _CashDetailRepository.InsertManyAsync(list.CashDetailList);
                await _CashFileRepository.InsertManyAsync(list.CashFileList);
                await _CashAmountRepository.InsertAsync(list.CashAmount);
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        async Task DeleteData(CashHead list)
        {
            var head = await _CashHeadRepository.GetByNo(list.rno);
            if (head != null)
                await _CashHeadRepository.DeleteAsync(head);

            var details = (await _CashDetailRepository.GetByNo(list.rno))?.ToList();
            if (details != null && details.Count > 0)
                await _CashDetailRepository.DeleteManyAsync(details);

            var invoices = (await _InvoiceRepository.GetByNo(list.rno))?.ToList();
            if (invoices != null && invoices.Count > 0)
                await _InvoiceRepository.DeleteManyAsync(invoices);

            var files = (await _CashFileRepository.GetByNo(list.rno))?.ToList();
            if (files != null && files.Count > 0)
                await _CashFileRepository.DeleteManyAsync(files);

            var amount = await _CashAmountRepository.GetByNo(list.rno);
            if (amount != null)
                await _CashAmountRepository.DeleteAsync(amount, true);

            var eFormPapers = (await _EFormPaperRepository.GetByNo(list.rno))?.ToList();
            if (eFormPapers != null && eFormPapers.Count > 0)
                await _EFormPaperRepository.DeleteManyAsync(eFormPapers);
        }

        async Task SaveFile(IFormCollection formCollection, CashHead list)
        {
            string area = await _minioDomainService.GetMinioArea(list.cuser);
            Dictionary<string, int> fileCount = new Dictionary<string, int>();
            List<string> fileNames = formCollection.Files.Select(w => w.FileName).ToList();
            foreach (var file in formCollection.Files)
            {
                string path = "";
                string type = "";
                if (!string.IsNullOrEmpty(_configuration.GetSection("UnitTest")?.Value))
                    type = "image/jpeg";
                else
                    type = file.ContentType;
                string fileName = file.FileName;
                using (var steam = file.OpenReadStream())
                {
                    if (fileCount.ContainsKey(fileName))
                    {
                        int count = fileCount[fileName];
                        fileCount[fileName] = count + 1;
                        fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)} ({count}){Path.GetExtension(file.FileName)}";
                    }
                    else
                    {
                        fileCount.Add(fileName, 1);
                    }
                    path = await _minioDomainService.PutObjectAsync(list.rno, fileName, steam, type, area, list.company);
                }
                list.SetOriginalFileNameAndSavePath(file.Name, path, fileName, type);
            }
        }
    }
}
