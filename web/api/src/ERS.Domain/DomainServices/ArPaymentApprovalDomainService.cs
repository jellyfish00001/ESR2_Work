using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArPayment;
using ERS.DTO.Fubon;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using static ERS.ERSConsts;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款簽核引擎（Stage1／Stage2／同意／駁回）
    /// </summary>
    public class ArPaymentApprovalDomainService : CommonDomainService, IArPaymentApprovalDomainService
    {
        private readonly IArApprovalFlowRepository _arApprovalFlowRepository;
        private readonly IArApproverRepository _arApproverRepository;
        private readonly IRepository<ArPaymentHead, Guid> _arPaymentHeadRepository;
        private readonly IRepository<ArSysPaymentItem, Guid> _paymentItemRepository;
        private readonly IRepository<ArSysPaymentType, Guid> _paymentTypeRepository;
        private readonly IBDCompanyCategoryRepository _companyCategoryRepository;
        private readonly IEmpOrgRepository _empOrgRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IObjectMapper _objectMapper;
        private readonly ILogger<ArPaymentApprovalDomainService> _logger;
        private readonly IArMailDomainService _arMailDomainService;
        private readonly IFubonDomainService _fubonDomainService;
        private readonly IRepository<ArPaymentDetail, Guid> _arPaymentDetailRepository;

        public ArPaymentApprovalDomainService(
            IArApprovalFlowRepository arApprovalFlowRepository,
            IArApproverRepository arApproverRepository,
            IRepository<ArPaymentHead, Guid> arPaymentHeadRepository,
            IRepository<ArSysPaymentItem, Guid> paymentItemRepository,
            IRepository<ArSysPaymentType, Guid> paymentTypeRepository,
            IBDCompanyCategoryRepository companyCategoryRepository,
            IEmpOrgRepository empOrgRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IObjectMapper objectMapper,
            ILogger<ArPaymentApprovalDomainService> logger,
            IArMailDomainService arMailDomainService,
            IFubonDomainService fubonDomainService,
            IRepository<ArPaymentDetail, Guid> arPaymentDetailRepository)
        {
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arApproverRepository = arApproverRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _paymentItemRepository = paymentItemRepository;
            _paymentTypeRepository = paymentTypeRepository;
            _companyCategoryRepository = companyCategoryRepository;
            _empOrgRepository = empOrgRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _objectMapper = objectMapper;
            _logger = logger;
            _arMailDomainService = arMailDomainService;
            _fubonDomainService = fubonDomainService;
            _arPaymentDetailRepository = arPaymentDetailRepository;
        }

        /// <summary>
        /// 產生第一階段簽核流程（帶入開立頁 head；對齊 ApplyApprovalFlow(CashHead)）
        /// </summary>
        public async Task<Result<List<ArApprovalFlowDto>>> GenerateStage1(ArPaymentHeadDto request, string userId)
        {
            Result<List<ArApprovalFlowDto>> result = new Result<List<ArApprovalFlowDto>>();
            try
            {
                string validateMessage = ValidateStage1Request(request);
                if (!string.IsNullOrEmpty(validateMessage))
                {
                    return ResultHelper.Error(result, validateMessage);
                }

                ArPaymentHead head = BuildHeadFromStage1Request(request, userId);
                string rno = head.rno;

                if (await HasOngoingFlow(rno))
                {
                    return ResultHelper.Error(result, $"Approval flow already ongoing: {rno}");
                }

                // 承辦／會計主檔仍查庫；單據業務欄位以頁面帶入為準（勿 FindHeadByRno 重查）
                ArSysPaymentItem item = await FindPaymentItem(head);
                string area = await _companyCategoryRepository.QueryAreaByCompany(head.company) ?? string.Empty;

                List<ArPaymentFlowStepCandidate> candidates = new List<ArPaymentFlowStepCandidate>();
                if (!string.IsNullOrWhiteSpace(item?.person_in_charge))
                {
                    ArPaymentFlowStepCandidate pic = await BuildAssigneesStep(
                        ERSConsts.FinanceSignType.PersonInCharge.ToValue(), item.person_in_charge);
                    if (pic != null)
                    {
                        candidates.Add(pic);
                    }
                }

                bool needDeptManager = await NeedDeptManagerStep(area, head.payment_type);
                if (needDeptManager)
                {
                    ArPaymentFlowStepCandidate deptStep = await BuildDeptManagerStep(head);
                    if (deptStep != null)
                    {
                        candidates.Add(deptStep);
                    }
                    else
                    {
                        _logger.LogWarning(
                            "Skip dept manager step for {Rno}: manager not found (dept={Dept}, company={Company})",
                            rno, head.applicant_dept, head.company);
                    }
                }

                decimal count = await _arApprovalFlowRepository.GetMaxCount(rno) + 1;
                if (candidates.Count == 0)
                {
                    return ResultHelper.Error(
                        result,
                        $"No Stage1 steps to create（請確認繳款事項承辦／部門主管關卡）：{rno}");
                }

                List<ArApprovalFlow> flows = await PersistFlowChain(head, candidates, count, userId);

                await SyncHeadPendingAfterStage1(head, userId);
                await TryIssueTwVirtualAccounts(head, null, true);
                await TrySendArNextMail(head, flows);

                return ResultHelper.Success(_objectMapper.Map<List<ArApprovalFlow>, List<ArApprovalFlowDto>>(flows), "Success", flows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 產生第二階段簽核流程（Job／狀態變更後呼叫）
        /// </summary>
        public async Task<Result<List<ArApprovalFlowDto>>> GenerateStage2(string rno, string userId)
        {
            Result<List<ArApprovalFlowDto>> result = new Result<List<ArApprovalFlowDto>>();
            try
            {
                if (string.IsNullOrWhiteSpace(rno))
                {
                    return ResultHelper.Error(result, "rno is required");
                }

                ArPaymentHead head = await FindHeadByRno(rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, $"Payment head not found: {rno}");
                }

                if (!IsStage2CheckStatusAllowed(head.check_status))
                {
                    return ResultHelper.Error(
                        result,
                        $"check_status must be Paid or IncorrectAmount; current={head.check_status}");
                }

                if (!await IsStage1Completed(rno))
                {
                    return ResultHelper.Error(result, "Stage1 is not completed");
                }

                if (await HasStage2Flows(rno))
                {
                    List<ArApprovalFlow> existing = await GetCurrentCountFlows(rno);
                    List<ArApprovalFlow> stage2 = existing
                        .Where(f => IsStage2Step(f.stepname))
                        .ToList();
                    return ResultHelper.Success(_objectMapper.Map<List<ArApprovalFlow>, List<ArApprovalFlowDto>>(stage2), "Stage2 already exists", stage2.Count);
                }

                if (await HasOngoingFlow(rno))
                {
                    return ResultHelper.Error(result, "Cannot append Stage2 while Stage1 still has pending/future steps");
                }

                ArSysPaymentItem item = await FindPaymentItem(head);
                List<ArPaymentFlowStepCandidate> candidates = new List<ArPaymentFlowStepCandidate>();

                if (string.Equals(head.payment_method, "CASH", StringComparison.OrdinalIgnoreCase))
                {
                    ArPaymentFlowStepCandidate fundStep = await BuildFundStep(head);
                    if (fundStep != null)
                    {
                        candidates.Add(fundStep);
                    }
                    else
                    {
                        _logger.LogWarning(
                            "Skip fund step for {Rno}: no Fund/Treasury approver for company={Company}",
                            rno, head.company);
                    }
                }

                if (!string.IsNullOrWhiteSpace(item?.person_in_charge))
                {
                    ArPaymentFlowStepCandidate pic2 = await BuildAssigneesStep(
                        ERSConsts.FinanceSignType.PersonInCharge2nd.ToValue(), item.person_in_charge);
                    if (pic2 != null)
                    {
                        candidates.Add(pic2);
                    }
                }

                if (item == null || string.IsNullOrWhiteSpace(item.finance1_pic))
                {
                    return ResultHelper.Error(result, "finance1_pic is required for Stage2");
                }

                ArPaymentFlowStepCandidate finance1 = await BuildAssigneesStep(
                    ERSConsts.FinanceSignType.Finance1.ToValue(), item.finance1_pic);
                if (finance1 == null)
                {
                    return ResultHelper.Error(result, "finance1_pic assignees not found");
                }
                candidates.Add(finance1);

                if (!string.IsNullOrWhiteSpace(item.finance2_pic))
                {
                    ArPaymentFlowStepCandidate finance2 = await BuildAssigneesStep(
                        ERSConsts.FinanceSignType.Finance2.ToValue(), item.finance2_pic);
                    if (finance2 != null)
                    {
                        candidates.Add(finance2);
                    }
                }

                if (candidates.Count == 0)
                {
                    return ResultHelper.Error(result, "No Stage2 steps to create");
                }

                decimal count = await ResolveCountForStage2(rno);
                List<ArApprovalFlow> flows = await PersistFlowChain(head, candidates, count, userId);

                head.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                head.muser = userId;
                head.mdate = DateTime.Now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);
                await TrySendArNextMail(head, flows);

                return ResultHelper.Success(_objectMapper.Map<List<ArApprovalFlow>, List<ArApprovalFlowDto>>(flows), "Success", flows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 同意當前關卡
        /// </summary>
        public async Task<Result<string>> Approve(ArApprovalFlowDto request, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.rno))
                {
                    return ResultHelper.Error(result, "rno is required");
                }

                string approverId = string.IsNullOrWhiteSpace(request.approveremplid)
                    ? userId
                    : request.approveremplid.Trim();
                if (string.IsNullOrWhiteSpace(approverId))
                {
                    return ResultHelper.Error(result, "approveremplid is required");
                }

                ArPaymentHead head = await FindHeadByRno(request.rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, $"Payment head not found: {request.rno}");
                }

                List<ArApprovalFlow> currentFlows = await GetCurrentCountFlows(request.rno);
                ArApprovalFlow current = currentFlows.FirstOrDefault(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    && IsAssignee(f.aassignedemplid, approverId));

                if (current == null)
                {
                    return ResultHelper.Error(result, "not the current signer");
                }

                EmployeeInfo employee = await _employeeInfoRepository.QueryByEmplid(approverId);
                DateTime now = DateTime.Now;
                current.status = ERSConsts.FormStatus.Approved.ToValue();
                current.approveremplid = approverId;
                current.approvername = employee?.name_a ?? employee?.name;
                current.approverdeptid = employee?.deptid;
                current.approvedate = now;
                current.comment = request.comment;
                current.muser = approverId;
                current.mdate = now;
                await _arApprovalFlowRepository.UpdateAsync(current, true);

                List<ArApprovalFlow> sameStepPending = currentFlows
                    .Where(f => f.Id != current.Id
                        && f.step == current.step
                        && f.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                    .ToList();
                foreach (ArApprovalFlow sibling in sameStepPending)
                {
                    sibling.status = ERSConsts.FormStatus.Approved.ToValue();
                    sibling.approveremplid = approverId;
                    sibling.approvername = current.approvername;
                    sibling.approverdeptid = current.approverdeptid;
                    sibling.approvedate = now;
                    sibling.comment = "Approved by peer assignee";
                    sibling.muser = approverId;
                    sibling.mdate = now;
                    await _arApprovalFlowRepository.UpdateAsync(sibling, true);
                }

                await ActivateNextStep(request.rno, current);
                await RefreshHeadStatusAfterApprove(head, request.rno, approverId);
                await TryIssueTwVirtualAccounts(head, current, false);
                await TrySendArApproveFollowUpMail(head);

                return ResultHelper.Success("OK");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 駁回（作廢單據與未完成關卡）
        /// </summary>
        public async Task<Result<string>> Reject(ArApprovalFlowDto request, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.rno))
                {
                    return ResultHelper.Error(result, "rno is required");
                }

                string approverId = string.IsNullOrWhiteSpace(request.approveremplid)
                    ? userId
                    : request.approveremplid.Trim();

                ArPaymentHead head = await FindHeadByRno(request.rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, $"Payment head not found: {request.rno}");
                }

                List<ArApprovalFlow> currentFlows = await GetCurrentCountFlows(request.rno);
                ArApprovalFlow current = currentFlows.FirstOrDefault(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    && IsAssignee(f.aassignedemplid, approverId));

                if (current == null)
                {
                    return ResultHelper.Error(result, "not the current signer");
                }

                EmployeeInfo employee = await _employeeInfoRepository.QueryByEmplid(approverId);
                DateTime now = DateTime.Now;
                current.status = ERSConsts.FormStatus.Rejected.ToValue();
                current.approveremplid = approverId;
                current.approvername = employee?.name_a ?? employee?.name;
                current.approverdeptid = employee?.deptid;
                current.approvedate = now;
                current.comment = request.comment;
                current.muser = approverId;
                current.mdate = now;
                await _arApprovalFlowRepository.UpdateAsync(current, true);

                List<ArApprovalFlow> openFlows = currentFlows
                    .Where(f => f.Id != current.Id
                        && (f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                            || f.status == ERSConsts.FormStatus.FutureApproval.ToValue()))
                    .ToList();
                foreach (ArApprovalFlow open in openFlows)
                {
                    open.status = ERSConsts.FormStatus.Rejected.ToValue();
                    open.comment = "Canceled by reject";
                    open.muser = approverId;
                    open.mdate = now;
                    await _arApprovalFlowRepository.UpdateAsync(open, true);
                }

                head.status = ERSConsts.FormStatus.Rejected.ToValue();
                head.muser = approverId;
                head.mdate = now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);
                await TrySendArRejectMail(head, request.comment, approverId);

                return ResultHelper.Success("OK");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 返回申請人（head／關卡改 returned；可再開立編輯再送出）
        /// </summary>
        public async Task<Result<string>> Return(ArApprovalFlowDto request, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.rno))
                {
                    return ResultHelper.Error(result, "rno is required");
                }

                string approverId = string.IsNullOrWhiteSpace(request.approveremplid)
                    ? userId
                    : request.approveremplid.Trim();

                ArPaymentHead head = await FindHeadByRno(request.rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, $"Payment head not found: {request.rno}");
                }

                List<ArApprovalFlow> currentFlows = await GetCurrentCountFlows(request.rno);
                ArApprovalFlow current = currentFlows.FirstOrDefault(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    && IsAssignee(f.aassignedemplid, approverId));

                if (current == null)
                {
                    return ResultHelper.Error(result, "not the current signer");
                }

                EmployeeInfo employee = await _employeeInfoRepository.QueryByEmplid(approverId);
                DateTime now = DateTime.Now;
                current.status = ERSConsts.FormStatus.Returned.ToValue();
                current.approveremplid = approverId;
                current.approvername = employee?.name_a ?? employee?.name;
                current.approverdeptid = employee?.deptid;
                current.approvedate = now;
                current.comment = request.comment;
                current.muser = approverId;
                current.mdate = now;
                await _arApprovalFlowRepository.UpdateAsync(current, true);

                List<ArApprovalFlow> openFlows = currentFlows
                    .Where(f => f.Id != current.Id
                        && (f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                            || f.status == ERSConsts.FormStatus.FutureApproval.ToValue()))
                    .ToList();
                foreach (ArApprovalFlow open in openFlows)
                {
                    open.status = ERSConsts.FormStatus.Returned.ToValue();
                    open.comment = "Canceled by return";
                    open.muser = approverId;
                    open.mdate = now;
                    await _arApprovalFlowRepository.UpdateAsync(open, true);
                }

                head.status = ERSConsts.FormStatus.Returned.ToValue();
                head.muser = approverId;
                head.mdate = now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);
                // 本期無 ReturnApply 範本；不誤用 RejectApply
                _logger.LogInformation(
                    "ArPayment Return completed for {Rno} by {Approver}; no return mail template",
                    request.rno,
                    approverId);

                return ResultHelper.Success("OK");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 查詢整單簽核流程
        /// </summary>
        public async Task<Result<List<ArApprovalFlowDto>>> GetFlowList(string rno)
        {
            Result<List<ArApprovalFlowDto>> result = new Result<List<ArApprovalFlowDto>>();
            try
            {
                if (string.IsNullOrWhiteSpace(rno))
                {
                    return ResultHelper.Error(result, "rno is required");
                }

                List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetByRno(rno);
                return ResultHelper.Success(_objectMapper.Map<List<ArApprovalFlow>, List<ArApprovalFlowDto>>(flows), "Success", flows.Count);
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 【暫存手測・串接後刪】建立最小繳款單 head（見 Controller stub TODO）
        /// </summary>
        public async Task<Result<ArPaymentHeadDto>> SeedHead(
            ArPaymentHeadDto request,
            string personInCharge,
            string finance1Pic,
            string finance2Pic,
            string userId)
        {
            Result<ArPaymentHeadDto> result = new Result<ArPaymentHeadDto>();
            try
            {
                if (request == null)
                {
                    return ResultHelper.Error(result, "request is required");
                }

                if (string.IsNullOrWhiteSpace(request.company)
                    || string.IsNullOrWhiteSpace(request.payment_method)
                    || string.IsNullOrWhiteSpace(request.payment_type)
                    || string.IsNullOrWhiteSpace(request.payment_subject))
                {
                    return ResultHelper.Error(
                        result,
                        "company, payment_method, payment_type, payment_subject are required");
                }

                // rno 欄位 varchar(15)：AP + yyMMddHHmmss = 14
                string rno = string.IsNullOrWhiteSpace(request.rno)
                    ? $"AP{DateTime.Now:yyMMddHHmmss}"
                    : request.rno.Trim();

                if (rno.Length > 15)
                {
                    return ResultHelper.Error(result, "rno max length is 15");
                }

                ArPaymentHead existing = await FindHeadByRno(rno);
                if (existing != null)
                {
                    return ResultHelper.Error(result, $"rno already exists: {rno}");
                }

                DateTime now = DateTime.Now;
                string company = request.company.Trim();
                string paymentType = request.payment_type.Trim();
                string paymentSubject = request.payment_subject.Trim();
                if (paymentSubject.Length > 10)
                {
                    return ResultHelper.Error(result, "payment_subject max length is 10");
                }

                string pic = string.IsNullOrWhiteSpace(personInCharge) ? userId : personInCharge.Trim();
                string finance1 = string.IsNullOrWhiteSpace(finance1Pic) ? userId : finance1Pic.Trim();
                string finance2 = string.IsNullOrWhiteSpace(finance2Pic) ? string.Empty : finance2Pic.Trim();

                await UpsertStubPaymentItem(company, paymentType, paymentSubject, pic, finance1, finance2, userId, now);

                ArPaymentHead head = new ArPaymentHead
                {
                    rno = rno,
                    formcode = string.IsNullOrWhiteSpace(request.formcode) ? "AR_PAY" : request.formcode.Trim(),
                    company = company,
                    payment_method = request.payment_method.Trim(),
                    payment_type = paymentType,
                    payment_subject = paymentSubject,
                    applicant_dept = request.applicant_dept,
                    applicant_name = request.applicant_name,
                    total_amount = request.total_amount,
                    status = ERSConsts.FormStatus.Temporary.ToValue(),
                    check_status = string.IsNullOrWhiteSpace(request.check_status)
                        ? ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue()
                        : request.check_status.Trim(),
                    cuser = userId,
                    cdate = now,
                    muser = userId,
                    mdate = now
                };
                head.SetCompany(head.company);
                await _arPaymentHeadRepository.InsertAsync(head, true);

                return ResultHelper.Success(_objectMapper.Map<ArPaymentHead, ArPaymentHeadDto>(head));
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 【暫存手測・串接後刪】確保繳款事項存在（僅 SeedHead 使用）
        /// </summary>
        private async Task UpsertStubPaymentItem(
            string company,
            string paymentType,
            string paymentSubject,
            string personInCharge,
            string finance1,
            string finance2,
            string userId,
            DateTime now)
        {
            ArSysPaymentItem item = await (await _paymentItemRepository.GetQueryableAsync())
                .FirstOrDefaultAsync(i =>
                    i.company == company
                    && i.payment_type_code == paymentType
                    && i.payment_subject == paymentSubject);

            if (item == null)
            {
                item = new ArSysPaymentItem
                {
                    company = company,
                    payment_type_code = paymentType,
                    payment_subject = paymentSubject,
                    payment_subject_module = "N",
                    person_in_charge = personInCharge ?? string.Empty,
                    finance1_pic = finance1 ?? string.Empty,
                    finance2_pic = finance2 ?? string.Empty,
                    isenable = "Y",
                    cuser = userId,
                    cdate = now,
                    muser = userId,
                    mdate = now
                };
                item.SetCompany(company);
                await _paymentItemRepository.InsertAsync(item, true);
                return;
            }

            item.person_in_charge = personInCharge ?? string.Empty;
            item.finance1_pic = finance1 ?? string.Empty;
            item.finance2_pic = finance2 ?? string.Empty;
            item.isenable = "Y";
            item.muser = userId;
            item.mdate = now;
            await _paymentItemRepository.UpdateAsync(item, true);
        }

        /// <summary>
        /// 【暫存手測・串接後刪】更新 check_status（見 Controller stub TODO）
        /// </summary>
        public async Task<Result<string>> UpdateCheckStatus(string rno, string checkStatus, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (string.IsNullOrWhiteSpace(rno))
                {
                    return ResultHelper.Error(result, "rno is required");
                }

                string status = (checkStatus ?? string.Empty).Trim();
                if (!IsKnownCheckStatus(status))
                {
                    return ResultHelper.Error(
                        result,
                        "check_status must be Unpaid, Paid or IncorrectAmount");
                }

                ArPaymentHead head = await FindHeadByRno(rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, $"Payment head not found: {rno}");
                }

                head.check_status = status;
                head.muser = userId;
                head.mdate = DateTime.Now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);
                return ResultHelper.Success("OK");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 依單號查繳款主檔
        /// </summary>
        /// <summary>
        /// 依 rno 查繳款單主檔
        /// </summary>
        private async Task<ArPaymentHead> FindHeadByRno(string rno)
        {
            return await (await _arPaymentHeadRepository.GetQueryableAsync())
                .FirstOrDefaultAsync(h => h.rno == rno);
        }

        /// <summary>
        /// 檢核 Stage1 開立頁必傳欄位（對照繳款單開立 header）
        /// </summary>
        private static string ValidateStage1Request(ArPaymentHeadDto request)
        {
            if (request == null)
            {
                return "request is required";
            }

            if (string.IsNullOrWhiteSpace(request.rno))
            {
                return "rno is required";
            }

            if (request.rno.Trim().Length > 15)
            {
                return "rno max length is 15";
            }

            if (string.IsNullOrWhiteSpace(request.company))
            {
                return "company is required";
            }

            if (string.IsNullOrWhiteSpace(request.payment_method))
            {
                return "payment_method is required";
            }

            if (string.IsNullOrWhiteSpace(request.payment_type))
            {
                return "payment_type is required";
            }

            if (string.IsNullOrWhiteSpace(request.payment_subject))
            {
                return "payment_subject is required";
            }

            if (request.payment_subject.Trim().Length > 10)
            {
                return "payment_subject max length is 10";
            }

            return null;
        }

        /// <summary>
        /// 以開立頁 DTO 組 Stage1 用 head（業務欄位不重查庫）
        /// </summary>
        private static ArPaymentHead BuildHeadFromStage1Request(ArPaymentHeadDto request, string userId)
        {
            DateTime now = DateTime.Now;
            ArPaymentHead head = new ArPaymentHead
            {
                rno = request.rno.Trim(),
                formcode = string.IsNullOrWhiteSpace(request.formcode) ? "AR_1" : request.formcode.Trim(),
                company = request.company.Trim(),
                payment_method = request.payment_method.Trim(),
                payment_type = request.payment_type.Trim(),
                payment_subject = request.payment_subject.Trim(),
                category = request.category,
                customer_code = request.customer_code,
                applicant_dept = request.applicant_dept,
                applicant_name = request.applicant_name,
                mobile_barcode = request.mobile_barcode,
                donate_invoice = request.donate_invoice,
                print_invoice = request.print_invoice,
                total_amount = request.total_amount,
                status = ERSConsts.FormStatus.PendingApproval.ToValue(),
                check_status = string.IsNullOrWhiteSpace(request.check_status)
                    ? ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue()
                    : request.check_status.Trim(),
                cuser = string.IsNullOrWhiteSpace(request.cuser) ? userId : request.cuser.Trim(),
                cdate = request.cdate ?? now,
                muser = userId,
                mdate = now
            };
            head.SetCompany(head.company);
            return head;
        }

        /// <summary>
        /// Stage1 後將 head 同步為 pending_approval；尚未落庫則依頁面資料新增
        /// </summary>
        private async Task SyncHeadPendingAfterStage1(ArPaymentHead headFromRequest, string userId)
        {
            DateTime now = DateTime.Now;
            ArPaymentHead existing = await FindHeadByRno(headFromRequest.rno);
            if (existing != null)
            {
                existing.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                existing.muser = userId;
                existing.mdate = now;
                await _arPaymentHeadRepository.UpdateAsync(existing, true);
                return;
            }

            // 開立頁直接送出尚未先暫存時：以頁面資料落庫 head（detail／附件仍由開立 Submit 負責）
            headFromRequest.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            headFromRequest.muser = userId;
            headFromRequest.mdate = now;
            await _arPaymentHeadRepository.InsertAsync(headFromRequest, true);
        }

        /// <summary>
        /// 依公司／類別／事項查繳款事項
        /// </summary>
        private async Task<ArSysPaymentItem> FindPaymentItem(ArPaymentHead head)
        {
            return await (await _paymentItemRepository.GetQueryableAsync())
                .FirstOrDefaultAsync(i =>
                    i.company == head.company
                    && i.payment_type_code == head.payment_type
                    && i.payment_subject == head.payment_subject);
        }

        /// <summary>
        /// 是否仍有待簽或未來簽核關
        /// </summary>
        private async Task<bool> HasOngoingFlow(string rno)
        {
            List<ArApprovalFlow> flows = await GetCurrentCountFlows(rno);
            return flows.Any(f =>
                f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                || f.status == ERSConsts.FormStatus.FutureApproval.ToValue());
        }

        /// <summary>
        /// 第一階段是否皆已同意（或無需 Stage1 關）
        /// </summary>
        private async Task<bool> IsStage1Completed(string rno)
        {
            List<ArApprovalFlow> flows = await GetCurrentCountFlows(rno);
            List<ArApprovalFlow> stage1 = flows
                .Where(f => IsStage1Step(f.stepname))
                .ToList();

            if (stage1.Count == 0)
            {
                return !flows.Any(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    || f.status == ERSConsts.FormStatus.FutureApproval.ToValue());
            }

            return stage1.All(f => f.status == ERSConsts.FormStatus.Approved.ToValue())
                && !stage1.Any(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    || f.status == ERSConsts.FormStatus.FutureApproval.ToValue());
        }

        /// <summary>
        /// 目前 count 是否已含 Stage2 關卡
        /// </summary>
        private async Task<bool> HasStage2Flows(string rno)
        {
            List<ArApprovalFlow> flows = await GetCurrentCountFlows(rno);
            return flows.Any(f => IsStage2Step(f.stepname));
        }

        /// <summary>
        /// 取得目前最大 count 的簽核關列表
        /// </summary>
        private async Task<List<ArApprovalFlow>> GetCurrentCountFlows(string rno)
        {
            List<ArApprovalFlow> all = await _arApprovalFlowRepository.GetByRno(rno);
            if (all.Count == 0)
            {
                return new List<ArApprovalFlow>();
            }

            decimal maxCount = all.Max(f => f.count);
            return all.Where(f => f.count == maxCount).OrderBy(f => f.order).ToList();
        }

        /// <summary>
        /// 決定 Stage2 寫入使用的 count
        /// </summary>
        private async Task<decimal> ResolveCountForStage2(string rno)
        {
            List<ArApprovalFlow> current = await GetCurrentCountFlows(rno);
            if (current.Count == 0)
            {
                return 1;
            }

            return current[0].count;
        }

        /// <summary>
        /// 是否為 Stage1 關卡名稱
        /// </summary>
        private static bool IsStage1Step(string stepName)
        {
            return string.Equals(stepName, ERSConsts.FinanceSignType.PersonInCharge.ToValue(), StringComparison.Ordinal)
                || string.Equals(stepName, ERSConsts.FinanceSignType.DepartmentManager.ToValue(), StringComparison.Ordinal);
        }

        /// <summary>
        /// 是否為 Stage2 關卡名稱
        /// </summary>
        private static bool IsStage2Step(string stepName)
        {
            return string.Equals(stepName, ERSConsts.FinanceSignType.Fund.ToValue(), StringComparison.Ordinal)
                || string.Equals(stepName, ERSConsts.FinanceSignType.PersonInCharge2nd.ToValue(), StringComparison.Ordinal)
                || string.Equals(stepName, ERSConsts.FinanceSignType.Finance1.ToValue(), StringComparison.Ordinal)
                || string.Equals(stepName, ERSConsts.FinanceSignType.Finance2.ToValue(), StringComparison.Ordinal);
        }

        /// <summary>
        /// check_status 是否允許產生 Stage2
        /// </summary>
        private static bool IsStage2CheckStatusAllowed(string checkStatus)
        {
            if (string.IsNullOrWhiteSpace(checkStatus))
            {
                return false;
            }

            string status = checkStatus.Trim();
            return string.Equals(
                    status,
                    ERSConsts.ArPaymentCheckStatus.Paid.ToValue(),
                    StringComparison.OrdinalIgnoreCase)
                || string.Equals(
                    status,
                    ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue(),
                    StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 是否為已知繳款狀態代碼
        /// </summary>
        private static bool IsKnownCheckStatus(string checkStatus)
        {
            return string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.Paid.ToValue(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 是否需產生部級主管關
        /// </summary>
        private async Task<bool> NeedDeptManagerStep(string area, string paymentTypeCode)
        {
            bool isTw = string.Equals(
                area, ERSConsts.InvoiceArea.TW.ToString(), StringComparison.OrdinalIgnoreCase);
            if (!isTw)
            {
                return true;
            }

            return await IsProjectLossPaymentType(paymentTypeCode);
        }

        /// <summary>
        /// 繳款類別名稱是否含遺失賠償
        /// </summary>
        private async Task<bool> IsProjectLossPaymentType(string paymentTypeCode)
        {
            if (string.IsNullOrWhiteSpace(paymentTypeCode))
            {
                return false;
            }

            ArSysPaymentType type = await (await _paymentTypeRepository.GetQueryableAsync())
                .FirstOrDefaultAsync(t => t.payment_type_code == paymentTypeCode);
            if (type == null)
            {
                return false;
            }

            string keyword = "遺失賠償";
            return ContainsKeyword(type.payment_type_name_zhtw, keyword)
                || ContainsKeyword(type.payment_type_name_zhcn, keyword)
                || ContainsKeyword(type.payment_type_name_en, keyword);
        }

        /// <summary>
        /// 字串是否含關鍵字（忽略大小寫）
        /// </summary>
        private static bool ContainsKeyword(string text, string keyword)
        {
            return !string.IsNullOrWhiteSpace(text)
                && text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// 依工號清單組一關指派資料
        /// </summary>
        private async Task<ArPaymentFlowStepCandidate> BuildAssigneesStep(string stepName, string emplidCsv)
        {
            List<string> ids = SplitIds(emplidCsv);
            if (ids.Count == 0)
            {
                return null;
            }

            List<EmployeeInfo> employees = await _employeeInfoRepository.QueryByEmplids(ids);
            List<string> names = new List<string>();
            List<string> depts = new List<string>();
            List<string> orderedIds = new List<string>();
            foreach (string id in ids)
            {
                EmployeeInfo emp = employees.FirstOrDefault(e => e.emplid == id);
                if (emp == null)
                {
                    continue;
                }

                orderedIds.Add(id);
                names.Add(emp.name_a ?? emp.name ?? id);
                depts.Add(emp.deptid ?? string.Empty);
            }

            if (orderedIds.Count == 0)
            {
                return null;
            }

            return new ArPaymentFlowStepCandidate
            {
                StepName = stepName,
                AssignedEmplids = string.Join(";", orderedIds),
                AssignedNames = string.Join(";", names),
                AssignedDeptids = string.Join(";", depts)
            };
        }

        /// <summary>
        /// 依申請部門組部級主管關
        /// </summary>
        private async Task<ArPaymentFlowStepCandidate> BuildDeptManagerStep(ArPaymentHead head)
        {
            if (string.IsNullOrWhiteSpace(head.applicant_dept))
            {
                return null;
            }

            EmpOrg org = await ResolveDepartmentOrg(head.applicant_dept, head.company);
            if (org == null || string.IsNullOrWhiteSpace(org.manager_id))
            {
                return null;
            }

            EmployeeInfo manager = await _employeeInfoRepository.QueryByEmplid(org.manager_id);
            if (manager == null)
            {
                return null;
            }

            return new ArPaymentFlowStepCandidate
            {
                StepName = ERSConsts.FinanceSignType.DepartmentManager.ToValue(),
                AssignedEmplids = manager.emplid,
                AssignedNames = manager.name_a ?? manager.name ?? manager.emplid,
                AssignedDeptids = manager.deptid ?? org.deptid
            };
        }

        /// <summary>
        /// 解析部級組織節點（tree_level 上溯）
        /// </summary>
        private async Task<EmpOrg> ResolveDepartmentOrg(string deptid, string company)
        {
            EmpOrg empOrg = await _empOrgRepository.GetDeptid(deptid, company);
            if (empOrg == null)
            {
                empOrg = await _empOrgRepository.GetDeptid(deptid);
            }

            int guard = 0;
            while (empOrg != null && empOrg.tree_level > 9 && guard < 20)
            {
                if (string.IsNullOrWhiteSpace(empOrg.uporg_code_a))
                {
                    break;
                }

                EmpOrg parent = await _empOrgRepository.GetDeptid(empOrg.uporg_code_a, company);
                if (parent == null)
                {
                    parent = await _empOrgRepository.GetDeptid(empOrg.uporg_code_a);
                }

                if (parent == null)
                {
                    break;
                }

                empOrg = parent;
                guard++;
            }

            return empOrg;
        }

        /// <summary>
        /// 依 ar_approver Fund／Treasury 組資金關
        /// </summary>
        private async Task<ArPaymentFlowStepCandidate> BuildFundStep(ArPaymentHead head)
        {
            List<ArApprover> approvers = await _arApproverRepository.GetByCompanyAndStepNames(
                head.company,
                new[]
                {
                    ERSConsts.FinanceSignType.Fund.ToValue(),
                    ERSConsts.FinanceSignType.Treasury.ToValue(),
                });
            List<string> ids = approvers
                .Select(a => a.approver_emplid)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (ids.Count == 0)
            {
                return null;
            }

            return await BuildAssigneesStep(ERSConsts.FinanceSignType.Fund.ToValue(), string.Join(";", ids));
        }

        /// <summary>
        /// 將候選關寫入 ar_approval_flow
        /// </summary>
        private async Task<List<ArApprovalFlow>> PersistFlowChain(
            ArPaymentHead head,
            List<ArPaymentFlowStepCandidate> candidates,
            decimal count,
            string userId)
        {
            DateTime now = DateTime.Now;
            List<ArApprovalFlow> flows = new List<ArApprovalFlow>();
            decimal step = 0;
            decimal order = 0;

            foreach (ArPaymentFlowStepCandidate candidate in candidates)
            {
                step++;
                order++;
                ArApprovalFlow flow = new ArApprovalFlow
                {
                    rno = head.rno,
                    step = step,
                    stepname = candidate.StepName,
                    aassignedemplid = candidate.AssignedEmplids,
                    assignedname = candidate.AssignedNames,
                    assigneddeptid = candidate.AssignedDeptids,
                    status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                    nextflowid = Guid.Empty,
                    company = head.company,
                    count = count,
                    order = order,
                    cuser = userId,
                    cdate = now,
                    muser = userId,
                    mdate = now
                };
                flow.SetId(Guid.NewGuid());
                flow.SetCompany(head.company);
                flows.Add(flow);
            }

            for (int i = 0; i < flows.Count; i++)
            {
                if (i < flows.Count - 1)
                {
                    flows[i].nextflowid = flows[i + 1].Id;
                }

                if (i == 0)
                {
                    flows[i].status = ERSConsts.FormStatus.PendingApproval.ToValue();
                }
            }

            if (flows.Count > 0)
            {
                await _arApprovalFlowRepository.InsertManyAsync(flows, true);
            }

            return flows;
        }

        /// <summary>
        /// 啟動下一 Future 關為 Pending
        /// </summary>
        private async Task ActivateNextStep(string rno, ArApprovalFlow current)
        {
            List<ArApprovalFlow> flows = await GetCurrentCountFlows(rno);
            ArApprovalFlow next = null;
            if (current.nextflowid != Guid.Empty)
            {
                next = flows.FirstOrDefault(f => f.Id == current.nextflowid);
            }

            if (next == null)
            {
                next = flows
                    .Where(f => f.order > current.order
                        && f.status == ERSConsts.FormStatus.FutureApproval.ToValue())
                    .OrderBy(f => f.order)
                    .FirstOrDefault();
            }

            if (next == null)
            {
                return;
            }

            next.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            next.mdate = DateTime.Now;
            await _arApprovalFlowRepository.UpdateAsync(next, true);
        }

        /// <summary>
        /// 同意後依關卡進度更新 head.status
        /// </summary>
        private async Task RefreshHeadStatusAfterApprove(ArPaymentHead head, string rno, string userId)
        {
            List<ArApprovalFlow> flows = await GetCurrentCountFlows(rno);
            bool hasOpen = flows.Any(f =>
                f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                || f.status == ERSConsts.FormStatus.FutureApproval.ToValue());

            if (hasOpen)
            {
                head.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            }
            else
            {
                bool hasStage2 = flows.Any(f => IsStage2Step(f.stepname));
                if (hasStage2)
                {
                    head.status = ERSConsts.FormStatus.Approved.ToValue();
                }
                else
                {
                    head.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                }
            }

            head.muser = userId;
            head.mdate = DateTime.Now;
            await _arPaymentHeadRepository.UpdateAsync(head, true);
        }

        /// <summary>
        /// 工號是否在指派清單（; 分隔）
        /// </summary>
        private static bool IsAssignee(string assignedCsv, string userId)
        {
            return SplitIds(assignedCsv)
                .Any(id => string.Equals(id, userId, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// TW 虛擬帳號產號時機（Stage1 無關卡立即產；否則等 VA 關 Approve）
        /// </summary>
        private async Task TryIssueTwVirtualAccounts(
            ArPaymentHead head,
            ArApprovalFlow approvedStep,
            bool fromGenerateStage1)
        {
            string area = await _companyCategoryRepository.QueryAreaByCompany(head.company) ?? string.Empty;
            if (!string.Equals(area, InvoiceArea.TW.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            List<ArApprovalFlow> flows = await GetCurrentCountFlows(head.rno);
            if (fromGenerateStage1)
            {
                if (flows.Any(f => IsStage1Step(f.stepname)))
                {
                    return;
                }
            }
            else if (!ShouldIssueVaOnApprove(approvedStep, flows))
            {
                return;
            }

            await IssueTwVirtualAccountsAndMail(head);
        }

        /// <summary>
        /// 是否為本期產號關（有主管則主管同意；否則承辦人同意）
        /// </summary>
        private static bool ShouldIssueVaOnApprove(ArApprovalFlow approvedStep, List<ArApprovalFlow> flows)
        {
            if (approvedStep == null)
            {
                return false;
            }

            string deptManager = FinanceSignType.DepartmentManager.ToValue();
            string personInCharge = FinanceSignType.PersonInCharge.ToValue();
            if (string.Equals(approvedStep.stepname, deptManager, StringComparison.Ordinal))
            {
                return true;
            }

            if (!string.Equals(approvedStep.stepname, personInCharge, StringComparison.Ordinal))
            {
                return false;
            }

            return !flows.Any(f => string.Equals(f.stepname, deptManager, StringComparison.Ordinal));
        }

        /// <summary>
        /// 未刪 detail 拆帳產號寫入 bank_account，並發 VA 信
        /// </summary>
        private async Task IssueTwVirtualAccountsAndMail(ArPaymentHead head)
        {
            List<ArPaymentDetail> details = await (await _arPaymentDetailRepository.GetQueryableAsync())
                .Where(d => d.rno == head.rno && !d.isdeleted)
                .OrderBy(d => d.line_no)
                .ToListAsync();

            List<FubonVirtualAccountItemDto> mailItems = new List<FubonVirtualAccountItemDto>();
            DateTime generateDate = DateTime.Now;
            DateTime now = DateTime.Now;

            foreach (ArPaymentDetail detail in details)
            {
                if (!string.IsNullOrWhiteSpace(detail.bank_account))
                {
                    continue;
                }

                decimal amount = detail.amount ?? 0;
                if (amount <= 0)
                {
                    continue;
                }

                IReadOnlyList<decimal> splits = _fubonDomainService.SplitPaymentAmounts(amount);
                List<int> seqs = new List<int>();
                for (int i = 0; i < splits.Count; i++)
                {
                    seqs.Add(await _fubonDomainService.NextBankAcctSeq());
                }

                IReadOnlyList<FubonVirtualAccountItemDto> items = _fubonDomainService.GenerateVirtualAccounts(
                    amount, seqs, generateDate);
                detail.bank_account = _fubonDomainService.JoinBankAccounts(items.Select(x => x.BankAccount));
                detail.muser = head.muser;
                detail.mdate = now;
                await _arPaymentDetailRepository.UpdateAsync(detail, true);
                mailItems.AddRange(items);
            }

            if (mailItems.Count == 0)
            {
                return;
            }

            await TrySendArVirtualAccountMail(head, mailItems);
        }

        /// <summary>
        /// Stage1／Stage2 產生後寄 AR NextApply 給當前 Pending
        /// </summary>
        private async Task TrySendArNextMail(ArPaymentHead head, List<ArApprovalFlow> flows)
        {
            ArApprovalFlow pending = flows?
                .Where(f => f.status == FormStatus.PendingApproval.ToValue())
                .OrderBy(f => f.order)
                .FirstOrDefault();
            if (pending == null || string.IsNullOrWhiteSpace(pending.aassignedemplid))
            {
                return;
            }

            MailParam mailParam = BuildArMailParam(head);
            mailParam.NextSign = pending.aassignedemplid;
            mailParam.finishToSign = false;
            await TrySendArMail(head.rno, () => _arMailDomainService.NextLevelApprovalEmail(mailParam));
        }

        /// <summary>
        /// Approve 後：有下一關寄 NextApply；Stage2 結束寄 FinishApply
        /// </summary>
        private async Task TrySendArApproveFollowUpMail(ArPaymentHead head)
        {
            List<ArApprovalFlow> flows = await GetCurrentCountFlows(head.rno);
            ArApprovalFlow pending = flows
                .Where(f => f.status == FormStatus.PendingApproval.ToValue())
                .OrderBy(f => f.order)
                .FirstOrDefault();
            if (pending != null && !string.IsNullOrWhiteSpace(pending.aassignedemplid))
            {
                MailParam nextMail = BuildArMailParam(head);
                nextMail.NextSign = pending.aassignedemplid;
                nextMail.finishToSign = false;
                await TrySendArMail(head.rno, () => _arMailDomainService.NextLevelApprovalEmail(nextMail));
                return;
            }

            if (!string.Equals(head.status, FormStatus.Approved.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            MailParam finishMail = BuildArMailParam(head);
            finishMail.finishToSign = true;
            await TrySendArMail(head.rno, () => _arMailDomainService.NextLevelApprovalEmail(finishMail));
        }

        /// <summary>
        /// 駁回寄 AR RejectApply 給申請人
        /// </summary>
        private async Task TrySendArRejectMail(ArPaymentHead head, string comment, string approverId)
        {
            MailParam mailParam = BuildArMailParam(head);
            mailParam.remark = comment;
            mailParam.signUser = approverId;
            await TrySendArMail(head.rno, () => _arMailDomainService.RejectEmail(mailParam));
        }

        /// <summary>
        /// 虛擬帳號信（QR PNG 附件）；發信失敗只 log
        /// </summary>
        private async Task TrySendArVirtualAccountMail(
            ArPaymentHead head,
            IReadOnlyList<FubonVirtualAccountItemDto> items)
        {
            StringBuilder listHtml = new StringBuilder();
            List<MailFile> files = new List<MailFile>();
            foreach (FubonVirtualAccountItemDto item in items)
            {
                listHtml.Append("帳號 ")
                    .Append(item.BankAccount)
                    .Append("　金額 ")
                    .Append(item.Amount)
                    .Append("<br/>");
                byte[] png = _fubonDomainService.GenerateQrCodePng(item.TwqrpPayload);
                files.Add(new MailFile
                {
                    file = new MemoryStream(png),
                    fileName = "VA_" + item.BankAccount + ".png"
                });
            }

            MailParam mailParam = BuildArMailParam(head);
            mailParam.remark = listHtml.ToString();
            mailParam.files = files;
            await TrySendArMail(head.rno, () => _arMailDomainService.VirtualAccountEmail(mailParam));
        }

        /// <summary>
        /// 組繳款 AR MailParam
        /// </summary>
        private static MailParam BuildArMailParam(ArPaymentHead head)
        {
            string formcode = head.formcode;
            if (string.IsNullOrWhiteSpace(formcode))
            {
                formcode = "AR_1";
            }

            string cdate = DateTime.Now.ToString("yyyy-MM-dd");
            if (head.cdate.HasValue)
            {
                cdate = head.cdate.Value.ToString("yyyy-MM-dd");
            }

            return new MailParam
            {
                company = head.company,
                rno = head.rno,
                formcode = formcode,
                cuser = head.cuser,
                cdate = cdate
            };
        }

        /// <summary>
        /// 發信失敗只 log，不擋簽核
        /// </summary>
        private async Task TrySendArMail(string rno, Func<Task> send)
        {
            try
            {
                await send();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AR approval mail failed for {Rno}", rno);
            }
        }

        /// <summary>
        /// 以分號拆分工號清單
        /// </summary>
        private static List<string> SplitIds(string csv)
        {
            if (string.IsNullOrWhiteSpace(csv))
            {
                return new List<string>();
            }

            return csv.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
