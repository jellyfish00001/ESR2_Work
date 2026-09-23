using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.CashCarryDetail;
using ERS.DTO.CashFile;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model.CashCarry;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.OpenXmlFormats.Dml;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NUglify.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Uow;

namespace ERS.DomainServices
{
    public class CashCarryDetailDomainService : CommonDomainService, ICashCarryDetailDomainService
    {
        private ICashHeadRepository _CashHeadRepository;
        private ICashDetailRepository _CashDetailRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IAutoNoRepository _AutoNoRepository;
        private ICashCarrydetailRepository _CashCarrydetailRepository;
        private ICashCarryheadRepository _CashCarryheadRepository;
        private ICompanyRepository _CompanyRepository;
        private IInvoiceRepository _InvoiceRepository;
        private IObjectMapper _ObjectMapper;
        private IDFcostcenterRepository _DFcostcenterRepository;
        private IAppConfigRepository _appConfigRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private IToSapLogRepository _ToSapLogRepository;
        private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        private IFinreviewRepository _FinreviewRepository;
        private IBDContactWindowRepository _bDContactWindowRepository;
        private ILogger<MobileSignSyncDomainService> _logger;
        private Common.EmailHelper _EmailHelper;
        private IInsapErsSaPostRepository _InsapErsSaPostRepository;
        private ICashFileRepository _CashFileRepository;
        private ICashFileDomainService _CashFileDomainService;
        private ICurrencyDomainService _currencyDomainService;
        private IAuthUserRoleRepository _AuthUserRoleRepository;

        public CashCarryDetailDomainService(
            ICashHeadRepository cashHeadRepository,
            ICashDetailRepository cashDetailRepository,
            ICashAmountRepository cashAmountRepository,
            IAutoNoRepository autoNoRepository,
            ICashCarrydetailRepository cashCarrydetailRepository,
            ICashCarryheadRepository cashCarryheadRepository,
            ICompanyRepository companyRepository,
            IInvoiceRepository invoiceRepository,
            IObjectMapper objectMapper,
            IDFcostcenterRepository dFcostcenterRepository,
            IAppConfigRepository appConfigRepository,
            IApprovalFlowRepository ApprovalFlowRepository,
            IToSapLogRepository toSapLogRepository,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IFinreviewRepository finreviewRepository,
            IBDContactWindowRepository bDContactWindowRepository,
            ILogger<MobileSignSyncDomainService> logger,
            Common.EmailHelper emailHelper,
            IInsapErsSaPostRepository insapErsSaPostRepository,
            ICashFileRepository cashFileRepository,
            ICashFileDomainService cashFileDomainService,
            ICurrencyDomainService currencyDomainService,
            IAuthUserRoleRepository authUserRoleRepository
        )
        {
            _CashHeadRepository = cashHeadRepository;
            _CashDetailRepository = cashDetailRepository;
            _CashAmountRepository = cashAmountRepository;
            _AutoNoRepository = autoNoRepository;
            _CashCarrydetailRepository = cashCarrydetailRepository;
            _CashCarryheadRepository = cashCarryheadRepository;
            _CompanyRepository = companyRepository;
            _InvoiceRepository = invoiceRepository;
            _ObjectMapper = objectMapper;
            _DFcostcenterRepository = dFcostcenterRepository;
            _appConfigRepository = appConfigRepository;
            _ApprovalFlowRepository = ApprovalFlowRepository;
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _FinreviewRepository = finreviewRepository;
            _bDContactWindowRepository = bDContactWindowRepository;
            _ToSapLogRepository = toSapLogRepository;
            _logger = logger;
            _EmailHelper = emailHelper;
            _InsapErsSaPostRepository = insapErsSaPostRepository;
            _CashFileRepository = cashFileRepository;
            _CashFileDomainService = cashFileDomainService;
            _currencyDomainService = currencyDomainService;
            _AuthUserRoleRepository = authUserRoleRepository;
        }
        /// <summary>
        /// 已申请表单修改
        /// </summary>
        public async Task<Result<string>> UpdateCashCarrydetail([FromBody] RequestCashCarryDetailDto requestDetailDto, string userid)
        {
            var result = new Result<string>();
            try
            {
                // 確保 FormCollection 不為空
                requestDetailDto.FormCollection ??= new List<CashCarryDetailDto>();

                // 驗證並準備初始資料
                ValidationData validationData = await ValidateAndPrepareData(requestDetailDto);
                if (!validationData.IsValid)
                {
                    return validationData.ErrorResult;
                }

                // 刪除所有現存明細
                await DeleteExistingDetails(requestDetailDto.Rno);

                // 處理所有 Head 和 Detail
                var processResult = await ProcessAllCarryHeadsAndDetails(validationData, requestDetailDto, userid);

                // 找目前對應的 carryhead
                List<CashCarryhead> carryHeadsToDelete = await _CashCarryheadRepository.GetListByRno(requestDetailDto.Rno);
                // 如果對應的 head 找不到對應明細則刪除
                if (carryHeadsToDelete != null && carryHeadsToDelete.Any())
                {
                    foreach (var head in carryHeadsToDelete)
                    {
                        if (!processResult.AllNewDetails.Any(d => d.@ref == head.Reference))
                        {
                            await _CashCarryheadRepository.DeleteAsync(head.Id, autoSave: true);
                        }
                    }
                }

                // 若最後不需要新增任何明細，代表該 rno 底下入帳已被清空直接跳出
                if (!processResult.AllNewDetails.Any())
                {
                    result.status = 1;
                    return result;
                }

                // 更新 Head
                if (processResult.HeadsToUpdate.Any())
                {
                    await _CashCarryheadRepository.UpdateManyAsync(processResult.HeadsToUpdate, autoSave: true);
                }

                // 批量新增所有明細
                if (processResult.AllNewDetails.Any())
                {
                    await _CashCarrydetailRepository.InsertManyAsync(processResult.AllNewDetails, autoSave: true);
                    await SyncCashDetailReferenceByCarryItem(requestDetailDto.Rno, processResult.AllNewDetails);
                }

                // 處理 postkey 為 50 的相關更新
                await UpdateCashDetailsForPostKey50(processResult.CashDetailsToUpdate, requestDetailDto.Rno, userid);
                await UpdateCashAmountForPostKey50(processResult.CashDetailsToUpdate, userid);

                result.status = 1;
                return result;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "UpdateCashCarrydetail: unexpected error");
                result.message = ex.Message;
                result.status = 2;
                return result;
            }
        }

        /// <summary>
        /// 驗證並準備初始資料
        /// </summary>
        private async Task<ValidationData> ValidateAndPrepareData(RequestCashCarryDetailDto requestDetailDto)
        {
            var validationData = new ValidationData();

            // 入賬 Head 資料先取單據
            List<CashCarryhead> carryHeads = await _CashCarryheadRepository.GetByRnoList(requestDetailDto.Rno);

            if (!carryHeads.Any())
            {
                validationData.ErrorResult = new Result<string>
                {
                    message = L["NoData"],
                    status = 2
                };
                return validationData;
            }

            // 用單據公司別取所屬地區
            var company = await _CompanyRepository.GetCompanyByCode(carryHeads.First().company);
            // 報銷表頭（表單代碼、薪資判斷與 ProcessSingleRnoAsync 一致）
            var expenseCashHead = await _CashHeadRepository.GetByNo(requestDetailDto.Rno);
            validationData.ExpenseFormCode = expenseCashHead?.formcode;
            validationData.IsSalary = expenseCashHead != null &&
                                      expenseCashHead.formcode == ERSConsts.FormCode.CASH_X.ToString();
            validationData.Invoices = (await _InvoiceRepository.ReadDetailsByNo(requestDetailDto.Rno))?.ToList() ??
                                      new List<Invoice>();
            // 獲取 CashDetail 資訊（用於判斷是否有發票）
            List<CashDetail> cashDetails = await _CashDetailRepository.GetCashDetailsByNo(requestDetailDto.Rno);

            // 查詢現存的所有入賬明細（用於比對變更）
            List<CashCarrydetail> existingDetails = await _CashCarrydetailRepository.GetListByRno(requestDetailDto.Rno);
            var existingDetailDict = existingDetails.ToDictionary(detail => detail.Id);

            // 建立 Head Id
            var headIdToSeq = new Dictionary<Guid, int>();
            foreach (var head in carryHeads)
            {
                var firstDetail = existingDetails.FirstOrDefault(d => d.CashCarryHeadID == head.Id);
                headIdToSeq[head.Id] = firstDetail?.seq ?? 0;
            }

            // 若有新的seq要新增傳票從 head 為模板新增一筆 cash_carryhead
            var frontendSeqs = (requestDetailDto.FormCollection ?? new List<CashCarryDetailDto>())
                .Select(d => d.seq)
                .Where(s => s > 0)
                .Distinct()
                .ToList();
            var existingHeadSeqs = headIdToSeq.Values.Where(s => s > 0).Distinct().ToHashSet();
            var newSeqs = frontendSeqs.Where(s => !existingHeadSeqs.Contains(s)).ToList();
            if (newSeqs.Count > 0)
            {
                CashCarryhead templateHead = carryHeads.First();
                foreach (int newSeq in newSeqs)
                {
                    var dto = requestDetailDto.FormCollection.FirstOrDefault(d => d.seq == newSeq);
                    if (dto == null)
                    {
                        continue;
                    }

                    // 建立新 head：以現有 head 複製必要欄位，再覆寫 Seq/Reference/幣別等
                    var newHead = (CashCarryhead)templateHead.Clone();
                    Guid newHeadId = Guid.NewGuid();
                    newHead.SetId(newHeadId);
                    newHead.Seq = newSeq;
                    newHead.Reference = dto.@ref?.Trim();
                    newHead.CarryNo = string.IsNullOrWhiteSpace(dto.carryno) ? templateHead.CarryNo : dto.carryno;
                    newHead.Doctyp = string.IsNullOrWhiteSpace(dto.doctyp) ? templateHead.Doctyp : dto.doctyp;
                    newHead.CompanySap = string.IsNullOrWhiteSpace(dto.companysap) ? templateHead.CompanySap : dto.companysap;
                    newHead.Acctant = string.IsNullOrWhiteSpace(dto.acctant) ? templateHead.Acctant : dto.acctant;
                    newHead.Bank = string.IsNullOrWhiteSpace(dto.bank) ? templateHead.Bank : dto.bank;
                    newHead.BaseCurr = string.IsNullOrWhiteSpace(dto.headBaseCurr) ? templateHead.BaseCurr : dto.headBaseCurr;
                    newHead.DocDate = dto.docdate == default ? (templateHead.DocDate ?? DateTime.Now) : dto.docdate;
                    newHead.PostDate = dto.postdate;
                    newHead.Stat = string.IsNullOrWhiteSpace(templateHead.Stat) ? "Y" : templateHead.Stat;
                    newHead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString();

                    await _CashCarryheadRepository.InsertAsync(newHead, autoSave: true);
                    carryHeads.Add(newHead);
                    headIdToSeq[newHeadId] = newSeq;
                    existingHeadSeqs.Add(newSeq);
                }
            }

            validationData.CarryHeads = carryHeads;
            validationData.Company = company;
            validationData.CashDetails = cashDetails;
            validationData.ExistingDetailDict = existingDetailDict;
            validationData.HeadIdToSeq = headIdToSeq;

            return validationData;
        }

        /// <summary>
        /// 刪除所有現存明細
        /// </summary>
        private async Task DeleteExistingDetails(string rno)
        {
            List<CashCarrydetail> existingDetails = await _CashCarrydetailRepository.GetListByRno(rno);
            if (existingDetails.Any())
            {
                await _CashCarrydetailRepository.DeleteManyAsync(existingDetails);
            }
        }

        /// <summary>
        /// 處理所有 CarryHead 和 Detail
        /// </summary>
        private async Task<ProcessResult> ProcessAllCarryHeadsAndDetails(ValidationData validationData, RequestCashCarryDetailDto requestDetailDto, string userid)
        {
            var processResult = new ProcessResult
            {
                AllNewDetails = new List<CashCarrydetail>(),
                HeadsToUpdate = new List<CashCarryhead>(),
                CashDetailsToUpdate = new List<(CashDetail detail, decimal oldAdvanceAmount, decimal newAdvanceAmount)>()
            };

            var changeFlags = new ChangeFlags();
            int saItem = 1;

            // 開始處裡每個入帳
            foreach (var carryHeadData in validationData.CarryHeads)
            {
                var headResult = await ProcessCarryHead(
                    carryHeadData,
                    requestDetailDto,
                    validationData,
                    userid,
                    changeFlags,
                    processResult.CashDetailsToUpdate,
                    saItem);
                saItem = headResult.saItem;

                processResult.AllNewDetails.AddRange(headResult.details);
                if (headResult.shouldUpdateHead && !processResult.HeadsToUpdate.Any(h => h.Id == carryHeadData.Id))
                {
                    processResult.HeadsToUpdate.Add(carryHeadData);
                }
            }

            processResult.HasAmountChanged = changeFlags.hasAmountChanged;
            processResult.HasPostKey50Changed = changeFlags.hasPostKey50Changed;

            return processResult;
        }

        /// <summary>
        /// 處理單個 CarryHead（含 Head ID 更新邏輯）
        /// 回傳須新增的 head detail 
        /// </summary>
        private async Task<(List<CashCarrydetail> details, bool shouldUpdateHead, int saItem)> ProcessCarryHead(
            CashCarryhead carryHeadData,
            RequestCashCarryDetailDto requestDetailDto,
            ValidationData validationData,
            string userid,
            ChangeFlags changeFlags,
            List<(CashDetail detail, decimal oldAdvanceAmount, decimal newAdvanceAmount)> cashDetailsToUpdate,
            int saItem)
        {
            // 依傳票序號 seq 與 ref 對應，前端修改 ref 後會傳新 ref，改為依 seq 比對
            int headSeq = validationData.HeadIdToSeq != null && validationData.HeadIdToSeq.TryGetValue(carryHeadData.Id, out var seq) ? seq : 0;
            var headDetailsFromFrontend = (headSeq != 0
                ? requestDetailDto.FormCollection.Where(dto => dto.seq == headSeq)
                : requestDetailDto.FormCollection.Where(dto => dto.@ref == carryHeadData.Reference)
            ).ToList();

            Guid newCarryHeadId = Guid.NewGuid();
            if (headDetailsFromFrontend.Any())
            {
                // 以前端傳入的 ref 更新 Head 的 Reference（使用者可能已修改 ref）
                carryHeadData.Reference = headDetailsFromFrontend.First().@ref ?? carryHeadData.Reference;
                // 匯率一併以明細最新 rate 回寫 Head（載入時已回填最新匯率）
                CashCarryDetailDto firstDetail = headDetailsFromFrontend.First();
                if (firstDetail.rate != 0m)
                {
                    carryHeadData.Rate = firstDetail.rate;
                }
                // posting date 同步回壓 Head
                CashCarryDetailDto detailWithPostDate = headDetailsFromFrontend.FirstOrDefault(d => d.postdate.HasValue);
                if (detailWithPostDate != null)
                {
                    carryHeadData.PostDate = detailWithPostDate.postdate;
                }
                await _CashCarryheadRepository.DeleteAsync(carryHeadData.Id, autoSave: true);
                carryHeadData.SetId(newCarryHeadId);
                carryHeadData.isdeleted = false;
                await _CashCarryheadRepository.InsertAsync(carryHeadData, autoSave: true);
            }
            else
            {
                newCarryHeadId = carryHeadData.Id;
            }

            var details = new List<CashCarrydetail>();
            bool isSaHead = string.Equals(
                carryHeadData.Doctyp,
                ERSConsts.SAPDocumentTypeEnum.SA.ToString(),
                StringComparison.OrdinalIgnoreCase);
            int item = 1;
            // 每條明細
            foreach (var detailDto in headDetailsFromFrontend)
            {
                int detailItem = isSaHead ? saItem++ : item++;

                var detailEntity = await ProcessCarryDetail(
                    detailDto,
                    carryHeadData,
                    newCarryHeadId,
                    requestDetailDto.Rno,
                    validationData,
                    userid,
                    detailItem,
                    changeFlags,
                    cashDetailsToUpdate);

                details.Add(detailEntity);
            }

            bool shouldUpdateHead = headDetailsFromFrontend.Any() && headDetailsFromFrontend.Any(d => d.postdate.HasValue);
            return (details, shouldUpdateHead, saItem);
        }

        /// <summary>
        /// 處理單個 CarryDetail（含建立實體、基本欄位、PostDate、LineText、歷史與金額變更邏輯）
        /// 回傳需要重新新增的明細
        /// </summary>
        private async Task<CashCarrydetail> ProcessCarryDetail(
            CashCarryDetailDto detailDto,
            CashCarryhead carryHeadData,
            Guid newCarryHeadId,
            string rno,
            ValidationData validationData,
            string userid,
            int item,
            ChangeFlags changeFlags,
            List<(CashDetail detail, decimal oldAdvanceAmount, decimal newAdvanceAmount)> cashDetailsToUpdate)
        {
            var company = validationData.Company;
            var cashDetails = validationData.CashDetails;
            var existingDetailDict = validationData.ExistingDetailDict;
            var isSalary = validationData.IsSalary;
            CashCarrydetail detailEntity;
            CashCarrydetail oldDetail = null;
            bool hasOldDetail = !string.IsNullOrWhiteSpace(detailDto.Id) &&
                                Guid.TryParse(detailDto.Id, out var detailId) &&
                                detailId != Guid.Empty &&
                                existingDetailDict.TryGetValue(detailId, out oldDetail);

            if (hasOldDetail)
            {
                detailEntity = new CashCarrydetail();
                _ObjectMapper.Map(detailDto, detailEntity);
            }
            else
            {
                detailEntity = _ObjectMapper.Map<CashCarryDetailDto, CashCarrydetail>(detailDto) ?? new CashCarrydetail();
            }
            detailEntity.SetId(Guid.NewGuid());

            detailEntity.AcctCode = detailDto.acctcode;
            detailEntity.formcode = detailDto.formcode;
            detailEntity.CarryItem = detailDto.CarryItem;
            detailEntity.item = item;
            detailEntity.CarryNo = carryHeadData.CarryNo;
            detailEntity.company = carryHeadData.company;
            detailEntity.CashCarryHeadID = newCarryHeadId;
            detailEntity.rno = rno;
            detailEntity.isdeleted = false;
            detailEntity.cdate = DateTime.Now;
            detailEntity.cuser = userid;
            detailEntity.mdate = DateTime.Now;
            detailEntity.muser = userid;

            // 不同地區需要調整時間欄位不同 && 同步更改linetext日期顯示
            bool isExp54 = cashDetails.Any(cd => cd.expcode == "EXP54") && company.Area == "TW";
            detailEntity.linetext = ApplyPostDateToCarryLinetextFromContext(new CarryPostingContext
            {
                CarryHead = carryHeadData,
                CarryDetail = detailEntity,
                Company = company,
                CashDetails = cashDetails,
                Invoices = validationData.Invoices ?? new List<Invoice>(),
                ExpenseFormCode = validationData.ExpenseFormCode,
                PostSapTime = detailDto.postdate,
                IsSalary = isSalary,
                IsExp54 = isExp54,
            });

            // 要比對舊單據資料紀錄並更改
            if (hasOldDetail)
            {
                List<string> historyList;
                try
                {
                    historyList = string.IsNullOrWhiteSpace(oldDetail.historyUpdate)
                        ? new List<string> { "OLD" }
                        : JsonConvert.DeserializeObject<List<string>>(oldDetail.historyUpdate) ?? new List<string> { "OLD" };
                }
                catch
                {
                    historyList = new List<string> { "OLD" };
                }
                if (!historyList.Any(v => string.Equals(v, "OLD", StringComparison.OrdinalIgnoreCase)))
                    historyList.Insert(0, "OLD");

                var fieldsToCheck = new Dictionary<string, (string OldValue, string NewValue)>
                {
                    { "acctcode", (oldDetail.AcctCode ?? string.Empty, detailEntity.AcctCode ?? string.Empty) },
                    { "order", (oldDetail.order ?? string.Empty, detailEntity.order ?? string.Empty) },
                    { "costcenter", (oldDetail.costcenter ?? string.Empty, detailEntity.costcenter ?? string.Empty) },
                    { "linetext", (oldDetail.linetext ?? string.Empty, detailEntity.linetext ?? string.Empty) },
                    { "basecurr", (oldDetail.basecurr ?? string.Empty, detailEntity.basecurr ?? string.Empty) },
                    { "amount1", (oldDetail.Actamt1.ToString(), detailEntity.Actamt1.ToString()) },
                    { "amount2", (oldDetail.Actamt2.ToString(), detailEntity.Actamt2.ToString()) }
                };
                foreach (var field in fieldsToCheck)
                {
                    if (!string.Equals(field.Value.OldValue, field.Value.NewValue, StringComparison.OrdinalIgnoreCase)
                        && !historyList.Contains(field.Key))
                        historyList.Add(field.Key);
                }
                detailEntity.historyUpdate = JsonConvert.SerializeObject(historyList
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Select(v => v.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList());

                bool amount1Changed = Math.Abs((oldDetail.Actamt1) - (detailEntity.Actamt1)) > 0.01m;
                bool amount2Changed = Math.Abs((oldDetail.Actamt2) - (detailEntity.Actamt2)) > 0.01m;

                if (amount1Changed || amount2Changed)
                    changeFlags.hasAmountChanged = true;

                if (detailEntity.PostKey == "50" && oldDetail.PostKey == "50" && (amount1Changed || amount2Changed))
                {
                    changeFlags.hasPostKey50Changed = true;
                    var correspondingCashDetail = cashDetails.FirstOrDefault(cd => cd.seq == detailEntity.CarryItem && cd.rno == rno);
                    if (correspondingCashDetail != null && !string.IsNullOrWhiteSpace(correspondingCashDetail.advancerno))
                        cashDetailsToUpdate.Add((correspondingCashDetail, oldDetail.Actamt1, detailEntity.Actamt1));
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(detailEntity.historyUpdate))
                    detailEntity.historyUpdate = JsonConvert.SerializeObject(new List<string> { "ADD" });
            }

            return detailEntity;
        }

        /// <summary>
        /// 更新 CashDetail（postkey 為 50 的情況）
        /// </summary>
        private async Task UpdateCashDetailsForPostKey50(
            List<(CashDetail detail, decimal oldAdvanceAmount, decimal newAdvanceAmount)> cashDetailsToUpdate,
            string rno,
            string userid)
        {
            if (!cashDetailsToUpdate.Any())
            {
                return;
            }

            // 獲取 CashHead 以取得 company
            var cashHead = await _CashHeadRepository.ReadCashHeadsByNo(rno);
            if (cashHead == null)
            {
                _logger?.LogWarning($"CashHead not found for rno: {rno}");
                return;
            }

            var detailsToDelete = new List<CashDetail>();
            var detailsToReinsert = new List<CashDetail>();

            foreach (var (detail, oldAdvanceAmount, newAdvanceAmount) in cashDetailsToUpdate)
            {
                detailsToDelete.Add(detail);

                var newDetail = _ObjectMapper.Map<CashDetail, CashDetail>(detail) ?? new CashDetail();
                newDetail.SetId(Guid.NewGuid());
                newDetail.advanceamount = newAdvanceAmount;
                newDetail.advancebaseamount = newAdvanceAmount * detail.rate;
                // 確保 company 欄位有值（AutoMapper 可能沒有正確映射 virtual 屬性，所以手動設置）
                newDetail.company = detail.company;
                // 確保 isdeleted 為 false（新增的記錄必須是未刪除狀態）
                newDetail.isdeleted = false;
                newDetail.cdate = DateTime.Now;
                newDetail.cuser = userid;
                newDetail.mdate = DateTime.Now;
                newDetail.muser = userid;

                detailsToReinsert.Add(newDetail);
            }

            // 先刪除並保存，確保刪除操作完成
            if (detailsToDelete.Any())
            {
                await _CashDetailRepository.DeleteManyAsync(detailsToDelete);
            }

            // 然後再新增
            if (detailsToReinsert.Any())
            {
                await _CashDetailRepository.InsertManyAsync(detailsToReinsert, autoSave: true);
            }
        }

        /// <summary>
        /// 更新 CashAmount（postkey 為 50 的情況）
        /// 更新預支金單據（advancerno 對應的單據）的 cash_amount
        /// 計算新舊金額差異並累加到 actamt 上，以處理多張單據共用同一張預支金的情況
        /// </summary>
        private async Task UpdateCashAmountForPostKey50(
            List<(CashDetail detail, decimal oldAdvanceAmount, decimal newAdvanceAmount)> cashDetailsToUpdate,
            string userid)
        {
            if (!cashDetailsToUpdate.Any())
            {
                return;
            }

            // 提取所有不為空的 advancerno（預支金單據的 rno）
            var advanceRnoList = cashDetailsToUpdate
                .Select(x => x.detail.advancerno)
                .Where(advancerno => !string.IsNullOrWhiteSpace(advancerno))
                .Distinct()
                .ToList();

            if (!advanceRnoList.Any())
            {
                return;
            }

            // 對於每個預支金單據，更新其 cash_amount
            foreach (var advanceRno in advanceRnoList)
            {
                // 計算該預支金單據所有相關修改的總差異
                // 找出所有使用該預支金單據的修改項目
                var relatedUpdates = cashDetailsToUpdate
                    .Where(x => x.detail.advancerno == advanceRno)
                    .ToList();

                // 計算總差異（新金額 - 舊金額）
                decimal totalAmountDifference = relatedUpdates
                    .Sum(x => x.newAdvanceAmount - x.oldAdvanceAmount);

                // 如果沒有差異，跳過
                if (Math.Abs(totalAmountDifference) == 0m)
                {
                    continue;
                }

                // 獲取該預支金單據的 cash_amount
                var cashAmount = await _CashAmountRepository.GetByNo(advanceRno);

                if (cashAmount != null)
                {
                    // 先刪除並保存，確保刪除操作完成
                    _logger?.LogInformation($"Deleting CashAmount record for advance rno: {advanceRno}, old actamt: {cashAmount.actamt}, amount difference: {totalAmountDifference}");
                    await _CashAmountRepository.DeleteAsync(cashAmount);
                    _logger?.LogInformation($"Successfully deleted CashAmount record for advance rno: {advanceRno}");

                    var newCashAmount = _ObjectMapper.Map<CashAmount, CashAmount>(cashAmount) ?? new CashAmount();
                    newCashAmount.SetId(Guid.NewGuid());
                    // 將差異累加到 actamt 上（而不是重新計算總和）
                    newCashAmount.actamt = cashAmount.actamt - totalAmountDifference;
                    // 確保 isdeleted 為 false（新增的記錄必須是未刪除狀態）
                    newCashAmount.isdeleted = false;
                    // 確保 rno 有值
                    newCashAmount.rno = cashAmount.rno ?? advanceRno;
                    newCashAmount.cdate = DateTime.Now;
                    newCashAmount.cuser = userid;
                    newCashAmount.mdate = DateTime.Now;
                    newCashAmount.muser = userid;

                    // 然後再新增
                    _logger?.LogInformation($"Inserting new CashAmount record for advance rno: {advanceRno}, new actamt: {newCashAmount.actamt}, old actamt: {cashAmount.actamt}, amount difference: {totalAmountDifference}");
                    await _CashAmountRepository.InsertAsync(newCashAmount, autoSave: true);
                    _logger?.LogInformation($"Successfully inserted new CashAmount record for advance rno: {advanceRno}");
                }
            }
        }

        /// <summary>
        /// 入帳明細修改 ref 後，依 CarryItem 對應 Detail.seq 同步更新 CashDetail.Reference。
        /// </summary>
        private async Task SyncCashDetailReferenceByCarryItem(string rno, List<CashCarrydetail> allNewDetails)
        {
            if (string.IsNullOrWhiteSpace(rno) || allNewDetails == null || !allNewDetails.Any())
                return;

            var refByCarryItem = allNewDetails
                .GroupBy(d => d.CarryItem)
                .ToDictionary(g => g.Key, g => g.First().@ref ?? string.Empty);

            List<CashDetail> cashDetails = await _CashDetailRepository.GetCashDetailsByNo(rno);
            var toUpdate = new List<CashDetail>();
            foreach (var cd in cashDetails)
            {
                if (!refByCarryItem.TryGetValue(cd.seq, out var newRef))
                    continue;

                bool isChanged = false;
                if (cd.Reference != newRef)
                {
                    cd.Reference = newRef;
                    isChanged = true;
                }

                // 若對應的明細 invoice 欄位已有值且與rno不相似(迴轉會有.或是-1-2)，ref 更新時也需同步更新 invoice
                if (!string.IsNullOrEmpty(cd.invoice) && cd.invoice != newRef && !IsSimilarRno(cd.rno, newRef))
                {
                    cd.invoice = newRef;
                    isChanged = true;
                }

                if (isChanged)
                    toUpdate.Add(cd);
            }
            if (toUpdate.Any())
                await _CashDetailRepository.UpdateManyAsync(toUpdate, autoSave: true);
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

        /// <summary>
        /// by 单号获取入账明细内容
        /// </summary>
        public async Task<Result<List<CashCarryDetailDto>>> GetCarryDetailByRno(string rno)
        {
            Result<List<CashCarryDetailDto>> result = new Result<List<CashCarryDetailDto>>();

            // 先查出單據資料
            List<CashCarryhead> cashCarryHeads = await _CashCarryheadRepository.GetListByRno(rno);
            // 單據 所有的 CashCarrydetail
            var carryNos = cashCarryHeads.Select(head => head.Rno).ToList();
            List<CashCarrydetail> allDetails = (await _CashCarrydetailRepository.WithDetailsAsync())
                .Where(detail => detail.isdeleted == false && detail.rno == rno)
                .ToList();

            // AutoMapper 映射資料
            List<CashCarryDetailDto> detailDtos = _ObjectMapper.Map<List<CashCarrydetail>, List<CashCarryDetailDto>>(allDetails);

            // queryRate3 可能被同一組幣別重複呼叫：做簡單快取降低 DB/外部查詢
            // 同時回填 rate（SAP raw）與 actrate（實際計算），皆取最新匯率（不帶日期）
            var rateCache = new Dictionary<string, (decimal actualRate, decimal rawRate)>(StringComparer.OrdinalIgnoreCase);

            foreach (var dto in detailDtos)
            {
                var carryHead = cashCarryHeads.FirstOrDefault(head => head.Reference == dto.@ref);
                if (carryHead != null)
                {
                    // 透過 Head 設定狀態
                    dto.post_status = carryHead.PostStatus;
                    // 明細單據幣別來源應以對應的 carryHead 為準
                    dto.headBaseCurr = carryHead.BaseCurr;
                }
                // 查詢 costCenter 是否存在
                dto.costcenterStatus = await _DFcostcenterRepository.checkCostcenterStatus(dto.costcenter);

                // 回填最新匯率：畫面顯示用 rate、前端金額互算用 actrate
                if (carryHead != null
                    && !string.IsNullOrWhiteSpace(carryHead.BaseCurr)
                    && !string.IsNullOrWhiteSpace(dto.basecurr))
                {
                    var cacheKey = $"{carryHead.BaseCurr}|{dto.basecurr}";
                    if (!rateCache.TryGetValue(cacheKey, out var cachedRates))
                    {
                        var (actualRate, rawRate, _) = await _currencyDomainService.queryRate3(carryHead.BaseCurr, dto.basecurr);
                        cachedRates = (actualRate, rawRate);
                        rateCache[cacheKey] = cachedRates;
                    }
                    dto.actrate = Math.Round(cachedRates.actualRate, 10, MidpointRounding.AwayFromZero);
                    dto.rate = Math.Round(cachedRates.rawRate, 5, MidpointRounding.AwayFromZero);
                }
                else
                {
                    // fallback：至少保證前端仍可計算
                    dto.actrate = Math.Round(dto.rate, 10, MidpointRounding.AwayFromZero);
                }
            }
            // 將結果排序
            detailDtos = detailDtos
                            .OrderBy(d => d.seq)
                            .ThenBy(d => d.carritem)
                            .ThenBy(d => d.postkey)
                            .ToList();
            // 將結果設置到返回值
            result.data = detailDtos;
            return result;
        }
        /// <summary>
        /// 是否為會計1或2（加上代理人）
        /// </summary>
        public async Task<bool> CheckIsFinance1or2(string rno, List<string> allowedUserIds, string company)
        {
            if (allowedUserIds == null || allowedUserIds.Count == 0)
                return false;

            // 判斷允許清單中是否有人為公司會計
            bool isFinance = (await _AuthUserRoleRepository.WithDetailsAsync())
                .Any(i => allowedUserIds.Contains(i.userkey) && i.company == company &&
                (i.rolekey == "FinanceAdmin" || i.rolekey == "Finance")
                );

            // 是否為該單據的會計1或2（允許清單與簽核人有交集）
            if (!isFinance)
            {
                List<ApprovalFlow> approvalFlowList = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
                var financeSteps = approvalFlowList
                    .Where(af =>
                        af.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() ||
                        af.stepname == ERSConsts.FinanceSignType.Finance2.ToValue() ||
                        af.stepname == ERSConsts.FinanceSignType.Finance1Confirm.ToValue())
                    .SelectMany(af => (af.aassignedemplid ?? string.Empty)
                    .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    .ToList();
                isFinance = financeSteps.Any(f => allowedUserIds.Contains(f));
            }

            return isFinance;
        }
        /// <summary>
        /// 是否為會計2且入账失败（加上代理人）
        /// </summary>
        public async Task<bool> CheckIsPostFailandFinance2(string rno, List<string> allowedUserIds, string type, string company)
        {
            if (allowedUserIds == null || allowedUserIds.Count == 0)
                return false;

            bool isApproved = false;
            // 單簽核和狀態是否為 approved
            CashHead cashHead = await _CashHeadRepository.ReadCashHeadsByNo(rno);
            if (cashHead.status == ERSConsts.FormStatus.Approved.ToValue())
                isApproved = false;

            // 代理人清單中是否有人為公司會計1或2
            bool isFinance2 = (await _FinreviewRepository.WithDetailsAsync())
                .Any(i => allowedUserIds.Contains(i.approver_emplid) && (i.step_name == ERSConsts.FinanceSignType.Finance1.ToValue() || i.step_name == ERSConsts.FinanceSignType.Finance2.ToValue()) && i.company == company);
            // 是否為該單據的会计1或2
            List<ApprovalFlow> approvalFlowList = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
            var financeSteps = approvalFlowList
                .Where(af => af.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() || af.stepname == ERSConsts.FinanceSignType.Finance2.ToValue())
                .SelectMany(af => (af.aassignedemplid ?? string.Empty)
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .ToList();
            isFinance2 = financeSteps.Any(f => allowedUserIds.Contains(f));

            List<CashCarryhead> carryHeads = await _CashCarryheadRepository.getPostErrorData(rno);
            // 確認不為空且沒有成功紀錄
            bool isPostFail = carryHeads != null && carryHeads.Count > 0;
            //入账明细为已回转的情况下可以显示重抛按钮
            bool isReverse = (await _CashCarryheadRepository.WithDetailsAsync())
                .Any(i => i.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString() && i.Rno == rno);

            return (isPostFail || isApproved || isReverse) && isFinance2;
        }
        /// <summary>
        /// 將前端傳入的 alluserid（逗號分隔）轉為 List；若為空則使用 currentUserId
        /// </summary>
        public List<string> ToAllowedUserIds(string alluserid, string currentUserId)
        {
            if (!string.IsNullOrWhiteSpace(alluserid))
            {
                var list = alluserid.Split(',')
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToList();
                if (list.Count > 0)
                    return list;
            }
            return string.IsNullOrEmpty(currentUserId) ? new List<string>() : new List<string> { currentUserId };
        }
        /// <summary>
        /// 是否Rno入帳都是已迴轉
        /// </summary>
        public async Task<bool> CheckAllReversedStatus(string rno)
        {
            // 取得所有carryhead
            List<CashCarryhead> carryHeads = await _CashCarryheadRepository.GetListByRno(rno);
            if (carryHeads == null || carryHeads.Count == 0)
                return false;

            var allowedStatuses = new HashSet<string>
            {
                ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString(),
                ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString()
            };

            // 檢查是否所有carryhead都是Reversed狀態
            bool allReversed = carryHeads.All(ch => allowedStatuses.Contains(ch.PostStatus));

            return allReversed;
        }

        /// <summary>
        /// 單據是否可被駁回
        /// </summary>
        public async Task<bool> CheckStatusCanReject(string rno)
        {
            // 尚未有入賬明細
            List<CashCarryhead> carryHeads = await _CashCarryheadRepository.GetListByRno(rno);
            if (carryHeads == null || carryHeads.Count == 0)
                return true;

            var allowedStatuses = new HashSet<string>
            {
                ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString(),
                ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString(),
                ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString(),
                ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString()
            };

            // 入帳明細狀態全為 Unposted, Reversed 或 PostFail 時，才允許駁回
            if (carryHeads.All(ch => allowedStatuses.Contains(ch.PostStatus)))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 取字串最後最多 N 個字元（不過濾字母或符號）
        /// </summary>
        private static string TakeLastChars(string input, int maxLength = 16)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;
            input = input.Trim();
            return input.Length <= maxLength ? input : input.Substring(input.Length - maxLength, maxLength);
        }

        /// <summary>
        /// 依地區與發票狀態更新入帳明細 docdate、BasLinDate、postdate
        /// </summary>
        private static void ApplyCarryPostingDatesAndLinetext(CarryPostingContext ctx)
        {
            if (ctx == null || ctx.CarryHead == null || ctx.CarryDetail == null || ctx.Company == null || ctx.PostSapTime == null)
                return;

            var cashDetails = ctx.CashDetails ?? Array.Empty<CashDetail>();
            var carryDetail = ctx.CarryDetail ?? new CashCarrydetail();
            var invoices = ctx.Invoices ?? Array.Empty<Invoice>();
            string area = ctx.Company.Area;

            CashDetail cashDetailForInvoice;
            if (ctx.ExpenseFormCode == ERSConsts.FormCode.CASH_5.ToString() && ctx.IsExp54)
                cashDetailForInvoice = cashDetails.FirstOrDefault();
            else
                cashDetailForInvoice = cashDetails.FirstOrDefault(c => c.seq == ctx.CarryDetail.CarryItem);

            var refKey = (ctx.CarryDetail.@ref ?? string.Empty);

            // 1) CashDetail.invoice 末 16 碼需等於入帳明細 ref
            bool haveInvoiceByCashDetail = cashDetails.Any(cd =>
                !string.IsNullOrEmpty(cd?.invoice) &&
                IsSimilarRno(TakeLastChars(cd.invoice, 16), refKey)
            );

            // 2) 發票號末 16 碼等於入帳明細 ref，且 seq 對得上
            bool haveInvoiceByInvoiceTable =
                cashDetailForInvoice != null
                && invoices.Any(inv =>
                    !string.IsNullOrEmpty(inv?.invno) &&
                    inv.seq == cashDetailForInvoice.seq &&
                    IsSimilarRno(TakeLastChars(inv.invno, 16), refKey)
                );

            // 3) 明細的 ref 是否對應的到發票號碼 
            bool haveInvoiceByCASH2A =
                invoices.Any(inv =>
                    !string.IsNullOrEmpty(inv?.invno) &&
                    IsSimilarRno(TakeLastChars(inv.invno, 16), refKey)
                );

            bool haveInvoice = haveInvoiceByCashDetail || haveInvoiceByInvoiceTable || haveInvoiceByCASH2A;

            switch (area)
            {
                case "TW":
                case "MY":
                    ctx.CarryHead.DocDate = haveInvoice ? ctx.CarryDetail.docdate : ctx.PostSapTime;
                    ctx.CarryDetail.docdate = haveInvoice ? ctx.CarryDetail.docdate : ctx.PostSapTime;
                    ctx.CarryDetail.BasLinDate = ctx.IsSalary ? ctx.CarryDetail.BasLinDate : ctx.PostSapTime;
                    break;
                case "CN":
                case "VN":
                case "PH":
                    ctx.CarryHead.DocDate = ctx.PostSapTime;
                    ctx.CarryDetail.docdate = ctx.PostSapTime;
                    ctx.CarryDetail.BasLinDate = ctx.IsSalary ? ctx.CarryDetail.BasLinDate : ctx.PostSapTime;
                    break;
                case "SG":
                case "US":
                case "MX":
                default:
                    break;
            }

            ctx.CarryDetail.postdate = ctx.PostSapTime;
            ctx.CarryDetail.linetext = ApplyPostDateToCarryLinetextFromContext(ctx);
        }

        /// <summary>
        /// 依 PostSAP 時間更新明細 linetext 日期
        /// 前綴可解析為對應日期格式時替換
        /// </summary>
        private static string ApplyPostDateToCarryLinetextFromContext(CarryPostingContext ctx)
        {
            // 沒有日期回傳原本linetext
            if (!ctx.PostSapTime.HasValue)
                return ctx.CarryDetail?.linetext;
            var linetext = ctx.CarryDetail?.linetext;
            string formcode = ctx.CarryDetail?.formcode;
            string detailCompanyCode = ctx.CarryDetail?.company;
            DateTime postSapTime = ctx.PostSapTime.Value;
            string area = ctx.Company?.Area;
            bool isExp54 = ctx.IsExp54;

            bool needChangeLintext = area switch
            {
                "TW" or "MY" or "CN" or "VN" or "PH" => true,
                _ => false,
            };
            if (!needChangeLintext || string.IsNullOrWhiteSpace(linetext))
                return linetext;

            bool isCash3 = formcode == ERSConsts.FormCode.CASH_3.ToString();
            int prefixLen = isCash3 ? 6 : 5;
            string dateFormat = isCash3 ? "yyyyMM" : "yy/MM";
            if (linetext.Length < prefixLen)
                return linetext;

            string prefix = linetext.Substring(0, prefixLen);
            string body = linetext.Length > prefixLen ? linetext.Substring(prefixLen) : string.Empty;

            if (!DateTime.TryParseExact(prefix, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                return linetext;

            if (isExp54)
                return linetext;

            bool skipCompany = isCash3
                && (detailCompanyCode == "WCQ" || detailCompanyCode == "WSCQ"
                    || detailCompanyCode == "WMCQ" || detailCompanyCode == "WCD"
                    || detailCompanyCode == "WCCD");
            if (skipCompany)
                return linetext;

            string newDatePrefix = postSapTime.ToString(dateFormat);
            return $"{newDatePrefix}{body}";
        }

        /// <summary>
        /// Job定时抛送入账明细到Sap
        /// </summary>
        [UnitOfWork]
        public async Task SendToSap()
        {
            try
            {
                // A. 获取需要过滤的公司列表
                var excludedCompanies = await GetExcludedCompaniesAsync();

                // B. 更新无需抛送到SAP的头表状态
                await UpdateNoPostStatusAsync(excludedCompanies);

                // C. 查询符合条件的单据
                var allHeads = await _CashCarryheadRepository.GetCashCarryHead(excludedCompanies);
                if (!allHeads.Any()) return;
                var rnoList = allHeads.Select(q => q.Rno).Distinct().ToList();
                if (!rnoList.Any()) return;

                // D.处理每一个 RNO,拆分reference，根据doctype抛送sap
                foreach (var rno in rnoList)
                {
                    try
                    {
                        // 处理单个 RNO
                        await ProcessSingleRnoAsync(rno);
                    }
                    catch (Exception ex)
                    {
                        // 捕获单次 RNO 的处理异常
                        _logger.LogError(ex, $"Failed to process RNO: {rno}");

                        // 可选：发送错误通知（例如通过邮件或日志）
                        await LogAndHandleExceptionAsync(rno, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                // 捕获方法级别的异常
                await LogAndHandleExceptionAsync("sendtosap", ex);
            }
        }

        /// <summary>
        /// 檢核入帳明細欄位長度
        /// </summary>
        public async Task<Result<string>> ValidateCashCarrydetailFieldLength(string rno)
        {
            Result<string> result = new Result<string>();
            result.status = 1;

            List<CashCarrydetail> cashCarrydetailList = await _CashCarrydetailRepository.GetListByRno(rno);

            if (cashCarrydetailList == null || cashCarrydetailList.Count == 0)
            {
                result.status = 1;
                result.message = "";
                return result;
            }

            List<string> errorMessages = new List<string>();
            var detailType = typeof(CashCarrydetail);

            for (int i = 0; i < cashCarrydetailList.Count; i++)
            {
                var detail = cashCarrydetailList[i];

                foreach (var fieldLimit in CashCarrydetailFieldLengthLimits)
                {
                    string fieldName = fieldLimit.Key;
                    int maxLength = fieldLimit.Value.MaxLength;
                    string displayName = fieldLimit.Value.DisplayName;

                    string propertyName = fieldName == "ref" ? "ref" : fieldName;
                    var property = detailType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                    if (property != null)
                    {
                        object propertyValue = property.GetValue(detail);
                        string fieldValue = null;

                        if (propertyValue == null)
                        {
                            continue;
                        }
                        else if (property.PropertyType == typeof(string))
                        {
                            fieldValue = propertyValue as string;
                        }
                        else if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
                        {
                            fieldValue = propertyValue.ToString();
                        }
                        else if (property.PropertyType == typeof(decimal) || property.PropertyType == typeof(decimal?))
                        {
                            decimal decVal = (decimal)propertyValue;
                            fieldValue = decVal == Math.Floor(decVal)
                                ? ((long)decVal).ToString(CultureInfo.InvariantCulture)
                                : decVal.ToString(CultureInfo.InvariantCulture);
                        }
                        else if (property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
                        {
                            fieldValue = propertyValue.ToString();
                        }
                        else
                        {
                            fieldValue = propertyValue.ToString();
                        }

                        if (!string.IsNullOrEmpty(fieldValue) && fieldValue.Length > maxLength)
                        {
                            errorMessages.Add(string.Format(
                                L["CashCarrydetailFieldLengthExceeded"],
                                detail.seq, detail.item, displayName, maxLength));
                        }
                    }
                }
            }

            if (errorMessages.Count > 0)
            {
                result.status = 2;
                result.message = string.Join("<br/>", errorMessages);
                return result;
            }

            result.status = 1;
            result.message = "";
            return result;
        }

        /// <summary>
        /// 重新抛送单据到 SAP（针对单个 rno）
        /// 根據每個 CashCarryhead 的 Reference 判斷是否需要重新拋送
        /// </summary>
        public async Task<Result<string>> RePostToSAP(string rno, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                // 判断单据是否签核结束，状态为 approved
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(rno);
                // 再次篩選cashHead狀態為 approved 的單據
                bool isApproved = cashHead != null && cashHead.status == ERSConsts.FormStatus.Approved.ToString();
                // 获取入账明细数据
                List<CashCarryhead> cashCarryheadList = await _CashCarryheadRepository.GetListByRno(rno);
                // 再次篩選 cashCarryheadList 中狀態有 Reversed 狀態的單據
                bool isReversed = cashCarryheadList
                    .Where(c => c.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString())
                    .ToList().Any();

                // 確認是否可以重新抛送
                if (isApproved && !isReversed)
                {
                    result.message = L["NoData"];
                    result.status = 2;
                    return result;
                }

                Result<string> validationResult = await ValidateCashCarrydetailFieldLength(rno);
                if (validationResult.status != 1)
                {
                    result.message = validationResult.message;
                    result.status = validationResult.status;
                    return result;
                }

                // 获取公司时区信息
                List<BDCompanyCategory> bdCompanyCategoryList = await _bDCompanyCategoryRepository.QueryTimeZoneByCompany(cashHead.company);
                DateTime currentTime;

                var timezoneBycompany = bdCompanyCategoryList.FirstOrDefault();
                if (timezoneBycompany != null && timezoneBycompany.TimeZone != 8)
                {
                    int timeZone = timezoneBycompany.TimeZone;
                    DateTime utcNow = DateTime.UtcNow;

                    TimeZoneInfo tzInfo = TimeZoneInfo.CreateCustomTimeZone(
                        "CustomZone",
                        TimeSpan.FromHours(timeZone),
                        "CustomZone",
                        "CustomZone");
                    currentTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, tzInfo);
                }
                else
                {
                    currentTime = DateTime.Now;
                }

                // 查询签核会计
                ApprovalFlow approvalFlow = await _ApprovalFlowRepository.GetApprovalFlowByRnoStep(rno);
                string acctant = cashCarryheadList.FirstOrDefault()?.Acctant;
                string accountId = !string.IsNullOrEmpty(acctant) ? acctant : approvalFlow?.approveremplid;

                // 準備要更新的 Head 和 Detail 列表
                var headsToUpdate = new List<CashCarryhead>();
                var detailsToUpdate = new List<CashCarrydetail>();

                // 若有 Reversed 單據，預先載入該 rno 的 CashDetail 以便一併更新其 Reference
                List<CashDetail> allCashDetails = null;
                var cashDetailsToUpdate = new List<CashDetail>();
                if (isReversed)
                {
                    allCashDetails = await _CashDetailRepository.GetCashDetailsByNo(rno);
                }
                Func<string, string> normalizeRef = s => string.IsNullOrWhiteSpace(s) ? string.Empty : s.Trim().TrimEnd('.');

                // 遍歷每個 CashCarryhead，根據 Reference 和 PostStatus 判斷是否需要重新拋送
                foreach (var carryHead in cashCarryheadList)
                {
                    // 如果狀態已經是 Posted，跳過此 Head
                    if (carryHead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Posted.ToString())
                    {
                        continue;
                    }
                    // 取得該 Head 的所有明細
                    List<CashCarrydetail> headDetails = await _CashCarrydetailRepository.GetListByRnoAndRef(rno, carryHead.Reference);

                    // 針對 Reversed 單據：將所有 ref 欄位尾端加上 "."（CarryHead.Reference、CarryDetail.@ref、對應的 CashDetail.Reference）
                    if (carryHead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString())
                    {
                        string originalRef = normalizeRef(carryHead.Reference);
                        string updatedReference = string.IsNullOrEmpty(originalRef) ? "." : (originalRef + ".").ToUpperInvariant();
                        updatedReference = TakeLastChars(updatedReference, 16);
                        carryHead.Reference = updatedReference;
                        foreach (var d in headDetails)
                        {
                            d.@ref = updatedReference;
                        }
                        if (allCashDetails != null)
                        {
                            foreach (var cd in allCashDetails.Where(d => normalizeRef(d.Reference) == originalRef))
                            {
                                cd.Reference = updatedReference;
                                cashDetailsToUpdate.Add(cd);
                            }
                        }
                    }

                    // 1 有改狀態洗掉 zmsId
                    carryHead.zmesgid =
                        carryHead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString()
                        || carryHead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.PostingFail.ToString()
                        || carryHead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString()
                        ? null
                        : carryHead.zmesgid;
                    // 2 是 postfail 再改回 Unposted
                    carryHead.PostStatus =
                        carryHead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString()
                        || carryHead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.PostingFail.ToString()
                        || carryHead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString()
                        ? ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString()
                        : carryHead.PostStatus;
                    // 更新 Head 的 PostDate
                    carryHead.PostDate = currentTime;
                    carryHead.mdate = DateTime.Now;
                    carryHead.muser = userId;
                    headsToUpdate.Add(carryHead);

                    //如果是SA数据重新抛送，需要刪除public下的InsapErsSaPost資料
                    if (carryHead.Doctyp == "SA")
                    {
                        List<InsapErsSaPost> insapErsSaPosts = await _InsapErsSaPostRepository.GetInsapErsSaPostByRnoAndRef(rno, carryHead.Reference);
                        if (insapErsSaPosts.Count > 0)
                        {
                            await _InsapErsSaPostRepository.DeleteManyAsync(insapErsSaPosts);
                        }

                    }

                    // 更新該 Head 下的所有 Detail
                    foreach (var detail in headDetails)
                    {
                        // 清空錯誤訊息
                        detail.sapmessage = string.Empty;
                        detail.postdate = currentTime;
                        detail.mdate = DateTime.Now;
                        detail.muser = userId;
                        detailsToUpdate.Add(detail);
                    }

                    // 批量更新 Head
                    await _CashCarryheadRepository.UpdateManyAsync(headsToUpdate, autoSave: true);
                    // 批量更新 Detail
                    await _CashCarrydetailRepository.UpdateManyAsync(detailsToUpdate, autoSave: true);
                }

                // Reversed 單據：一併更新對應 CashDetail 的 Reference（尾端已加 "."）
                if (cashDetailsToUpdate.Any())
                {
                    await _CashDetailRepository.UpdateManyAsync(cashDetailsToUpdate, autoSave: true);
                }

                result.message = L["RePostSuccess"];
                result.status = 1;
                return result;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "RePostToSAP: unexpected error for rno {Rno}", rno);
                result.message = L["RePostFail"] + ": " + ex.Message;
                result.status = 2;
                return result;
            }
        }

        /// <summary>
        /// 入账明细job使用
        /// 查询不需要抛送的公司并且更新为无需抛送
        /// </summary>
        private async Task<List<string>> GetExcludedCompaniesAsync()
        {
            var companyListRaw = await _appConfigRepository.GetValue("not_toSap");
            return !string.IsNullOrEmpty(companyListRaw?.value)
                ? companyListRaw.value.Split(',').ToList()
                : new List<string>();
        }
        /// <summary>
        /// 在排除清單內的公司入帳表頭狀態更新為"無需拋送"
        /// </summary>
        private async Task UpdateNoPostStatusAsync(List<string> excludedCompanies)
        {
            List<CashCarryhead> CashCarryheadnoNeedPostList =
             await _CashCarryheadRepository.GetCashCarryHeadNoNeedPost(excludedCompanies);
            //只更新单据完成的单据
            if (CashCarryheadnoNeedPostList.Count > 0)
            {
                var rnoList = CashCarryheadnoNeedPostList
                    .Select(h => h.Rno)
                    .Where(rno => !string.IsNullOrWhiteSpace(rno))
                    .Distinct()
                    .ToList();

                var cashHeads = await _CashHeadRepository.GetCashHead(rnoList);
                var approvedCashHeadRnos = cashHeads
                    .Where(h => !h.isdeleted && h.status == ERSConsts.FormStatus.Approved.ToValue())
                    .Select(h => h.rno)
                    .ToHashSet();

                var headsToUpdate = CashCarryheadnoNeedPostList
                    .Where(h => !string.IsNullOrWhiteSpace(h.Rno) && approvedCashHeadRnos.Contains(h.Rno))
                    .ToList();

                foreach (var cashCarryheadNoneed in headsToUpdate)
                {
                    cashCarryheadNoneed.PostStatus = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString();
                }

                if (headsToUpdate.Count > 0)
                {
                    await _CashCarryheadRepository.UpdateManyAsync(headsToUpdate);
                }
            }
        }
        /// <summary>
        /// 針對單一 RNO 取得核准資料、調整各筆入帳欄位
        /// 並依 KR SA 類型呼叫對應的 SAP 介面
        /// </summary>
        [UnitOfWork]
        public async Task ProcessSingleRnoAsync(string rno)
        {
            try
            {
                Console.WriteLine($"执行单号: {rno}");
                // 根据 RNO 获取已核准数据
                var cashHead = await _CashHeadRepository.GetApprovedData(rno, ERSConsts.FormStatus.Approved.ToValue());
                if (cashHead == null) return;

                // 單具類型
                string fromCode = cashHead.formcode;

                // 取對應明細
                List<CashDetail> cashDetails = await _CashDetailRepository.GetCashDetailsByNo(rno);

                // 获取关联的 CarryHead 和 CarryDetails
                var carryHeadList = await _CashCarryheadRepository.getReversingData(rno, ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString());
                if (!carryHeadList.Any()) return;

                // 用單據公司別取所屬地區
                var company = await _CompanyRepository.GetCompanyByCode(cashHead.company);

                // TW的海外營業稅（EXP54）單據需要特例處理，因為由附件上傳
                bool isEXP54 = cashDetails.Any(cd => cd.expcode == "EXP54") && company.Area == "TW";

                // 是否為薪資請款
                bool isSalary = cashHead.formcode == ERSConsts.FormCode.CASH_X.ToString();

                // 获取公司时区对应时间
                var currentTime = await GetCompanyLocalTimeAsync(cashHead.company);

                // SA：同 rno 只拋送一次，避免多 Ref 重複拋送
                bool saProcedureCalled = false;

                // 调用 SAP 接口并更新状态
                foreach (var carryHead in carryHeadList)
                {
                    // 入帳時間
                    DateTime PostSAPTime = carryHead.PostDate.HasValue ? carryHead.PostDate.Value : currentTime;

                    // 更新 PostDate 字段
                    carryHead.PostDate = PostSAPTime;

                    // 更新carrydetail的 PostDate 字段
                    List<CashCarrydetail> relatedDetails = await _CashCarrydetailRepository.GetListByCashHeadId(carryHead.Id);
                    List<Invoice> invoicesForRno = (await _InvoiceRepository.ReadDetailsByNo(rno))?.ToList() ?? new List<Invoice>();
                    foreach (var cashCarrydetail in relatedDetails)
                    {
                        // 日期和linetext調正
                        ApplyCarryPostingDatesAndLinetext(new CarryPostingContext
                        {
                            CarryHead = carryHead,
                            CarryDetail = cashCarrydetail,
                            Company = company,
                            CashDetails = cashDetails,
                            Invoices = invoicesForRno,
                            ExpenseFormCode = fromCode,
                            PostSapTime = PostSAPTime,
                            IsSalary = isSalary,
                            IsExp54 = isEXP54,
                        });
                    }

                    await RefreshCarryExchangeRatesByPostingDateAsync(
                        carryHead, relatedDetails, cashHead, company);

                    // 表頭空補上 Acctant (避免會計一簽過偶爾有寫入錯誤)
                    if (string.IsNullOrEmpty(carryHead.Acctant))
                    {
                        carryHead.Acctant = relatedDetails.FirstOrDefault()?.ref2;
                    }

                    DateTime modifyTime = DateTime.Now;
                    carryHead.mdate = modifyTime;
                    foreach (var cashCarrydetail in relatedDetails)
                    {
                        cashCarrydetail.mdate = modifyTime;
                    }

                    // 在呼叫 SP 前先落地，避免同一 UoW 追蹤中的舊狀態覆寫 SP 更新結果（例如 post_status）。
                    await _CashCarryheadRepository.UpdateAsync(carryHead, autoSave: true);
                    await _CashCarrydetailRepository.UpdateManyAsync(relatedDetails, autoSave: true);

                    // 根据 Doctyp 调用不同存储过程
                    bool result = false;
                    switch (carryHead.Doctyp)
                    {
                        case "KR":
                            result = await _ApprovalFlowRepository.CallInsertToSAPProcedure(rno, carryHead.Acctant, carryHead.Reference,"KR");
                            break;
                        case "KG":
                            result = await _ApprovalFlowRepository.CallInsertToSAPProcedure(rno, carryHead.Acctant, carryHead.Reference, "KG");
                            break;
                        case "SA":
                            // SA：同 rno 只允許拋送一次
                            if (!saProcedureCalled)
                            {
                                saProcedureCalled = true;
                                result = await _ApprovalFlowRepository.CallInsertToSAPProcedure_SA(rno, carryHead.Acctant, carryHead.Reference);
                                break;
                            }
                            // 重複 rno 不同 Ref 略過
                            await _ToSapLogRepository.InsertAsync(new ToSapLog
                            {
                                rno = rno,
                                logType = "SendToSap",
                                cuser = "Job_SA",
                                cdate = DateTime.Now,
                                tosapmessage = $"Skip duplicate SA procedure call. Reference:{carryHead.Reference}"
                            }, autoSave: true);
                            result = true;
                            break;
                        case "AR":
                            //result = await _ApprovalFlowRepository.CallInsertToSAPProcedure_AR(rno, carryHead.Acctant);
                            break;
                    }

                    if (!result)
                    {
                        // 存储失败日志
                        var errorLog = new ToSapLog
                        {
                            rno = rno,
                            logType = "SendToSap",
                            cuser = $"Job_{carryHead.Doctyp}",
                            cdate = DateTime.Now,
                            tosapmessage = $"CallInsertToSAPProcedure_{carryHead.Doctyp} Failed"
                        };
                        await _ToSapLogRepository.InsertAsync(errorLog, true);
                    }
                }
            }
            catch (Exception ex)
            {
                await LogAndHandleExceptionAsync(rno, ex);
            }
        }
        /// <summary>
        /// 公司所屬時區換算當前時間
        /// </summary>
        private async Task<DateTime> GetCompanyLocalTimeAsync(string company)
        {
            List<BDCompanyCategory> BDCompanyCategoryList = await _bDCompanyCategoryRepository.QueryTimeZoneByCompany(company);
            var timezoneBycompany = BDCompanyCategoryList.FirstOrDefault();
            if (timezoneBycompany != null && timezoneBycompany.TimeZone != 8)
            {
                int timeZone = timezoneBycompany.TimeZone;

                // 获取当前 UTC 时间
                DateTime utcNow = DateTime.UtcNow;

                // 转换为公司时区时间
                TimeZoneInfo tzInfo = TimeZoneInfo.CreateCustomTimeZone(
                    "CustomZone",
                    TimeSpan.FromHours(timeZone),
                    "CustomZone",
                    "CustomZone");
                return TimeZoneInfo.ConvertTimeFromUtc(utcNow, tzInfo);
            }
            else
            {
                return DateTime.Now;
            }
        }
        /// <summary>
        /// 回转，更新回转docno
        /// </summary>
        public async Task<Result<string>> UpdateReverseDocno([FromBody] Request<CashCarryStatusDto> request, string userId)
        {
            Result<string> result = new Result<string>();

            if (request.data == null)
            {
                return new Result<string>()
                {
                    status = 2,
                    message = L["Invalid data"],
                };
            }
            List<CashCarryhead> data = await _CashCarryheadRepository.GetListByRef(request.data.Rno, request.data.Reference);

            if (data != null && data.Count > 0)
            {
                foreach (var CashCarryhead in data)
                {
                    if (CashCarryhead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.ApprovedReversed.ToString())
                    {
                        CashCarryhead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString();
                        CashCarryhead.ReverseDocNo = request.data.ReverseDocno;
                    }
                }
                await _CashCarryheadRepository.UpdateManyAsync(data);
            }
            //会计回压docno时，需要更新单据状态为approved
            CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(request.data.Rno);
            if (cashHead != null)
            {
                cashHead.mdate = DateTime.Now;
                cashHead.muser = userId;
                cashHead.status = ERSConsts.FormStatus.Approved.ToValue();
                await _CashHeadRepository.UpdateAsync(cashHead);
            }
            return new Result<string>()
            {
                status = 1,
            };

        }

        /// <summary>
        /// 根據附件產生入帳明細
        /// </summary>
        public async Task<Result<string>> CashCarryByFile([FromBody] Request<UpdateFileRequestDto> request, string userId)
        {
            Result<string> result = new Result<string>();
            if (request.data == null || request.data.selectedIds == null || !request.data.selectedIds.Any())
            {
                return ResultHelper.Error(result, L["ExcelNoData"]);
            }

            try
            {
                // 獲取 rno
                var rno = request.data.selectedIds[0].rno;

                // 抓取所有資料
                var totalAttachFile = await _CashFileRepository.FindByRnoAndIsHeadAsync(rno);

                // 對每一個資料進行操作，統一設置 isForAccounting 為 false
                totalAttachFile.ForEach(file =>
                {
                    file.isForAccounting = false;
                });

                // 如果需要保存到資料庫，可執行更新邏輯（根據業務需求）
                await _CashFileRepository.UpdateManyAsync(totalAttachFile);

                // 收集需要更新的檔案 Id 和對應的 URL
                var idUrlMap = request.data.selectedIds
                    .Where(item => item.id.HasValue && !string.IsNullOrWhiteSpace(item.url))
                    .ToDictionary(item => item.id.Value, item => item.url);

                if (!idUrlMap.Any())
                {
                    return ResultHelper.Error(result, L["ExcelNoData"]);
                }

                // 查詢符合條件的檔案記錄
                var idsToUpdate = idUrlMap.Keys.ToList();
                var cashFileList = await _CashFileRepository.FindByIdRange(idsToUpdate);

                if (!cashFileList.Any())
                {
                    return ResultHelper.Error<string>(result, L["ExcelNoData"]);
                }

                // 新的檔案處理集合
                var tasks = new List<Task>();
                var updatedCashFileList = new List<CashFile>();
                var fileContentDictionary = new Dictionary<Guid, byte[]>(); // 用於儲存下載的檔案內容

                // 遍歷每個檔案記錄
                foreach (var cashFile in cashFileList)
                {
                    if (!idUrlMap.TryGetValue(cashFile.Id, out var fileUrl) || string.IsNullOrWhiteSpace(fileUrl))
                    {
                        Console.WriteLine($"檔案 ID: {cashFile.Id} 的 URL 無效，跳過處理");
                        continue;
                    }

                    // 新增下載任務
                    tasks.Add(Task.Run(async () =>
                    {
                        try
                        {
                            // 使用下載功能下載檔案
                            var fileContent = await _CashFileDomainService.DownloadFileAsync(fileUrl);

                            // 將下載的檔案內容儲存至字典
                            lock (fileContentDictionary)
                            {
                                fileContentDictionary[cashFile.Id] = fileContent;
                            }

                            // 更新 CashFile 資訊
                            cashFile.muser = userId;
                            cashFile.mdate = DateTime.Now;
                            cashFile.isForAccounting = true;

                            lock (updatedCashFileList)
                            {
                                updatedCashFileList.Add(cashFile); // 儲存已更新的檔案記錄
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"檔案 ID: {cashFile.Id} 處理失敗 - {ex.Message}");
                        }
                    }));
                }

                // 等待所有下載與處理完成
                await Task.WhenAll(tasks);

                if (updatedCashFileList.Any())
                {
                    // 取第一筆資料的公司別
                    var company = cashFileList.FirstOrDefault()?.company;
                    // 處理明細
                    foreach (var (id, fileContent) in fileContentDictionary)
                    {
                        try
                        {
                            // 解析 Excel 並寫入入帳清單
                            await SaveCashCarryDetailByFile(id, fileContent, userId, company);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"檔案 ID: {id} 解析 Excel 寫入入帳清單失敗");
                        }
                    }

                    // 批量更新資料庫
                    await _CashFileRepository.UpdateManyAsync(updatedCashFileList, true);
                    Console.WriteLine("檔案已成功下載並更新資料庫記錄");
                }
                else
                {
                    Console.WriteLine("未有資料被更新");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"處理檔案錯誤: {ex.Message}");
            }

            return ResultHelper.Success(result.data, L["SaveSuccessMsg"]);
        }

        /// <summary>將字串截斷至指定長度</summary>
        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || maxLength <= 0) return value ?? "";
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        /// <summary>
        /// 解析 Excel 入帳清單並寫入
        /// </summary>
        private async Task SaveCashCarryDetailByFile(Guid id, byte[] fileContent, string userId, string company)
        {
            var cashFile = await _CashFileRepository.GetAsync(id);
            if (cashFile == null || string.IsNullOrWhiteSpace(cashFile.rno))
            {
                _logger.LogWarning($"CashFile Id={id} 不存在或 rno 為空");
                return;
            }
            string rno = cashFile.rno;

            IWorkbook workbook;
            using (var ms = new MemoryStream(fileContent))
            {
                bool isXls = fileContent.Length >= 2 && fileContent[0] == 0xD0 && fileContent[1] == 0xCF;
                workbook = isXls ? new HSSFWorkbook(ms) : new XSSFWorkbook(ms);
            }
            var sheet = workbook?.GetSheetAt(0);
            if (sheet == null || sheet.LastRowNum < 1)
            {
                _logger.LogWarning($"Excel 檔案無有效資料列");
                return;
            }
            // 查詢公司別資料
            BDCompanyCategory companyInfo = await _bDCompanyCategoryRepository.QueryTimeZoneByCompany(company).ContinueWith(t => t.Result.FirstOrDefault());

            const int colSeq = 0, colDocumentDate = 1, colPTDate = 2, colCompanyCode = 3, colCurrencykey = 4, colExchangeRate = 5, colReference = 6, colDocumentHeaderText = 7, colDocumentType = 8, colPostingKey = 9, colAccountNumber = 10, colSpecialGL = 11, colAmountDoc = 12, colAmountLocal = 13, colPaymentTerm = 14, colPaymentMethod = 15, colBaselinedate = 16, colTaxcode = 17, colTaxBaseAmount = 18, colLCBaseAmount = 19, colWHTaxType = 20, colWHTaxCode = 21, colWHTaxBase = 22, colWHTaxAmount = 23, colCostCenter = 24, colOrder = 25, colLineText = 26, colAssignmentNumber = 27, colProfitCenter = 28, colPartnerProfitCenter = 29, colCustomerCode = 30, colPlant = 31, colBusinessType = 32, colEndcustomer = 33, colMaterialDivision = 34, colSalesDivision = 35, colReference1 = 36, colReference2 = 37, colReference3 = 38, colUNIFYCODE = 39, colCERTIFICATE = 40;

            // 依 Reference 分組
            var rowsByRef = new Dictionary<string, List<IRow>>();
            for (int r = 1; r <= sheet.LastRowNum; r++)
            {
                var row = sheet.GetRow(r);
                if (row == null) continue;
                var firstCell = row.GetCell(colSeq);
                if (firstCell == null || string.IsNullOrWhiteSpace(ExcelHelper.GetCellStringValue(firstCell))) continue;
                string refVal = ExcelHelper.GetCellStringValue(row.GetCell(colReference))?.Trim();
                if (string.IsNullOrEmpty(refVal)) refVal = $"ROW{r}";
                refVal = Truncate(refVal, 50);
                if (!rowsByRef.ContainsKey(refVal)) rowsByRef[refVal] = new List<IRow>();
                rowsByRef[refVal].Add(row);
            }

            if (!rowsByRef.Any())
            {
                _logger.LogWarning($"Excel 無有效資料列");
                return;
            }

            string carryNo = await _AutoNoRepository.CreateAccountNo();
            var now = DateTime.Now;
            int headSeq = 1;

            // 依 Ref 分組：每組一個 CashCarryHead、多筆 CashCarryDetail
            foreach (var kv in rowsByRef)
            {
                string refKey = kv.Key;
                var detailRows = kv.Value;
                var firstRow = detailRows[0];
                DateTime? docDate = ExcelHelper.ParseCellToDateTime(firstRow.GetCell(colDocumentDate));
                DateTime? ptDate = ExcelHelper.ParseCellToDateTime(firstRow.GetCell(colPTDate));
                DateTime? baseLineDate = ExcelHelper.ParseCellToDateTime(firstRow.GetCell(colBaselinedate));
                decimal rate = ExcelHelper.ParseCellToDecimal(firstRow.GetCell(colExchangeRate), 1m);
                string companySap = ExcelHelper.GetCellStringValue(firstRow.GetCell(colCompanyCode))?.Trim() ?? "";
                string doctyp = ExcelHelper.GetCellStringValue(firstRow.GetCell(colDocumentType))?.Trim() ?? "KR";

                var carryHead = new CashCarryhead();
                carryHead.SetId(Guid.NewGuid());
                carryHead.CarryNo = carryNo;
                carryHead.Seq = headSeq;
                carryHead.PostDate = ptDate;
                carryHead.CompanyCode = company;
                carryHead.CompanySap = companySap;
                carryHead.company = company;
                carryHead.Reference = refKey;
                carryHead.Doctyp = doctyp;
                carryHead.DocDate = docDate ?? ptDate ?? now;
                carryHead.BaseCurr = Truncate(ExcelHelper.GetCellStringValue(firstRow.GetCell(colCurrencykey))?.Trim() ?? "", 20);
                carryHead.Rate = rate;
                carryHead.Rno = rno;
                carryHead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString();
                carryHead.Stat = "Y";
                carryHead.cdate = now;
                carryHead.cuser = userId;
                carryHead.mdate = now;
                carryHead.muser = userId;
                carryHead.isdeleted = false;
                Guid headId = carryHead.Id;
                int item = 1;
                int insertedDetailCount = 0;

                foreach (var row in detailRows)
                {
                    decimal actamt1 = ExcelHelper.ParseCellToDecimal(row.GetCell(colAmountDoc), 0m);
                    decimal actamt2 = ExcelHelper.ParseCellToDecimal(row.GetCell(colAmountLocal), 0m);
                    decimal? taxAmt1 = ExcelHelper.ParseCellToNullableDecimal(row.GetCell(colTaxBaseAmount));
                    decimal? taxAmt2 = ExcelHelper.ParseCellToNullableDecimal(row.GetCell(colLCBaseAmount));
                    // Amount1, Amount2, TaxAmt1, TaxAmt2 皆為 0 則不匯入此筆明細
                    if (actamt1 == 0m && actamt2 == 0m && (taxAmt1 ?? 0m) == 0m && (taxAmt2 ?? 0m) == 0m)
                        continue;

                    int seq = (int)ExcelHelper.ParseCellToDecimal(row.GetCell(colSeq), item);
                    DateTime? rowDocDate = ExcelHelper.ParseCellToDateTime(row.GetCell(colDocumentDate));
                    DateTime? rowPTDate = ExcelHelper.ParseCellToDateTime(row.GetCell(colPTDate));
                    DateTime? rowBaseLine = ExcelHelper.ParseCellToDateTime(row.GetCell(colBaselinedate));
                    decimal rowRate = ExcelHelper.ParseCellToDecimal(row.GetCell(colExchangeRate), 1m);

                    var detail = new CashCarrydetail();
                    detail.SetId(Guid.NewGuid());
                    detail.CarryNo = carryNo;
                    detail.CarryItem = 0;
                    detail.CashCarryHeadID = headId;
                    detail.seq = headSeq;
                    detail.item = item++;
                    detail.docdate = rowDocDate ?? rowPTDate;
                    detail.postdate = rowPTDate;
                    detail.company = company;
                    detail.companysap = Truncate(companySap, 20);
                    detail.basecurr = companyInfo?.BaseCurrency ?? "";
                    detail.rate = rowRate;
                    detail.@ref = refKey;
                    detail.DocHead = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colDocumentHeaderText))?.Trim(), 20);
                    detail.DocTyp = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colDocumentType))?.Trim() ?? "KR", 20);
                    detail.PostKey = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colPostingKey))?.Trim() ?? "40", 20);
                    detail.AcctCode = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colAccountNumber))?.Trim(), 20);
                    detail.SpecGl = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colSpecialGL))?.Trim(), 20);
                    detail.Actamt1 = actamt1;
                    detail.Actamt2 = actamt2;
                    detail.PayTerm = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colPaymentTerm))?.Trim(), 20);
                    detail.PayTyp = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colPaymentMethod))?.Trim() ?? "T", 20);
                    detail.BasLinDate = rowBaseLine ?? rowPTDate;
                    detail.TxtCode = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colTaxcode))?.Trim(), 20);
                    detail.TaxAmt1 = taxAmt1;
                    detail.TaxAmt2 = taxAmt2;
                    detail.WTaxTyp = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colWHTaxType))?.Trim(), 20);
                    detail.WTaxCode = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colWHTaxCode))?.Trim(), 20);
                    detail.WTaxAmt1 = ExcelHelper.ParseCellToNullableDecimal(row.GetCell(colWHTaxBase));
                    detail.wtaxamt2 = ExcelHelper.ParseCellToNullableDecimal(row.GetCell(colWHTaxAmount));
                    detail.costcenter = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colCostCenter))?.Trim(), 20);
                    detail.order = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colOrder))?.Trim(), 20);
                    detail.linetext = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colLineText))?.Trim() ?? "", 500);
                    detail.asinmnt = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colAssignmentNumber))?.Trim(), 50);
                    detail.proficenter1 = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colProfitCenter))?.Trim(), 20);
                    detail.proficenter2 = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colPartnerProfitCenter))?.Trim(), 20);
                    detail.custercode = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colCustomerCode))?.Trim(), 20);
                    detail.plant = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colPlant))?.Trim(), 20);
                    detail.busityp = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colBusinessType))?.Trim(), 20);
                    detail.ecuster = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colEndcustomer))?.Trim(), 20);
                    detail.mtrldiv = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colMaterialDivision))?.Trim(), 20);
                    detail.salsdiv = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colSalesDivision))?.Trim(), 20);
                    detail.ref1 = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colReference1))?.Trim() ?? "", 20);
                    detail.ref2 = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colReference2))?.Trim(), 50);
                    detail.ref3 = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colReference3))?.Trim(), 50);
                    detail.formcode = ERSConsts.FormCode.CASH_5.ToString();
                    detail.unifycode = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colUNIFYCODE))?.Trim(), 50);
                    detail.certificate = Truncate(ExcelHelper.GetCellStringValue(row.GetCell(colCERTIFICATE))?.Trim(), 50);
                    detail.rno = Truncate(rno, 20);
                    detail.stat = "Y";
                    detail.cdate = now;
                    detail.cuser = userId;
                    detail.mdate = now;
                    detail.muser = userId;
                    detail.isdeleted = false;
                    await _CashCarrydetailRepository.InsertAsync(detail, autoSave: true);
                    insertedDetailCount++;
                }
                // 僅在有匯入至少一筆明細時才新增 Head
                if (insertedDetailCount > 0)
                {
                    await _CashCarryheadRepository.InsertAsync(carryHead, autoSave: true);
                    headSeq++;
                }
            }
            // Excel 明細都寫入後：非 31 依 pretaxamount 配 CarryItem、同 ref 未對應者用最大 CarryItem；若同 ref 全非 31 仍全為 0 再補未用過的 seq
            await SyncImportedCarryItemsBy31AmountAsync(rno, carryNo);
        }

        /// <summary>
        /// Excel 匯入後：處理 postkey 非 31 的入帳明細。
        /// 入帳明細 Actamt1 比對同 ref 之 cash_detail.pretaxamount
        /// 對 CarryItem 對應 cash_detail.seq；同一筆明細 seq 不重複
        /// 非 31 行對應不到，則該行 CarryItem 改為同 ref 下目前已出現之 CarryItem 最大值（含已配對行）
        /// 最後若同 ref 下全部非 31 仍皆為 0，再依序補上整張單尚未使用過的 cash_detail.seq，避免整組傳票完全對不到明細
        /// postkey 31 行不變更 CarryItem 固定為 0
        /// </summary>
        private async Task SyncImportedCarryItemsBy31AmountAsync(string rno, string carryNo)
        {
            if (string.IsNullOrWhiteSpace(rno) || string.IsNullOrWhiteSpace(carryNo))
            {
                return;
            }

            List<CashDetail> cashDetails = await _CashDetailRepository.GetCashDetailsByNo(rno);
            List<CashCarrydetail> importedCarryDetails = await _CashCarrydetailRepository.GetListByCarryNo(carryNo);
            if (cashDetails == null || importedCarryDetails == null || !cashDetails.Any() || !importedCarryDetails.Any())
            {
                return;
            }

            static string NormalizeRef(string value) => (value ?? string.Empty).Trim().ToUpperInvariant();
            static decimal NormalizeAmount(decimal? value) => Math.Round(value ?? 0m, 2, MidpointRounding.AwayFromZero);

            string creditPostKey = ERSConsts.SAPPostingKeyEnum.Credit.ToValue();
            // 一筆 cash_detail.seq 配給一行入帳明細避免重複
            var usedDetailSeq = new HashSet<int>();

            var detailsToUpdate = new List<CashCarrydetail>();
            foreach (var refGroup in importedCarryDetails
                .Where(d => !string.IsNullOrWhiteSpace(d.@ref))
                .GroupBy(d => NormalizeRef(d.@ref)))
            {
                List<CashCarrydetail> non31Lines = refGroup
                    .Where(d => !string.Equals((d.PostKey ?? string.Empty).Trim(), creditPostKey, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(d => d.item)
                    .ToList();
                if (!non31Lines.Any())
                {
                    continue;
                }

                // 同 ref cash_detail.Reference 的明細比對 pretaxamount
                List<CashDetail> detailsForRef = cashDetails
                    .Where(d => !d.isdeleted && NormalizeRef(d.invoice) == refGroup.Key)
                    .OrderBy(d => d.seq)
                    .ToList();

                foreach (CashCarrydetail carryLine in non31Lines)
                {
                    decimal carryAmt = NormalizeAmount(carryLine.Actamt1);
                    CashDetail matched = detailsForRef.FirstOrDefault(d =>
                        NormalizeAmount(d.pretaxamount) == carryAmt
                        && !usedDetailSeq.Contains(d.seq));
                    if (matched == null)
                    {
                        continue;
                    }

                    if (carryLine.CarryItem != matched.seq)
                    {
                        carryLine.CarryItem = matched.seq;
                        detailsToUpdate.Add(carryLine);
                    }

                    usedDetailSeq.Add(matched.seq);
                }

                // 同 ref 下仍為 0：CarryItem 改為該 ref 群組內目前最大的 CarryItem
                int maxCarryInRef = refGroup.Max(d => d.CarryItem);
                if (maxCarryInRef <= 0)
                {
                    continue;
                }

                foreach (CashCarrydetail carryLine in non31Lines.Where(d => d.CarryItem == 0))
                {
                    if (carryLine.CarryItem == maxCarryInRef)
                    {
                        continue;
                    }

                    carryLine.CarryItem = maxCarryInRef;
                    detailsToUpdate.Add(carryLine);
                }
            }

            // 最後查：同 ref 非 31 的 CarryItem 為 0，補上未用 cash_detail.seq
            var unusedSeqQueue = new Queue<int>(
                cashDetails
                    .Where(d => !d.isdeleted && !usedDetailSeq.Contains(d.seq))
                    .OrderBy(d => d.seq)
                    .Select(d => d.seq));
            foreach (var refGroup in importedCarryDetails
                .Where(d => !string.IsNullOrWhiteSpace(d.@ref))
                .GroupBy(d => NormalizeRef(d.@ref)))
            {
                List<CashCarrydetail> non31Lines = refGroup
                    .Where(d => !string.Equals((d.PostKey ?? string.Empty).Trim(), creditPostKey, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(d => d.item)
                    .ToList();
                if (!non31Lines.Any() || non31Lines.Any(d => d.CarryItem != 0))
                {
                    continue;
                }

                foreach (CashCarrydetail carryLine in non31Lines)
                {
                    if (unusedSeqQueue.Count == 0)
                    {
                        break;
                    }

                    int seq = unusedSeqQueue.Dequeue();
                    carryLine.CarryItem = seq;
                    usedDetailSeq.Add(seq);
                    detailsToUpdate.Add(carryLine);
                }
            }

            if (detailsToUpdate.Any())
            {
                // 同一筆入帳明細可能先金額配對再 fallback，避免重複送進 UpdateMany
                detailsToUpdate = detailsToUpdate
                    .GroupBy(d => d.Id)
                    .Select(g => g.First())
                    .ToList();
                await _CashCarrydetailRepository.UpdateManyAsync(detailsToUpdate, autoSave: true);
            }
        }

        /// <summary>
        /// CashCarrydetail 欄位長度限制定義
        /// </summary>
        private record FieldLengthLimit(int MaxLength, string DisplayName);

        private static readonly Dictionary<string, FieldLengthLimit> CashCarrydetailFieldLengthLimits = new Dictionary<string, FieldLengthLimit>
        {
            { "item",         new FieldLengthLimit(3,  "Item") },
            { "ref",         new FieldLengthLimit(16,  "Reference") },
            { "PostKey",      new FieldLengthLimit(2,  "Posting Key") },
            { "AcctCode",     new FieldLengthLimit(10, "Account Number") },
            { "SpecGl",       new FieldLengthLimit(1,  "Special GL Indicator") },
            { "Actamt1",      new FieldLengthLimit(13, "Amount in Document Currency") },
            { "Actamt2",      new FieldLengthLimit(13, "Amount in Local Currency") },
            { "PayTerm",      new FieldLengthLimit(4,  "Payment Term") },
            { "PayTyp",       new FieldLengthLimit(1,  "Payment Method") },
            { "BasLinDate",   new FieldLengthLimit(29, "Base Line Date") },
            { "TxtCode",      new FieldLengthLimit(2,  "Tax Code") },
            { "TaxAmt1",      new FieldLengthLimit(13, "Tax Base Amount") },
            { "TaxAmt2",      new FieldLengthLimit(13, "LC Tax Base Amount") },
            { "WTaxTyp",      new FieldLengthLimit(2,  "WTaxTyp") },
            { "WTaxCode",     new FieldLengthLimit(2,  "WTaxCode") },
            { "WTaxAmt1",     new FieldLengthLimit(15, "WTaxAmt1") },
            { "wtaxamt2",     new FieldLengthLimit(15, "wtaxamt2") },
            { "costcenter",   new FieldLengthLimit(10, "Cost Center") },
            { "order",        new FieldLengthLimit(12, "Order") },
            { "linetext",     new FieldLengthLimit(50, "Line Text") },
            { "asinmnt",      new FieldLengthLimit(18, "Assignment Number") },
            { "proficenter1", new FieldLengthLimit(10, "proficenter1") },
            { "proficenter2", new FieldLengthLimit(10, "proficenter2") },
            { "custercode",   new FieldLengthLimit(10, "custercode") },
            { "plant",        new FieldLengthLimit(4,  "plant") },
            { "busityp",      new FieldLengthLimit(6,  "busityp") },
            { "ecuster",      new FieldLengthLimit(10, "ecuster") },
            { "mtrldiv",      new FieldLengthLimit(2,  "mtrldiv") },
            { "salsdiv",      new FieldLengthLimit(2,  "salsdiv") },
            { "ref1",         new FieldLengthLimit(12, "Reference 1") },
            { "ref2",         new FieldLengthLimit(12, "Reference 2") },
            { "ref3",         new FieldLengthLimit(20, "Reference 3") },
            { "unifycode",    new FieldLengthLimit(8,  "Unify Code") },
            { "certificate",  new FieldLengthLimit(1,  "Certificate") }
        };

        /// <summary>
        /// 入帳日期更新後，依 <see cref="CashCarryhead.PostDate"/> 所屬月份重查匯率；
        /// 與既有 rate 不同則更新 head／detail 並重算本位幣金額（TW／VN）。
        /// </summary>
        private async Task RefreshCarryExchangeRatesByPostingDateAsync(
            CashCarryhead carryHead,
            List<CashCarrydetail> details,
            CashHead cashHead,
            BDCompanyCategory company)
        {
            if (carryHead == null || details == null || details.Count == 0 || cashHead == null || company == null)
                return;

            if (!carryHead.PostDate.HasValue)
                return;

            DateTime rateDate = carryHead.PostDate.Value;

            string area = company.Area ?? string.Empty;
            bool isTw = string.Equals(area, "TW", StringComparison.OrdinalIgnoreCase);
            bool isVn = string.Equals(area, "VN", StringComparison.OrdinalIgnoreCase);
            if (!isTw && !isVn)
                return;

            bool isCash5 = string.Equals(cashHead.formcode, ERSConsts.FormCode.CASH_5.ToString(), StringComparison.OrdinalIgnoreCase);

            List<CashCarrydetail> linesForHead = details.OrderBy(d => d.item).ToList();
            CashCarrydetail firstLine = linesForHead[0];
            string docCurr = carryHead.BaseCurr;
            if (string.IsNullOrWhiteSpace(docCurr) || string.IsNullOrWhiteSpace(firstLine.basecurr))
                return;

            var (actualRate, rawRate, _) = await _currencyDomainService.queryRate3(docCurr, firstLine.basecurr, rateDate);
            if (CashCarrySapRateEquals(firstLine.rate, rawRate))
                return;

            int amountDecimals = (isTw || isVn) && isCash5 && IsNtdOrVndCurrency(firstLine.basecurr) ? 0 : 2;

            carryHead.Rate = rawRate;
            foreach (CashCarrydetail line in linesForHead)
            {
                line.rate = rawRate;
                line.Actamt2 = Math.Round(line.Actamt1 * actualRate, amountDecimals, MidpointRounding.AwayFromZero);
                line.TaxAmt2 = line.TaxAmt1.HasValue
                    ? Math.Round(line.TaxAmt1.Value * actualRate, amountDecimals, MidpointRounding.AwayFromZero)
                    : (decimal?)null;
                line.wtaxamt2 = line.WTaxAmt1.HasValue
                    ? Math.Round(line.WTaxAmt1.Value * actualRate, amountDecimals, MidpointRounding.AwayFromZero)
                    : (decimal?)null;
            }
        }

        /// <summary>本位幣為 NTD（台幣）或 VND 時需整數金額。</summary>
        private static bool IsNtdOrVndCurrency(string basecurr)
        {
            if (string.IsNullOrWhiteSpace(basecurr))
                return false;
            string c = basecurr.Trim().ToUpperInvariant();
            return c == "NTD" || c == "VND";
        }

        /// <summary>比對 SAP 入庫之 raw 匯率</summary>
        private static bool CashCarrySapRateEquals(decimal stored, decimal computed) =>
            Math.Round(stored, 5) == Math.Round(computed, 5);

        /// <summary>
        /// 拋送錯誤 LOG 寄信 IT 聯絡窗口
        /// </summary>
        private async Task LogAndHandleExceptionAsync(string rno, Exception ex)
        {
            // 记录日志
            _logger.LogError(ex, $"Processing failed for RNO: {rno}");

            CashHead cashhead = await _CashHeadRepository.GetByNo(rno);
            string company = cashhead != null ? cashhead.company : "ALL";
            // 获取接收邮件的收件人
            var mailTo = await _appConfigRepository.GetReplaceMailBySite("IT")
                          ?? await _bDContactWindowRepository.QueryEmailByCompany(company);

            if (mailTo != null && mailTo.Any())
            {
                var primaryRecipient = mailTo.First();
                var ccRecipients = string.Join(";", mailTo.Skip(1));

                // 发送错误邮件
                _EmailHelper.SendEmail($"SendToSap Failed for {rno}", primaryRecipient, ccRecipients, ex.ToString());
            }
        }

    }
}

