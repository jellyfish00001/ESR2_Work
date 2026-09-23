using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArFinancePendingReverse;
using ERS.DTO.ArPayment;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款待簽核 Reverse 清單（Reverse Review）
    /// </summary>
    public class ArFinancePendingReverseDomainService : CommonDomainService, IArFinancePendingReverseDomainService
    {
        private const string PostStatusReversing = "Reversing";
        private const string PostStatusApprovedReversed = "ApprovedReversed";
        private const string PostStatusPosted = "Posted";

        private readonly IRepository<ArApprovalFlow, Guid> _arApprovalFlowRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IRepository<ArCashCarryhead, Guid> _arCashCarryheadRepository;
        private readonly IRepository<ArCashCarrydetail, Guid> _arCashCarrydetailRepository;
        private readonly IRepository<ArSysPaymentType, Guid> _paymentTypeRepository;

        public ArFinancePendingReverseDomainService(
            IRepository<ArApprovalFlow, Guid> arApprovalFlowRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IRepository<ArCashCarryhead, Guid> arCashCarryheadRepository,
            IRepository<ArCashCarrydetail, Guid> arCashCarrydetailRepository,
            IRepository<ArSysPaymentType, Guid> paymentTypeRepository)
        {
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _arCashCarryheadRepository = arCashCarryheadRepository;
            _arCashCarrydetailRepository = arCashCarrydetailRepository;
            _paymentTypeRepository = paymentTypeRepository;
        }

        /// <summary>
        /// 待簽核 Reverse 列表分頁查詢
        /// </summary>
        public async Task<Result<List<ArFinancePendingReverseListDto>>> QueryList(
            Request<ArFinancePendingReverseQueryDto> request, string userId)
        {
            Result<List<ArFinancePendingReverseListDto>> result = new Result<List<ArFinancePendingReverseListDto>>();
            try
            {
                List<ArFinancePendingReverseListDto> all = await BuildListAsync(request?.data, userId);
                int total = all.Count;
                int pageIndex = request?.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request?.pageSize > 0 ? request.pageSize : 10;
                List<ArFinancePendingReverseListDto> page = all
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
        /// Reverse Review 待簽公司別下拉
        /// </summary>
        public async Task<Result<List<string>>> GetCompanies(string userId)
        {
            Result<List<string>> result = new Result<List<string>>();
            try
            {
                List<ArFinancePendingReverseListDto> all = await BuildListAsync(null, userId);
                List<string> companies = all
                    .Select(x => x.company)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();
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
        public async Task<Result<List<ArFinancePendingReverseDetailDto>>> QueryDetail(
            string rno, string carryNo, string userId)
        {
            Result<List<ArFinancePendingReverseDetailDto>> result = new Result<List<ArFinancePendingReverseDetailDto>>();
            try
            {
                if (string.IsNullOrWhiteSpace(carryNo) && string.IsNullOrWhiteSpace(rno))
                {
                    return ResultHelper.Error(result, "carryNo or rno is required");
                }

                List<ArFinancePendingReverseListDto> pending = await BuildListAsync(null, userId);
                bool allowed = pending.Any(x =>
                    (!string.IsNullOrWhiteSpace(carryNo) && x.carryNo == carryNo.Trim())
                    || (!string.IsNullOrWhiteSpace(rno) && x.rno == rno.Trim()));
                if (!allowed)
                {
                    return ResultHelper.Success(new List<ArFinancePendingReverseDetailDto>(), "Success", 0);
                }

                IQueryable<ArCashCarrydetail> query = (await _arCashCarrydetailRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(d => !d.isdeleted);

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

                List<ArFinancePendingReverseDetailDto> rows = details.Select(MapDetail).ToList();
                return ResultHelper.Success(rows, "Success", rows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 批次同意 Reverse Review
        /// </summary>
        public async Task<Result<string>> Approve(List<string> rnoList, string approveRemark, string userId)
        {
            return await SignAsync(rnoList, approveRemark, userId, approve: true);
        }

        /// <summary>
        /// 批次駁回 Reverse Review
        /// </summary>
        public async Task<Result<string>> Reject(List<string> rnoList, string approveRemark, string userId)
        {
            if (string.IsNullOrWhiteSpace(approveRemark))
            {
                Result<string> empty = new Result<string>();
                return ResultHelper.Error(empty, "Reject remark is required");
            }

            return await SignAsync(rnoList, approveRemark, userId, approve: false);
        }

        /// <summary>
        /// 批次同意或駁回 Reverse Review（更新 flow／PostStatus；同意另取消 Post Review）
        /// </summary>
        private async Task<Result<string>> SignAsync(
            List<string> rnoList, string approveRemark, string userId, bool approve)
        {
            Result<string> result = new Result<string>();
            try
            {
                List<string> signedList = rnoList?
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim())
                    .Distinct()
                    .ToList() ?? new List<string>();

                if (signedList.Count == 0)
                {
                    return ResultHelper.Error(result, "Please select at least one record");
                }

                string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
                string reverseReview = ERSConsts.FinanceSignType.ReverseReview.ToValue();
                string postReview = ERSConsts.FinanceSignType.PostReview.ToValue();
                string approvedStatus = ERSConsts.FormStatus.Approved.ToValue();
                string rejectedStatus = ERSConsts.FormStatus.Rejected.ToValue();
                string headRejected = ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue();
                string remark = approveRemark?.Trim() ?? string.Empty;
                DateTime now = DateTime.Now;

                List<ArApprovalFlow> flows = (await _arApprovalFlowRepository.WithDetailsAsync())
                    .Where(f => !f.isdeleted
                        && signedList.Contains(f.rno)
                        && f.stepname == reverseReview
                        && f.status == pendingStatus)
                    .ToList()
                    .Where(f => IsAssignedToUser(f.aassignedemplid, userId))
                    .ToList();

                if (flows.Count == 0)
                {
                    return ResultHelper.Error(result, "No pending Reverse Review flow for current user");
                }

                List<string> signedRnos = flows.Select(f => f.rno).Distinct().ToList();

                foreach (ArApprovalFlow flow in flows)
                {
                    flow.status = approve ? approvedStatus : rejectedStatus;
                    flow.approveremplid = userId;
                    flow.comment = remark;
                    flow.approvedate = now;
                    flow.muser = userId;
                    flow.mdate = now;
                }

                await _arApprovalFlowRepository.UpdateManyAsync(flows);

                List<ArCashCarryhead> reversingCarries = (await _arCashCarryheadRepository.WithDetailsAsync())
                    .Where(c => !c.isdeleted
                        && signedRnos.Contains(c.Rno)
                        && c.PostStatus == PostStatusReversing)
                    .ToList();

                string targetPostStatus = approve ? PostStatusApprovedReversed : PostStatusPosted;
                foreach (ArCashCarryhead carry in reversingCarries)
                {
                    carry.PostStatus = targetPostStatus;
                    carry.muser = userId;
                    carry.mdate = now;
                }

                if (reversingCarries.Count > 0)
                {
                    await _arCashCarryheadRepository.UpdateManyAsync(reversingCarries);
                }

                if (approve)
                {
                    List<ArApprovalFlow> pendingPostReviews = (await _arApprovalFlowRepository.WithDetailsAsync())
                        .Where(f => !f.isdeleted
                            && signedRnos.Contains(f.rno)
                            && f.stepname == postReview
                            && f.status == pendingStatus)
                        .ToList();

                    foreach (ArApprovalFlow postFlow in pendingPostReviews)
                    {
                        postFlow.status = rejectedStatus;
                        postFlow.approveremplid = userId;
                        postFlow.comment = "Reversed Approved，Post Review Auto Rejected";
                        postFlow.approvedate = now;
                        postFlow.muser = userId;
                        postFlow.mdate = now;
                    }

                    if (pendingPostReviews.Count > 0)
                    {
                        await _arApprovalFlowRepository.UpdateManyAsync(pendingPostReviews);
                    }

                    List<ArPaymentHead> heads = (await _arPaymentHeadRepository.WithDetailsAsync())
                        .Where(h => !h.isdeleted && signedRnos.Contains(h.rno))
                        .ToList();

                    foreach (ArPaymentHead head in heads)
                    {
                        head.status = headRejected;
                        head.muser = userId;
                        head.mdate = now;
                    }

                    if (heads.Count > 0)
                    {
                        await _arPaymentHeadRepository.UpdateManyAsync(heads);
                    }
                }

                return ResultHelper.Success("OK", "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 組裝登入者 Reverse Review 待簽列表（含篩選；隱含 PostStatus=Reversing）
        /// </summary>
        private async Task<List<ArFinancePendingReverseListDto>> BuildListAsync(
            ArFinancePendingReverseQueryDto query, string userId)
        {
            string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
            string reverseReview = ERSConsts.FinanceSignType.ReverseReview.ToValue();

            List<ArApprovalFlow> flows = (await _arApprovalFlowRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(f => !f.isdeleted
                    && f.status == pendingStatus
                    && f.stepname == reverseReview)
                .ToList()
                .Where(f => IsAssignedToUser(f.aassignedemplid, userId))
                .ToList();

            if (flows.Count == 0)
            {
                return new List<ArFinancePendingReverseListDto>();
            }

            Dictionary<string, string> reverseReasonByRno = flows
                .GroupBy(f => f.rno)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.cdate).FirstOrDefault()?.comment ?? string.Empty);

            List<string> rnos = flows.Select(f => f.rno).Distinct().ToList();
            List<ArPaymentHead> heads = (await _arPaymentHeadRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(h => !h.isdeleted && rnos.Contains(h.rno))
                .ToList();

            List<ArCashCarryhead> carryHeads = (await _arCashCarryheadRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(c => !c.isdeleted
                    && rnos.Contains(c.Rno)
                    && c.PostStatus == PostStatusReversing)
                .ToList();

            List<string> carryNos = carryHeads.Select(c => c.CarryNo).Distinct().ToList();
            List<ArCashCarrydetail> details = carryNos.Count == 0
                ? new List<ArCashCarrydetail>()
                : (await _arCashCarrydetailRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(d => !d.isdeleted && carryNos.Contains(d.CarryNo))
                    .ToList();

            Dictionary<string, decimal> amountByCarry = details
                .GroupBy(d => d.CarryNo)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Actamt1));

            IEnumerable<ArCashCarryhead> filteredCarry = carryHeads;

            if (!string.IsNullOrWhiteSpace(query?.rno))
            {
                string rnoKey = query.rno.Trim().ToUpperInvariant();
                filteredCarry = filteredCarry.Where(c =>
                    !string.IsNullOrEmpty(c.Rno) && c.Rno.ToUpperInvariant().Contains(rnoKey));
            }

            if (!string.IsNullOrWhiteSpace(query?.company))
            {
                string company = query.company.Trim();
                filteredCarry = filteredCarry.Where(c => c.company == company);
            }

            if (!string.IsNullOrWhiteSpace(query?.acctant))
            {
                string acctant = query.acctant.Trim();
                filteredCarry = filteredCarry.Where(c => c.Acctant == acctant);
            }

            if (query?.startDate != null)
            {
                DateTime start = query.startDate.Value.Date;
                filteredCarry = filteredCarry.Where(c => c.PostDate != null && c.PostDate.Value.Date >= start);
            }

            if (query?.endDate != null)
            {
                DateTime end = query.endDate.Value.Date;
                filteredCarry = filteredCarry.Where(c => c.PostDate != null && c.PostDate.Value.Date <= end);
            }

            Dictionary<string, ArPaymentHead> headMap = heads.ToDictionary(h => h.rno, h => h);
            List<ArFinancePendingReverseListDto> rows = new List<ArFinancePendingReverseListDto>();

            foreach (ArCashCarryhead carry in filteredCarry)
            {
                if (!headMap.TryGetValue(carry.Rno, out ArPaymentHead head))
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

                amountByCarry.TryGetValue(carry.CarryNo, out decimal amount);
                reverseReasonByRno.TryGetValue(carry.Rno, out string reverseReason);
                rows.Add(new ArFinancePendingReverseListDto
                {
                    carryNo = carry.CarryNo,
                    company = carry.company,
                    rno = carry.Rno,
                    postDate = carry.PostDate,
                    postStatus = carry.PostStatus,
                    formType = "繳款單",
                    paymentType = head.payment_type,
                    paymentSubject = head.payment_subject,
                    baseCurr = carry.BaseCurr,
                    amount = amount,
                    applicantEmplid = head.cuser,
                    applicantName = head.applicant_name,
                    applicantDept = head.applicant_dept,
                    acctant = carry.Acctant,
                    reverseDocNo = carry.ReverseDocNo,
                    reverseReason = reverseReason ?? string.Empty
                });
            }

            return rows
                .OrderByDescending(x => x.postDate)
                .ThenBy(x => x.rno)
                .ToList();
        }

        /// <summary>
        /// 判斷 aassigned_emplid（可 ; 多人）是否含登入工號
        /// </summary>
        private static bool IsAssignedToUser(string assignedEmplid, string userId)
        {
            if (string.IsNullOrWhiteSpace(assignedEmplid) || string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return assignedEmplid
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Any(x => string.Equals(x, userId, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 入賬明細 Entity 映射為 Detail DTO
        /// </summary>
        private static ArFinancePendingReverseDetailDto MapDetail(ArCashCarrydetail d)
        {
            return new ArFinancePendingReverseDetailDto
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

            return type.payment_type_name_zhcn ?? type.payment_type_code;
        }
    }
}
