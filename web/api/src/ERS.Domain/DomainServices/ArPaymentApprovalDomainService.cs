using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArApprovalFlow;
using ERS.DTO.ArCashCarryDetail;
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
using Volo.Abp.Uow;
using static ERS.ERSConsts;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款簽核引擎（Stage1／Stage2／同意／駁回）
    /// </summary>
    public class ArPaymentApprovalDomainService : CommonDomainService, IArPaymentApprovalDomainService
    {
        private const string LegacyTreasuryStepName = "Treasure";
        private readonly IArApprovalFlowRepository _arApprovalFlowRepository;
        private readonly IArApproverRepository _arApproverRepository;
        private readonly IArPaymentHeadRepository _arPaymentHeadRepository;
        private readonly IArPaymentItemRepository _paymentItemRepository;
        private readonly IBDCompanyCategoryRepository _companyCategoryRepository;
        private readonly IEmpOrgRepository _empOrgRepository;
        private readonly IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IBDTreelevelRepository _bdTreelevelRepository;
        private readonly IObjectMapper _objectMapper;
        private readonly ILogger<ArPaymentApprovalDomainService> _logger;
        private readonly IArMailDomainService _arMailDomainService;
        private readonly IFubonDomainService _fubonDomainService;
        private readonly IArBankStmtDomainService _bankStmtDomainService;
        private readonly IArPaymentDetailRepository _arPaymentDetailRepository;
        private readonly IArCashCarryHeadDetailDomainService _arCashCarryHeadDetailDomainService;
        private readonly IArCashCarryDomainService _arCashCarryDomainService;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IAppConfigRepository _appConfigRepository;
        private readonly IArApproverDomainService _arApproverDomainService;
        private readonly IMailLogRepository _mailLogRepository;
        private readonly Common.EmailHelper _emailHelper;
        private HashSet<string> _treeLevelNamesCache;

        public ArPaymentApprovalDomainService(
            IArApprovalFlowRepository arApprovalFlowRepository,
            IArApproverRepository arApproverRepository,
            IArPaymentHeadRepository arPaymentHeadRepository,
            IArPaymentItemRepository paymentItemRepository,
            IBDCompanyCategoryRepository companyCategoryRepository,
            IEmpOrgRepository empOrgRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDTreelevelRepository bdTreelevelRepository,
            IObjectMapper objectMapper,
            ILogger<ArPaymentApprovalDomainService> logger,
            IArMailDomainService arMailDomainService,
            IFubonDomainService fubonDomainService,
            IArBankStmtDomainService bankStmtDomainService,
            IArPaymentDetailRepository arPaymentDetailRepository,
            IArCashCarryHeadDetailDomainService arCashCarryHeadDetailDomainService,
            IArCashCarryDomainService arCashCarryDomainService,
            IUnitOfWorkManager unitOfWorkManager,
            IAppConfigRepository appConfigRepository,
            IArApproverDomainService arApproverDomainService,
            IMailLogRepository mailLogRepository,
            Common.EmailHelper emailHelper)
        {
            _arApprovalFlowRepository = arApprovalFlowRepository;
            _arApproverRepository = arApproverRepository;
            _arPaymentHeadRepository = arPaymentHeadRepository;
            _paymentItemRepository = paymentItemRepository;
            _companyCategoryRepository = companyCategoryRepository;
            _empOrgRepository = empOrgRepository;
            _employeeInfoRepository = employeeInfoRepository;
            _bdTreelevelRepository = bdTreelevelRepository;
            _objectMapper = objectMapper;
            _logger = logger;
            _arMailDomainService = arMailDomainService;
            _fubonDomainService = fubonDomainService;
            _bankStmtDomainService = bankStmtDomainService;
            _arPaymentDetailRepository = arPaymentDetailRepository;
            _arCashCarryHeadDetailDomainService = arCashCarryHeadDetailDomainService;
            _arCashCarryDomainService = arCashCarryDomainService;
            _unitOfWorkManager = unitOfWorkManager;
            _appConfigRepository = appConfigRepository;
            _arApproverDomainService = arApproverDomainService;
            _mailLogRepository = mailLogRepository;
            _emailHelper = emailHelper;
        }

        /// <summary>
        /// 產生第一階段簽核流程（帶入開立頁 head；對齊 ApplyApprovalFlow(CashHead)）
        /// </summary>
        public async Task<Result<List<ArApprovalFlowDto>>> GenerateStage1(ArPaymentHead head, string userId)
        {
            Result<List<ArApprovalFlowDto>> result = new Result<List<ArApprovalFlowDto>>();
            try
            {
                string validateMessage = ValidateStage1Request(head);
                if (!string.IsNullOrEmpty(validateMessage))
                {
                    return ResultHelper.Error(result, validateMessage);
                }

                if (await HasOngoingFlow(head.rno))
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-FlowOngoing", head.rno]);
                }

                // 承辦／會計主檔仍查庫；單據業務欄位以頁面帶入為準（勿 FindHeadByRno 重查）
                ArSysPaymentItem item = await FindPaymentItem(head);
                string area = await _companyCategoryRepository.QueryAreaByCompany(head.company) ?? string.Empty;

                // 承辦人關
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

                // 部級主管關
                bool isTw = string.Equals(
                    area, ERSConsts.InvoiceArea.TW.ToString(), StringComparison.OrdinalIgnoreCase);
                bool needDeptManager = NeedDeptManagerStep(area, head.payment_type);
                if (needDeptManager)
                {
                    ArPaymentFlowStepCandidate deptStep = await BuildDeptManagerStep(head);
                    if (deptStep != null)
                    {
                        candidates.Add(deptStep);
                    }
                    else if (!isTw)
                    {
                        return ResultHelper.Error(result, L["ArPaymentApproval-DeptManagerRequired", head.rno]);
                    }
                    else
                    {
                        _logger.LogWarning(
                            "Skip dept manager step for {Rno}: manager not found (dept={Dept}, company={Company})",
                            head.rno, head.applicant_dept, head.company);
                    }
                }

                decimal count = await _arApprovalFlowRepository.GetMaxCount(head.rno) + 1;
                if (isTw && candidates.Count == 0)
                {
                    // TW 第一階段無任何關卡即繳款事項未設承辦人
                    return ResultHelper.Error(result, L["ArPaymentApproval-TwPersonInChargeRequired", head.rno]);
                }

                // 已繳款／金額有誤，或現金（無論繳款狀態）→ 同次產第二階段；失敗整筆不寫入
                List<ArPaymentFlowStepCandidate> stage2Candidates = null;
                if (ShouldGenerateStage2OnSubmit(head.check_status, head.payment_method))
                {
                    stage2Candidates = new List<ArPaymentFlowStepCandidate>();
                    string stage2Error = await BuildStage2Candidates(head, item, stage2Candidates);
                    if (!string.IsNullOrEmpty(stage2Error))
                    {
                        return ResultHelper.Error(result, stage2Error);
                    }
                }

                // 寫入第一階段，有第二階段接續寫入
                List<ArApprovalFlow> flows = await PersistFlowChain(head, candidates, count, userId);

                await SyncHeadPendingAfterStage1(head, userId);
                if (stage2Candidates != null)
                {
                    ArPaymentHead savedHead = await FindHeadByRno(head.rno);
                    List<ArApprovalFlow> stage2Flows = await PersistStage2Flows(savedHead, stage2Candidates, userId);
                    flows.AddRange(stage2Flows);
                }

                // 虛擬帳號與通知信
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
        /// 產生第二階段簽核流程（收款狀態變更後呼叫；第一階段未完成時第一關為 future）
        /// </summary>
        public async Task<Result<List<ArApprovalFlowDto>>> GenerateStage2(string rno, string userId)
        {
            Result<List<ArApprovalFlowDto>> result = new Result<List<ArApprovalFlowDto>>();
            try
            {
                if (string.IsNullOrWhiteSpace(rno))
                {
                    return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
                }

                // 檢核單據與收款狀態
                ArPaymentHead head = await FindHeadByRno(rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-HeadNotFound", rno]);
                }

                if (!IsStage2CheckStatusAllowed(head.check_status))
                {
                    return ResultHelper.Error(
                        result,
                        L["ArPaymentApproval-Stage2CheckStatusInvalid", head.check_status]);
                }

                // 已有進行中 Stage2 則不重產；補繳刪後續關後暫無 open Stage2，待 Job 再呼叫時可 append
                if (await HasOpenStage2Flows(rno))
                {
                    List<ArApprovalFlow> existing = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
                    List<ArApprovalFlow> stage2 = existing
                        .Where(f => IsStage2Step(f.stepname))
                        .ToList();
                    return ResultHelper.Success(_objectMapper.Map<List<ArApprovalFlow>, List<ArApprovalFlowDto>>(stage2), "Stage2 already exists", stage2.Count);
                }

                // 暫存／駁回／取消／返回單無進行中關卡，會被誤判為第一階段已完成
                if (!string.Equals(
                        head.status,
                        ERSConsts.FormStatus.PendingApproval.ToValue(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    return ResultHelper.Error(
                        result,
                        L["ArPaymentApproval-Stage2HeadStatusInvalid", head.status]);
                }

                // 組關卡並寫入
                ArSysPaymentItem item = await FindPaymentItem(head);
                List<ArPaymentFlowStepCandidate> candidates = new List<ArPaymentFlowStepCandidate>();
                string stage2Error = await BuildStage2Candidates(head, item, candidates);
                if (!string.IsNullOrEmpty(stage2Error))
                {
                    return ResultHelper.Error(result, stage2Error);
                }

                List<ArApprovalFlow> flows = await PersistStage2Flows(head, candidates, userId);
                bool stage2Started = flows.Count > 0
                    && flows[0].status == ERSConsts.FormStatus.PendingApproval.ToValue();
                if (!stage2Started)
                {
                    // 第一階段未完成：第二階段先 future，待第一階段最後一關同意後由 ActivateNextStep 接續
                    return ResultHelper.Success(_objectMapper.Map<List<ArApprovalFlow>, List<ArApprovalFlowDto>>(flows), "Success", flows.Count);
                }

                // AR01 只有待簽關已是會計初審一時才結案；資金／承辦人二次仍待人簽
                if (await TryCloseNoNeedPostStage2(head, rno, userId))
                {
                    await TrySendArApproveFollowUpMail(head);
                    List<ArApprovalFlow> closed = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
                    List<ArApprovalFlow> stage2Closed = closed
                        .Where(f => IsStage2Step(f.stepname))
                        .ToList();
                    return ResultHelper.Success(
                        _objectMapper.Map<List<ArApprovalFlow>, List<ArApprovalFlowDto>>(stage2Closed),
                        "Success",
                        stage2Closed.Count);
                }

                // head 轉待簽並通知
                head.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                head.muser = userId;
                head.mdate = DateTime.Now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);
                await TryGenerateCarryOnEnterFinance1(head, rno, userId);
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
                    return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
                }

                // 找出簽核人的待簽關
                string approverId = string.IsNullOrWhiteSpace(request.approveremplid)
                    ? userId
                    : request.approveremplid.Trim();
                if (string.IsNullOrWhiteSpace(approverId))
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-ApproverRequired"]);
                }

                ArPaymentHead head = await FindHeadByRno(request.rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-HeadNotFound", request.rno]);
                }

                List<ArApprovalFlow> currentFlows = await _arApprovalFlowRepository.GetCurrentCountByRno(request.rno);
                ArApprovalFlow current = currentFlows.FirstOrDefault(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    && StringHelper.ContainsId(f.aassignedemplid, approverId));

                if (current == null)
                {
                    return ResultHelper.Error(result, L["notTheCurrentSigner"]);
                }

                // Finance 1 同意前檢核入賬明細
                bool isInvite = (request.inviteMethod == -1 || request.inviteMethod == 1)
                    && !string.IsNullOrWhiteSpace(request.inviteEmplid);
                bool approvesCurrent = !isInvite || request.inviteMethod == 1;
                bool isFinance1Approve = approvesCurrent && IsCarryFinance1Step(head, current);
                if (isFinance1Approve)
                {
                    Result<List<string>> carryCheck =
                        await _arCashCarryDomainService.ValidateForFinance1Async(request.rno);
                    if (carryCheck.status != 1)
                    {
                        return ResultHelper.Error(result, carryCheck.message);
                    }
                }

                EmployeeInfo employee = await _employeeInfoRepository.QueryByEmplid(approverId);
                DateTime now = DateTime.Now;

                // 邀簽（對齊請款 ApprovalFlowDomainService.Approve）
                if (isInvite)
                {
                    await ProcessInviteOnApprove(request, current, employee, approverId, now);
                    if (request.inviteMethod == 1)
                    {
                        // After 視同當前關已同意
                        await RefreshHeadStatusAfterApprove(head, request.rno, approverId);
                        await TryIssueTwVirtualAccounts(head, current, false);
                        await FillNonTwBankNames(head, current, approverId);
                        await TrySetCarryAcctant(isFinance1Approve, request.rno, approverId);
                        if (!isFinance1Approve)
                        {
                            await TryGenerateCarryOnEnterFinance1(head, request.rno, approverId);
                        }
                    }

                    List<ArApprovalFlow> afterInvite = await _arApprovalFlowRepository.GetCurrentCountByRno(request.rno);
                    await TrySendArNextMail(head, afterInvite);
                    return ResultHelper.Success("OK");
                }

                // 當前關與同關其他人一併同意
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

                // 推進下一關；AR01 走到會計初審一才由 system 結案
                await ActivateNextStep(request.rno, current);
                await TryCloseNoNeedPostStage2(head, request.rno, approverId);
                await RefreshHeadStatusAfterApprove(head, request.rno, approverId);

                // 虛擬帳號、入賬明細與通知信
                await TryIssueTwVirtualAccounts(head, current, false);
                await FillNonTwBankNames(head, current, approverId);
                await TrySetCarryAcctant(isFinance1Approve, request.rno, approverId);
                if (!isFinance1Approve)
                {
                    await TryGenerateCarryOnEnterFinance1(head, request.rno, approverId);
                }

                await TrySendArApproveFollowUpMail(head);

                return ResultHelper.Success("OK");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 同意時寫入邀簽關（before／after；對齊請款 Approve 邀簽段）
        /// </summary>
        private async Task ProcessInviteOnApprove(
            ArApprovalFlowDto request,
            ArApprovalFlow currentFlow,
            EmployeeInfo employeeInfo,
            string userId,
            DateTime now)
        {
            EmployeeInfo inviteEmployee = await _employeeInfoRepository.QueryByEmplid(request.inviteEmplid);
            if (inviteEmployee == null)
            {
                throw new InvalidOperationException(L["ArPaymentApproval-InviteEmployeeNotFound", request.inviteEmplid]);
            }

            string inviteByName = employeeInfo?.name_a ?? employeeInfo?.name ?? userId;
            Guid flowId = currentFlow.Id;

            // Before 留邀簽人紀錄
            if (request.inviteMethod == -1)
            {
                ArApprovalFlow inviteByFlow = new ArApprovalFlow
                {
                    rno = currentFlow.rno,
                    step = currentFlow.step - 1m,
                    stepname = currentFlow.stepname,
                    aassignedemplid = currentFlow.aassignedemplid,
                    assignedname = currentFlow.assignedname,
                    assigneddeptid = currentFlow.assigneddeptid,
                    status = ERSConsts.FormStatus.Invited.ToValue(),
                    company = currentFlow.company,
                    nextflowid = Guid.Empty,
                    count = currentFlow.count,
                    approvedate = now,
                    approverdeptid = employeeInfo?.deptid,
                    approveremplid = userId,
                    approvername = inviteByName,
                    cdate = currentFlow.cdate,
                    cuser = employeeInfo?.emplid ?? userId,
                    muser = userId,
                    mdate = now,
                    comment = request.comment,
                    order = currentFlow.order
                };
                inviteByFlow.SetId(Guid.NewGuid());
                inviteByFlow.SetCompany(currentFlow.company);
                await _arApprovalFlowRepository.InsertAsync(inviteByFlow, true);
            }

            // 新增受邀者待簽關
            Guid inviteFlowId = Guid.NewGuid();
            string inviteStepPrefix = request.inviteMethod == -1
                ? ERSConsts.FinanceSignType.InviteBefore.ToValue()
                : ERSConsts.FinanceSignType.InviteAfter.ToValue();
            ArApprovalFlow inviteFlow = new ArApprovalFlow
            {
                rno = currentFlow.rno,
                step = currentFlow.step,
                stepname = inviteStepPrefix + "[Invite By " + inviteByName + "]",
                aassignedemplid = request.inviteEmplid,
                assignedname = inviteEmployee.name_a ?? inviteEmployee.name,
                assigneddeptid = inviteEmployee.deptid,
                status = ERSConsts.FormStatus.PendingApproval.ToValue(),
                company = currentFlow.company,
                nextflowid = request.inviteMethod == -1 ? flowId : currentFlow.nextflowid,
                count = currentFlow.count,
                order = request.inviteMethod == -1 ? currentFlow.order : ++currentFlow.order,
                cuser = userId,
                cdate = now,
                muser = userId,
                mdate = now
            };
            inviteFlow.SetId(inviteFlowId);
            inviteFlow.SetCompany(currentFlow.company);
            await _arApprovalFlowRepository.InsertAsync(inviteFlow, true);

            // 更新原關狀態
            currentFlow.status = request.inviteMethod == -1
                ? ERSConsts.FormStatus.FutureApproval.ToValue()
                : ERSConsts.FormStatus.Approved.ToValue();

            if (request.inviteMethod == 1)
            {
                currentFlow.approveremplid = userId;
                currentFlow.approvername = inviteByName;
                currentFlow.approverdeptid = employeeInfo?.deptid;
                currentFlow.mdate = now;
                currentFlow.approvedate = now;
                currentFlow.comment = request.comment;

                ArApprovalFlow inviteAfterByFlow = new ArApprovalFlow
                {
                    rno = currentFlow.rno,
                    step = currentFlow.step,
                    stepname = currentFlow.stepname,
                    aassignedemplid = currentFlow.aassignedemplid,
                    assignedname = currentFlow.assignedname,
                    assigneddeptid = currentFlow.assigneddeptid,
                    status = ERSConsts.FormStatus.Invited.ToValue(),
                    company = currentFlow.company,
                    nextflowid = Guid.Empty,
                    count = currentFlow.count,
                    approvedate = now.AddSeconds(10),
                    approverdeptid = employeeInfo?.deptid,
                    approveremplid = userId,
                    approvername = inviteByName,
                    cdate = currentFlow.cdate,
                    cuser = employeeInfo?.emplid ?? userId,
                    muser = userId,
                    mdate = now,
                    comment = request.comment,
                    order = currentFlow.order
                };
                inviteAfterByFlow.SetId(Guid.NewGuid());
                inviteAfterByFlow.SetCompany(currentFlow.company);
                await _arApprovalFlowRepository.InsertAsync(inviteAfterByFlow, true);
            }

            await _arApprovalFlowRepository.UpdateAsync(currentFlow, true);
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
                    return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
                }

                string approverId = string.IsNullOrWhiteSpace(request.approveremplid)
                    ? userId
                    : request.approveremplid.Trim();

                ArPaymentHead head = await FindHeadByRno(request.rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-HeadNotFound", request.rno]);
                }

                List<ArApprovalFlow> currentFlows = await _arApprovalFlowRepository.GetCurrentCountByRno(request.rno);
                ArApprovalFlow current = currentFlows.FirstOrDefault(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    && StringHelper.ContainsId(f.aassignedemplid, approverId));

                if (current == null)
                {
                    return ResultHelper.Error(result, L["notTheCurrentSigner"]);
                }

                // 當前關駁回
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

                // 取消其餘未完成關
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

                // head 駁回並通知申請人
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
                    return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
                }

                string approverId = string.IsNullOrWhiteSpace(request.approveremplid)
                    ? userId
                    : request.approveremplid.Trim();

                ArPaymentHead head = await FindHeadByRno(request.rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-HeadNotFound", request.rno]);
                }

                List<ArApprovalFlow> currentFlows = await _arApprovalFlowRepository.GetCurrentCountByRno(request.rno);
                ArApprovalFlow current = currentFlows.FirstOrDefault(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    && StringHelper.ContainsId(f.aassignedemplid, approverId));

                if (current == null)
                {
                    return ResultHelper.Error(result, L["notTheCurrentSigner"]);
                }

                // 當前關返回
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

                // 取消其餘未完成關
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

                // head 返回申請人
                head.status = ERSConsts.FormStatus.Returned.ToValue();
                head.muser = approverId;
                head.mdate = now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);

                MailParam returnMail = BuildArMailParam(head);
                returnMail.remark = request.comment;
                returnMail.signUser = approverId;
                await TrySendArMail(head.rno, () => _arMailDomainService.ReturnEmail(returnMail));

                return ResultHelper.Success("OK");
            }
            catch (Exception ex)
            {
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 承辦二次補繳：通過 PIC2、關閉後續關、寄短缺補繳信；不產 Stage2（待 Job 確認補繳入帳後再 GenerateStage2）
        /// </summary>
        public async Task<Result<string>> Makeup(ArApprovalFlowDto request, string userId)
        {
            Result<string> result = new Result<string>();
            try
            {
                if (request == null || string.IsNullOrWhiteSpace(request.rno))
                {
                    return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
                }

                string approverId = string.IsNullOrWhiteSpace(request.approveremplid)
                    ? userId
                    : request.approveremplid.Trim();
                if (string.IsNullOrWhiteSpace(approverId))
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-ApproverRequired"]);
                }

                ArPaymentHead head = await FindHeadByRno(request.rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-HeadNotFound", request.rno]);
                }

                List<ArApprovalFlow> currentFlows = await _arApprovalFlowRepository.GetCurrentCountByRno(request.rno);
                ArApprovalFlow current = currentFlows.FirstOrDefault(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    && StringHelper.ContainsId(f.aassignedemplid, approverId));

                if (current == null)
                {
                    return ResultHelper.Error(result, L["notTheCurrentSigner"]);
                }

                if (!string.Equals(
                        current.stepname,
                        ERSConsts.FinanceSignType.PersonInCharge2nd.ToValue(),
                        StringComparison.Ordinal))
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-MakeupNotPic2"]);
                }

                List<ArPaymentDetail> details = await _arPaymentDetailRepository.GetByRnoAsync(request.rno);
                List<ArPaymentDetail> shortfallDetails = (details ?? new List<ArPaymentDetail>())
                    .Where(d => string.Equals(
                        ArPaymentCheckStatusHelper.NormalizeDetailStatus(d.check_status),
                        ERSConsts.ArPaymentDetailCheckStatus.Shortfall.ToValue(),
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (shortfallDetails.Count == 0)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-MakeupNoShortfall"]);
                }

                EmployeeInfo employee = await _employeeInfoRepository.QueryByEmplid(approverId);
                DateTime now = DateTime.Now;
                string makeupComment = ERSConsts.ArMakeupApproveComment;

                current.status = ERSConsts.FormStatus.Approved.ToValue();
                current.approveremplid = approverId;
                current.approvername = employee?.name_a ?? employee?.name;
                current.approverdeptid = employee?.deptid;
                current.approvedate = now;
                current.comment = makeupComment;
                current.nextflowid = Guid.Empty;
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
                    sibling.comment = makeupComment;
                    sibling.nextflowid = Guid.Empty;
                    sibling.muser = approverId;
                    sibling.mdate = now;
                    await _arApprovalFlowRepository.UpdateAsync(sibling, true);
                }

                // 移除 PIC2 之後尚未完成的關卡；補繳入帳後由 Job UpdateCheckStatus 再 GenerateStage2
                List<ArApprovalFlow> subsequentOpen = currentFlows
                    .Where(f => f.order > current.order && IsOpenFlowStatus(f.status))
                    .ToList();
                foreach (ArApprovalFlow open in subsequentOpen)
                {
                    await _arApprovalFlowRepository.DeleteAsync(open, true);
                }

                // 維持審核中、暫無待簽關；等 Job 確認補繳入帳後才重啟 Stage2
                head.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                head.muser = approverId;
                head.mdate = now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);

                await TrySendArMakeupShortfallMail(head, shortfallDetails);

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
                    return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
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
                    return ResultHelper.Error(result, L["ArPaymentSlip-HeadRequired"]);
                }

                if (string.IsNullOrWhiteSpace(request.company)
                    || string.IsNullOrWhiteSpace(request.payment_method)
                    || string.IsNullOrWhiteSpace(request.payment_type)
                    || string.IsNullOrWhiteSpace(request.payment_subject))
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-SeedFieldsRequired"]);
                }

                // rno 欄位 varchar(15)：AP + yyMMddHHmmss = 14
                string rno = string.IsNullOrWhiteSpace(request.rno)
                    ? $"AP{DateTime.Now:yyMMddHHmmss}"
                    : request.rno.Trim();

                if (rno.Length > 15)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-RnoTooLong", 15]);
                }

                ArPaymentHead existing = await FindHeadByRno(rno);
                if (existing != null)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-RnoAlreadyExists", rno]);
                }

                DateTime now = DateTime.Now;
                string company = request.company.Trim();
                string paymentType = request.payment_type.Trim();
                string paymentSubject = request.payment_subject.Trim();
                if (paymentSubject.Length > 10)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-PaymentSubjectTooLong", 10]);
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
                    return ResultHelper.Error(result, L["ArPaymentSlip-RnoRequired"]);
                }

                string status = (checkStatus ?? string.Empty).Trim();
                bool isHeadStatus = IsKnownCheckStatus(status);
                bool isDetailStatus = IsKnownDetailCheckStatus(status);
                if (!isHeadStatus && !isDetailStatus)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-CheckStatusInvalid"]);
                }

                ArPaymentHead head = await FindHeadByRno(rno);
                if (head == null)
                {
                    return ResultHelper.Error(result, L["ArPaymentApproval-HeadNotFound", rno]);
                }

                DateTime now = DateTime.Now;
                List<ArPaymentDetail> details = (await _arPaymentDetailRepository.WithDetailsAsync())
                    .Where(d => !d.isdeleted && d.rno == head.rno)
                    .ToList();

                string detailStatus;
                string headStatus;
                if (isDetailStatus)
                {
                    detailStatus = ArPaymentCheckStatusHelper.NormalizeDetailStatus(status);
                    foreach (ArPaymentDetail detail in details)
                    {
                        detail.check_status = detailStatus;
                        detail.muser = userId;
                        detail.mdate = now;
                    }
                    headStatus = ArPaymentCheckStatusHelper.AggregateHeadStatus(
                        details.Select(d => d.check_status));
                }
                else
                {
                    headStatus = status;
                    detailStatus = ArPaymentCheckStatusHelper.MapDetailFromHead(status);
                    foreach (ArPaymentDetail detail in details)
                    {
                        detail.check_status = detailStatus;
                        detail.muser = userId;
                        detail.mdate = now;
                    }
                }

                head.check_status = headStatus;
                head.muser = userId;
                head.mdate = now;
                await _arPaymentHeadRepository.UpdateAsync(head, true);

                if (details.Count > 0)
                {
                    await _arPaymentDetailRepository.UpdateManyAsync(details, true);
                }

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
            return (await _arPaymentHeadRepository.GetByRno(rno));
                
        }

        /// <summary>
        /// 檢核 Stage1 開立頁必傳欄位（對照繳款單開立 header）
        /// </summary>
        private string ValidateStage1Request(ArPaymentHead request)
        {
            if (request == null)
            {
                return L["ArPaymentSlip-HeadRequired"];
            }

            if (string.IsNullOrWhiteSpace(request.rno))
            {
                return L["ArPaymentSlip-RnoRequired"];
            }

            if (request.rno.Trim().Length > 15)
            {
                return L["ArPaymentApproval-RnoTooLong", 15];
            }

            if (string.IsNullOrWhiteSpace(request.company))
            {
                return L["ArPaymentSlip-CompanyRequired"];
            }

            if (string.IsNullOrWhiteSpace(request.payment_method))
            {
                return L["ArPaymentApproval-PaymentMethodRequired"];
            }

            if (string.IsNullOrWhiteSpace(request.payment_type))
            {
                return L["ArPaymentApproval-PaymentTypeRequired"];
            }

            if (string.IsNullOrWhiteSpace(request.payment_subject))
            {
                return L["ArPaymentApproval-PaymentSubjectRequired"];
            }

            if (request.payment_subject.Trim().Length > 100)
            {
                return L["ArPaymentApproval-PaymentSubjectTooLong", 100];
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
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
            return flows.Any(f =>
                f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                || f.status == ERSConsts.FormStatus.FutureApproval.ToValue());
        }

        /// <summary>
        /// 目前 count 是否仍有進行中（pending／future）的 Stage2 關卡
        /// </summary>
        private async Task<bool> HasOpenStage2Flows(string rno)
        {
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
            return flows.Any(f => IsStage2Step(f.stepname) && IsOpenFlowStatus(f.status));
        }

        /// <summary>
        /// 決定 Stage2 寫入使用的 count
        /// </summary>
        private async Task<decimal> ResolveCountForStage2(string rno)
        {
            List<ArApprovalFlow> current = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
            if (current.Count == 0)
            {
                return 1;
            }

            return current[0].count;
        }

        /// <summary>
        /// 是否為 Stage1 關卡名稱（承辦人或部級／treelevel）
        /// </summary>
        private static bool IsStage1Step(string stepName, HashSet<string> treeLevelNames)
        {
            if (string.Equals(stepName, ERSConsts.FinanceSignType.PersonInCharge.ToValue(), StringComparison.Ordinal))
            {
                return true;
            }

            return IsDeptManagerStepName(stepName, treeLevelNames);
        }

        /// <summary>
        /// 是否為部級主管關（legacy Department Manager 或 bd_treelevel.levelname）
        /// </summary>
        private static bool IsDeptManagerStepName(string stepName, HashSet<string> treeLevelNames)
        {
            if (string.IsNullOrWhiteSpace(stepName))
            {
                return false;
            }

            if (string.Equals(stepName, ERSConsts.FinanceSignType.DepartmentManager.ToValue(), StringComparison.Ordinal))
            {
                return true;
            }

            return treeLevelNames != null && treeLevelNames.Contains(stepName);
        }

        /// <summary>
        /// 載入 bd_treelevel.levelname（快取）
        /// </summary>
        private async Task<HashSet<string>> GetTreeLevelNamesAsync()
        {
            if (_treeLevelNamesCache != null)
            {
                return _treeLevelNamesCache;
            }

            List<BDTreelevel> levels = await _bdTreelevelRepository.GetListAsync();
            _treeLevelNamesCache = levels
                .Where(l => !string.IsNullOrWhiteSpace(l.levelname))
                .Select(l => l.levelname.Trim())
                .ToHashSet(StringComparer.Ordinal);
            return _treeLevelNamesCache;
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
        /// 是否為已知表頭繳款狀態代碼
        /// </summary>
        private static bool IsKnownCheckStatus(string checkStatus)
        {
            return string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.Paid.ToValue(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(checkStatus, ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 是否為已知明細繳款狀態代碼
        /// </summary>
        private static bool IsKnownDetailCheckStatus(string checkStatus)
        {
            return string.Equals(checkStatus, ERSConsts.ArPaymentDetailCheckStatus.Unpaid.ToValue(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(checkStatus, ERSConsts.ArPaymentDetailCheckStatus.Even.ToValue(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(checkStatus, ERSConsts.ArPaymentDetailCheckStatus.Overpaid.ToValue(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(checkStatus, ERSConsts.ArPaymentDetailCheckStatus.Shortfall.ToValue(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 是否需產生部級主管關
        /// </summary>
        private static bool NeedDeptManagerStep(string area, string paymentTypeCode)
        {
            bool isTw = string.Equals(
                area, ERSConsts.InvoiceArea.TW.ToString(), StringComparison.OrdinalIgnoreCase);
            if (!isTw)
            {
                return true;
            }

            return IsProjectLossPaymentType(paymentTypeCode);
        }

        /// <summary>
        /// 繳款類別是否為 AR02（專案遺失賠償）
        /// </summary>
        private static bool IsProjectLossPaymentType(string paymentTypeCode)
        {
            return string.Equals(
                paymentTypeCode?.Trim(),
                ERSConsts.ArPaymentType_ProjectLoss,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 付款方式是否為現金
        /// </summary>
        private static bool IsCashPaymentMethod(string paymentMethod)
        {
            return string.Equals(paymentMethod?.Trim(), "CASH", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 送出時是否同產 Stage2：已繳／金額有誤，或現金（含未繳）
        /// </summary>
        internal static bool ShouldGenerateStage2OnSubmit(string checkStatus, string paymentMethod)
        {
            return IsStage2CheckStatusAllowed(checkStatus) || IsCashPaymentMethod(paymentMethod);
        }

        /// <summary>
        /// 依工號清單組一關指派資料
        /// </summary>
        private async Task<ArPaymentFlowStepCandidate> BuildAssigneesStep(string stepName, string emplidCsv)
        {
            List<string> ids = StringHelper.SplitIds(emplidCsv);
            if (ids.Count == 0)
            {
                return null;
            }

            // 查無員工者略過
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

            // 取部級節點主管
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
                StepName = await ResolveDeptManagerStepName(org.tree_level),
                AssignedEmplids = manager.emplid,
                AssignedNames = manager.name_a ?? manager.name ?? manager.emplid,
                AssignedDeptids = manager.deptid ?? org.deptid
            };
        }

        /// <summary>
        /// 依組織 tree_level 取 bd_treelevel.levelname；查無則 fallback Department Manager
        /// </summary>
        private async Task<string> ResolveDeptManagerStepName(int treeLevel)
        {
            BDTreelevel level = await _bdTreelevelRepository.GetBDTreelevelByLevelnum(treeLevel);
            if (level != null && !string.IsNullOrWhiteSpace(level.levelname))
            {
                return level.levelname.Trim();
            }

            return ERSConsts.FinanceSignType.DepartmentManager.ToValue();
        }

        /// <summary>
        /// 解析部級組織節點（tree_level 上溯）
        /// </summary>
        private async Task<EmpOrg> ResolveDepartmentOrg(string deptid, string company)
        {
            // 查部門（先限公司）
            EmpOrg empOrg = await _empOrgRepository.GetDeptid(deptid, company);
            if (empOrg == null)
            {
                empOrg = await _empOrgRepository.GetDeptid(deptid);
            }

            // 往上找到部級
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
            // Fund／Treasury 人員合併為一關；簽核人員維護頁（ar_approval_step_name 字典）只能存 Treasure
            List<ArApprover> approvers = await _arApproverRepository.GetByCompanyAndStepNames(
                head.company,
                new[]
                {
                    ERSConsts.FinanceSignType.Fund.ToValue(),
                    ERSConsts.FinanceSignType.Treasury.ToValue(),
                    LegacyTreasuryStepName,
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
        /// 將候選關寫入 ar_approval_flow（Stage2 需接續 Stage1 的 step／order，否則同輪排序會撞號）
        /// </summary>
        private async Task<List<ArApprovalFlow>> PersistFlowChain(
            ArPaymentHead head,
            List<ArPaymentFlowStepCandidate> candidates,
            decimal count,
            string userId,
            decimal startStep = 0,
            decimal startOrder = 0,
            bool activateFirst = true)
        {
            DateTime now = DateTime.Now;
            List<ArApprovalFlow> flows = new List<ArApprovalFlow>();
            decimal step = startStep;
            decimal order = startOrder;

            // 每個候選關一筆，預設 future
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

            // 串接 nextflowid，第一關視情況設 pending
            for (int i = 0; i < flows.Count; i++)
            {
                if (i < flows.Count - 1)
                {
                    flows[i].nextflowid = flows[i + 1].Id;
                }

                if (i == 0 && activateFirst)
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
        /// 組第二階段候選關（資金／承辦人二次／初審一／初審二）；回傳錯誤訊息，成功為 null
        /// </summary>
        private async Task<string> BuildStage2Candidates(
            ArPaymentHead head,
            ArSysPaymentItem item,
            List<ArPaymentFlowStepCandidate> candidates)
        {
            // 現金才有資金關，查無人員即中止
            if (IsCashPaymentMethod(head.payment_method))
            {
                ArPaymentFlowStepCandidate fundStep = await BuildFundStep(head);
                if (fundStep == null)
                {
                    return L["ArPaymentApproval-FundApproverRequired"];
                }

                candidates.Add(fundStep);
            }

            // 承辦人二次關
            if (!string.IsNullOrWhiteSpace(item?.person_in_charge))
            {
                ArPaymentFlowStepCandidate pic2 = await BuildAssigneesStep(
                    ERSConsts.FinanceSignType.PersonInCharge2nd.ToValue(), item.person_in_charge);
                if (pic2 != null)
                {
                    candidates.Add(pic2);
                }
            }

            // 初審一必有，初審二可選
            if (item == null || string.IsNullOrWhiteSpace(item.finance1_pic))
            {
                return L["ArPaymentApproval-Finance1Required"];
            }

            ArPaymentFlowStepCandidate finance1 = await BuildAssigneesStep(
                ERSConsts.FinanceSignType.Finance1.ToValue(), item.finance1_pic);
            if (finance1 == null)
            {
                return L["ArPaymentApproval-Finance1AssigneesNotFound"];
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
                return L["ArPaymentApproval-NoStage2Steps"];
            }

            return null;
        }

        /// <summary>
        /// 寫入第二階段關卡（接續同輪 step／order）；第一階段已無待簽／未來關時第一關才 pending
        /// </summary>
        private async Task<List<ArApprovalFlow>> PersistStage2Flows(
            ArPaymentHead head,
            List<ArPaymentFlowStepCandidate> candidates,
            string userId)
        {
            decimal count = await ResolveCountForStage2(head.rno);
            List<ArApprovalFlow> stage1Flows = await _arApprovalFlowRepository.GetCurrentCountByRno(head.rno);
            decimal startStep = 0;
            decimal startOrder = 0;
            if (stage1Flows.Count > 0)
            {
                startStep = stage1Flows.Max(f => f.step);
                startOrder = stage1Flows.Max(f => f.order);
            }

            bool stage1Done = !stage1Flows.Any(f => IsOpenFlowStatus(f.status));
            return await PersistFlowChain(head, candidates, count, userId, startStep, startOrder, stage1Done);
        }

        /// <summary>
        /// AR01：待簽關已是會計初審一時，初審一與初審二由 system 結案並產生 NoNeedPost 入賬明細
        /// </summary>
        private async Task<bool> TryCloseNoNeedPostStage2(ArPaymentHead head, string rno, string userId)
        {
            if (!IsNoNeedPostPaymentType(head.payment_type))
            {
                return false;
            }

            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
            ArApprovalFlow pending = flows
                .Where(f => IsStage2Step(f.stepname)
                    && f.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                .OrderBy(f => f.order)
                .FirstOrDefault();
            if (pending == null
                || !string.Equals(
                    pending.stepname,
                    ERSConsts.FinanceSignType.Finance1.ToValue(),
                    StringComparison.Ordinal))
            {
                return false;
            }

            List<ArApprovalFlow> financeSteps = flows
                .Where(f => IsFinanceSystemStep(f.stepname) && IsOpenFlowStatus(f.status))
                .ToList();
            await CloseStage2BySystem(head, financeSteps);
            await TryGenerateNoNeedPostCarry(rno, userId);
            return true;
        }

        /// <summary>
        /// 是否為 AR01 要由 system 結掉的會計初審關
        /// </summary>
        private static bool IsFinanceSystemStep(string stepName)
        {
            return string.Equals(stepName, ERSConsts.FinanceSignType.Finance1.ToValue(), StringComparison.Ordinal)
                || string.Equals(stepName, ERSConsts.FinanceSignType.Finance2.ToValue(), StringComparison.Ordinal);
        }

        /// <summary>
        /// 是否為待簽或未來簽核狀態
        /// </summary>
        private static bool IsOpenFlowStatus(string status)
        {
            return status == ERSConsts.FormStatus.PendingApproval.ToValue()
                || status == ERSConsts.FormStatus.FutureApproval.ToValue();
        }

        /// <summary>
        /// 繳款類別是否為 AR01（會計初審由 system 結案，入賬狀態 NoNeedPost）
        /// </summary>
        private static bool IsNoNeedPostPaymentType(string paymentType)
        {
            return string.Equals(
                paymentType?.Trim(),
                ERSConsts.ArPaymentType_NoNeedPost,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 是否為需產生 Unposted 入賬的 Finance1 關（AR01 改在結案時另產 NoNeedPost）
        /// </summary>
        private static bool IsCarryFinance1Step(ArPaymentHead head, ArApprovalFlow flow)
        {
            return flow != null
                && string.Equals(flow.stepname, ERSConsts.FinanceSignType.Finance1.ToValue(), StringComparison.Ordinal)
                && !IsNoNeedPostPaymentType(head.payment_type);
        }

        /// <summary>
        /// AR01 結案時產生入賬明細（狀態由產生邏輯寫成 NoNeedPost；失敗只記 log）
        /// </summary>
        private async Task TryGenerateNoNeedPostCarry(string rno, string userId)
        {
            try
            {
                using (IUnitOfWork uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
                {
                    Result<List<ArCashCarryheadDto>> generated =
                        await _arCashCarryHeadDetailDomainService.GenerateAsync(rno, userId);
                    if (generated.status != 1)
                    {
                        _logger.LogWarning("ArCashCarry NoNeedPost generate skipped for {Rno}: {Message}", rno, generated.message);
                        return;
                    }

                    await uow.CompleteAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ArCashCarry NoNeedPost generate failed for {Rno}", rno);
            }
        }

        /// <summary>
        /// 進入 Finance1 待簽時產生入賬明細（獨立交易；失敗只記 log 不擋流程，由會計重產）
        /// </summary>
        private async Task TryGenerateCarryOnEnterFinance1(ArPaymentHead head, string rno, string userId)
        {
            try
            {
                List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
                bool enteringFinance1 = flows.Any(f =>
                    f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                    && IsCarryFinance1Step(head, f));
                if (!enteringFinance1)
                {
                    return;
                }

                using (IUnitOfWork uow = _unitOfWorkManager.Begin(requiresNew: true, isTransactional: true))
                {
                    Result<List<ArCashCarryheadDto>> generated =
                        await _arCashCarryHeadDetailDomainService.GenerateAsync(rno, userId);
                    if (generated.status != 1)
                    {
                        _logger.LogWarning("ArCashCarry generate skipped for {Rno}: {Message}", rno, generated.message);
                        return;
                    }

                    await uow.CompleteAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ArCashCarry generate failed for {Rno}", rno);
            }
        }

        /// <summary>
        /// Finance1 同意後回壓 ch／cd.acctant（失敗只記 log）
        /// </summary>
        private async Task TrySetCarryAcctant(bool isFinance1Approve, string rno, string approverId)
        {
            if (!isFinance1Approve)
            {
                return;
            }

            try
            {
                Result<string> updated = await _arCashCarryDomainService.SetAcctantAsync(rno, approverId);
                if (updated.status != 1)
                {
                    _logger.LogWarning("ArCashCarry set acctant skipped for {Rno}: {Message}", rno, updated.message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ArCashCarry set acctant failed for {Rno}", rno);
            }
        }

        /// <summary>
        /// 傳入的關卡由 system 同意，並將表頭結案
        /// </summary>
        private async Task CloseStage2BySystem(ArPaymentHead head, List<ArApprovalFlow> flows)
        {
            DateTime now = DateTime.Now;
            string systemUser = ERSConsts.ArSystemApprover;
            string noNeedPost = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString();

            foreach (ArApprovalFlow flow in flows)
            {
                flow.status = ERSConsts.FormStatus.Approved.ToValue();
                flow.aassignedemplid = systemUser;
                flow.assignedname = systemUser;
                flow.approveremplid = systemUser;
                flow.approvername = systemUser;
                flow.approverdeptid = null;
                flow.approvedate = now;
                flow.comment = noNeedPost;
                flow.muser = systemUser;
                flow.mdate = now;
            }

            if (flows.Count > 0)
            {
                await _arApprovalFlowRepository.UpdateManyAsync(flows, true);
            }

            head.status = ERSConsts.FormStatus.Approved.ToValue();
            head.muser = systemUser;
            head.mdate = now;
            await _arPaymentHeadRepository.UpdateAsync(head, true);
        }

        /// <summary>
        /// 啟動下一 Future 關為 Pending
        /// </summary>
        private async Task ActivateNextStep(string rno, ArApprovalFlow current)
        {
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
            ArApprovalFlow next = null;
            if (current.nextflowid != Guid.Empty)
            {
                next = flows.FirstOrDefault(f => f.Id == current.nextflowid);
            }

            // 無 nextflowid 時找 order 較大的 future 關（接第二階段）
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
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetCurrentCountByRno(rno);
            bool hasOpen = flows.Any(f =>
                f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                || f.status == ERSConsts.FormStatus.FutureApproval.ToValue());

            if (hasOpen)
            {
                head.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            }
            else
            {
                // 第二階段簽完才算 approved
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
        /// 非 TW：有承辦關則承辦人同意後寫入；無承辦關則任一關同意後寫入（CN 常無承辦）
        /// </summary>
        private async Task FillNonTwBankNames(ArPaymentHead head, ArApprovalFlow approvedStep, string userId)
        {
            if (head == null || approvedStep == null)
            {
                return;
            }

            string area = await _companyCategoryRepository.QueryAreaByCompany(head.company) ?? string.Empty;
            if (string.Equals(area, InvoiceArea.TW.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string personInCharge = FinanceSignType.PersonInCharge.ToValue();
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetByRno(head.rno);
            bool hasPicStep = flows.Any(flow =>
                string.Equals(flow.stepname, personInCharge, StringComparison.Ordinal));
            if (hasPicStep
                && !string.Equals(approvedStep.stepname, personInCharge, StringComparison.Ordinal))
            {
                return;
            }

            List<ArPaymentDetail> details = await _arPaymentDetailRepository.GetByRnoAsync(head.rno);
            DateTime now = DateTime.Now;
            foreach (ArPaymentDetail detail in details)
            {
                if (!detail.stmt_id.HasValue || detail.stmt_id.Value == Guid.Empty)
                {
                    continue;
                }

                bool needName = string.IsNullOrWhiteSpace(detail.bank_name);
                bool needAccount = string.IsNullOrWhiteSpace(detail.bank_account);
                if (!needName && !needAccount)
                {
                    continue;
                }

                Guid stmtId = detail.stmt_id.Value;
                if (needName)
                {
                    string bankName = await _bankStmtDomainService.ResolveMatchedBankName(stmtId);
                    if (!string.IsNullOrWhiteSpace(bankName))
                    {
                        detail.bank_name = bankName;
                    }
                }

                if (needAccount)
                {
                    string bankAccount = await _bankStmtDomainService.ResolveMatchedBankAccount(stmtId);
                    if (!string.IsNullOrWhiteSpace(bankAccount))
                    {
                        detail.bank_account = bankAccount;
                    }
                }

                if (string.IsNullOrWhiteSpace(detail.bank_name)
                    && string.IsNullOrWhiteSpace(detail.bank_account))
                {
                    continue;
                }

                detail.muser = userId;
                detail.mdate = now;
                await _arPaymentDetailRepository.UpdateAsync(detail, true);
            }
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

            // 送出時只在無第一階段關卡才產；同意時看是否為產號關
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetCurrentCountByRno(head.rno);
            HashSet<string> treeLevelNames = await GetTreeLevelNamesAsync();
            if (fromGenerateStage1)
            {
                if (flows.Any(f => IsStage1Step(f.stepname, treeLevelNames)))
                {
                    return;
                }
            }
            else if (!ShouldIssueVaOnApprove(approvedStep, flows, treeLevelNames))
            {
                return;
            }

            await IssueTwVirtualAccountsAndMail(head);
        }

        /// <summary>
        /// 是否為本期產號關（有主管則主管同意；否則承辦人同意）
        /// </summary>
        private static bool ShouldIssueVaOnApprove(
            ArApprovalFlow approvedStep,
            List<ArApprovalFlow> flows,
            HashSet<string> treeLevelNames)
        {
            if (approvedStep == null)
            {
                return false;
            }

            if (IsDeptManagerStepName(approvedStep.stepname, treeLevelNames))
            {
                return true;
            }

            string personInCharge = FinanceSignType.PersonInCharge.ToValue();
            if (!string.Equals(approvedStep.stepname, personInCharge, StringComparison.Ordinal))
            {
                return false;
            }

            return !flows.Any(f => IsDeptManagerStepName(f.stepname, treeLevelNames));
        }

        /// <summary>
        /// 未刪 detail 拆帳產號寫入 bank_account，並發 VA 信
        /// </summary>
        private async Task IssueTwVirtualAccountsAndMail(ArPaymentHead head)
        {
            List<ArPaymentDetail> details = (await _arPaymentDetailRepository.IssueTwVirtualAccountsAndMail(head));

            List<FubonVirtualAccountItemDto> mailItems = new List<FubonVirtualAccountItemDto>();
            DateTime generateDate = DateTime.Now;
            DateTime now = DateTime.Now;

            // 已有帳號或金額為 0 的明細略過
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

                // 依上限拆帳，每段一個虛擬帳號
                IReadOnlyList<decimal> splits = _fubonDomainService.SplitPaymentAmounts(amount);
                List<int> seqs = new List<int>();
                for (int i = 0; i < splits.Count; i++)
                {
                    seqs.Add(await _fubonDomainService.NextBankAcctSeq());
                }

                IReadOnlyList<FubonVirtualAccountItemDto> items = _fubonDomainService.GenerateVirtualAccounts(
                    amount, seqs, generateDate);
                detail.bank_account = _fubonDomainService.JoinBankAccounts(items.Select(x => x.BankAccount));
                detail.bank_name = _fubonDomainService.BankCode;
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
        /// Stage1／Stage2 產生後寄 AR NextApply 給當前 Pending（同關共簽全員）
        /// </summary>
        private async Task TrySendArNextMail(ArPaymentHead head, List<ArApprovalFlow> flows)
        {
            string nextSign = ResolvePendingNextSign(flows);
            if (string.IsNullOrWhiteSpace(nextSign))
            {
                return;
            }

            MailParam mailParam = BuildArMailParam(head);
            mailParam.NextSign = nextSign;
            mailParam.finishToSign = false;
            await TrySendArMail(head.rno, () => _arMailDomainService.NextLevelApprovalEmail(mailParam));
        }

        /// <summary>
        /// Approve 後：有下一關寄 NextApply（同關共簽全員）；Stage2 結束寄 FinishApply
        /// </summary>
        private async Task TrySendArApproveFollowUpMail(ArPaymentHead head)
        {
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetCurrentCountByRno(head.rno);
            string nextSign = ResolvePendingNextSign(flows);
            if (!string.IsNullOrWhiteSpace(nextSign))
            {
                MailParam nextMail = BuildArMailParam(head);
                nextMail.NextSign = nextSign;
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
        /// 取當前最小 order 的全部 Pending 指派工號（;／,／「工號 姓名」正規化後以 ; 合併）
        /// </summary>
        private static string ResolvePendingNextSign(List<ArApprovalFlow> flows)
        {
            List<ArApprovalFlow> pendingList = (flows ?? new List<ArApprovalFlow>())
                .Where(f => f.status == FormStatus.PendingApproval.ToValue())
                .OrderBy(f => f.order)
                .ToList();
            if (pendingList.Count == 0)
            {
                return null;
            }

            decimal minOrder = pendingList[0].order;
            List<string> ids = pendingList
                .Where(f => f.order == minOrder)
                .SelectMany(f => StringHelper.SplitIds(f.aassignedemplid))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (ids.Count == 0)
            {
                return null;
            }

            return string.Join(";", ids);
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
                    .Append(item.Amount.ToString("#,##0.##", CultureInfo.InvariantCulture))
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
        /// 短缺補繳信：依富邦實繳算短缺額，QR 金額＝補繳金額
        /// </summary>
        private async Task TrySendArMakeupShortfallMail(
            ArPaymentHead head,
            List<ArPaymentDetail> shortfallDetails)
        {
            if (head == null || shortfallDetails == null || shortfallDetails.Count == 0)
            {
                return;
            }

            StringBuilder listHtml = new StringBuilder();
            List<MailFile> files = new List<MailFile>();
            foreach (ArPaymentDetail detail in shortfallDetails)
            {
                decimal expected = detail.amount ?? 0m;
                List<string> bankList = _fubonDomainService.ParseBankAccounts(detail.bank_account).ToList();
                decimal actual = 0m;
                if (bankList.Count > 0)
                {
                    actual = await _bankStmtDomainService.GetFubonAmount(bankList);
                }

                decimal shortfall = expected - actual;
                if (shortfall <= 0)
                {
                    continue;
                }

                IReadOnlyList<FubonVirtualAccountItemDto> items =
                    BuildMakeupShortfallQrItems(shortfall, detail.bank_account);
                if (items.Count == 0)
                {
                    listHtml.Append("明細 ")
                        .Append(detail.line_no ?? "")
                        .Append("　補繳金額 ")
                        .Append(shortfall.ToString("#,##0.##", CultureInfo.InvariantCulture))
                        .Append("（尚無虛擬帳號）<br/>");
                    continue;
                }

                foreach (FubonVirtualAccountItemDto item in items)
                {
                    listHtml.Append("帳號 ")
                        .Append(item.BankAccount)
                        .Append("　補繳金額 ")
                        .Append(item.Amount.ToString("#,##0.##", CultureInfo.InvariantCulture))
                        .Append("<br/>");
                    if (!string.IsNullOrWhiteSpace(item.TwqrpPayload))
                    {
                        byte[] png = _fubonDomainService.GenerateQrCodePng(item.TwqrpPayload);
                        files.Add(new MailFile
                        {
                            file = new MemoryStream(png),
                            fileName = "Makeup_" + item.BankAccount + ".png"
                        });
                    }
                }
            }

            if (listHtml.Length == 0)
            {
                _logger.LogWarning("ArMakeupShortfall mail skipped: no positive shortfall for {Rno}", head.rno);
                return;
            }

            MailParam mailParam = BuildArMailParam(head);
            mailParam.remark = listHtml.ToString();
            mailParam.files = files;
            await TrySendArMail(head.rno, () => _arMailDomainService.MakeupShortfallEmail(mailParam));
        }

        /// <summary>
        /// 以既有虛擬帳號組補繳金額的 TWQRP（依 3 萬拆帳對應帳號）
        /// </summary>
        private IReadOnlyList<FubonVirtualAccountItemDto> BuildMakeupShortfallQrItems(
            decimal shortfallAmount,
            string bankAccount)
        {
            IReadOnlyList<string> accounts = _fubonDomainService.ParseBankAccounts(bankAccount);
            if (accounts.Count == 0 || shortfallAmount <= 0)
            {
                return Array.Empty<FubonVirtualAccountItemDto>();
            }

            IReadOnlyList<decimal> splits = _fubonDomainService.SplitPaymentAmounts(shortfallAmount);
            // 帳號不足拆帳筆數時改以首帳號承載全額補繳 QR
            if (accounts.Count < splits.Count)
            {
                string account = accounts[0];
                return new List<FubonVirtualAccountItemDto>
                {
                    new FubonVirtualAccountItemDto
                    {
                        BankAccount = account,
                        Amount = shortfallAmount,
                        TwqrpPayload = _fubonDomainService.BuildTwqrpPayload(shortfallAmount, account)
                    }
                };
            }

            var items = new List<FubonVirtualAccountItemDto>();
            for (int i = 0; i < splits.Count; i++)
            {
                string account = accounts[i];
                decimal amount = splits[i];
                items.Add(new FubonVirtualAccountItemDto
                {
                    BankAccount = account,
                    Amount = amount,
                    TwqrpPayload = _fubonDomainService.BuildTwqrpPayload(amount, account)
                });
            }

            return items;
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
        /// 依 AR 簽核人設定追加入帳／沖帳覆核；PostReviewBypass 時不寄待簽通知。
        /// </summary>
        public async Task<Result<string>> AddARPostReviewer(ArPaymentHead arPayment, string category, string type)
        {
            ArApprovalFlow currentFlow = new ArApprovalFlow();
            Result<string> result = new Result<string>();
            ArApprovalFlow newFlow = new ArApprovalFlow();
            List<EmployeeInfo> empInfo = new List<EmployeeInfo>();

            string signstatus = ERSConsts.FormStatus.PendingApproval.ToValue();

            var companyListRaw = await _appConfigRepository.GetValue("PostReviewBypass");
            List<string> companyList = !string.IsNullOrEmpty(companyListRaw?.value)
                ? companyListRaw.value.Split(',').ToList()
                : new List<string>();
            bool PostReviewBypass = companyList.Contains(arPayment.company);
            string signer = (await _arApproverRepository.WithDetailsAsync()).Where(w => w.step_name == ERSConsts.FinanceSignType.Finance1.ToValue() && w.company == arPayment.company).Select(w => w.approver_emplid).AsNoTracking().FirstOrDefault();
            string signfin1 = (await _arApprovalFlowRepository.WithDetailsAsync()).Where(w => w.rno == arPayment.rno && w.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()).Select(w => w.approveremplid).AsNoTracking().FirstOrDefault();

            EmployeeInfo empinfo = await _employeeInfoRepository.QueryByEmplid(signfin1);
            if (empinfo != null)
            {
                signer = signfin1;
            }

            try
            {
                var ArApproverList = await _arApproverDomainService.GetPostReviewApprover(arPayment.company,
                    category, arPayment.applicant_dept, type);
                string level = "";
                string allP = "";
                if (ArApproverList.data == null || ArApproverList.data.Count == 0)
                {
                    EmployeeInfo employee = await _employeeInfoRepository.QueryByEmplid(signer);
                    EmpOrg empOrg = await _empOrgRepository.GetDeptid(employee.deptid);
                    while (empOrg != null && empOrg.tree_level >= 9)
                    {
                        allP = empOrg.manager_id;
                        empOrg = await _empOrgRepository.GetDeptid(empOrg.uporg_code_a);
                    }
                }
                else if ((ArApproverList.data != null || ArApproverList.data.Count > 0) && ArApproverList.data.Any(x => string.IsNullOrEmpty(x.approver_emplid) && !string.IsNullOrEmpty(x.signlevel)))
                {
                    EmployeeInfo employee = await _employeeInfoRepository.QueryByEmplid(signer);
                    EmpOrg empOrg = await _empOrgRepository.GetDeptid(employee.deptid);
                    allP = empOrg.manager_id;
                    if (level == "7")
                    {
                        while (empOrg.tree_level >= 7)
                        {
                            if (empOrg != null)
                            {
                                allP = empOrg.manager_id;
                            }
                            empOrg = await _empOrgRepository.GetDeptid(empOrg.uporg_code_a);
                        }
                    }
                    else
                    {
                        while (empOrg.tree_level >= 9)
                        {
                            if (empOrg != null)
                            {
                                allP = empOrg.manager_id;
                            }
                            empOrg = await _empOrgRepository.GetDeptid(empOrg.uporg_code_a);
                        }
                    }
                }
                else
                {
                    level = ArApproverList.data.FirstOrDefault().signlevel;
                    allP = string.Join(";", ArApproverList.data.Select(f => f.approver_emplid));
                }

                decimal order = await GetMaxOrder(arPayment.rno) + 1;
                decimal step = await GetMaxStep(arPayment.rno) + 1;
                if (type == ERSConsts.FinanceSignType.ReverseReview.ToValue())
                {
                    step = await GetMaxStep(arPayment.rno) + 2;
                    order = await GetMaxOrder(arPayment.rno) + 2;
                }
                Guid newId = Guid.NewGuid();
                newFlow.SetId(newId);
                newFlow.rno = arPayment.rno;
                newFlow.step = step;
                newFlow.order = order;
                newFlow.stepname = type;
                newFlow.aassignedemplid = allP;
                var empList = await _employeeInfoRepository.QueryByEmplidOrEngName(allP);
                var emp = empList.FirstOrDefault();
                if (!string.IsNullOrEmpty(allP))
                {
                    newFlow.assignedname = emp?.name_a ?? "";
                    newFlow.assigneddeptid = emp?.deptid ?? "";
                }
                else
                {
                    newFlow.assignedname = "";
                    newFlow.assigneddeptid = "";
                }
                if (PostReviewBypass && newFlow.stepname == ERSConsts.FinanceSignType.PostReview.ToValue())
                {
                    newFlow.approvername = emp?.name_a ?? "";
                    newFlow.approveremplid = allP;
                    newFlow.comment = "Post Review By Pass";
                    newFlow.approvedate = DateTime.Now;
                    signstatus = ERSConsts.FormStatus.Approved.ToValue();
                    arPayment.status = ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue();
                    await _arPaymentHeadRepository.UpdateAsync(arPayment, true);
                }
                newFlow.status = signstatus;
                newFlow.company = arPayment.company;
                newFlow.cdate = DateTime.Now;
                newFlow.count = await _arApprovalFlowRepository.GetMaxCount(arPayment.rno);
                currentFlow = newFlow;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw;
            }

            await _arApprovalFlowRepository.InsertAsync(newFlow, true);
            result.status = 1;
            result.message = "success";

            int mailsigntype = 1;
            if (type == ERSConsts.FinanceSignType.ReverseReview.ToValue())
            {
                mailsigntype = 2;
            }
            else if (type == ERSConsts.FinanceSignType.PostReview.ToValue())
            {
                mailsigntype = 1;
            }

            try
            {
                if (currentFlow != null && signstatus == ERSConsts.FormStatus.PendingApproval.ToValue())
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = arPayment.company,
                            rno = arPayment.rno,
                            cuser = arPayment.cuser,
                            formcode = arPayment.formcode,
                            NextSign = currentFlow.aassignedemplid,
                            finishToSign = false,
                            mailType = mailsigntype
                        };
                        await _arMailDomainService.NextLevelApprovalEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(arPayment.rno, ex, arPayment.company, arPayment.formcode, currentFlow.aassignedemplid, "AddPostReviewer-入账签核通知", type);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw;
            }

            return result;
        }

        private async Task<decimal> GetMaxStep(string rno)
        {
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetByRno(rno);
            return flows.Any() ? flows.Max(x => x.step) : 0;
        }

        private async Task<decimal> GetMaxOrder(string rno)
        {
            List<ArApprovalFlow> flows = await _arApprovalFlowRepository.GetByRno(rno);
            return flows.Any() ? flows.Max(x => x.order) : 0;
        }

        private async Task sendMailExceptionLog(string rno, Exception ex, string company, string formcode, string aassignedemplid, string apiService, string apiRemark)
        {
            _logger.LogError(ex, $"Mail Error failed for RNO: {rno}");

            MailLog mailLog = new MailLog();
            mailLog.cdate = new DateTime();
            mailLog.company = company;
            mailLog.rno = rno;
            mailLog.formcode = formcode;
            mailLog.status = "N";
            mailLog.mail = apiService;
            mailLog.cuser = "API-LOG";
            mailLog.remark = ex.ToString();
            mailLog.mailContent = apiRemark;
            mailLog.emplid = aassignedemplid;
            mailLog.emailAddress = aassignedemplid;
            mailLog.isdeleted = false;
            await _mailLogRepository.InsertAsync(mailLog);

            var mailTo = new List<string> { "K8SWHQERS@wistron.com" };
            if (mailTo != null && mailTo.Any())
            {
                var primaryRecipient = mailTo.First();
                var ccRecipients = string.Join(";", mailTo.Skip(1));
                _emailHelper.SendEmail($"{apiService} {apiRemark} Failed for {rno}", primaryRecipient, ccRecipients, ex.ToString());
            }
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
    }
}
