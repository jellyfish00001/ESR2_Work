using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArAccountReport;
using ERS.DTO.ArFinancePendingAccount;
using ERS.DTO.ArPayment;
using ERS.DTO.BDCompanyCategory;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using NPOI.XSSF.UserModel;
using Volo.Abp.Domain.Repositories;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款入賬清單明細報表
    /// </summary>
    public class ArAccountReportDomainService : CommonDomainService, IArAccountReportDomainService
    {
        private static readonly List<string> ManageRoles = new List<string>
        {
            ERSConsts.UserRole.Admin.ToString(),
            ERSConsts.UserRole.AR_Finance.ToString(),
            ERSConsts.UserRole.AR_FinanceAdmin.ToString()
        };

        private readonly IArApprovalFlowRepository _arApprovalFlowRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IRepository<ArCashCarryhead, Guid> _arCashCarryheadRepository;
        private readonly IRepository<ArCashCarrydetail, Guid> _arCashCarrydetailRepository;
        private readonly IRepository<ArSysPaymentType, Guid> _paymentTypeRepository;
        private readonly IArApproverRepository _arApproverRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IAuthDomainService _authDomainService;
        private readonly IAuthUserRoleRepository _authUserRoleRepository;
        private readonly IBDCompanyCategoryDomainService _companyCategoryService;

        /// <summary>
        /// 建構入賬清單明細報表 DomainService
        /// </summary>
        public ArAccountReportDomainService(
            IArApprovalFlowRepository arApprovalFlowRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IRepository<ArCashCarryhead, Guid> arCashCarryheadRepository,
            IRepository<ArCashCarrydetail, Guid> arCashCarrydetailRepository,
            IRepository<ArSysPaymentType, Guid> paymentTypeRepository,
            IArApproverRepository arApproverRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IAuthDomainService authDomainService,
            IAuthUserRoleRepository authUserRoleRepository,
            IBDCompanyCategoryDomainService companyCategoryService)
        {
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _arCashCarryheadRepository = arCashCarryheadRepository;
            _arCashCarrydetailRepository = arCashCarrydetailRepository;
            _paymentTypeRepository = paymentTypeRepository;
            _arApproverRepository = arApproverRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _authDomainService = authDomainService;
            _authUserRoleRepository = authUserRoleRepository;
            _companyCategoryService = companyCategoryService;
        }

        /// <summary>
        /// 入賬清單分頁查詢
        /// </summary>
        public async Task<Result<List<ArAccountReportListDto>>> QueryList(
            Request<ArAccountReportQueryDto> request, string userId)
        {
            Result<List<ArAccountReportListDto>> result = new Result<List<ArAccountReportListDto>>();
            try
            {
                // 篩選跨 carry／payment／flow，先組全量再記憶體分頁
                List<ArAccountReportListDto> all = await BuildListAsync(request?.data, userId);
                int total = all.Count;
                int pageIndex = request?.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request?.pageSize > 0 ? request.pageSize : 10;
                List<ArAccountReportListDto> page = all
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                return ResultHelper.Success(page, "Success", total);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 登入者有權限公司別
        /// </summary>
        public async Task<Result<List<string>>> GetAuthorizedCompanies(string userId)
        {
            Result<List<string>> result = new Result<List<string>>();
            try
            {
                List<string> companies = await ResolveAuthorizedCompaniesAsync(userId);
                return ResultHelper.Success(companies, "Success", companies.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        public async Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes()
        {
            Result<List<ArPaymentPendingOptionDto>> result = new Result<List<ArPaymentPendingOptionDto>>();
            try
            {
                List<ArSysPaymentType> types = (await _paymentTypeRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(x => !x.isdeleted)
                    .OrderBy(x => x.payment_type_code)
                    .ToList();
                List<ArPaymentPendingOptionDto> options = types.Select(t => new ArPaymentPendingOptionDto
                {
                    code = t.payment_type_code,
                    name = ResolveTypeName(t)
                }).ToList();
                return ResultHelper.Success(options, "Success", options.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 入賬明細查詢
        /// </summary>
        public async Task<Result<List<ArFinancePendingAccountDetailDto>>> QueryDetail(
            string rno, string carryNo, string userId)
        {
            Result<List<ArFinancePendingAccountDetailDto>> result =
                new Result<List<ArFinancePendingAccountDetailDto>>();
            try
            {
                if (string.IsNullOrWhiteSpace(carryNo) && string.IsNullOrWhiteSpace(rno))
                {
                    return ResultHelper.Error(result, "carryNo or rno is required");
                }

                // 無權限公司則回空列，避免把其他公司明細帶出
                List<string> authorized = await ResolveAuthorizedCompaniesAsync(userId);
                if (authorized.Count == 0)
                {
                    return ResultHelper.Success(new List<ArFinancePendingAccountDetailDto>(), "Success", 0);
                }

                HashSet<string> allowedCompanies = new HashSet<string>(authorized, StringComparer.OrdinalIgnoreCase);

                IQueryable<ArCashCarrydetail> query = (await _arCashCarrydetailRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(d => !d.isdeleted);

                // 有 carryNo 以清單為準；否則用 rno 撈該單全部明細
                if (!string.IsNullOrWhiteSpace(carryNo))
                {
                    string carryNoValue = carryNo.Trim();
                    query = query.Where(d => d.CarryNo == carryNoValue);
                }
                else
                {
                    string rnoValue = rno.Trim();
                    query = query.Where(d => d.Rno == rnoValue);
                }

                List<ArCashCarrydetail> details = query
                    .OrderBy(d => d.CarryNo)
                    .ThenBy(d => d.Seq)
                    .ThenBy(d => d.Item)
                    .ToList();

                // 以 head.company 再過濾一次權限
                HashSet<string> carryNos = details
                    .Select(d => d.CarryNo)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                List<ArCashCarryhead> heads = carryNos.Count == 0
                    ? new List<ArCashCarryhead>()
                    : (await _arCashCarryheadRepository.WithDetailsAsync())
                        .AsNoTracking()
                        .Where(c => !c.isdeleted && carryNos.Contains(c.CarryNo))
                        .ToList();
                HashSet<string> allowedCarry = heads
                    .Where(c => allowedCompanies.Contains(c.company))
                    .Select(c => c.CarryNo)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                List<ArFinancePendingAccountDetailDto> rows = details
                    .Where(d => allowedCarry.Contains(d.CarryNo))
                    .Select(MapDetail)
                    .ToList();
                return ResultHelper.Success(rows, "Success", rows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 下載入賬清單 Excel
        /// </summary>
        public async Task<XSSFWorkbook> Download(
            Request<ArAccountReportQueryDto> request, string userId, string allPage)
        {
            Request<ArAccountReportQueryDto> downloadRequest = request ?? new Request<ArAccountReportQueryDto>();
            bool downloadAll = string.Equals(allPage, "Y", StringComparison.OrdinalIgnoreCase);
            // Y＝同一篩選條件全量；否則沿用目前分頁
            if (downloadAll)
            {
                downloadRequest.pageIndex = 1;
                downloadRequest.pageSize = int.MaxValue;
            }
            else
            {
                if (downloadRequest.pageIndex <= 0)
                {
                    downloadRequest.pageIndex = 1;
                }

                if (downloadRequest.pageSize <= 0)
                {
                    downloadRequest.pageSize = 10;
                }
            }

            Result<List<ArAccountReportListDto>> queryResult = await QueryList(downloadRequest, userId);
            // 表頭走 i18n，資料列對齊畫面 14 個可匯出欄（不含展開／操作）
            List<string> headers = new List<string>
            {
                L["rno"],
                L["ar-account-report.form-type"],
                L["ar-account-report.payment-subject"],
                L["applicant-emplid"],
                L["applicant-name"],
                L["CarryDetail-Reference"],
                L["Report-docno"],
                L["ar-account-report.post-status"],
                L["ar-account-report.form-status"],
                L["ar-account-report.acctant"],
                L["ar-account-report.sign-time"],
                L["ar-account-report.company"],
                L["ar-account-report.amount"],
                L["currency"]
            };

            List<ArAccountReportListDto> source = queryResult?.data ?? new List<ArAccountReportListDto>();
            List<object[]> rows = new List<object[]>();
            foreach (ArAccountReportListDto item in source)
            {
                string signTimeText = string.Empty;
                if (item.signTime.HasValue)
                {
                    signTimeText = item.signTime.Value.ToString("yyyy-MM-dd HH:mm");
                }

                rows.Add(new object[]
                {
                    item.rno ?? "",
                    item.formType ?? "",
                    item.paymentSubject ?? "",
                    item.applicantEmplid ?? "",
                    item.applicantName ?? "",
                    item.reference ?? "",
                    item.docNo ?? "",
                    item.postStatus ?? "",
                    item.formStatus ?? "",
                    item.acctant ?? "",
                    signTimeText,
                    item.company ?? "",
                    item.amount,
                    item.baseCurr ?? ""
                });
            }

            return NPOIHelper.CreateWorkbook(headers, rows);
        }

        /// <summary>
        /// 發起 Reverse（Posted → Reversing + Reverse Review）
        /// </summary>
        public async Task<Result<string>> Reverse(string carryNo, string reverseReason, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (string.IsNullOrWhiteSpace(carryNo))
                {
                    return ResultHelper.Error(result, "carryNo is required");
                }

                string reason = reverseReason?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(reason))
                {
                    return ResultHelper.Error(result, L["ar-account-report.reverse-reason-required"]);
                }

                string carryNoValue = carryNo.Trim();
                ArCashCarryhead carry = (await _arCashCarryheadRepository.WithDetailsAsync())
                    .FirstOrDefault(c => !c.isdeleted && c.CarryNo == carryNoValue);
                if (carry == null)
                {
                    return ResultHelper.Error(result, "Carry record not found");
                }

                // 僅 Posted 且入賬會計＝登入者可發起
                if (!string.Equals(
                    carry.PostStatus,
                    ERSConsts.CashCarryDetailStatusEnum.Posted.ToString(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return ResultHelper.Error(result, "Only Posted records can reverse");
                }

                string acctantEmplid = ExtractEmplid(carry.Acctant);
                if (!string.Equals(acctantEmplid, userId, StringComparison.OrdinalIgnoreCase))
                {
                    return ResultHelper.Error(result, "Only the posting accountant can reverse");
                }

                // 簽核人來自 ar_approver Reverse Review；無人則請先維護主檔
                string reverseReview = ERSConsts.FinanceSignType.ReverseReview.ToValue();
                List<ArApprover> signers = await _arApproverRepository.GetByCompanyAndStepNames(
                    carry.company,
                    new[] { reverseReview });
                List<ArApprover> validSigners = signers
                    .Where(a => !string.IsNullOrWhiteSpace(a.approver_emplid))
                    .GroupBy(a => a.approver_emplid.Trim(), StringComparer.OrdinalIgnoreCase)
                    .Select(g => g.First())
                    .ToList();
                if (validSigners.Count == 0)
                {
                    return ResultHelper.Error(result, L["NeedMaintainSigner"]);
                }

                // 已有 pending Reverse Review 不重插關卡，仍把狀態改 Reversing
                string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
                List<ArApprovalFlow> existingFlows = await _arApprovalFlowRepository.GetByRno(carry.Rno);
                bool hasPendingReverse = existingFlows.Any(f =>
                    !f.isdeleted
                    && f.stepname == reverseReview
                    && f.status == pendingStatus);
                if (!hasPendingReverse)
                {
                    await InsertReverseReviewFlow(carry, validSigners, reason, userId, existingFlows);
                }

                DateTime now = DateTime.Now;
                carry.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Reversing.ToString();
                carry.muser = userId;
                carry.mdate = now;
                await _arCashCarryheadRepository.UpdateAsync(carry, true);

                return ResultHelper.Success(carry.DocNo ?? string.Empty, "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 更新 Reverse 傳票號（ApprovedReversed → Reversed）
        /// </summary>
        public async Task<Result<string>> UpdateReverseDocNo(string carryNo, string docNo, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (string.IsNullOrWhiteSpace(carryNo))
                {
                    return ResultHelper.Error(result, "carryNo is required");
                }

                string reverseDocNo = docNo?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(reverseDocNo))
                {
                    return ResultHelper.Error(result, L["ar-account-report.docno-required"]);
                }

                string carryNoValue = carryNo.Trim();
                ArCashCarryhead carry = (await _arCashCarryheadRepository.WithDetailsAsync())
                    .FirstOrDefault(c => !c.isdeleted && c.CarryNo == carryNoValue);
                if (carry == null)
                {
                    return ResultHelper.Error(result, "Carry record not found");
                }

                // 僅 ApprovedReversed 且入賬會計＝登入者可改 Reverse 傳票號
                if (!string.Equals(
                    carry.PostStatus,
                    ERSConsts.CashCarryDetailStatusEnum.ApprovedReversed.ToString(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return ResultHelper.Error(result, "Only ApprovedReversed records can update voucher no");
                }

                string acctantEmplid = ExtractEmplid(carry.Acctant);
                if (!string.Equals(acctantEmplid, userId, StringComparison.OrdinalIgnoreCase))
                {
                    return ResultHelper.Error(result, "Only the posting accountant can update voucher no");
                }

                // 寫 ReverseDocNo、狀態改 Reversed；不改 payment head.status
                DateTime now = DateTime.Now;
                carry.ReverseDocNo = reverseDocNo;
                carry.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString();
                carry.muser = userId;
                carry.mdate = now;
                await _arCashCarryheadRepository.UpdateAsync(carry, true);

                return ResultHelper.Success(reverseDocNo, "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 組裝入賬清單（含篩選與權限公司）
        /// </summary>
        private async Task<List<ArAccountReportListDto>> BuildListAsync(
            ArAccountReportQueryDto query, string userId)
        {
            List<string> authorized = await ResolveAuthorizedCompaniesAsync(userId);
            if (authorized.Count == 0)
            {
                return new List<ArAccountReportListDto>();
            }

            // 未選公司＝權限內全部；有選則須落在權限內
            HashSet<string> companySet = new HashSet<string>(authorized, StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(query?.company))
            {
                string selected = query.company.Trim();
                if (!companySet.Contains(selected))
                {
                    return new List<ArAccountReportListDto>();
                }

                companySet = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { selected };
            }

            List<ArCashCarryhead> carryHeads = (await _arCashCarryheadRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(c => !c.isdeleted && companySet.Contains(c.company))
                .ToList();

            if (carryHeads.Count == 0)
            {
                return new List<ArAccountReportListDto>();
            }

            // 先用 head 欄位篩：單號／入賬會計／入賬日／入賬狀態
            if (!string.IsNullOrWhiteSpace(query?.rno))
            {
                string rnoKey = query.rno.Trim().ToUpperInvariant();
                carryHeads = carryHeads
                    .Where(c => !string.IsNullOrEmpty(c.Rno) && c.Rno.ToUpperInvariant().Contains(rnoKey))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.acctant))
            {
                string acctant = query.acctant.Trim();
                carryHeads = carryHeads
                    .Where(c => string.Equals(ExtractEmplid(c.Acctant), acctant, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (query?.startDate != null)
            {
                DateTime start = query.startDate.Value.Date;
                carryHeads = carryHeads
                    .Where(c => c.PostDate != null && c.PostDate.Value.Date >= start)
                    .ToList();
            }

            if (query?.endDate != null)
            {
                DateTime end = query.endDate.Value.Date;
                carryHeads = carryHeads
                    .Where(c => c.PostDate != null && c.PostDate.Value.Date <= end)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.postStatus))
            {
                string statusFilter = query.postStatus.Trim();
                carryHeads = carryHeads
                    .Where(c => string.Equals(c.PostStatus, statusFilter, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (carryHeads.Count == 0)
            {
                return new List<ArAccountReportListDto>();
            }

            List<string> carryNos = carryHeads.Select(c => c.CarryNo).Distinct().ToList();
            List<ArCashCarrydetail> details = (await _arCashCarrydetailRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(d => !d.isdeleted && carryNos.Contains(d.CarryNo))
                .ToList();

            // 傳票號：head.DocNo 或任一明細 docno 模糊命中即保留該清單
            if (!string.IsNullOrWhiteSpace(query?.docNo))
            {
                string docKey = query.docNo.Trim().ToUpperInvariant();
                HashSet<string> matchedCarryNos = details
                    .Where(d => !string.IsNullOrEmpty(d.DocNo) && d.DocNo.ToUpperInvariant().Contains(docKey))
                    .Select(d => d.CarryNo)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                carryHeads = carryHeads
                    .Where(c =>
                        (!string.IsNullOrEmpty(c.DocNo) && c.DocNo.ToUpperInvariant().Contains(docKey))
                        || matchedCarryNos.Contains(c.CarryNo))
                    .ToList();
            }

            // 關聯 ar_payment_head：繳款類別／事項／申請人／表單狀態
            List<string> rnos = carryHeads
                .Select(c => c.Rno)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            List<ArPaymentHead> heads = rnos.Count == 0
                ? new List<ArPaymentHead>()
                : (await _arPaymentHeadRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(h => !h.isdeleted && rnos.Contains(h.rno))
                    .ToList();

            Dictionary<string, ArPaymentHead> headMap = heads
                .GroupBy(h => h.rno)
                .ToDictionary(g => g.Key, g => g.First());

            // 簽核時間＝Finance 1 已同意的 approve_date（取最新一筆）
            string finance1 = ERSConsts.FinanceSignType.Finance1.ToValue();
            string approvedStatus = ERSConsts.FormStatus.Approved.ToValue();
            List<ArApprovalFlow> financeFlows = rnos.Count == 0
                ? new List<ArApprovalFlow>()
                : (await _arApprovalFlowRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(f => !f.isdeleted
                        && rnos.Contains(f.rno)
                        && f.stepname == finance1
                        && f.status == approvedStatus
                        && f.approvedate != null)
                    .ToList();
            Dictionary<string, DateTime> signTimeByRno = financeFlows
                .GroupBy(f => f.rno)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.approvedate).First().approvedate.Value);

            // 金額＝該清單明細 Actamt1 加總
            Dictionary<string, decimal> amountByCarry = details
                .GroupBy(d => d.CarryNo)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Actamt1));

            List<string> acctantIds = carryHeads
                .Select(c => ExtractEmplid(c.Acctant))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            Dictionary<string, string> nameByEmplid = await LoadEmployeeNames(acctantIds);

            // 須有 payment head；繳款類別／事項／申請人／會計審核日在此再篩
            List<ArAccountReportListDto> rows = new List<ArAccountReportListDto>();
            foreach (ArCashCarryhead carry in carryHeads)
            {
                if (string.IsNullOrWhiteSpace(carry.Rno) || !headMap.TryGetValue(carry.Rno, out ArPaymentHead head))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(query?.paymentType)
                    && !string.Equals(head.payment_type, query.paymentType.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(query?.paymentSubject))
                {
                    string subjectKey = query.paymentSubject.Trim().ToUpperInvariant();
                    string subject = head.payment_subject ?? string.Empty;
                    if (!subject.ToUpperInvariant().Contains(subjectKey))
                    {
                        continue;
                    }
                }

                if (!string.IsNullOrWhiteSpace(query?.cuser)
                    && !string.Equals(head.cuser, query.cuser.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                DateTime? signTime = null;
                if (signTimeByRno.TryGetValue(carry.Rno, out DateTime financeSignTime))
                {
                    signTime = financeSignTime;
                }

                // 會計審核日有填時，無 Finance 1 簽核時間的列直接排除
                if (query?.signTimeStart != null)
                {
                    DateTime start = query.signTimeStart.Value.Date;
                    if (signTime == null || signTime.Value.Date < start)
                    {
                        continue;
                    }
                }

                if (query?.signTimeEnd != null)
                {
                    DateTime end = query.signTimeEnd.Value.Date;
                    if (signTime == null || signTime.Value.Date > end)
                    {
                        continue;
                    }
                }

                amountByCarry.TryGetValue(carry.CarryNo, out decimal amount);
                string emplid = ExtractEmplid(carry.Acctant);
                bool isAcctant = string.Equals(emplid, userId, StringComparison.OrdinalIgnoreCase);
                // Reverse／更新傳票號僅入賬會計本人；按鈕可用條件與規格一致
                rows.Add(new ArAccountReportListDto
                {
                    carryNo = carry.CarryNo,
                    rno = carry.Rno,
                    formType = L["ar-account-report.form-type-payment"],
                    paymentSubject = head.payment_subject,
                    applicantEmplid = head.cuser,
                    applicantName = head.applicant_name,
                    reference = carry.Reference,
                    docNo = carry.DocNo,
                    postStatus = carry.PostStatus,
                    formStatus = head.status,
                    acctant = FormatAcctant(emplid, nameByEmplid),
                    signTime = signTime,
                    company = carry.company,
                    amount = amount,
                    baseCurr = carry.BaseCurr,
                    canReverse = isAcctant
                        && string.Equals(
                            carry.PostStatus,
                            ERSConsts.CashCarryDetailStatusEnum.Posted.ToString(),
                            StringComparison.OrdinalIgnoreCase),
                    canUpdateDocNo = isAcctant
                        && string.Equals(
                            carry.PostStatus,
                            ERSConsts.CashCarryDetailStatusEnum.ApprovedReversed.ToString(),
                            StringComparison.OrdinalIgnoreCase)
                });
            }

            // 無排序時預設簽核時間降序，空簽核時間排後
            return rows
                .OrderByDescending(x => x.signTime.HasValue)
                .ThenByDescending(x => x.signTime)
                .ThenByDescending(x => x.rno)
                .ToList();
        }

        /// <summary>
        /// 寫入 Reverse Review 待簽關卡
        /// </summary>
        private async Task InsertReverseReviewFlow(
            ArCashCarryhead carry,
            List<ArApprover> signers,
            string reason,
            string userId,
            List<ArApprovalFlow> existingFlows)
        {
            decimal count = existingFlows
                .Where(f => !f.isdeleted)
                .Select(f => f.count)
                .DefaultIfEmpty(0)
                .Max();
            if (count <= 0)
            {
                count = 1;
            }

            // 接在目前 count 最後一步之後，避免插進既有關卡中間
            List<ArApprovalFlow> sameCount = existingFlows
                .Where(f => !f.isdeleted && f.count == count)
                .ToList();
            decimal maxStep = sameCount.Select(f => f.step).DefaultIfEmpty(0).Max();
            decimal maxOrder = sameCount.Select(f => f.order).DefaultIfEmpty(0).Max();

            List<string> ids = signers.Select(a => a.approver_emplid.Trim()).ToList();
            List<string> names = signers.Select(a =>
            {
                if (!string.IsNullOrWhiteSpace(a.approver_name))
                {
                    return a.approver_name.Trim();
                }

                return a.approver_emplid.Trim();
            }).ToList();

            DateTime now = DateTime.Now;
            // 同關卡多人併在 aassignedemplid／assignedname（欄位長度 100）
            ArApprovalFlow flow = new ArApprovalFlow
            {
                rno = carry.Rno,
                step = maxStep + 1,
                stepname = ERSConsts.FinanceSignType.ReverseReview.ToValue(),
                aassignedemplid = JoinLimited(ids, 100),
                assignedname = JoinLimited(names, 100),
                assigneddeptid = string.Empty,
                status = ERSConsts.FormStatus.PendingApproval.ToValue(),
                nextflowid = Guid.Empty,
                comment = reason,
                company = carry.company,
                count = count,
                order = maxOrder + 1,
                cuser = userId,
                cdate = now,
                muser = userId,
                mdate = now
            };
            flow.SetId(Guid.NewGuid());
            flow.SetCompany(carry.company);
            await _arApprovalFlowRepository.InsertAsync(flow, true);
        }

        /// <summary>
        /// 解析登入者可查公司別
        /// </summary>
        private async Task<List<string>> ResolveAuthorizedCompaniesAsync(string userId)
        {
            HashSet<string> companies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 可填單公司 ∪ 管理角色（Admin／AR_Finance／AR_FinanceAdmin）公司
            Result<List<BDCompanyCategoryParamDto>> fillable =
                await _companyCategoryService.GetCategoryListByUserId(userId);
            if (fillable?.data != null)
            {
                foreach (BDCompanyCategoryParamDto item in fillable.data)
                {
                    // 優先公司類別代碼，空則退回公司代碼
                    string code = item.CompanyCategory;
                    if (string.IsNullOrWhiteSpace(code))
                    {
                        code = item.Company;
                    }

                    if (!string.IsNullOrWhiteSpace(code))
                    {
                        companies.Add(code.Trim());
                    }
                }
            }

            bool isManage = await _authDomainService.IsAuthRole(userId, ManageRoles);
            // 管理角色再併入角色綁定公司，與可填單公司取聯集
            if (isManage)
            {
                List<string> roleCompanies =
                    await _authUserRoleRepository.GetUserRoleCompanys(userId, ManageRoles);
                if (roleCompanies != null)
                {
                    foreach (string code in roleCompanies)
                    {
                        if (!string.IsNullOrWhiteSpace(code))
                        {
                            companies.Add(code.Trim());
                        }
                    }
                }
            }

            return companies.OrderBy(x => x).ToList();
        }

        /// <summary>
        /// 批次載入員工中文名
        /// </summary>
        private async Task<Dictionary<string, string>> LoadEmployeeNames(List<string> emplids)
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (emplids == null || emplids.Count == 0)
            {
                return map;
            }

            List<EmployeeInfo> employees = await _employeeInfoRepository.QueryByEmplids(emplids);
            foreach (EmployeeInfo emp in employees)
            {
                if (emp == null || string.IsNullOrWhiteSpace(emp.emplid) || map.ContainsKey(emp.emplid))
                {
                    continue;
                }

                string name = emp.name;
                if (string.IsNullOrWhiteSpace(name))
                {
                    name = emp.name_a;
                }

                map[emp.emplid] = name ?? string.Empty;
            }

            return map;
        }

        /// <summary>
        /// 入賬明細 Entity 映射為 Detail DTO
        /// </summary>
        private static ArFinancePendingAccountDetailDto MapDetail(ArCashCarrydetail d)
        {
            return new ArFinancePendingAccountDetailDto
            {
                rNo = d.Rno,
                docNo = d.DocNo,
                documentDate = d.DocDate,
                postingDate = d.PostDate,
                companyCode = d.CompanySap,
                currencyKey = d.BaseCurr,
                exchangeRate = d.Rate.ToString(CultureInfo.InvariantCulture),
                reference = d.Ref,
                documentHeaderText = d.DocHead,
                documentType = d.DocTyp,
                postingKey = d.PostKey,
                accountNumber = d.AcctCode,
                specialGLIndicator = d.SpecGl,
                amountInDocCurrency = d.Actamt2.ToString("0.00", CultureInfo.InvariantCulture),
                amountInLocalCurrency = d.Actamt1.ToString("0.00", CultureInfo.InvariantCulture),
                paymentTerm = d.PayTerm,
                paymentMethod = d.PayTyp,
                baselineDate = d.BasLinDate,
                taxCode = d.TxtCode,
                taxBaseAmount = FormatNullableDecimal(d.TaxAmt2),
                lcTaxBaseAmount = FormatNullableDecimal(d.TaxAmt1),
                withholdingTaxType = d.WTaxTyp,
                withholdingTaxCode = d.WTaxCode,
                withholdingTaxBaseAmount = FormatNullableDecimal(d.WTaxAmt2),
                withholdingTaxAmount = FormatNullableDecimal(d.WTaxAmt1),
                costCenter = d.CostCenter,
                order = d.OrderNo,
                lineText = d.LineText,
                assignmentNumber = d.Asinmnt,
                profitCenter = d.ProfiCenter1,
                partnerProfitCenter = d.ProfiCenter2,
                customerCode = d.CusterCode,
                plant = d.Plant,
                businessType = d.BusiTyp,
                endCustomer = d.ECuster,
                carryNo = d.CarryNo
            };
        }

        /// <summary>
        /// 繳款類別顯示名稱（優先繁中）
        /// </summary>
        private static string ResolveTypeName(ArSysPaymentType type)
        {
            if (!string.IsNullOrWhiteSpace(type.payment_type_name_zhtw))
            {
                return type.payment_type_name_zhtw;
            }

            if (!string.IsNullOrWhiteSpace(type.payment_type_name_en))
            {
                return type.payment_type_name_en;
            }

            if (!string.IsNullOrWhiteSpace(type.payment_type_name_zhcn))
            {
                return type.payment_type_name_zhcn;
            }

            return type.payment_type_code;
        }

        /// <summary>
        /// 取 acctant 斜線前工號
        /// </summary>
        private static string ExtractEmplid(string acctant)
        {
            if (string.IsNullOrWhiteSpace(acctant))
            {
                return string.Empty;
            }

            string value = acctant.Trim();
            int slash = value.IndexOf('/');
            if (slash < 0)
            {
                return value;
            }

            return value.Substring(0, slash).Trim();
        }

        /// <summary>
        /// 顯示入賬會計為工號/姓名
        /// </summary>
        private static string FormatAcctant(string emplid, Dictionary<string, string> nameByEmplid)
        {
            if (string.IsNullOrWhiteSpace(emplid))
            {
                return string.Empty;
            }

            if (nameByEmplid != null && nameByEmplid.TryGetValue(emplid, out string name)
                && !string.IsNullOrWhiteSpace(name))
            {
                return emplid + "/" + name;
            }

            return emplid;
        }

        /// <summary>
        /// 以分號串接並截斷至欄位長度
        /// </summary>
        private static string JoinLimited(IEnumerable<string> values, int maxLength)
        {
            string joined = string.Join(";", values.Where(x => !string.IsNullOrWhiteSpace(x)));
            if (joined.Length <= maxLength)
            {
                return joined;
            }

            return joined.Substring(0, maxLength);
        }
    }
}
