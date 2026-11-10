using ERS.DTO;
using ERS.DTO.ArFinancePendingAccount;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using static ERS.ERSConsts;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款報表
    /// </summary>
    public class ArReportDomainService : CommonDomainService, IArReportDomainService
    {
        private readonly IArPaymentHeadRepository _arPaymentHeadRepository;
        private readonly IArApprovalFlowRepository _arApprovalFlowRepository;
        private readonly IArCashCarryheadRepository _arCashCarryheadRepository;
        private readonly IArCashCarryDetailRepository _arCashCarryDetailRepository;

        private readonly IArApproverRepository _arApproverRepository;
        private readonly IBDCompanyCategoryRepository _companyCategoryRepository;
        private readonly IEmpOrgRepository _empOrgRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IBDTreelevelRepository _bdTreelevelRepository;
        private readonly IObjectMapper _objectMapper;
        private readonly ILogger<ArPaymentApprovalDomainService> _logger;
        private readonly IArMailDomainService _arMailDomainService;
        private readonly IFubonDomainService _fubonDomainService;
        private readonly IRepository<ArPaymentDetail, Guid> _arPaymentDetailRepository;

        public ArReportDomainService(
            IArPaymentHeadRepository arPaymentHeadRepository,
            IArApprovalFlowRepository arApprovalFlowRepository,
            IArCashCarryheadRepository arCashCarryheadRepository,
            IArCashCarryDetailRepository arCashCarryDetailRepository,

            IArApproverRepository arApproverRepository,
            IBDCompanyCategoryRepository companyCategoryRepository,
            IEmpOrgRepository empOrgRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDTreelevelRepository bdTreelevelRepository,
            IObjectMapper objectMapper,
            ILogger<ArPaymentApprovalDomainService> logger,
            IArMailDomainService arMailDomainService,
            IFubonDomainService fubonDomainService,
            IRepository<ArPaymentDetail, Guid> arPaymentDetailRepository)
        {
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arCashCarryheadRepository = arCashCarryheadRepository;
            _arCashCarryDetailRepository = arCashCarryDetailRepository;

            _arApproverRepository = arApproverRepository;
            _companyCategoryRepository = companyCategoryRepository;
            _empOrgRepository = empOrgRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _bdTreelevelRepository = bdTreelevelRepository;
            _objectMapper = objectMapper;
            _logger = logger;
            _arMailDomainService = arMailDomainService;
            _fubonDomainService = fubonDomainService;
            _arPaymentDetailRepository = arPaymentDetailRepository;
        }

        /// <summary>
        /// 待簽核入賬列表分頁查詢
        /// </summary>
        public async Task<Result<List<ArFinancePendingAccountListDto>>> QueryList(
            Request<ArFinancePendingAccountQueryDto> request, string userId , string stepname)
        {
            Result<List<ArFinancePendingAccountListDto>> result = new Result<List<ArFinancePendingAccountListDto>>();
            try
            {
                List<ArFinancePendingAccountListDto> all = await BuildListAsync(request?.data, userId, stepname);
                int total = all.Count;
                int pageIndex = request?.pageIndex > 0 ? request.pageIndex : 1;
                int pageSize = request?.pageSize > 0 ? request.pageSize : 10;
                List<ArFinancePendingAccountListDto> page = all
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
        /// 入賬明細查詢
        /// </summary>
        public async Task<Result<List<ArFinancePendingAccountDetailDto>>> QueryDetail(string carryheadId)
        {
            Result<List<ArFinancePendingAccountDetailDto>> result = new Result<List<ArFinancePendingAccountDetailDto>>();
            try
            {
                if (!Guid.TryParse(carryheadId, out Guid headId))
                {
                    return ResultHelper.Error(result, "Invalid carryheadId format");
                }

                List<ArCashCarrydetail> detailList = await _arCashCarryDetailRepository.GetByCarryHeadIdAsyncList(headId);

                // 無 AutoMapper profile，沿用入賬報表的手動映射
                List<ArFinancePendingAccountDetailDto> detailListDto = detailList
                    .Select(ArAccountReportDomainService.MapDetail)
                    .ToList();
                return ResultHelper.Success(detailListDto, "Success", detailListDto.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 批次同意 Post Review
        /// </summary>
        public async Task<Result<string>> Approve(List<string> rnoList, string approveRemark, string userId)
        {
            return await SignAsync(rnoList, approveRemark, userId, approve: true);
        }

        /// <summary>
        /// 批次駁回 Post Review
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
        /// 批次同意 Reverse Review（Reversing → ApprovedReversed）
        /// </summary>
        public async Task<Result<string>> ReverseApprove(List<string> rnoList, string approveRemark, string userId)
        {
            return await ReverseSignAsync(rnoList, approveRemark, userId, approve: true);
        }

        /// <summary>
        /// 批次駁回 Reverse Review（Reversing → Posted）
        /// </summary>
        public async Task<Result<string>> ReverseReject(List<string> rnoList, string approveRemark, string userId)
        {
            if (string.IsNullOrWhiteSpace(approveRemark))
            {
                Result<string> empty = new Result<string>();
                return ResultHelper.Error(empty, "Reject remark is required");
            }

            return await ReverseSignAsync(rnoList, approveRemark, userId, approve: false);
        }

        /// <summary>
        /// 組裝登入者 Post Review 待簽入賬列表（含篩選）
        /// </summary>
        private async Task<List<ArFinancePendingAccountListDto>> BuildListAsync(
            ArFinancePendingAccountQueryDto query, string userId, string stepname)
        {
            // 抓取 User ID 所需入帳，rno 查詢從 簽核流程就直接過濾掉
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetFlowByStepNameAndStepCount(
                ERSConsts.FormStatus.PendingApproval.ToValue(), stepname, userId, query.rno);

            if (flows.Count == 0)
            {
                return new List<ArFinancePendingAccountListDto>();
            }

            // 所有吻合的單號
            List<string> rnos = flows.Select(f => f.rno).Distinct().ToList();

            // Step 1: 先按 paymentType/paymentSubject 過濾 heads（範圍最小）；Reverse 清單事項為模糊比對
            bool isReverseList = stepname == ERSConsts.FinanceSignType.ReverseReview.ToValue();
            List<ArPaymentHead> heads = await _arPaymentHeadRepository.GetByRnoWithPaymentFiltersAsync(
                rnos,
                query?.paymentType,
                query?.paymentSubject,
                isReverseList);

            if (heads.Count == 0)
            {
                return new List<ArFinancePendingAccountListDto>();
            }

            // Step 2: 從過濾後的 heads 提取 rno，減少 carryHeads 查詢範圍
            List<string> filteredRnos = heads.Select(h => h.rno).Distinct().ToList();

            // Step 3: 用過濾後的 rno 查 carryHeads（再過濾 company/acctant/date）
            List<ArCashCarryhead> carryHeads = await _arCashCarryheadRepository.GetByRnoWithFiltersAsync(
                filteredRnos,
                query?.company,
                query?.acctant,
                query?.startDate,
                query?.endDate);

            // Reverse 清單只列 Reversing；同 rno 有 DR／SA 時其餘入賬不重複出現
            if (isReverseList)
            {
                carryHeads = carryHeads
                    .Where(c => StringHelper.EqualsEnum(c.PostStatus, ERSConsts.CashCarryDetailStatusEnum.Reversing))
                    .ToList();
            }

            if (carryHeads.Count == 0)
            {
                return new List<ArFinancePendingAccountListDto>();
            }

            List<string> carryNos = carryHeads.Select(c => c.CarryNo).Distinct().ToList();

            List<ArCashCarrydetail> details = carryNos.Count == 0
                ? new List<ArCashCarrydetail>()
                : await _arCashCarryDetailRepository.GetByCarryNoAsyncList(carryNos);

            // 設定字典以便後續資料組裝
            Dictionary<string, ArPaymentHead> headMap = heads.ToDictionary(h => h.rno, h => h);

            // 簽核意見 reverse
            Dictionary<string, string> reverseReasonByRno = flows
                .GroupBy(f => f.rno)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.cdate).FirstOrDefault()?.comment ?? string.Empty);

            // 借貸兩邊加總會變兩倍，與入賬報表一致只加貸方
            Dictionary<string, decimal> amountByCarry = details
                .GroupBy(d => d.CarryNo)
                .ToDictionary(g => g.Key, g => ArAccountReportDomainService.SumCreditAmount(g));

            List<ArFinancePendingAccountListDto> rows = new List<ArFinancePendingAccountListDto>();
            foreach (ArCashCarryhead carry in carryHeads)
            {
                if (!headMap.TryGetValue(carry.Rno, out ArPaymentHead head))
                {
                    continue;
                }

                amountByCarry.TryGetValue(carry.CarryNo, out decimal amount);
                reverseReasonByRno.TryGetValue(carry.Rno, out string reverseReason);
                rows.Add(new ArFinancePendingAccountListDto
                {
                    carryHeadId = carry.Id,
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
        /// 批次同意或駁回 Post Review
        /// </summary>
        private async Task<Result<string>> SignAsync(List<string> rnoList, string approveRemark, string userId, bool approve)
        {
            Result<string> result = new Result<string>();
            try
            {
                // 簽核流程查詢
                List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetFlowRnoListCount(
                    ERSConsts.FormStatus.PendingApproval.ToValue(), ERSConsts.FinanceSignType.PostReview.ToValue(), userId, rnoList);

                if (flows.Count == 0)
                {
                    return ResultHelper.Error(result, "No pending Post Review flow for current user");
                }

                foreach (ArApprovalFlow flow in flows)
                {
                    flow.status = approve ? ERSConsts.FormStatus.Approved.ToValue() : ERSConsts.FormStatus.Rejected.ToValue();
                    flow.approveremplid = userId;
                    flow.comment = approveRemark?.Trim() ?? string.Empty;
                    flow.approvedate = DateTime.Now;
                    flow.muser = userId;
                    flow.mdate = DateTime.Now;
                }

                // 更新簽核
                await _arApprovalFlowRepository.UpdateManyAsync(flows);

                // 同步更新 ArPaymentHead
                List<string> signedRnos = flows.Select(f => f.rno).Distinct().ToList();
                List<ArPaymentHead> heads = await _arPaymentHeadRepository.GetByRnoAsyncList(signedRnos);

                // Post Review 確認入賬結果：同意 confirmed_posted_approved、駁回 confirmed_posted_rejected
                string headStatus = ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue();
                if (approve)
                {
                    headStatus = ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue();
                }

                foreach (ArPaymentHead head in heads)
                {
                    head.status = headStatus;
                    head.muser = userId;
                    head.mdate = DateTime.Now;
                }

                // 更新單據狀態
                await _arPaymentHeadRepository.UpdateManyAsync(heads);

                foreach (ArPaymentHead head in heads)
                {
                    await SendPostReviewMail(head, userId, approveRemark, approve);
                }

                return ResultHelper.Success(result.data, "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// Post Review 結果通知入帳會計；寄信失敗不影響簽核結果
        /// </summary>
        private async Task SendPostReviewMail(ArPaymentHead head, string userId, string approveRemark, bool approve)
        {
            MailParam mailParam = new MailParam
            {
                company = head.company,
                rno = head.rno,
                formcode = head.formcode,
                cuser = head.cuser,
                signUser = userId,
                remark = approveRemark?.Trim() ?? string.Empty
            };
            try
            {
                if (approve)
                {
                    await _arMailDomainService.AgreeCreditEmail(mailParam);
                }
                else
                {
                    await _arMailDomainService.RejectCreditEmail(mailParam);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AR post review mail failed for {Rno}", head.rno);
            }
        }

        /// <summary>
        /// 批次同意或駁回 Reverse Review，同步更新入賬狀態與單據狀態
        /// </summary>
        private async Task<Result<string>> ReverseSignAsync(
            List<string> rnoList, string approveRemark, string userId, bool approve)
        {
            Result<string> result = new Result<string>();
            try
            {
                List<string> rnos = (rnoList ?? new List<string>())
                    .Where(r => !string.IsNullOrWhiteSpace(r))
                    .Select(r => r.Trim())
                    .Distinct()
                    .ToList();
                if (rnos.Count == 0)
                {
                    return ResultHelper.Error(result, "rnoList is required");
                }

                string pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();
                string reverseReview = ERSConsts.FinanceSignType.ReverseReview.ToValue();
                string postReview = ERSConsts.FinanceSignType.PostReview.ToValue();

                // 簽核人可能多人以分號併存，先撈同 rno 待簽關卡再比對登入者
                List<ArApprovalFlow> pendingFlows = await _arApprovalFlowRepository.GetListAsync(
                    f => rnos.Contains(f.rno) && f.status == pendingStatus && !f.isdeleted);
                List<ArApprovalFlow> flows = pendingFlows
                    .Where(f => f.stepname == reverseReview && IsAssignedTo(f.aassignedemplid, userId))
                    .ToList();
                if (flows.Count == 0)
                {
                    return ResultHelper.Error(result, "No pending Reverse Review flow for current user");
                }

                DateTime now = DateTime.Now;
                foreach (ArApprovalFlow flow in flows)
                {
                    flow.status = approve ? ERSConsts.FormStatus.Approved.ToValue() : ERSConsts.FormStatus.Rejected.ToValue();
                    flow.approveremplid = userId;
                    flow.comment = approveRemark?.Trim() ?? string.Empty;
                    flow.approvedate = now;
                    flow.muser = userId;
                    flow.mdate = now;
                }

                List<string> signedRnos = flows.Select(f => f.rno).Distinct().ToList();
                List<ArApprovalFlow> changedFlows = new List<ArApprovalFlow>(flows);
                if (approve)
                {
                    // Reverse 同意後原入賬結果作廢，同 rno 待簽 Post Review 一併取消
                    List<ArApprovalFlow> postReviewFlows = pendingFlows
                        .Where(f => f.stepname == postReview && signedRnos.Contains(f.rno))
                        .ToList();
                    foreach (ArApprovalFlow flow in postReviewFlows)
                    {
                        flow.status = ERSConsts.FormStatus.Canceled.ToValue();
                        flow.comment = "Canceled by reverse approved";
                        flow.muser = userId;
                        flow.mdate = now;
                    }

                    changedFlows.AddRange(postReviewFlows);
                }

                // 更新簽核
                await _arApprovalFlowRepository.UpdateManyAsync(changedFlows);

                // 同步更新入賬狀態：同意 ApprovedReversed、駁回退回 Posted
                List<ArCashCarryhead> carries = (await _arCashCarryheadRepository.GetByRnoAsyncList(signedRnos))
                    .Where(c => !c.isdeleted
                        && StringHelper.EqualsEnum(c.PostStatus, ERSConsts.CashCarryDetailStatusEnum.Reversing))
                    .ToList();
                foreach (ArCashCarryhead carry in carries)
                {
                    carry.PostStatus = approve
                        ? ERSConsts.CashCarryDetailStatusEnum.ApprovedReversed.ToString()
                        : ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
                    carry.muser = userId;
                    carry.mdate = now;
                }

                await _arCashCarryheadRepository.UpdateManyAsync(carries);

                // 同意才改單據狀態；駁回維持原狀
                if (approve)
                {
                    List<ArPaymentHead> heads = await _arPaymentHeadRepository.GetByRnoAsyncList(signedRnos);
                    foreach (ArPaymentHead head in heads)
                    {
                        head.status = ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue();
                        head.muser = userId;
                        head.mdate = now;
                    }

                    await _arPaymentHeadRepository.UpdateManyAsync(heads);
                }

                return ResultHelper.Success(result.data, "Success");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 登入者是否在簽核人清單（多人以分號併存）
        /// </summary>
        private static bool IsAssignedTo(string aassignedemplid, string userId)
        {
            if (string.IsNullOrWhiteSpace(aassignedemplid) || string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return aassignedemplid
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Any(id => string.Equals(id, userId.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}
