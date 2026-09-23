using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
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
    /// 繳款已簽核查詢（簽核人曾簽過的繳款單）
    /// </summary>
    public class ArPaymentApprovedDomainService : CommonDomainService, IArPaymentApprovedDomainService
    {
        private static readonly List<string> ManageRoles = new List<string>
        {
            ERSConsts.UserRole.Admin.ToString(),
            ERSConsts.UserRole.AR_Finance.ToString(),
            ERSConsts.UserRole.AR_FinanceAdmin.ToString()
        };

        private readonly IRepository<ArApprovalFlow, Guid> _arApprovalFlowRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IRepository<ArPaymentDetail, Guid> _arPaymentDetailRepository;
        private readonly IRepository<ArSysPaymentType, Guid> _paymentTypeRepository;
        private readonly IAuthDomainService _authDomainService;
        private readonly IAuthUserRoleRepository _authUserRoleRepository;
        private readonly IBDCompanyCategoryDomainService _companyCategoryService;

        /// <summary>
        /// 建構已簽核查詢 DomainService
        /// </summary>
        public ArPaymentApprovedDomainService(
            IRepository<ArApprovalFlow, Guid> arApprovalFlowRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IRepository<ArPaymentDetail, Guid> arPaymentDetailRepository,
            IRepository<ArSysPaymentType, Guid> paymentTypeRepository,
            IAuthDomainService authDomainService,
            IAuthUserRoleRepository authUserRoleRepository,
            IBDCompanyCategoryDomainService companyCategoryService)
        {
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _arPaymentDetailRepository = arPaymentDetailRepository;
            _paymentTypeRepository = paymentTypeRepository;
            _authDomainService = authDomainService;
            _authUserRoleRepository = authUserRoleRepository;
            _companyCategoryService = companyCategoryService;
        }

        /// <summary>
        /// 已簽核列表分頁查詢
        /// </summary>
        public async Task<Result<List<ArPaymentApprovedListDto>>> QueryApprovedList(
            Request<ArPaymentApprovedQueryDto> request, string userId)
        {
            Result<List<ArPaymentApprovedListDto>> result = new Result<List<ArPaymentApprovedListDto>>();
            try
            {
                ArPaymentApprovedQueryDto query = await NormalizeQueryAsync(request?.data, userId);
                List<ArPaymentApprovedListDto> all = await BuildApprovedListAsync(query);
                all = ApplySort(all, query?.sortField, query?.sortOrder);

                int total = all.Count;
                int pageIndex = request?.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request?.pageSize > 0 ? request.pageSize : 10;
                List<ArPaymentApprovedListDto> page = all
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
        /// 有權限公司別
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
        /// 下載已簽核列表 Excel
        /// </summary>
        public async Task<XSSFWorkbook> DownloadApprovedList(
            Request<ArPaymentApprovedQueryDto> request, string userId)
        {
            Request<ArPaymentApprovedQueryDto> downloadRequest = request ?? new Request<ArPaymentApprovedQueryDto>();
            downloadRequest.pageIndex = 1;
            downloadRequest.pageSize = int.MaxValue;
            Result<List<ArPaymentApprovedListDto>> queryResult =
                await QueryApprovedList(downloadRequest, userId);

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

            List<ArPaymentApprovedListDto> source = queryResult?.data ?? new List<ArPaymentApprovedListDto>();
            List<object[]> rows = new List<object[]>();
            foreach (ArPaymentApprovedListDto item in source)
            {
                rows.Add(new object[]
                {
                    item.company ?? "",
                    item.rno ?? "",
                    item.paymentTypeName ?? item.paymentType ?? "",
                    item.paymentSubject ?? "",
                    item.category ?? "",
                    item.statusDisplay ?? item.status ?? "",
                    MapCheckStatusLabel(item.checkStatus),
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
        /// 正規化查詢條件（公司別權限交集）
        /// </summary>
        private async Task<ArPaymentApprovedQueryDto> NormalizeQueryAsync(
            ArPaymentApprovedQueryDto query, string userId)
        {
            ArPaymentApprovedQueryDto data = query ?? new ArPaymentApprovedQueryDto();
            bool isManage = await _authDomainService.IsAuthRole(userId, ManageRoles);
            if (!isManage)
            {
                data.approverEmplid = userId;
            }

            List<string> authorized = await ResolveAuthorizedCompaniesAsync(userId);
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
        /// 解析登入者可查公司別
        /// </summary>
        private async Task<List<string>> ResolveAuthorizedCompaniesAsync(string userId)
        {
            HashSet<string> companies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Result<List<BDCompanyCategoryParamDto>> fillable =
                await _companyCategoryService.GetCategoryListByUserId(userId);
            if (fillable?.data != null)
            {
                foreach (BDCompanyCategoryParamDto item in fillable.data)
                {
                    string code = !string.IsNullOrWhiteSpace(item.CompanyCategory)
                        ? item.CompanyCategory
                        : item.Company;
                    if (!string.IsNullOrWhiteSpace(code))
                    {
                        companies.Add(code.Trim());
                    }
                }
            }

            bool isManage = await _authDomainService.IsAuthRole(userId, ManageRoles);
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
        /// 依條件組裝已簽核列表（含狀態本地化與審核中步驟）
        /// </summary>
        private async Task<List<ArPaymentApprovedListDto>> BuildApprovedListAsync(
            ArPaymentApprovedQueryDto query)
        {
            string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
            string futureStatus = ERSConsts.FormStatus.FutureApproval.ToValue();
            List<string> signedExclude = new List<string> { pendingStatus, futureStatus };

            string approverKeyword = query?.approverEmplid?.Trim();
            string rnoKeyword = query?.rno?.Trim();
            bool rnoOnly = !string.IsNullOrWhiteSpace(rnoKeyword);

            List<ArApprovalFlow> allFlows = (await _arApprovalFlowRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(f => !f.isdeleted)
                .ToList();

            IEnumerable<ArApprovalFlow> signedFlows = allFlows
                .Where(f => !signedExclude.Contains(f.status));

            if (!string.IsNullOrWhiteSpace(approverKeyword))
            {
                string approverLower = approverKeyword.ToLowerInvariant();
                signedFlows = signedFlows.Where(f =>
                    !string.IsNullOrWhiteSpace(f.approveremplid)
                    && f.approveremplid.ToLowerInvariant().Contains(approverLower));
            }

            HashSet<string> signedRnos = signedFlows
                .Select(f => f.rno)
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (signedRnos.Count == 0)
            {
                return new List<ArPaymentApprovedListDto>();
            }

            List<ArPaymentHead> heads = (await _arPaymentHeadRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(h => !h.isdeleted && signedRnos.Contains(h.rno))
                .ToList();

            if (rnoOnly)
            {
                string rnoLower = rnoKeyword.ToLowerInvariant();
                heads = heads
                    .Where(h => h.rno != null && h.rno.ToLowerInvariant().Contains(rnoLower))
                    .ToList();
            }
            else
            {
                if (query?.startDate.HasValue == true)
                {
                    DateTime start = query.startDate.Value.Date;
                    heads = heads
                        .Where(h => h.cdate.HasValue && h.cdate.Value.Date >= start)
                        .ToList();
                }

                if (query?.endDate.HasValue == true)
                {
                    DateTime end = query.endDate.Value.Date;
                    heads = heads
                        .Where(h => h.cdate.HasValue && h.cdate.Value.Date <= end)
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(query?.paymentType))
                {
                    string paymentType = query.paymentType.Trim();
                    heads = heads.Where(h => h.payment_type == paymentType).ToList();
                }

                if (!string.IsNullOrWhiteSpace(query?.paymentSubject))
                {
                    string subjectLower = query.paymentSubject.Trim().ToLowerInvariant();
                    heads = heads
                        .Where(h => h.payment_subject != null
                            && h.payment_subject.ToLowerInvariant().Contains(subjectLower))
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(query?.applicantEmplid))
                {
                    string applicantLower = query.applicantEmplid.Trim().ToLowerInvariant();
                    heads = heads
                        .Where(h => h.cuser != null
                            && h.cuser.ToLowerInvariant().Contains(applicantLower))
                        .ToList();
                }

                if (!string.IsNullOrWhiteSpace(query?.checkStatus))
                {
                    string checkStatus = query.checkStatus.Trim();
                    heads = heads.Where(h => h.check_status == checkStatus).ToList();
                }

                if (query?.status != null && query.status.Count > 0)
                {
                    HashSet<string> statusSet = query.status
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);
                    if (statusSet.Count > 0)
                    {
                        heads = heads
                            .Where(h => h.status != null && statusSet.Contains(h.status))
                            .ToList();
                    }
                }

                if (query?.company != null && query.company.Count > 0)
                {
                    HashSet<string> companySet = query.company
                        .Where(c => !string.IsNullOrWhiteSpace(c))
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);
                    heads = heads
                        .Where(h => h.company != null && companySet.Contains(h.company))
                        .ToList();
                }
            }

            if (heads.Count == 0)
            {
                return new List<ArPaymentApprovedListDto>();
            }

            HashSet<string> headRnos = heads.Select(h => h.rno).ToHashSet(StringComparer.OrdinalIgnoreCase);

            List<ArPaymentDetail> details = (await _arPaymentDetailRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(d => !d.isdeleted && headRnos.Contains(d.rno))
                .ToList();

            Dictionary<string, string> typeNameMap = (await _paymentTypeRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(t => !t.isdeleted)
                .ToList()
                .ToDictionary(t => t.payment_type_code, ResolveTypeName, StringComparer.OrdinalIgnoreCase);

            Dictionary<string, string> pendingStepMap = allFlows
                .Where(f => f.status == pendingStatus && headRnos.Contains(f.rno))
                .GroupBy(f => f.rno, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.step).Select(x => x.stepname).FirstOrDefault() ?? "",
                    StringComparer.OrdinalIgnoreCase);

            List<ArPaymentApprovedListDto> list = new List<ArPaymentApprovedListDto>();
            foreach (ArPaymentHead head in heads)
            {
                ArPaymentDetail firstDetail = details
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

                list.Add(new ArPaymentApprovedListDto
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
        private static List<ArPaymentApprovedListDto> ApplySort(
            List<ArPaymentApprovedListDto> source, string sortField, string sortOrder)
        {
            bool ascending = string.Equals(sortOrder, "asc", StringComparison.OrdinalIgnoreCase);
            string field = (sortField ?? "").Trim().ToLowerInvariant();

            IOrderedEnumerable<ArPaymentApprovedListDto> ordered;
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
