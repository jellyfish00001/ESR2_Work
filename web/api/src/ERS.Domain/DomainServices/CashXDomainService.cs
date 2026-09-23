using ERS.Application.Contracts.DTO.Application;
using ERS.Application.Contracts.DTO.Emporg;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Application.CashX;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.BDVender;
using ERS.DTO.Employee;
using ERS.Entities;
using ERS.Entities.Company;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Spire.Additions.Xps.Schema;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace ERS.DomainServices
{
    public class CashXDomainService : CommonDomainService, ICashXDomainService
    {
        private IAutoNoRepository _AutoNoRepository;
        private IObjectMapper _ObjectMapper;
        private ICashHeadRepository _CashHeadRepository;
        private IConfiguration _Configuration;
        private ICashDetailRepository _CashDetailRepository;
        private ICashFileRepository _CashFileRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IMinioDomainService _MinioDomainService;
        private ICompanyRepository _CompanyRepository;
        private IBDVenderCodeRepository _BDVenderCodeRepository;
        private IRepository<SAPExchRate, Guid> _SAPExchRateRepository;
        private IRepository<BdPayTyp, Guid> _BdPayTypRepository;
        private IAccountDomainService _AccountDomainService;
        private IMinioDomainService _minioDomainService;
        private IBDCompanySiteRepository _bDCompanySiteRepository;
        private IAppConfigRepository _appConfigRepository;
        private IApprovalFlowDomainService _approvalFlowDomainService;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;
        private IVCFCodeRepository _vCFCodeRepository;
        private IDataDictionaryRepository _dataDictionaryRepository;
        private IDataDictionaryDomainService _dataDictionaryDomainService;
        private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        private IEmployeeInfoRepository _EmployeeinfoRepository;
        private IBDVenderDomainService _bDVenderDomainService;
        private IBankinfoRepository _bankinfoRepository;
        private IBDExpenseSenarioDomainService _bDExpenseSenarioDomainService;
        private IEmployeeDomainService _employeeDomainService;
        private IEmporgService _emporgService;
        public CashXDomainService(
            IAutoNoRepository AutoNoRepository,
            IObjectMapper ObjectMapper,
            ICashHeadRepository CashHeadRepository,
            IConfiguration Configuration,
            ICashDetailRepository CashDetailRepository,
            ICashFileRepository CashFileRepository,
            IMinioDomainService MinioDomainService,
            ICompanyRepository CompanyRepository,
            IBDVenderCodeRepository BDVenderCodeRepository,
            IRepository<SAPExchRate, Guid> SAPExchRateRepository,
            IRepository<BdPayTyp, Guid> BdPayTypRepository,
            ICashAmountRepository CashAmountRepository,
            IAccountDomainService AccountDomainService,
            IMinioDomainService minioDomainService,
            IBDCompanySiteRepository bDCompanySiteRepository,
            IAppConfigRepository appConfigRepository,
            IApprovalFlowDomainService approvalFlowDomainService,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository,
            IVCFCodeRepository vCFCodeRepository,
            IDataDictionaryRepository dataDictionaryRepository,
            IDataDictionaryDomainService dataDictionaryDomainService,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IEmployeeInfoRepository EmployeeinfoRepository,
            IBDVenderDomainService bDVenderDomainService,
            IBankinfoRepository bankinfoRepository,
            IBDExpenseSenarioDomainService bDExpenseSenarioDomainService,
            IEmployeeDomainService employeeDomainService,
            IEmporgService emporgService
        )
        {
            _AutoNoRepository = AutoNoRepository;
            _ObjectMapper = ObjectMapper;
            _CashHeadRepository = CashHeadRepository;
            _Configuration = Configuration;
            _CashDetailRepository = CashDetailRepository;
            _CashFileRepository = CashFileRepository;
            _MinioDomainService = MinioDomainService;
            _CompanyRepository = CompanyRepository;
            _BDVenderCodeRepository = BDVenderCodeRepository;
            _SAPExchRateRepository = SAPExchRateRepository;
            _BdPayTypRepository = BdPayTypRepository;
            _CashAmountRepository = CashAmountRepository;
            _AccountDomainService = AccountDomainService;
            _minioDomainService = minioDomainService;
            _bDCompanySiteRepository = bDCompanySiteRepository;
            _appConfigRepository = appConfigRepository;
            _approvalFlowDomainService = approvalFlowDomainService;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
            _vCFCodeRepository = vCFCodeRepository;
            _dataDictionaryRepository = dataDictionaryRepository;
            _dataDictionaryDomainService = dataDictionaryDomainService;
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _EmployeeinfoRepository = EmployeeinfoRepository;
            _bDVenderDomainService = bDVenderDomainService;
            _bankinfoRepository = bankinfoRepository;
            _bDExpenseSenarioDomainService = bDExpenseSenarioDomainService;
            _employeeDomainService = employeeDomainService;
            _emporgService = emporgService;
        }
        /// <summary>
        /// 摘要生成
        /// </summary>
        public async Task<Result<string>> GenerateSummary(SummaryInfoDto summaryInfo)
        {
            BDCompanyCategory bDCompanyCategory = (await _CompanyRepository.WithDetailsAsync()).Where(w => w.CompanyCategory == summaryInfo.company).FirstOrDefault();

            string area = bDCompanyCategory?.Area;
            string companyCategory = bDCompanyCategory?.CompanyCategory;
            string bank = (await _AccountDomainService.QueryBanks(companyCategory)).data?.FirstOrDefault(w => w == summaryInfo.payname);
            string bankAbbr = (await _BDVenderCodeRepository.WithDetailsAsync()).FirstOrDefault(w => w.name == bank && w.company == companyCategory)?.bank_abbr;

            string summaryData;
            // 依公司別查詢地區
            if (area == ERSConsts.InvoiceArea.TW.ToString())
            {
                // TW: 薪资所属年月-报销情景-用戶填寫的備註
                summaryData = $"{summaryInfo.summary}-{summaryInfo.scenarioTypeName}-{summaryInfo.digest}";
            }
            else
            {
                // 非 TW：當天年月+需款日期+"支付"+費用(薪資)所屬期+"-"+報銷情景+用戶填寫的摘要+付款對象("銀行"或"現金")+"-"+公司代碼
                summaryData = $@"{DateTime.Now.ToString("yyyy/MM")} {summaryInfo.feeDate} 支付 {summaryInfo.summary} - {summaryInfo.scenarioTypeName} {summaryInfo.digest} {summaryInfo.payname} - {summaryInfo.companycode}";
            }

            Result<string> result = new() { data = summaryData };
            return result;
        }
        public async Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status = "P")
        {
            Result<CashResult> result = new();
            result.status = 2;
            CashResult cash = new();

            // 依公司別切分為多張子單
            List<CashHead> heads = await TransformAndSetData(formCollection, user, status);

            // 取得來源單號與存檔類型
            string sourceRno = heads.FirstOrDefault()?.rno ?? string.Empty;
            // 保存模板
            bool isSourceTemplate = heads.Any(h => h.istemp == "Y" && h.istemplate == "Y");
            // 暫存
            bool isSourceDraft = heads.Any(h => h.istemp == "Y" && h.istemplate != "Y");

            // 保存模板送出為原始 rno 暫存/新送出為空
            string TempRno = isSourceTemplate ? sourceRno : string.Empty;
            // FileSourceRno：附件複製來源
            string FileSourceRno = (isSourceTemplate || isSourceDraft) ? sourceRno : string.Empty;

            // 處理每張單據
            foreach (var list in heads)
            {
                string Applicationstatus = list.status;
                // 單據正在簽核中則不可編輯
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(list.rno);
                {
                    if (cashHead != null)
                    {

                        if (!new string[] { ERSConsts.FormStatus.Temporary.ToValue(), ERSConsts.FormStatus.Rejected.ToValue(), ERSConsts.FormStatus.Returned.ToValue(), ERSConsts.FormStatus.Canceled.ToValue() }.Contains(cashHead.status))
                        {
                            result.message = string.Format(L["008"], L[cashHead.status]);
                            return result;
                        }
                    }
                    // 是否非本人建立
                    if (await _CashHeadRepository.IsSelfCreate(list.rno, user))
                    {
                        result.message = L["009"];
                        return result;
                    }
                }
                // 取得不需要檢查銀行資訊的 company 白名單
                string noNeedCheckBankCompanyInfo = (await _appConfigRepository.WithDetailsAsync())
                    .FirstOrDefault(x => x.key == ERSConsts.AppconfigKeyEnum.no_needBankInfo.ToString())?.value ?? "";
                // 若目前單據公司不在白名單內，則補齊收款帳戶資料
                if (!noNeedCheckBankCompanyInfo.Contains(list.company))
                {
                    BankInfoDto data = await _employeeDomainService.GetBankByEmpIdAndCompany(list.payeeId, list.company);
                    list.SetPayeeBank(data);
                }
                // 存狀態 暫存/簽核中
                if (status.Equals("P"))
                {
                    list.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                    list.istemp = "N";
                    list.istemplate = "N";
                }
                // 沒有單號 重送 / 覆蓋：需刪除舊資料再插入
                if (cashHead == null)
                {
                    string rno = await _AutoNoRepository.CreateCashXNo();
                    list.SetRno(rno);
                    // 複製檔案到新的rno單據
                    await CopyFilesByRno(FileSourceRno, formCollection, list);
                }
                else
                {
                    await DeleteData(list);
                    list.SetRno(list.rno);
                }

                // 檔案
                await SaveFile(formCollection, list);
                cash.Stat = false;
                if (status.Equals("P") && !CashDetailExpenseFieldValidator.TryValidate(list.CashDetailList, result, L))
                {
                    return result;
                }
                await InsertData(list);

                // 正式送簽建立簽核流程
                if (status.Equals("P") && list.rno != TempRno)
                {
                    if (Applicationstatus == ERSConsts.FormStatus.Returned.ToValue())
                    {
                        Result<string> signFlowResult = await _approvalFlowDomainService.ApplicantSupplementApprove(list.rno, user, list);
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }
                    }
                    else
                    {
                        Result<List<ApprovalFlowDto>> signFlowResult = await _approvalFlowDomainService.ApplyApprovalFlow(list, list.CashDetailList.ToList(), list.CashAmount);
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }

                    }

                }
            }

            cash.Stat = true;
            // 列出所有heads單號
            List<string> rnoList = heads.Select(w => w.rno).Distinct().ToList();
            cash.rno = string.Join(",", rnoList);
            result.data = cash;
            result.status = 1;
            return result;
        }
        /// <summary>
        /// 薪資請款資料送出解析
        /// </summary>
        public async Task<List<CashHead>> TransformAndSetData(IFormCollection formCollection, string user, string status)
        {
            // 前端以多段 JSON 字串
            string head = formCollection["head"];
            string detail = formCollection["detail"];
            string file = formCollection["file"];
            string inv = formCollection["inv"];
            string amount = formCollection["amount"];

            // 反序列化成各自的 DTO
            CashHeadDto hData = JsonConvert.DeserializeObject<CashHeadDto>(head);
            IList<CashDetailDto> dDtos = JsonConvert.DeserializeObject<IList<CashDetailDto>>(detail);
            IList<CashFileDto> fDtos = JsonConvert.DeserializeObject<IList<CashFileDto>>(file);
            IList<CashAmountDto> aDtos = JsonConvert.DeserializeObject<IList<CashAmountDto>>(amount);

            // 回傳
            var heads = new List<CashHead>();
            // 暫存保存模板
            if (status == "T")
            {
                bool isTemplateKeep = hData?.istemplate == "Y";
                // 暫存不拆分包含所有明細/附件；金額合計為一筆
                var child = _ObjectMapper.Map<CashHeadDto, CashHead>(hData);
                // 如果都是新增child先加上單號做暫存檔案
                if (string.IsNullOrEmpty(child.rno))
                {
                    string rno = await _AutoNoRepository.CreateCashXNo();
                    child.rno = rno;
                }
                var userDetail = await _EmployeeinfoRepository.QueryByEmplid(user);
                var company = (await _bDCompanySiteRepository.WithDetailsAsync())
                    .Where(w => w.CompanyCategory == userDetail.sal_location && w.Company == userDetail.company && w.Site == userDetail.site && w.Primary == true)
                    .Select(w => w.CompanyCategory).FirstOrDefault();
                // 公司別/代碼
                if (!string.IsNullOrEmpty(company))
                {
                    child.company = company;
                    // 加上公司sap
                    child.companysap = await _CompanyRepository.GetCompanySapByCompanyCategory(child.company);
                }
                child.SetCashX(child, user);
                // 全部明細
                IList<CashDetail> detailDataAll = _ObjectMapper.Map<IList<CashDetailDto>, IList<CashDetail>>(dDtos);
                // 保存模板：清空金額與費用所屬期(summary)，避免帶入暫存/歷史資料
                if (isTemplateKeep && detailDataAll != null)
                {
                    foreach (var d in detailDataAll)
                    {
                        d.amount1 = null;
                        d.amount = null;
                        d.summary = null;
                        d.baseamt = null;
                    }
                }
                child.AddCashXDetail(detailDataAll);
                // 全部附件（SaveFile 會用 key 過濾，只上傳此單需要的檔案）
                // 保存模板：附件不入庫，避免模板帶出舊附件
                IList<CashFile> fileDataAll = isTemplateKeep
                    ? new List<CashFile>()
                    : _ObjectMapper.Map<IList<CashFileDto>, IList<CashFile>>(fDtos ?? new List<CashFileDto>());
                child.AddFile(fileDataAll);
                // 畫面金額 為各公司別陣列 暫存合計為一筆
                // 保存模板：金額彙總固定 0，避免帶入暫存/歷史資料
                decimal total = isTemplateKeep ? 0m : (aDtos ?? new List<CashAmountDto>()).Sum(x => x.amount);
                var childAmount = new CashAmount
                {
                    currency = child.currency,
                    amount = total,
                    actamt = total,
                    forex = child.currency,
                    forexamount = total,
                    forexactamt = total
                };
                child.AddCashAmount(childAmount);
                // 薪資不使用發票
                child.AddInvoice(new List<Invoice>());
                // SetKeepStatus 設定 istemp=Y；依前端傳入 istemplate 區分保存模板(Y)或暫存(N)
                child.SetKeepStatus("RQ701");
                child.istemplate = hData.istemplate == "Y" ? "Y" : "N";
                child.status = ERSConsts.FormStatus.Temporary.ToValue();
                heads.Add(child);
                return heads;
            }

            // 送出單據依公司別+需款日期+核決部門分組
            var groups = dDtos.GroupBy(d => new
            {
                Company = d.company ?? string.Empty,
                RDate = d.rdate,
                DeptId = d.deptid ?? string.Empty
            }).ToList();

            // 暫存送出：首筆子單保留原 rno，後續筆產生新 rno
            bool isFirstDraftGroup = true;

            foreach (var grp in groups)
            {
                // 建立子表頭
                CashHead childs = _ObjectMapper.Map<CashHeadDto, CashHead>(hData);
                // 直接來自 AutoMapper 映射結果，可用於以下 rno 分配判斷
                childs.SetCashX(childs, user);
                // rno 分配規則：
                //   保存模板送出 (istemp=Y, istemplate=Y) → 全部子單清空 rno，原模板保留
                //   暫存送出     (istemp=Y, istemplate=N) → 首筆保留原 rno，其餘清空
                if (childs.istemp == "Y" && childs.istemplate == "Y")
                    childs.rno = string.Empty;
                else if (childs.istemp == "Y" && childs.istemplate != "Y" && !isFirstDraftGroup)
                    childs.rno = string.Empty;
                if (childs.istemp == "Y" && childs.istemplate != "Y")
                    isFirstDraftGroup = false;
                // 設定公司別
                childs.SetCompany(grp.Key.Company);
                // 公司別訊息
                BDCompanyCategory companyInfo = await _CompanyRepository.GetCompanyByCode(grp.Key.Company);
                // 加上公司sap
                childs.companysap = companyInfo.CompanySap;
                // 僅該公司別+需款日期明細
                IList<CashDetail> detailData = _ObjectMapper.Map<IList<CashDetailDto>, IList<CashDetail>>(grp.ToList());
                childs.AddCashXDetail(detailData);

                // 抓出外幣的資料 (若單一公司別，又超過一種外幣以上 可能會有資料存取問題)
                var forexData = detailData
                    .Where(detail => detail.currency != childs.currency)
                    .FirstOrDefault();

                // 附件 - 根據公司別、需款日期、核決部門篩選
                var fPick = (fDtos ?? new List<CashFileDto>())
                  .Where(f =>
                    !string.IsNullOrEmpty(f.company) &&
                    f.company == grp.Key.Company &&
                    f.rdate.HasValue
                    && f.rdate == grp.Key.RDate &&
                    // 舊資料/暫存可能未帶 deptid：允許空值落在該子單
                    (string.IsNullOrEmpty(f.deptid) || f.deptid == grp.Key.DeptId)
                   )
                  .ToList();
                IList<CashFile> fileData = _ObjectMapper.Map<IList<CashFileDto>, IList<CashFile>>(fPick);
                childs.AddFile(fileData ?? new List<CashFile>());

                // 明細合計金額 - 根據公司別和需款日期查找
                CashAmount childAmounts;
                childAmounts = new CashAmount();
                var sum = childs.CashDetailList.Where(d => d.baseamt.HasValue).Sum(d => d.baseamt.Value);

                // 外幣總和計算依據當時填單所用的匯率，所以外幣應直接除上匯率顯示當時的外幣金而加總
                childAmounts.SetAmount(new CashAmount
                {
                    company = childs.company,
                    currency = companyInfo.BaseCurrency,
                    amount = sum,
                    actamt = sum,
                    forex = forexData != null ? forexData.currency : companyInfo.BaseCurrency,
                    forexamount = forexData != null && forexData.rate.HasValue ? sum / forexData.rate.Value : sum
                });

                childs.AddCashAmount(childAmounts);

                // 薪資不需要發票暫放空值
                childs.AddInvoice(new List<Invoice>());

                // 費用情境與科目
                List<string> codes = detailData.Select(w => w.expcode).Distinct().ToList();
                List<string> acctcodes = detailData.Select(w => w.acctcode).Distinct().ToList();
                List<Guid?> senarioIds = detailData.Select(w => w.senarioid).Distinct().ToList();
                // 簽核人設定類別
                string type = await _bDExpenseSenarioDomainService.GetSignDType(childs.company, senarioIds);
                childs.Setdtype(type);

                heads.Add(childs);
            }
            return heads;
        }
        /// <summary>
        /// 刪除單據資料
        /// </summary>
        async Task DeleteData(CashHead list)
        {
            // 依單號刪除舊資料 (重新送單/覆蓋情境)
            await _CashHeadRepository.DeleteAsync(await _CashHeadRepository.GetByNo(list.rno));
            await _CashDetailRepository.DeleteManyAsync(await _CashDetailRepository.GetByNo(list.rno));
            await _CashFileRepository.DeleteManyAsync(await _CashFileRepository.GetByNo(list.rno));
            await _CashAmountRepository.DeleteAsync(await _CashAmountRepository.GetByNo(list.rno));
        }
        /// <summary>
        /// 寫入單據資料
        /// </summary>
        async Task InsertData(CashHead list)
        {
            try
            {
                await _CashHeadRepository.InsertAsync(list);
                await _CashDetailRepository.InsertManyAsync(list.CashDetailList);
                await _CashFileRepository.InsertManyAsync(list.CashFileList);
                await _CashAmountRepository.InsertAsync(list.CashAmount);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        /// <summary>
        /// 存入檔案
        /// </summary>
        async Task SaveFile(IFormCollection formCollection, CashHead list)
        {
            // 依使用者取得 Minio 儲存區域
            string area = await _minioDomainService.GetMinioArea(list.cuser);

            var validKeys = new HashSet<string>((list.CashFileList ?? new List<CashFile>())
              .Where(f => !string.IsNullOrEmpty(f.key)).Select(f => f.key));
            // 沒有任何檔案 meta key 時，不應上傳任何檔案（避免模板保存/無附件情境把所有 formCollection.Files 上傳）
            if (validKeys.Count == 0) return;

            foreach (var file in formCollection.Files)
            {
                if (validKeys.Count > 0 && !validKeys.Contains(file.Name)) continue;

                string path = "";
                string type = "";

                // 單元測試情境可強制 MIME，避免自動判斷
                if (!string.IsNullOrEmpty(_Configuration.GetSection("UnitTest")?.Value))
                    type = "image/jpeg";
                else
                    type = file.ContentType;

                // 上傳實體檔案到 Minio，取回路徑
                using (var steam = file.OpenReadStream())
                    path = await _MinioDomainService.PutObjectAsync(list.rno, file.FileName, steam, type, area, list.company);

                // 寫入實體的原始檔名 + 存放路徑
                list.SetOriginalFileNameAndSavePath(file.Name, path, file.FileName, type);
            }
        }
        /// <summary>
        /// 複製舊檔案資料至新檔
        /// </summary>
        async Task CopyFilesByRno(string orgRno, IFormCollection formCollection, CashHead target)
        {
            // 如果是直接送出沒有rno，不需要複製檔案
            if (string.IsNullOrEmpty(orgRno)) return;
            // 來源：申請單或舊簽核單
            var oldFiles = await _CashFileRepository.GetByNo(orgRno) ?? new List<CashFile>();
            string area = await _minioDomainService.GetMinioArea(target.cuser);

            foreach (var meta in target.CashFileList ?? new List<CashFile>())
            {
                // 有新二進位就交給 SaveFile，上傳；沒有才複製/沿用
                var hasNewBinary = formCollection.Files.Any(f => f.Name == meta.key);
                if (hasNewBinary) continue;

                // 依檔名/公司比對來源檔
                var src = oldFiles.FirstOrDefault(o =>
                    o.filename == meta.filename &&
                    (string.IsNullOrEmpty(meta.company) || o.company == meta.company));
                if (src == null) continue;

                // 複製到新 rno 路徑
                var newPath = await _MinioDomainService.CopyRnoFileAsync(target.rno, src.path, area, target.company);

                target.SetOriginalFileNameAndSavePath(meta.key, newPath, src.filename, src.filetype);
            }
        }
        /// <summary>
        /// 大量匯入Excel處理
        /// </summary>
        public async Task<Result<List<ApplyInfoDto>>> GetApplyInfoFromExcel(IFormFile excelFile, List<XZCompanyDto> companyList)
        {
            Result<List<ApplyInfoDto>> results = new() { data = new() };
            // 確認檔案是否為Excel
            if (excelFile.FileName.ToLower().EndsWith(".xls") || excelFile.FileName.ToLower().EndsWith(".xlsx"))
            {
                DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile);
                    var list = dt.Rows.Cast<DataRow>().Select((s, i) => new
                    {
                        company = s[0].ToString().Trim(),
                        companycode = s[1].ToString().Trim(),
                        deptid = s[2].ToString().Trim(),
                        expinfo = s[3].ToString().Trim(),
                        reqdate = s[4].ToString().Trim(),
                        salarydate = s[5].ToString().Trim(),
                        vendor = s[6].ToString().Trim(),
                        payway = s[7].ToString().Trim(),
                        currency = s[8].ToString().Trim(),
                        amount = s[9].ToString().Trim(),
                        remarks = s[10].ToString().Trim(),
                        costdeptid = dt.Columns.Count >= 12 ? s[11]?.ToString().Trim() : "",
                    }).ToList();
                if (list.Count > 0)
                {
                    // 公司別
                    List<BDCompanyCategory> comCategoriesQuery = (await _bDCompanyCategoryRepository.WithDetailsAsync()).ToList();
                    // 公司
                    List<BDCompanySite> comQuery = (await _bDCompanySiteRepository.WithDetailsAsync()).ToList();
                    // 報銷情境
                    List<BDExpenseSenario> xzExpQuery = (await _bDExpenseSenarioRepository.WithDetailsAsync()).ToList();
                    // 付款對象篩選
                    List<VCFCode> vendorCodeQuery = (await _vCFCodeRepository.WithDetailsAsync()).Where(w => w.AccountGroup == "Z201").ToList();
                    // 取供應商清單
                    Result<List<BDVenderParamDto>> venderList = await _bDVenderDomainService.GetAllVendors();
                    // 將供應商加入付款對象清單
                    foreach (var vender in venderList.data)
                    {
                        vendorCodeQuery.Add(new VCFCode()
                        {
                            AccountNumber = vender.VenderCode,
                            Name1 = vender.VenderName
                        });
                    }
                    // 幣種
                    List<string> currQuery = (await _SAPExchRateRepository.WithDetailsAsync()).Select(w => w.ccurfrom).Distinct().ToList();
                    // 付款方式
                    List<DataDictionary> payTypeQuery = (await _dataDictionaryRepository.WithDetailsAsync()).Where(w => w.Category == "payment_way").ToList();
                    // 檢核並組合每欄
                    int lineNumber = 1;
                    var deptExistCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                    foreach (var item in list)
                    {
                        // 取所在公司地區
                        string area = companyList.Where(w => w.companyCategory == item.company).Select(s => s.area).FirstOrDefault();
                        // 公司別
                        if (!companyList.Select(w => w.companyCategory).Contains(item.company))
                        {
                            Validate(results, "", String.Format(L["CompanyCode-NotExist"], item.company), "");
                            return results;
                        }
                        // 公司代碼
                        if (!comQuery.Where(w => w.CompanyCategory == item.company).Select(s => s.Company).Contains(item.companycode))
                        {
                            Validate(results, "", String.Format(L["BatchUpload-NotBelongCom"], item.companycode, item.company), "");
                            return results;
                        }
                        // 報銷情境
                        if (!xzExpQuery.Select(w => w.senarioname).Contains(item.expinfo))
                        {
                            Validate(results, "", String.Format(L["ExpScene-NotExist"], item.expinfo), "");
                            return results;
                        }
                        // vendor 不可為空
                        if (string.IsNullOrWhiteSpace(item.vendor))
                        {
                            Validate(results, "", String.Format(L["Bank-NotExist"], item.vendor), "");
                            return results;
                        }
                        // deptid 核決部門不可為空
                        if (string.IsNullOrWhiteSpace(item.deptid))
                        {
                            Validate(results, "", String.Format(L["DepartmentNotEmpty"], item.vendor), "");
                            return results;
                        }
                        // 申請日期是否正確
                        if (!Validate(results, item.reqdate, String.Format(L["ReqDate-Incorrect"], item.reqdate), "Date"))
                            return results;
                        if (!Validate(results, item.reqdate, String.Format(L["ReqDate-Valid"], item.reqdate), "FutureOrTodayDate"))
                            return results;
                        // 薪資日期是否正確
                        if (!Validate(results, item.salarydate, String.Format(L["SalaryDate-Incorrect"], item.salarydate), "YearMonthOrYear"))
                            return results;
                        // 金額是否為數字
                        if (!Validate(results, item.amount, String.Format(L["Amount-Incorrect"], item.amount), "Number"))
                            return results;
                        // 付款對象
                        if (!vendorCodeQuery.Select(w => w.AccountNumber).Contains(item.vendor))
                        {
                            if (item.vendor != "Cash" && area != "CN")
                            {
                                Validate(results, "", String.Format(L["Vendor-NotExist"], item.vendor), "");
                                return results;
                            }
                        }
                        //幣別
                        if (!currQuery.Contains(item.currency))
                        {
                            Validate(results, "", String.Format(L["Currency-NotExist"], item.currency), "");
                            return results;
                        }
                        //檢查費用歸屬部門是否有效
                        if (!string.IsNullOrEmpty(item.costdeptid))
                        {
                            if (!string.IsNullOrEmpty(item.costdeptid) && item.costdeptid.Length < 6)
                            {
                                Validate(results, "", String.Format(L["cashx-excel-costdeptid"], lineNumber), "");
                                return results;
                            }

                            var empOrgs = await _emporgService.QueryVagues(item.costdeptid, item.company);
                            if (empOrgs != null && empOrgs.Any())
                            {
                                deptExistCache[item.costdeptid] = true;
                            }
                            else
                            {
                                Validate(results, "", String.Format(L["cashx-excel-costdeptid"], lineNumber), "");
                                return results;
                            }
                        }

                        // 付款方式
                        DataDictionary payTypeInfo = payTypeQuery.Where(w =>
                                    w.Name == item.payway ||
                                    w.NameCz == item.payway ||
                                    w.NameEs == item.payway ||
                                    w.NameVn == item.payway ||
                                    w.NameZhcn == item.payway ||
                                    w.NameZhtw == item.payway
                        ).FirstOrDefault();
                        // CN地區現金一定是Cash
                        if (payTypeInfo.Value == "E" && area == "CN")
                        {
                            if (item.vendor != "Cash")
                            {
                                Validate(results, "", L["CashBank-Check"], "");
                                return results;
                            }
                        }
                        // 公司別是否包含在所屬公司
                        if (!companyList.Select(c => c.companyCategory).Contains(item.company))
                        {
                            Validate(results, "", String.Format(L["Not-Owned-Company"], item.company), "");
                            return results;
                        }
                        // 報銷情境
                        BDExpenseSenario xzExpInfo = xzExpQuery.Where(w => w.senarioname == item.expinfo && w.company == item.company).FirstOrDefault();
                        if (xzExpInfo == null)
                        {
                            Validate(results, "", String.Format(L["ExpScene-NotExist"], item.company + item.expinfo), "");
                            return results;
                        }
                        // 付款對象
                        VCFCode vendorInfo = vendorCodeQuery.Where(w => w.AccountNumber == item.vendor).FirstOrDefault();
                        // 驗證是否有付款對象
                        if (vendorInfo == null && (item.vendor == "Cash" && area != "CN"))
                        {
                            Validate(results, "", String.Format(L["Vendor-NotExist"], item.vendor), "");
                            return results;
                        }
                        // 摘要
                        SummaryInfoDto summaryInfoDto = new()
                        {
                            // 改為放置yyyy/MM/dd格式
                            feeDate = Convert.ToDateTime(item.reqdate).ToString("yyyy/MM/dd"),
                            summary = item.salarydate,
                            scenarioTypeName = xzExpInfo.senarioname,
                            digest = item.remarks,
                            payname = item.vendor,
                            company = item.company,
                            companycode = item.companycode
                        };
                        // 明細資料
                        ApplyInfoDto applyInfoDto = new()
                        {
                            company = item.company,
                            companycode = item.companycode,
                            deptid = item.deptid,
                            expinfo = new XZExpDto()
                            {
                                Id = xzExpInfo.Id,
                                expensecode = xzExpInfo.expensecode,
                                accountcode = xzExpInfo.accountcode,
                                senarioname = xzExpInfo.senarioname,
                            },
                            reqdate = Convert.ToDateTime(item.reqdate),
                            salarydate = item.salarydate,
                            // CN地區放固定值
                            vendorCode = area == "CN" ? "Z800001" : vendorInfo.AccountNumber,
                            vendorName = area == "CN" ? "薪資費用" : vendorInfo.Name1,
                            bank = area == "CN" ? item.vendor : "",
                            payway = new()
                            {
                                paytype = payTypeInfo.Value,
                                payname = item.payway
                            },
                            currency = item.currency,
                            amount = Math.Truncate(Convert.ToDecimal(item.amount) * 100) / 100,
                            digest = (await GenerateSummary(summaryInfoDto)).data,
                            remarks = summaryInfoDto.digest,
                            costdeptid = item.costdeptid
                        };
                        results.data.Add(applyInfoDto);
                        lineNumber++;
                    }
                }
            }
            results.total = results.data.Count;
            return results;
        }
        /// <summary>
        /// 檢核個欄位型別
        /// </summary>
        private bool Validate(Result<List<ApplyInfoDto>> results, string value, string errorMessage, string type)
        {
            bool ok = false;
            switch (type)
            {
                case "NotEmpty":
                    ok = !string.IsNullOrWhiteSpace(value);
                    break;
                case "Date":
                    ok = DateTime.TryParse(value, out _);
                    break;
                case "FutureOrTodayDate":
                    ok = DateTime.TryParse(value, out var d) && d.Date >= DateTime.Today;
                    break;
                case "YearMonthOrYear":
                    ok =
                        DateTime.TryParseExact(value, "yyyyMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) ||
                        DateTime.TryParseExact(value, "yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
                    break;
                case "YearMonth":
                    ok = DateTime.TryParseExact(value, "yyyyMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
                    break;
                case "Year":
                    ok = DateTime.TryParseExact(value, "yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
                    break;
                case "Number":
                    ok = Regex.IsMatch(value ?? "", @"^[0-9]+(\.[0-9]+)?$");
                    break;
                default:
                    // 非欄位型別驗證，預設當作錯誤
                    results.status = 2;
                    results.data = null;
                    results.message = errorMessage;
                    return false;
            }

            if (!ok)
            {
                results.status = 2;
                results.data = null;
                results.message = errorMessage;
                return false;
            }
            return true;
        }

        /// <summary>
        /// 更新明細金額（CN地區申請人簽核時，刪除原始數據後重新新增）
        /// </summary>
        public async Task<Result<string>> UpdateDetailAmounts(IFormCollection formCollection, string user)
        {
            var result = new Result<string>();
            try
            {
                // 解析數據
                string rno = formCollection["rno"];
                string detail = formCollection["detail"];

                if (string.IsNullOrEmpty(rno))
                {
                    result.status = 0;
                    result.message = L["RnoRequired"];
                    return result;
                }

                // 反序列化 detail 為 List<CashDetailDto>
                List<CashDetailDto> detailList = JsonConvert.DeserializeObject<List<CashDetailDto>>(detail) ?? new List<CashDetailDto>();

                // 原始明細
                var originalDetails = (await _CashDetailRepository.WithDetailsAsync())
                    .Where(x => x.rno == rno)
                    .OrderBy(x => x.seq)
                    .ToList();

                // 建立 seq 字典
                var detailDict = detailList.ToDictionary(d => d.seq);

                // 刪除原始明細
                foreach (var originalDetail in originalDetails)
                {
                    await _CashDetailRepository.DeleteAsync(originalDetail, true);
                }

                // 重新新增
                foreach (var originalDetail in originalDetails)
                {
                    if (!detailDict.TryGetValue(originalDetail.seq, out var detailDto))
                    {
                        continue;
                    }

                    // 映射
                    var newDetail = _ObjectMapper.Map<CashDetail, CashDetail>(originalDetail);

                    // 更新金額相關欄位
                    if (detailDto.amount1.HasValue)
                    {
                        newDetail.amount1 = detailDto.amount1.Value;
                    }
                    if (detailDto.baseamt.HasValue)
                    {
                        newDetail.baseamt = detailDto.baseamt.Value;
                    }

                    // 賦予新 ID
                    newDetail.SetId(Guid.NewGuid());
                    newDetail.isdeleted = false;
                    newDetail.cuser = user;
                    newDetail.cdate = DateTime.Now;

                    await _CashDetailRepository.InsertAsync(newDetail);
                }

                // 更新總金額
                var cashAmount = (await _CashAmountRepository.WithDetailsAsync())
                    .Where(x => x.rno == rno)
                    .FirstOrDefault();

                if (cashAmount != null)
                {
                    // 更新單據金額
                    decimal totalAmount = detailList.Where(d => d.baseamt.HasValue).Sum(d => d.baseamt.Value);
                    cashAmount.actamt = totalAmount;
                    cashAmount.forexactamt = totalAmount;
                    await _CashAmountRepository.UpdateAsync(cashAmount);
                }

                result.status = 1;
                result.message = L["UpdateSuccess"];
            }
            catch (Exception ex)
            {
                result.status = 0;
                result.message = L["UpdateFail"];
            }

            return result;
        }

        /// <summary>
        /// 僅更新表頭附件（CN 地區申請人簽核時保存附件用，參考 Submit 的 SaveFile 流程）
        /// </summary>
        public async Task<Result<string>> UpdateHeadFile(IFormCollection formCollection, string user)
        {
            var result = new Result<string>();
            try
            {
                string rno = formCollection["rno"].ToString();
                string fileJson = formCollection["file"].ToString();

                var head = await _CashHeadRepository.GetByNo(rno);

                // 刪除該單據既有表頭附件（ishead == "Y"）
                var headFiles = (await _CashFileRepository.FindByRnoAndIsHeadAsync(rno)).ToList();
                string headCompany = !string.IsNullOrEmpty(head.company)
                    ? head.company
                    : headFiles.FirstOrDefault()?.company;
                if (headFiles.Any())
                    await _CashFileRepository.DeleteManyAsync(headFiles);

                var fDtos = JsonConvert.DeserializeObject<IList<CashFileDto>>(string.IsNullOrEmpty(fileJson) ? "[]" : fileJson) ?? new List<CashFileDto>();
                if (fDtos.Count == 0)
                {
                    result.status = 1;
                    result.message = L["UpdateSuccess"];
                    return result;
                }

                // 組裝新 CashFile 清單（key 供 SaveFile 比對 formCollection.Files，與 Submit/Keep 一致；company 為 DB 必填，用 SetCompany 設定）
                var newFileList = new List<CashFile>();
                for (int i = 0; i < fDtos.Count; i++)
                {
                    var dto = fDtos[i];
                    var cf = new CashFile
                    {
                        rno = rno,
                        seq = 0,
                        item = dto.item,
                        filetype = dto.filetype,
                        filename = dto.filename,
                        tofn = dto.filename,
                        ishead = "Y",
                        key = dto.key,
                        cuser = user,
                        cdate = DateTime.Now
                    };
                    cf.SetId(Guid.NewGuid());
                    cf.SetCompany(headCompany);
                    newFileList.Add(cf);
                }

                // 暫存用表頭，僅帶附件清單與 cuser，供 SaveFile 上傳至 Minio
                var tempHead = new CashHead
                {
                    rno = rno,
                    cuser = head.cuser,
                    CashFileList = newFileList
                };

                await SaveFile(formCollection, tempHead);
                await _CashFileRepository.InsertManyAsync(newFileList);

                result.status = 1;
                result.message = L["UpdateSuccess"];
            }
            catch (Exception ex)
            {
                result.status = 0;
                result.message = L["UpdateFail"];
            }

            return result;
        }

        /// <summary>
        /// 取得登入者建立的薪資請款模板清單
        /// </summary>
        public async Task<Result<List<CashXTemplateListItemDto>>> GetCashXTemplateList(string userId)
        {
            var result = new Result<List<CashXTemplateListItemDto>>();
            try
            {
                var heads = (await _CashHeadRepository.WithDetailsAsync())
                    .Where(h => h.formcode == "CASH_X"
                             && h.cuser == userId
                             && h.istemp == "Y"
                             && h.istemplate == "Y"
                             && !h.isdeleted)
                    .OrderByDescending(h => h.cdate)
                    .ToList();

                var items = new List<CashXTemplateListItemDto>();
                foreach (var head in heads)
                {
                    var details = await _CashDetailRepository.GetByNo(head.rno);

                    var senarioNames = details
                        .Where(d => !string.IsNullOrWhiteSpace(d.senarioname))
                        .Select(d => d.senarioname)
                        .Distinct()
                        .OrderBy(s => s)
                        .ToList();

                    var companies = details
                        .Where(d => !string.IsNullOrWhiteSpace(d.company))
                        .Select(d => d.company)
                        .Distinct()
                        .OrderBy(c => c)
                        .ToList();

                    items.Add(new CashXTemplateListItemDto
                    {
                        templateName = head.template_name ?? string.Empty,
                        rno = head.rno,
                        senarioName = string.Join(", ", senarioNames),
                        company = string.Join(", ", companies)
                    });
                }

                result.data = items;
                result.status = 1;
            }
            catch (Exception ex)
            {
                result.status = 0;
                result.message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 刪除本人建立的 CASH_X 暫存模板（表頭、明細；一併清除附檔與金額彙總避免孤兒資料）
        /// </summary>
        public async Task<Result<string>> DeleteCashXTemplate(string rno, string userId)
        {
            var result = new Result<string>();
            try
            {
                if (string.IsNullOrWhiteSpace(rno))
                {
                    result.status = 2;
                    result.message = L["InvalidRequest"];
                    return result;
                }

                var head = await _CashHeadRepository.GetByNo(rno);
                if (head == null || head.isdeleted)
                {
                    result.status = 2;
                    result.message = L["docNotFound"];
                    return result;
                }

                if (head.formcode != "CASH_X"
                    || head.cuser != userId
                    || head.istemplate != "Y"
                    || head.istemp != "Y")
                {
                    result.status = 2;
                    result.message = L["CashXTemplateDeleteDenied"];
                    return result;
                }

                await _CashHeadRepository.DeleteAsync(head);

                var details = await _CashDetailRepository.GetByNo(rno);
                if (details != null && details.Any())
                    await _CashDetailRepository.DeleteManyAsync(details);

                var files = await _CashFileRepository.GetByNo(rno);
                if (files != null && files.Any())
                    await _CashFileRepository.DeleteManyAsync(files);

                var amount = await _CashAmountRepository.GetByNo(rno);
                if (amount != null)
                    await _CashAmountRepository.DeleteAsync(amount);

                result.status = 1;
                result.message = L["DeleteSuccess"];
            }
            catch (Exception ex)
            {
                result.status = 0;
                result.message = L["DeleteFail"] + ": " + ex.Message;
            }

            return result;
        }

    }
}
