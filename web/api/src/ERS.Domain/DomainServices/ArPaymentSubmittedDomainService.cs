using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NPOI.XSSF.UserModel;
using Volo.Abp.Domain.Repositories;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款已申請查詢（申請人視角，直接查 ar_payment_head）
    /// </summary>
    public class ArPaymentSubmittedDomainService : CommonDomainService, IArPaymentSubmittedDomainService
    {
        private readonly IRepository<ArApprovalFlow, Guid> _arApprovalFlowRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IRepository<ArPaymentDetail, Guid> _arPaymentDetailRepository;
        private readonly IRepository<ArSysPaymentType, Guid> _paymentTypeRepository;
        private readonly IAuthDomainService _authDomainService;
        private readonly IBDCompanyCategoryDomainService _companyCategoryService;
        private readonly IArBankStmtDomainService _bankStmtDomainService;
        private readonly IArMailDomainService _arMailDomainService;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly ILogger<ArPaymentSubmittedDomainService> _logger;

        /// <summary>
        /// 建構已申請查詢 DomainService
        /// </summary>
        public ArPaymentSubmittedDomainService(
            IRepository<ArApprovalFlow, Guid> arApprovalFlowRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IRepository<ArPaymentDetail, Guid> arPaymentDetailRepository,
            IRepository<ArSysPaymentType, Guid> paymentTypeRepository,
            IAuthDomainService authDomainService,
            IBDCompanyCategoryDomainService companyCategoryService,
            IArBankStmtDomainService bankStmtDomainService,
            IArMailDomainService arMailDomainService,
            IEmployeeInfoRepository employeeInfoRepository,
            ILogger<ArPaymentSubmittedDomainService> logger)
        {
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _arPaymentDetailRepository = arPaymentDetailRepository;
            _paymentTypeRepository = paymentTypeRepository;
            _authDomainService = authDomainService;
            _companyCategoryService = companyCategoryService;
            _bankStmtDomainService = bankStmtDomainService;
            _arMailDomainService = arMailDomainService;
            _employeeInfoRepository = employeeInfoRepository;
            _logger = logger;
        }

        /// <summary>
        /// 已申請列表分頁查詢
        /// </summary>
        public async Task<Result<List<ArPaymentSubmittedListDto>>> QuerySubmittedList(
            Request<ArPaymentSubmittedQueryDto> request, string userId)
        {
            Result<List<ArPaymentSubmittedListDto>> result = new Result<List<ArPaymentSubmittedListDto>>();
            try
            {
                List<ArPaymentSubmittedListDto> all = await BuildSubmittedListAsync(request?.data);

                int total = all.Count;
                int pageIndex = request?.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request?.pageSize > 0 ? request.pageSize : 10;
                List<ArPaymentSubmittedListDto> page = all
                    .OrderByDescending(x => x.applyDate)
                    .ThenByDescending(x => x.rno)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                return ResultHelper.Success(page, L["RequestSuccess"], total);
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
                return ResultHelper.Success(options, L["RequestSuccess"], options.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 下載已申請列表 Excel
        /// </summary>
        public async Task<XSSFWorkbook> DownloadSubmittedList(
            Request<ArPaymentSubmittedQueryDto> request, string userId)
        {
            Request<ArPaymentSubmittedQueryDto> downloadRequest = request ?? new Request<ArPaymentSubmittedQueryDto>();
            downloadRequest.pageIndex = 1;
            downloadRequest.pageSize = int.MaxValue;
            Result<List<ArPaymentSubmittedListDto>> queryResult =
                await QuerySubmittedList(downloadRequest, userId);

            List<string> headers = new List<string>
            {
                L["ar-payment-report.company"],
                L["ar-payment-report.rno"],
                L["ar-payment-report.payment-type"],
                L["ar-payment-report.payment-subject"],
                L["ar-payment-report.category"],
                L["ar-payment-report.status"],
                L["ar-payment-report.check-status"],
                L["ar-payment-report.applicant-dept"],
                L["ar-payment-report.applicant-emplid"],
                L["ar-payment-report.applicant-name"],
                L["ar-payment-report.apply-date"],
                L["ar-payment-report.currency"],
                L["ar-payment-report.total-amount"]
            };

            List<ArPaymentSubmittedListDto> source = queryResult?.data ?? new List<ArPaymentSubmittedListDto>();
            List<object[]> rows = new List<object[]>();
            foreach (ArPaymentSubmittedListDto item in source)
            {
                rows.Add(new object[]
                {
                    item.company ?? "",
                    item.rno ?? "",
                    item.paymentTypeName ?? item.paymentType ?? "",
                    item.paymentSubject ?? "",
                    MapCategoryLabel(item.category),
                    item.statusDisplay ?? item.status ?? "",
                    item.checkStatusDisplay ?? MapCheckStatusLabel(item.checkStatus),
                    item.applicantDept ?? "",
                    item.applicantEmplid ?? "",
                    item.applicantName ?? "",
                    item.applyDate.HasValue ? item.applyDate.Value.ToString("yyyy/MM/dd HH:mm:ss") : "",
                    item.currency ?? "",
                    item.totalAmount ?? 0m
                });
            }

            return NPOIHelper.CreateWorkbook(headers, rows);
        }

        /// <summary>
        /// 繳款對象代碼轉顯示文字（員工／廠商）
        /// </summary>
        private string MapCategoryLabel(string category)
        {
            if (string.Equals(category, "Employee", StringComparison.OrdinalIgnoreCase))
            {
                return L["ar-payment-report.category-employee"];
            }
            if (string.Equals(category, "Vendor", StringComparison.OrdinalIgnoreCase))
            {
                return L["ar-payment-report.category-vendor"];
            }
            return category ?? "";
        }

        /// <summary>
        /// 取消繳款單（temporary／pending_approval；申請人本人；對齊請款 Finance1 閘門與取消簽核列）
        /// </summary>
        public async Task<Result<string>> Cancel(string rno, string userId, string reason)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (string.IsNullOrWhiteSpace(rno))
                {
                    return ResultHelper.Error(result, L["ar-payment-report.rno-not-found"]);
                }

                string paymentRno = rno.Trim();
                ArPaymentHead head = await _arPaymentHeadRepository.FirstOrDefaultAsync(
                    h => h.rno == paymentRno && !h.isdeleted);
                if (head == null)
                {
                    return ResultHelper.Error(result, L["ar-payment-report.rno-not-found"]);
                }

                if (!string.Equals(head.cuser, userId, StringComparison.OrdinalIgnoreCase))
                {
                    return ResultHelper.Error(result, L["ar-payment-report.not-applicant"]);
                }

                string temporary = ERSConsts.FormStatus.Temporary.ToValue();
                string pendingApproval = ERSConsts.FormStatus.PendingApproval.ToValue();
                string futureApproval = ERSConsts.FormStatus.FutureApproval.ToValue();
                string approved = ERSConsts.FormStatus.Approved.ToValue();
                string canceled = ERSConsts.FormStatus.Canceled.ToValue();
                string finance1 = ERSConsts.FinanceSignType.Finance1.ToValue();

                if (head.status != temporary && head.status != pendingApproval)
                {
                    return ResultHelper.Error(result, L["ar-payment-report.not-cancellable"]);
                }

                DateTime now = DateTime.Now;
                if (head.status == temporary)
                {
                    head.status = canceled;
                    head.muser = userId;
                    head.mdate = now;
                    await _arPaymentHeadRepository.UpdateAsync(head, true);
                    Result<string> draftUnbind = await _bankStmtDomainService.UnbindPaymentSlipRnoAsync(paymentRno);
                    if (draftUnbind.status != 1)
                    {
                        return ResultHelper.Error(result, draftUnbind.message);
                    }

                    return ResultHelper.Success(result.data, L["ar-payment-report.cancel-success"]);
                }

                if (string.IsNullOrWhiteSpace(reason))
                {
                    return ResultHelper.Error(result, L["ar-payment-report.cancel-reason-required"]);
                }

                string cancelReason = reason.Trim();
                List<ArApprovalFlow> allFlows = (await _arApprovalFlowRepository.WithDetailsAsync())
                    .Where(f => f.rno == paymentRno)
                    .ToList();

                List<ArApprovalFlow> finance1Flows = allFlows
                    .Where(f => string.Equals(f.stepname, finance1, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (finance1Flows.Count > 0)
                {
                    decimal maxCount = finance1Flows.Max(f => f.count);
                    List<ArApprovalFlow> maxCountFlows = finance1Flows.Where(f => f.count == maxCount).ToList();
                    bool allFuture = maxCountFlows.All(f =>
                        string.Equals(f.status, futureApproval, StringComparison.OrdinalIgnoreCase));
                    if (!allFuture)
                    {
                        return ResultHelper.Error(result, L["NotCanCancelled"]);
                    }
                }

                // 關閉前收集收件人（申請人＋已簽＋當時待簽；不含 future）
                List<string> notifyUsers = new List<string>();
                if (!string.IsNullOrWhiteSpace(head.cuser))
                {
                    notifyUsers.Add(head.cuser.Trim());
                }

                foreach (ArApprovalFlow flow in allFlows.Where(f =>
                    string.Equals(f.status, approved, StringComparison.OrdinalIgnoreCase)))
                {
                    AddEmplids(notifyUsers, flow.approveremplid);
                }

                foreach (ArApprovalFlow flow in allFlows.Where(f =>
                    string.Equals(f.status, pendingApproval, StringComparison.OrdinalIgnoreCase)))
                {
                    AddEmplids(notifyUsers, flow.aassignedemplid);
                }

                notifyUsers = notifyUsers
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .Select(id => id.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                List<ArApprovalFlow> openFlows = allFlows
                    .Where(f => string.Equals(f.status, pendingApproval, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(f.status, futureApproval, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                foreach (ArApprovalFlow flow in openFlows)
                {
                    flow.comment = cancelReason;
                    flow.status = canceled;
                    flow.approvedate = now;
                    flow.muser = userId;
                    flow.mdate = now;
                    await _arApprovalFlowRepository.UpdateAsync(flow, true);
                }

                decimal maxStep = allFlows.Count > 0 ? allFlows.Max(f => f.step) : 0;
                decimal maxOrder = allFlows.Count > 0 ? allFlows.Max(f => f.order) : 0;
                decimal flowMaxCount = allFlows.Count > 0 ? allFlows.Max(f => f.count) : 0;
                EmployeeInfo applicant = await _employeeInfoRepository.QueryByEmplid(head.cuser);
                string applicantName = applicant?.name_a ?? applicant?.name ?? head.cuser ?? userId;
                string applicantEmplid = head.cuser ?? userId;
                ArApprovalFlow cancelFlow = new ArApprovalFlow
                {
                    rno = paymentRno,
                    step = maxStep + 1,
                    order = maxOrder + 1,
                    count = flowMaxCount + 1,
                    stepname = canceled,
                    status = canceled,
                    company = head.company,
                    nextflowid = Guid.Empty,
                    aassignedemplid = applicantEmplid,
                    assignedname = applicantName,
                    assigneddeptid = applicant?.deptid ?? string.Empty,
                    // 簽核紀錄 UI 讀 approver*／approvedate 顯示簽核意見（非 aassigned*）
                    approveremplid = applicantEmplid,
                    approvername = applicantName,
                    approverdeptid = applicant?.deptid ?? string.Empty,
                    comment = cancelReason,
                    approvedate = now,
                    cuser = userId,
                    cdate = now,
                    muser = userId,
                    mdate = now
                };
                cancelFlow.SetId(Guid.NewGuid());
                cancelFlow.SetCompany(head.company);
                await _arApprovalFlowRepository.InsertAsync(cancelFlow, true);

                head.status = canceled;
                head.muser = userId;
                head.mdate = now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);

                try
                {
                    MailParam mailParam = new MailParam
                    {
                        company = head.company,
                        formcode = string.IsNullOrWhiteSpace(head.formcode) ? "AR_1" : head.formcode,
                        rno = paymentRno,
                        signUser = notifyUsers.Count > 0 ? string.Join(",", notifyUsers) : null,
                        remark = cancelReason,
                        cuser = head.cuser,
                    };
                    await _arMailDomainService.CanceledEmail(mailParam);
                }
                catch (Exception mailEx)
                {
                    _logger.LogWarning(
                        mailEx,
                        "AR CanceledEmail failed for {Rno}; cancel already committed",
                        paymentRno);
                }

                Result<string> unbindResult = await _bankStmtDomainService.UnbindPaymentSlipRnoAsync(paymentRno);
                if (unbindResult.status != 1)
                {
                    return ResultHelper.Error(result, unbindResult.message);
                }

                return ResultHelper.Success(result.data, L["ar-payment-report.cancel-success"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 將分號／逗號分隔工號加入名單
        /// </summary>
        private static void AddEmplids(List<string> target, string raw)
        {
            if (string.IsNullOrWhiteSpace(raw) || target == null)
            {
                return;
            }

            foreach (string part in raw.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string id = part.Trim();
                if (id.Length > 0)
                {
                    target.Add(id);
                }
            }
        }

        /// <summary>
        /// 正規化查詢條件（申請人鎖定、公司別權限交集）
        /// </summary>
        private async Task<ArPaymentSubmittedQueryDto> NormalizeQueryAsync(
            ArPaymentSubmittedQueryDto query, string userId)
        {
            ArPaymentSubmittedQueryDto data = query ?? new ArPaymentSubmittedQueryDto();
            bool isManage = await _authDomainService.IsArManageRole(userId);
            if (!isManage)
            {
                data.applicantEmplid = userId;
            }

            Result<List<string>> authorizedResult = await _companyCategoryService.GetArCategoryListByUserId(userId);
            List<string> authorized = authorizedResult?.data ?? new List<string>();
            if (data.company == null || data.company.Count == 0)
            {
                data.company = authorized;
            }
            else
            {
                data.company = data.company
                    .Where(c => !string.IsNullOrWhiteSpace(c) && authorized.Contains(c))
                    .Distinct()
                    .ToList();
                if (data.company.Count == 0)
                {
                    data.company = authorized;
                }
            }

            return data;
        }

        /// <summary>
        /// 依條件組裝已申請列表（含狀態本地化與審核中步驟）
        /// </summary>
        private async Task<List<ArPaymentSubmittedListDto>> BuildSubmittedListAsync(
            ArPaymentSubmittedQueryDto query)
        {
            string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
            string rnoKeyword = query?.rno?.Trim();
            bool rnoOnly = !string.IsNullOrWhiteSpace(rnoKeyword);

            List<ArPaymentHead> heads = (await _arPaymentHeadRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(h => !h.isdeleted)
                .ToList();

            if (rnoOnly)
            {
                string rnoLower = rnoKeyword.ToLowerInvariant();
                heads = heads
                    .Where(h => h.rno != null && h.rno.ToLowerInvariant().Contains(rnoLower))
                    .ToList();

                if (!string.IsNullOrWhiteSpace(query?.applicantEmplid))
                {
                    string applicantLower = query.applicantEmplid.Trim().ToLowerInvariant();
                    heads = heads
                        .Where(h => h.cuser != null
                            && h.cuser.ToLowerInvariant().Contains(applicantLower))
                        .ToList();
                }
            }
            else
            {
                heads = ApplyNonRnoFilters(heads, query);
            }

            if (heads.Count == 0)
            {
                return new List<ArPaymentSubmittedListDto>();
            }

            HashSet<string> headRnos = heads.Select(h => h.rno).ToHashSet(StringComparer.OrdinalIgnoreCase);

            // 僅投影幣別欄，避免 DEV 尚未有 stmt_id 等 Entity 欄位時全表 SELECT 失敗
            IQueryable<ArPaymentDetail> detailQuery = await _arPaymentDetailRepository.GetQueryableAsync();
            var details = detailQuery
                .AsNoTracking()
                .Where(d => !d.isdeleted && headRnos.Contains(d.rno))
                .Select(d => new { d.rno, d.line_no, d.currency })
                .ToList();

            Dictionary<string, string> typeNameMap = (await _paymentTypeRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(t => !t.isdeleted)
                .ToList()
                .ToDictionary(t => t.payment_type_code, ResolveTypeName, StringComparer.OrdinalIgnoreCase);

            List<ArApprovalFlow> pendingFlows = (await _arApprovalFlowRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(f => !f.isdeleted && f.status == pendingStatus && headRnos.Contains(f.rno))
                .ToList();

            Dictionary<string, string> pendingStepMap = pendingFlows
                .GroupBy(f => f.rno, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.step).Select(x => x.stepname).FirstOrDefault() ?? "",
                    StringComparer.OrdinalIgnoreCase);

            List<ArPaymentSubmittedListDto> list = new List<ArPaymentSubmittedListDto>();
            foreach (ArPaymentHead head in heads)
            {
                var firstDetail = details
                    .Where(d => d.rno == head.rno)
                    .OrderBy(d => d.line_no)
                    .FirstOrDefault();

                string typeName = head.payment_type;
                if (!string.IsNullOrWhiteSpace(head.payment_type)
                    && typeNameMap.TryGetValue(head.payment_type, out string mappedName))
                {
                    typeName = mappedName;
                }

                string stepName = "";
                if (string.Equals(head.status, pendingStatus, StringComparison.OrdinalIgnoreCase)
                    && pendingStepMap.TryGetValue(head.rno, out string pendingStep))
                {
                    stepName = pendingStep ?? "";
                }

                string statusDisplay = BuildStatusDisplay(head.status, stepName);
                string checkStatusDisplay = MapCheckStatusLabel(head.check_status);

                list.Add(new ArPaymentSubmittedListDto
                {
                    company = head.company,
                    rno = head.rno,
                    paymentType = head.payment_type,
                    paymentTypeName = typeName,
                    paymentSubject = head.payment_subject,
                    category = head.category,
                    status = head.status,
                    statusDisplay = statusDisplay,
                    stepName = stepName,
                    checkStatus = head.check_status,
                    checkStatusDisplay = checkStatusDisplay,
                    applicantDept = head.applicant_dept,
                    applicantEmplid = head.cuser,
                    applicantName = head.applicant_name,
                    applyDate = head.cdate,
                    currency = firstDetail?.currency,
                    totalAmount = head.total_amount
                });
            }

            return list;
        }

        /// <summary>
        /// 套用非單號優先的一般篩選條件
        /// </summary>
        private static List<ArPaymentHead> ApplyNonRnoFilters(
            List<ArPaymentHead> heads, ArPaymentSubmittedQueryDto query)
        {
            List<ArPaymentHead> filtered = heads;

            if (query?.startDate.HasValue == true)
            {
                DateTime start = query.startDate.Value.Date;
                filtered = filtered
                    .Where(h => h.cdate.HasValue && h.cdate.Value.Date >= start)
                    .ToList();
            }

            if (query?.endDate.HasValue == true)
            {
                DateTime end = query.endDate.Value.Date;
                filtered = filtered
                    .Where(h => h.cdate.HasValue && h.cdate.Value.Date <= end)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.paymentType))
            {
                string paymentType = query.paymentType.Trim();
                filtered = filtered.Where(h => h.payment_type == paymentType).ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.paymentSubject))
            {
                string subjectLower = query.paymentSubject.Trim().ToLowerInvariant();
                filtered = filtered
                    .Where(h => h.payment_subject != null
                        && h.payment_subject.ToLowerInvariant().Contains(subjectLower))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(query?.applicantEmplid))
            {
                string applicantLower = query.applicantEmplid.Trim().ToLowerInvariant();
                filtered = filtered
                    .Where(h => h.cuser != null
                        && h.cuser.ToLowerInvariant().Contains(applicantLower))
                    .ToList();
            }

            if (query?.checkStatus != null && query.checkStatus.Count > 0)
            {
                HashSet<string> checkStatusSet = query.checkStatus
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s.Trim())
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                if (checkStatusSet.Count > 0)
                {
                    filtered = filtered
                        .Where(h => h.check_status != null && checkStatusSet.Contains(h.check_status))
                        .ToList();
                }
            }

            if (query?.status != null && query.status.Count > 0)
            {
                HashSet<string> statusSet = query.status
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                if (statusSet.Count > 0)
                {
                    filtered = filtered
                        .Where(h => h.status != null && statusSet.Contains(h.status))
                        .ToList();
                }
            }

            if (query?.company != null && query.company.Count > 0)
            {
                HashSet<string> companySet = query.company
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                filtered = filtered
                    .Where(h => h.company != null && companySet.Contains(h.company))
                    .ToList();
            }

            return filtered;
        }

        /// <summary>
        /// 組裝單據狀態顯示文案（審核中含步驟；其餘走本地化）
        /// </summary>
        private string BuildStatusDisplay(string status, string stepName)
        {
            string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
            if (string.Equals(status, pendingStatus, StringComparison.OrdinalIgnoreCase))
            {
                string pendingLabel = L["pending_approval"];
                if (!string.IsNullOrWhiteSpace(stepName))
                {
                    return string.Format(L["ar-payment-report.status-pending-with-step"], stepName, pendingLabel);
                }

                return pendingLabel;
            }

            return LocalizeStatus(status);
        }

        /// <summary>
        /// 依 FormStatus Description 取本地化標籤；無 key 則回傳原值
        /// </summary>
        private string LocalizeStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return "";
            }

            string localized = L[status];
            if (!string.IsNullOrWhiteSpace(localized) && localized != status)
            {
                return localized;
            }

            return status;
        }

        /// <summary>
        /// 繳款狀態代碼轉本地化顯示
        /// </summary>
        private string MapCheckStatusLabel(string checkStatus)
        {
            if (string.IsNullOrWhiteSpace(checkStatus))
            {
                return "";
            }

            if (string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue(),
                StringComparison.OrdinalIgnoreCase))
            {
                return L["ar-payment-report.check-unpaid"];
            }

            if (string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.Paid.ToValue(),
                StringComparison.OrdinalIgnoreCase))
            {
                return L["ar-payment-report.check-paid"];
            }

            if (string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue(),
                StringComparison.OrdinalIgnoreCase))
            {
                return L["ar-payment-report.check-incorrect"];
            }

            return checkStatus;
        }

        /// <summary>
        /// 伺服端排序
        /// </summary>
        private static List<ArPaymentSubmittedListDto> ApplySort(
            List<ArPaymentSubmittedListDto> source, string sortField, string sortOrder)
        {
            bool ascending = string.Equals(sortOrder, "asc", StringComparison.OrdinalIgnoreCase);
            string field = (sortField ?? "").Trim().ToLowerInvariant();

            IOrderedEnumerable<ArPaymentSubmittedListDto> ordered;
            switch (field)
            {
                case "company":
                    ordered = ascending
                        ? source.OrderBy(x => (x.company ?? "").ToLowerInvariant())
                        : source.OrderByDescending(x => (x.company ?? "").ToLowerInvariant());
                    break;
                case "rno":
                    ordered = ascending
                        ? source.OrderBy(x => (x.rno ?? "").ToLowerInvariant())
                        : source.OrderByDescending(x => (x.rno ?? "").ToLowerInvariant());
                    break;
                case "paymenttype":
                case "paymenttypename":
                    ordered = ascending
                        ? source.OrderBy(x => (x.paymentTypeName ?? x.paymentType ?? "").ToLowerInvariant())
                        : source.OrderByDescending(x => (x.paymentTypeName ?? x.paymentType ?? "").ToLowerInvariant());
                    break;
                case "paymentsubject":
                    ordered = ascending
                        ? source.OrderBy(x => (x.paymentSubject ?? "").ToLowerInvariant())
                        : source.OrderByDescending(x => (x.paymentSubject ?? "").ToLowerInvariant());
                    break;
                case "status":
                case "statusdisplay":
                    ordered = ascending
                        ? source.OrderBy(x => (x.statusDisplay ?? x.status ?? "").ToLowerInvariant())
                        : source.OrderByDescending(x => (x.statusDisplay ?? x.status ?? "").ToLowerInvariant());
                    break;
                case "checkstatus":
                    ordered = ascending
                        ? source.OrderBy(x => (x.checkStatus ?? "").ToLowerInvariant())
                        : source.OrderByDescending(x => (x.checkStatus ?? "").ToLowerInvariant());
                    break;
                case "checkstatusdisplay":
                    ordered = ascending
                        ? source.OrderBy(x => (x.checkStatusDisplay ?? x.checkStatus ?? "").ToLowerInvariant())
                        : source.OrderByDescending(x => (x.checkStatusDisplay ?? x.checkStatus ?? "").ToLowerInvariant());
                    break;
                case "totalamount":
                    ordered = ascending
                        ? source.OrderBy(x => x.totalAmount ?? 0m)
                        : source.OrderByDescending(x => x.totalAmount ?? 0m);
                    break;
                case "applydate":
                default:
                    ordered = ascending
                        ? source.OrderBy(x => x.applyDate ?? DateTime.MinValue)
                        : source.OrderByDescending(x => x.applyDate ?? DateTime.MinValue);
                    break;
            }

            return ordered.ThenBy(x => x.rno).ToList();
        }

        /// <summary>
        /// 解析繳款類別顯示名稱（優先繁中）
        /// </summary>
        private static string ResolveTypeName(ArSysPaymentType type)
        {
            if (type == null)
            {
                return "";
            }

            if (!string.IsNullOrWhiteSpace(type.payment_type_name_zhtw))
            {
                return type.payment_type_name_zhtw;
            }

            if (!string.IsNullOrWhiteSpace(type.payment_type_name_en))
            {
                return type.payment_type_name_en;
            }

            return type.payment_type_name_zhcn ?? type.payment_type_code;
        }
    }
}
