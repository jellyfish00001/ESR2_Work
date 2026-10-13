﻿using Abp.Domain.Uow;
using ERS.Application.Contracts.DTO.Invoice;
using ERS.Application.Contracts.DTO.Report;
using ERS.Domain.DomainServices;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Account;
using ERS.DTO.Application;
using ERS.DTO.Approval;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.BDExpenseSenario;
using ERS.DTO.BDInvoiceFolder;
using ERS.DTO.Invoice;
using ERS.DTO.Report;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Dml;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    [UnitOfWork]
    public class ApprovalFlowDomainService : CommonDomainService, IApprovalFlowDomainService
    {
        private ILogger<ApprovalFlowDomainService> _logger;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private IAppConfigRepository _AppConfigRepository;
        private IApprovalAssignedApproverRepository _ApprovalAssignedApproverRepository;
        private IBDTreelevelRepository _BDTreelevelRepository;
        private IBDExpRepository _BDExpRepository;
        private IBDSignlevelRepository _BDSignlevelRepository;
        private IBDExpenseSenarioRepository _BDSenarioRepository;
        private IDataDictionaryRepository _DataDictionaryRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IEmpOrgRepository _EmpOrgRepository;
        private IApprovalAuditRepository _EFormAuditRepository;
        private IFinreviewRepository _FinreviewRepository;
        private IObjectMapper _ObjectMapper;
        private IMailDomainService _MailDomainService;
        private IProxyRepository _proxyRepository;
        private ICashCarryDetailDomainService _CashCarryDetailDomainService;
        private IExpenseSenarioExtraStepsRepository _expenseSenarioExtraStepsRepository;
        private ICashHeadRepository _cashHeadRepository;
        private ICashDetailRepository _cashDetailRepository;
        private readonly Common.EmailHelper _EmailHelper;
        private IFinApproverDomainService _FinApproverDomainService;
        private ICashCarryheadRepository _CashCarryheadRepository;
        private ICashCarrydetailRepository _CashCarrydetailRepository;
        private IBDFormRepository _BDFormRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IApprovalPaperDomainService _ApprovalPaperDomainService;
        private IApprovalPaperRepository _ApprovalPaperRepository;
        private IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private ICompanyRepository _CompanyRepository;
        private IHolidayRepository _holidayRepository;
        private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        private IBDExpenseSenarioRepository _BdExpenseSenarioRepository;
        private IInvoiceRepository _InvoiceRepository;
        private IBDContactWindowRepository _BDContactWindowRepository;
        private IMinioDomainService _MinioDomainService;
        private IConfiguration _Configuration;
        private ICashFileRepository _CashFileRepository;
        private IEmpOrgCoheadRepository _EmpOrgCoheadRepository;
        private IEmpOrgCrossRepository _EmpOrgCrossRepository;
        private ICashCarryHeadDetailDomainService _CashCarryHeadDetailDomainService;
        private IBDInvoiceTypeRepository _IBDInvoiceTypeRepository;
        private IHttpClientFactory _HttpClient;
        private IAuthDomainService _iAuthDomainService;
        private IBDInvoiceRailRepository _BdInvoiceRailRepository;
        private ICurrencyDomainService _currencyDomainService;
        private IMailLogRepository _MailLogRepository;
        private IEmpOrgchartRepository _EmpOrgchartRepository;
        private IBDVirtualDeptRepository _BDVirtualDeptRepository;
        private IUberTransactionalDayRepository _UberTransactionalDayRepository;
        private IUberMonthlyStatusDetailRepository _UberMonthlyStatusDetailRepository;
        public ApprovalFlowDomainService(
            IExpenseSenarioExtraStepsRepository expenseSenarioExtraStepsRepository,
            IProxyRepository proxyRepository,
            ICashCarrydetailRepository CashCarrydetailRepository,
            ILogger<ApprovalFlowDomainService> logger,
            IMailDomainService mailDomainService,
            IApprovalFlowRepository iApprovalFlowRepository,
            IAppConfigRepository iAppConfigRepository,
            IApprovalAssignedApproverRepository iApprovalAssignedApproverRepository,
            IBDTreelevelRepository iBDTreelevelRepository,
            IBDSignlevelRepository iBDSignlevelRepository,
            IBDExpRepository iBDExpRepository,
            IBDExpenseSenarioRepository iBDSenarioRepository,
            IDataDictionaryRepository iDataDictionaryRepository,
            IEmployeeInfoRepository iEmployeeInfoRepository,
            IEmpOrgRepository iEmpOrgRepository,
            IApprovalAuditRepository iEFormAuditRepository,
            IFinreviewRepository iFinreviewRepository,
            ICashCarryDetailDomainService cashCarryDetailDomainService,
            IObjectMapper iObjectMapper,
            ICashHeadRepository iCashHeadRepository,
            ICashDetailRepository iCashDetailRepository,
            Common.EmailHelper emailHelper,
            IFinApproverDomainService finApproverDomainService,
            ICashCarryheadRepository CashCarryheadRepository,
            IBDFormRepository BDFormRepository,
            IApprovalPaperRepository ApprovalPaperRepository,
            ICashAmountRepository CashAccountRepository,
            IApprovalPaperDomainService approvalPaperDomainService,
            IBDInvoiceFolderRepository BDInvoiceFolderRepository,
            ICompanyRepository CompanyRepository,
            IHolidayRepository holidayRepository,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IBDExpenseSenarioRepository bdExpenseSenarioRepository,
            IInvoiceRepository InvoiceRepository,
            IBDContactWindowRepository BDContactWindowRepository,
            IMinioDomainService minioDomainService,
            IConfiguration configuration,
            ICashFileRepository cashFileRepository,
            IEmpOrgCoheadRepository empOrgCoheadRepository,
            IEmpOrgCrossRepository empOrgCrossRepository,
            ICashCarryHeadDetailDomainService cashCarryHeadDetailDomainService,
            IBDInvoiceTypeRepository BDInvoiceTypeRepository,
            IHttpClientFactory HttpClient,
            IAuthDomainService iAuthDomainService,
            IBDInvoiceRailRepository bdInvoiceRailRepository,
            ICurrencyDomainService currencyDomainService,
            IMailLogRepository MailLogRepository,
            IEmpOrgchartRepository empOrgchartRepository,
            IBDVirtualDeptRepository bDVirtualDeptRepository,
            IUberTransactionalDayRepository UberTransactionalDayRepository,
            IUberMonthlyStatusDetailRepository UberMonthlyStatusDetailRepository
            )
        {
            _logger = logger;
            _proxyRepository = proxyRepository;
            _MailDomainService = mailDomainService;
            _ApprovalFlowRepository = iApprovalFlowRepository;
            _CashCarrydetailRepository = CashCarrydetailRepository;
            _AppConfigRepository = iAppConfigRepository;
            _ApprovalAssignedApproverRepository = iApprovalAssignedApproverRepository;
            _BDTreelevelRepository = iBDTreelevelRepository;
            _BDSignlevelRepository = iBDSignlevelRepository;
            _BDExpRepository = iBDExpRepository;
            _BDSenarioRepository = iBDSenarioRepository;
            _DataDictionaryRepository = iDataDictionaryRepository;
            _EmployeeInfoRepository = iEmployeeInfoRepository;
            _EmpOrgRepository = iEmpOrgRepository;
            _EFormAuditRepository = iEFormAuditRepository;
            _FinreviewRepository = iFinreviewRepository;
            _ObjectMapper = iObjectMapper;
            _CashCarryDetailDomainService = cashCarryDetailDomainService;
            _expenseSenarioExtraStepsRepository = expenseSenarioExtraStepsRepository;
            _cashHeadRepository = iCashHeadRepository;
            _cashDetailRepository = iCashDetailRepository;
            _EmailHelper = emailHelper;
            _FinApproverDomainService = finApproverDomainService;
            _CashCarryheadRepository = CashCarryheadRepository;
            _BDFormRepository = BDFormRepository;
            _CashAmountRepository = CashAccountRepository;
            _ApprovalPaperRepository = ApprovalPaperRepository;
            _ApprovalPaperDomainService = approvalPaperDomainService;
            _BDInvoiceFolderRepository = BDInvoiceFolderRepository;
            _CompanyRepository = CompanyRepository;
            _holidayRepository = holidayRepository;
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _BdExpenseSenarioRepository = bdExpenseSenarioRepository;
            _InvoiceRepository = InvoiceRepository;
            _BDContactWindowRepository = BDContactWindowRepository;
            _MinioDomainService = minioDomainService;
            _Configuration = configuration;
            _CashFileRepository = cashFileRepository;
            _EmpOrgCoheadRepository = empOrgCoheadRepository;
            _EmpOrgCrossRepository = empOrgCrossRepository;
            _CashCarryHeadDetailDomainService = cashCarryHeadDetailDomainService;
            _IBDInvoiceTypeRepository = BDInvoiceTypeRepository;
            _HttpClient = HttpClient;
            _iAuthDomainService = iAuthDomainService;
            _BdInvoiceRailRepository = bdInvoiceRailRepository;
            _currencyDomainService = currencyDomainService;
            _MailLogRepository = MailLogRepository;
            _EmpOrgchartRepository = empOrgchartRepository;
            _BDVirtualDeptRepository = bDVirtualDeptRepository;
            _UberTransactionalDayRepository = UberTransactionalDayRepository;
            _UberMonthlyStatusDetailRepository = UberMonthlyStatusDetailRepository;
        }

        /// <summary>
        /// 預設Wiwi
        /// </summary>
        string ErrorMailTo = "wiwi_wei@wistron.com";
        string ErrorMailcc = "";

        /// <summary>
        /// Uber簽核流程
        /// </summary>
        public async Task<Result<string>> ApplyUberApprovalFlow(CashHead cashHead, List<CashDetail> cashDetails)
        {
            Result<string> result = new Result<string>();

            //檢查rno是否存在有效流程
            bool isOngoing = CheckIsFlowOnGoing(cashHead.rno).Result;
            if (isOngoing) return errorResult(result, String.Format(L["ApprovalFlowAlreadyExists"], cashHead.rno));

            // 透過字典轉換取得簽核流程
            ERSConsts.checkCashStatus status = UberProgramEnumExtensions.ToCheckCashStatus(cashHead.Program);

            if (status == ERSConsts.checkCashStatus.checkError)
            {
                return errorResult(result, L["NoData"]);
            }

            // 簽核流程
            List<ApprovalFlow> totalFlow = new List<ApprovalFlow>(); //欲儲存的流程
            ApprovalFlow currentFlow = new ApprovalFlow();
            decimal step = await GetMaxStep(cashHead.rno) + 1; //取得當前最大步驟
            decimal order = await GetMaxOrder(cashHead.rno) + 1; //取得當前最大步驟
            // 申請人資訊
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(cashHead.cuser);

            // 簽核紀錄
            ApprovalFlow flow1 = new ApprovalFlow
            {
                rno = cashHead.rno,
                step = step,
                stepname = ERSConsts.FinanceSignType.UberApplyer.ToValue(),
                aassignedemplid = cashHead.cuser,
                assignedname = employeeInfo.name_a,
                assigneddeptid = employeeInfo.deptid,
                status = ERSConsts.FormStatus.PendingApproval.ToValue(),
                nextflowid = Guid.Empty,
                cdate = cashHead.cdate,
                count = 1,
                company = cashHead.company,
                order = order
            };
            totalFlow.Add(flow1);
            currentFlow = flow1;
            // 撈取簽核人設定 (交通車)
            string step_name = "Shuttle Unavailable";
            if (cashHead.Program == ERSConsts.UberProgram.FULL_SHUTTLE.ToValue())
            {
                step_name = "Shuttle Unavailable";
            }
            else if (cashHead.Program == ERSConsts.UberProgram.GENERAL_BUSINESS.ToValue())
            {
                step_name = "General Transit Fare";
            }
            else if (cashHead.Program == ERSConsts.UberProgram.LATE_NIGHT_OVERTIME.ToValue())
            {
                step_name = "Late-night Overtime";
            }
            FinancialApprover finreview = (await _FinreviewRepository.WithDetailsAsync())
                .Where(w => w.company == cashHead.company && w.category == ERSConsts.SenarioCategoryEnum.Uber.ToValue() &&
                            w.step_name == step_name).FirstOrDefault();

            if (finreview is null || string.IsNullOrEmpty(finreview.approver_emplid))
            {
                return errorResult(result, L["UberSignIDNotFound"]);
            }
            //增加主管簽核，申請人就是總務 (添加 WIH Company)
            if ((status != ERSConsts.checkCashStatus.UberGeneralAffairs || cashHead.cuser == finreview.approver_emplid)
                || cashHead.company == ERSConsts.Company_Code_WIH)
            {
                string deptid = cashDetails[0].deptid;
                if (cashDetails[0].deptid == "--" || cashDetails[0].deptid == null || cashHead.Program == ERSConsts.UberProgram.FULL_SHUTTLE.ToValue())
                {
                    deptid = employeeInfo.deptid;
                }
                // 1. 根據 deptid 分群並計算總金額以及統計expcode
                // 1. 将 details 转换成新的 CashDetailDto 列表，同时处理 deptid 为 JSON 的情况
                List<BDSignlevel> signLevels = (await _BDSignlevelRepository.WithDetailsAsync())
                .Where(x => x.company == cashHead.company && x.item == "A1-1")
                .ToList();
                var newDetails = cashDetails.SelectMany(detail =>
                {
                    // 检查 deptid 是否为 JSON 格式
                    var deptInfo = detail.deptid.StartsWith("[") && detail.deptid.EndsWith("]")
                        ? JsonConvert.DeserializeObject<List<departCost>>(detail.deptid)
                        : null;

                    if (deptInfo != null)
                    {
                        // JSON 格式的情况：生成多个 CashDetailDto
                        return deptInfo.Select(item => new CashDetailDto()
                        {
                            formcode = detail.formcode,
                            deptid = item.deptId,
                            flag = detail.flag,
                            expcode = detail.expcode,
                            amount = item.amount,
                            baseamt = item.baseamount,
                            senarioid = detail.senarioid,
                            Id = Guid.NewGuid()
                        });
                    }
                    else
                    {
                        // 非 JSON 格式，直接映射
                        return new[] { _ObjectMapper.Map<CashDetail, CashDetailDto>(detail) };
                    }
                }).ToList();

                // Adjustment 金額為負數轉換成正數跑簽核流程
                var amount = Math.Abs(cashDetails.LastOrDefault()?.baseamt ?? 0);
                SignDept signDept = new SignDept()
                {
                    deptid = deptid,
                    amount = amount, // 保留原邏輯
                    senarioLevel = ["A1-1"]
                };
                string bestSignItem = null;
                List<string> collectedSignLevels = new List<string>();
                decimal minSignLevel = 100;
                //判断此部门有没有设定特殊核决权限
                // 過濾 SignLevel
                List<EmpOrg> empOrgs = await _EmpOrgRepository.GetDeptidListByTreeLevel(signDept.deptid, 9) ?? new List<EmpOrg>();
                foreach (var signItem in signDept.senarioLevel.Distinct())
                {
                    List<BDSignlevel> deptLevels = signLevels
                    .Where(sl =>
                        sl.item == signItem && sl.money <= signDept.amount && sl.company == cashHead.company &&
                       (empOrgs.Select(w => w.deptid).Contains(sl.deptid) || sl.deptid == signDept.deptid))
                    .OrderBy(sl => int.Parse(sl.signlevel))
                    .ToList();
                    if (deptLevels.Any())
                    {
                        List<EmpOrg> empOrgAll = await _EmpOrgRepository.GetDeptidListByTreeLevel(signDept.deptid, 2) ?? new List<EmpOrg>();
                        deptLevels = signLevels
                        .Where(sl =>
                            sl.item == signItem && sl.money <= signDept.amount && sl.company == cashHead.company &&
                           (empOrgAll.Select(w => w.deptid).Contains(sl.deptid) || sl.deptid == signDept.deptid))
                        .OrderBy(sl => int.Parse(sl.signlevel))
                        .ToList();
                        bestSignItem = signItem;
                        collectedSignLevels.AddRange(deptLevels.Select(sl => sl.signlevel));
                    }
                    else
                    {
                        // 過濾 SignLevel
                        List<BDSignlevel> applicableLevels = signLevels
                            .Where(sl => sl.item == signItem && sl.money <= signDept.amount && sl.company == cashHead.company)
                            .OrderByDescending(sl => int.Parse(sl.signlevel)) // 按照 signlevel 升序排列
                            .ToList();

                        if (applicableLevels.Any())
                        {
                            if (bestSignItem == null)
                            {
                                collectedSignLevels.AddRange(applicableLevels.Select(sl => sl.signlevel));
                                minSignLevel = applicableLevels.Min(sl => int.Parse(sl.signlevel));
                                bestSignItem = signItem;
                            }
                            else
                            {
                                if (applicableLevels.Min(sl => int.Parse(sl.signlevel)) < minSignLevel)
                                {
                                    collectedSignLevels.Clear();
                                    collectedSignLevels.AddRange(applicableLevels.Select(sl => sl.signlevel));
                                    minSignLevel = applicableLevels.Min(sl => int.Parse(sl.signlevel));
                                    bestSignItem = signItem;
                                }
                            }
                        }
                        else
                        {
                            result.message = String.Format(L["SignLevelDetailNotFound"], signItem);
                            return result;
                        }
                    }
                }
                signDept.signitem = bestSignItem ?? string.Empty;
                // 預設值為 100 避免空集合錯誤
                var minValue = collectedSignLevels.Any() ? collectedSignLevels.Select(x => Convert.ToInt32(x)).Min() : 100;
                signDept.signlevel = minValue.ToString();
                //5.取得TreeLevel資料
                List<BDTreelevel> treeLevel = (await _BDTreelevelRepository.WithDetailsAsync()).ToList();
                //增加共同營運長層級
                treeLevel.Add(new BDTreelevel
                {
                    levelnum = 3.5M,
                    levelname = "Co-COO",
                    levelcnname = "共同營運長",
                    leveltwname = "共同營運長"
                });
                List<SignManager> signManager = await ProcessSignManagerNew(treeLevel, signDept, cashHead.payeeId, cashHead.company);
                if (signManager != null && signManager.Count > 0)
                {
                    foreach (SignManager manager in signManager)
                    {
                        ApprovalFlow flow = SetManagerFlow(treeLevel, cashHead, manager, ref step);
                        totalFlow.Add(flow);
                    }
                }
                //4,排序
                totalFlow = AdjustManagerFlowStepNew(totalFlow, treeLevel, ref step, currentFlow.step);
                foreach (ApprovalFlow flow in totalFlow)
                {
                    flow.order = flow.step;
                    flow.count = 1;
                }
            }
            step = ++step;
            order = totalFlow.Select(f => f.order).Max() + 1;
            ApprovalFlow flowGeneralAffairs = new ApprovalFlow
            {
                rno = cashHead.rno,
                step = step,
                stepname = ERSConsts.FinanceSignType.GeneralAffairs.ToValue(),
                aassignedemplid = finreview.approver_emplid,
                assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(finreview.approver_emplid).Result.FirstOrDefault().name_a,
                assigneddeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(finreview.approver_emplid).Result.FirstOrDefault().deptid,
                status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                cdate = cashHead.cdate,
                count = 1,
                company = cashHead.company,
                order = order
            };
            totalFlow.Add(flowGeneralAffairs);
            await _ApprovalFlowRepository.InsertManyAsync(totalFlow);
            ////发邮件
            if (currentFlow != null)
            {
                try
                {
                    MailParam mailParam = new MailParam
                    {
                        company = cashHead.company,
                        rno = cashHead.rno,
                        cuser = cashHead.cuser,
                        formcode = cashHead.formcode,
                        NextSign = currentFlow.aassignedemplid,
                        finishToSign = false
                    };
                    await _MailDomainService.NextLevelApprovalEmail(mailParam);
                }
                catch (Exception ex)
                {
                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, currentFlow.aassignedemplid, "ApplyUberApprovalFlow", "finishToSign = false");
                }
            }
            result.status = 1;
            result.message = L["ApplyUberApprovalFlowSuccess"];
            return result;
        }

        public async Task<Result<string>> ApplyUberApprovalFlowSecond(CashHead cashHead, List<CashDetail> cashDetails)
        {
            if (cashHead == null || string.IsNullOrWhiteSpace(cashHead.cuser))
            {
                return errorResult(new Result<string>(), L["RnoHaveNoData"]);
            }

            return await ApplyUberApprovalFlowSecond(cashHead, cashDetails, cashHead.cuser);
        }

        public async Task<Result<string>> ApplyUberApprovalFlowSecond(CashHead cashHead, List<CashDetail> cashDetails, string userId)
        {
            Result<string> result = new Result<string>();
            if (cashHead == null || cashDetails == null || cashDetails.Count == 0)
            {
                return errorResult(result, L["RnoHaveNoData"]);
            }

            // 1. 将 details 转换成新的 CashDetailDto 列表，同时处理 deptid 为 JSON 的情况
            List<BDSignlevel> signLevels = (await _BDSignlevelRepository.WithDetailsAsync())
            .Where(x => x.company == cashHead.company && x.item == "A1-1")
            .ToList();
            var newDetails = cashDetails.SelectMany(detail =>
            {
                // 检查 deptid 是否为 JSON 格式
                var deptInfo = detail.deptid.StartsWith("[") && detail.deptid.EndsWith("]")
                    ? JsonConvert.DeserializeObject<List<departCost>>(detail.deptid)
                    : null;

                if (deptInfo != null)
                {
                    // JSON 格式的情况：生成多个 CashDetailDto
                    return deptInfo.Select(item => new CashDetailDto()
                    {
                        formcode = detail.formcode,
                        deptid = item.deptId,
                        flag = detail.flag,
                        expcode = detail.expcode,
                        amount = item.amount,
                        baseamt = item.baseamount,
                        senarioid = detail.senarioid,
                        Id = Guid.NewGuid()
                    });
                }
                else
                {
                    // 非 JSON 格式，直接映射
                    return new[] { _ObjectMapper.Map<CashDetail, CashDetailDto>(detail) };
                }
            }).ToList();

            // 過濾後若沒有任何有效的 deptid，則返回不修改簽核流程
            newDetails = newDetails.Where(x => x.deptid != "--").ToList();

            if (!newDetails.Any())
            {
                return ResultHelper.Success("noDeptidHaveApprovalSign");
            }

            // 確認部門是否存在 Table
            foreach (var deptData in newDetails)
            {
                var empOrg = await _EmpOrgRepository.GetDeptid(deptData.deptid);

                if (empOrg == null)
                {
                    return ResultHelper.SystemError(result, "DeptNotFound");
                }
            }

            // 取得尚未簽核的步驟
            List<ApprovalFlow> allFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == cashHead.rno && (f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                                                     || f.status ==
                                                     ERSConsts.FormStatus.FutureApproval.ToValue())) //取得正在處理和尚未處理的流程
                .ToList();

            //代理簽核也要可以，查詢當前登錄人代理了哪些人 aassignedemplid有多個值分號隔開的
            List<string> proxyUserIds = await _proxyRepository.GetProxy(userId);
            ApprovalFlow currentFlow = allFlows.FirstOrDefault(f =>
            {
                // 拆分 aassignedemplid
                var assignedIds = (f.aassignedemplid ?? "")
                    .Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                // 判断是否包含当前用户或代理人
                bool isUserOrProxy = assignedIds.Contains(userId) || assignedIds.Any(id => proxyUserIds.Contains(id));
                return isUserOrProxy && f.status == ERSConsts.FormStatus.PendingApproval.ToValue();
            });
            if (currentFlow is null)
            {
                return errorResult(new Result<string>(), L["notTheCurrentSigner"]);
            }
            //1，只保留当前步骤，其他步骤删掉
            List<ApprovalFlow> keepFlows = allFlows.Where(f => f.step == currentFlow.step).ToList();
            List<ApprovalFlow> removeFlows = allFlows.Where(f => f.step != currentFlow.step).ToList();

            ApprovalFlow generalAffairsFlow = allFlows
                .Where(f => f.stepname == ERSConsts.FinanceSignType.GeneralAffairs.ToValue())
                .OrderBy(f => f.step)
                .ThenBy(f => f.order)
                .FirstOrDefault();

            if (removeFlows.Any())
            {
                await _ApprovalFlowRepository.DeleteManyAsync(removeFlows);
            }


            //2,拆分出部门和金额返回 Result<List<SignDept>>

            // 1. 根據 deptid 分群並計算總金額以及統計expcode
            List<SignDept> signDept = newDetails
                .GroupBy(d => d.deptid)
                .Select(g => new SignDept
                {
                    deptid = g.Key,
                    amount = Math.Abs(g.Sum(d => d.baseamt ?? 0)),
                    senarioLevel = ["A1-1"]
                }).ToList();

            foreach (SignDept dept in signDept)
            {
                string bestSignItem = null;
                List<string> collectedSignLevels = new List<string>();
                decimal minSignLevel = 100;
                //判断此部门有没有设定特殊核决权限
                // 過濾 SignLevel
                List<EmpOrg> empOrgs = await _EmpOrgRepository.GetDeptidListByTreeLevel(dept.deptid, 9) ?? new List<EmpOrg>();

                foreach (var signItem in dept.senarioLevel.Distinct())
                {
                    List<BDSignlevel> deptLevels = signLevels
                    .Where(sl =>
                        sl.item == signItem && sl.money <= dept.amount && sl.company == cashHead.company &&
                       (empOrgs.Select(w => w.deptid).Contains(sl.deptid) || sl.deptid == dept.deptid))
                    .OrderBy(sl => int.Parse(sl.signlevel))
                    .ToList();
                    if (deptLevels.Any())
                    {
                        List<EmpOrg> empOrgAll = await _EmpOrgRepository.GetDeptidListByTreeLevel(dept.deptid, 2) ?? new List<EmpOrg>();
                        deptLevels = signLevels
                        .Where(sl =>
                            sl.item == signItem && sl.money <= dept.amount && sl.company == cashHead.company &&
                           (empOrgAll.Select(w => w.deptid).Contains(sl.deptid) || sl.deptid == dept.deptid))
                        .OrderBy(sl => int.Parse(sl.signlevel))
                        .ToList();
                        bestSignItem = signItem;
                        collectedSignLevels.AddRange(deptLevels.Select(sl => sl.signlevel));
                    }
                    else
                    {
                        // 過濾 SignLevel
                        List<BDSignlevel> applicableLevels = signLevels
                            .Where(sl => sl.item == signItem && sl.money <= dept.amount && sl.company == cashHead.company)
                            .OrderByDescending(sl => int.Parse(sl.signlevel)) // 按照 signlevel 升序排列
                            .ToList();

                        if (applicableLevels.Any())
                        {
                            if (bestSignItem == null)
                            {
                                collectedSignLevels.AddRange(applicableLevels.Select(sl => sl.signlevel));
                                minSignLevel = applicableLevels.Min(sl => int.Parse(sl.signlevel));
                                bestSignItem = signItem;
                            }
                            else
                            {
                                if (applicableLevels.Min(sl => int.Parse(sl.signlevel)) < minSignLevel)
                                {
                                    collectedSignLevels.Clear();
                                    collectedSignLevels.AddRange(applicableLevels.Select(sl => sl.signlevel));
                                    minSignLevel = applicableLevels.Min(sl => int.Parse(sl.signlevel));
                                    bestSignItem = signItem;
                                }
                            }
                        }
                        else
                        {
                            result.message = String.Format(L["SignLevelDetailNotFound"], signItem);
                            return result;
                        }
                    }
                }
                dept.signitem = bestSignItem ?? string.Empty;
                // 預設值為 100 避免空集合錯誤
                var minValue = collectedSignLevels.Any() ? collectedSignLevels.Select(x => Convert.ToInt32(x)).Min() : 100;
                dept.signlevel = minValue.ToString();

            }
            //3,循环取核决主管
            List<ApprovalFlow> totalFlow = new List<ApprovalFlow>();
            //5.取得TreeLevel資料
            List<BDTreelevel> treeLevel = (await _BDTreelevelRepository.WithDetailsAsync()).ToList();
            //增加共同營運長層級
            treeLevel.Add(new BDTreelevel
            {
                levelnum = 3.5M,
                levelname = "Co-COO",
                levelcnname = "共同營運長",
                leveltwname = "共同營運長"
            });
            decimal step = currentFlow.step + 1;
            decimal order = currentFlow.order + 1;
            foreach (SignDept dept in signDept)
            {
                List<SignManager> signManager = await ProcessSignManagerNew(treeLevel, dept, cashHead.payeeId, cashHead.company);
                if (signManager != null && signManager.Count > 0)
                {
                    foreach (SignManager manager in signManager)
                    {
                        ApprovalFlow flow = SetManagerFlow(treeLevel, cashHead, manager, ref step);
                        totalFlow.Add(flow);
                    }
                }
            }

            //4,排序
            totalFlow = AdjustManagerFlowStepNew(totalFlow, treeLevel, ref step, currentFlow.step);
            foreach (ApprovalFlow flow in totalFlow)
            {
                flow.order = flow.step;
                flow.count = 1;
            }
            await _ApprovalFlowRepository.InsertManyAsync(totalFlow, true);
            //取出最大order
            order = totalFlow.Select(x => x.order).DefaultIfEmpty(order).Max();
            //5,找到总务签核关，修正step和order
            if (generalAffairsFlow != null)
            {
                ApprovalFlow generalAffairsFlowNew = generalAffairsFlow;
                step = ++step;
                order = ++order;
                generalAffairsFlowNew.SetId(Guid.NewGuid());
                generalAffairsFlowNew.step = step;
                generalAffairsFlowNew.order = order;
                generalAffairsFlowNew.isdeleted = false;
                await _ApprovalFlowRepository.InsertAsync(generalAffairsFlowNew, true);
            }
            result.status = 1;
            result.message = L["ApplyUberApprovalFlowSuccess"];
            return result;
        }
        /// <summary>
        /// 签核流程
        /// </summary>
        public async Task<Result<List<ApprovalFlowDto>>> ApplyApprovalFlow(CashHead cashHead, List<CashDetail> cashDetails, CashAmount cashAmount, bool isPreview = false)
        {
            //簽核三階段(step name)：Payee, AddSignBefore, Supervisor, AddSignAfter, Finance；各階段內，全都要approve才會往下個階段簽
            Result<List<ApprovalFlowDto>> result = new Result<List<ApprovalFlowDto>>();
            ApprovalFlow newFlow = new ApprovalFlow(); //欲儲存的流程
            ApprovalFlow savedFlow = new ApprovalFlow(); //剛儲存的流程
            List<ApprovalFlow> totalFlow = new List<ApprovalFlow>(); //欲儲存的流程

            //level1 *****根據rno查詢主單資訊是否合規*****
            //1.檢查cashHead和cashDetail
            if (cashHead == null || cashDetails == null || cashDetails.Count == 0)
                return errorResult(result, L["RnoHaveNoData"]);
            string rno = cashHead.rno;
            Guid lastFlowId = Guid.Empty;
            decimal maxStep = GetMaxStep(cashHead.rno).Result;
            decimal maxCount = await GetMaxCount(cashHead.rno);
            decimal step = maxStep;
            cashDetails = cashDetails.OrderBy(cashDetail => cashDetail.seq).ToList(); //按照seq排序
            string area = await _bDCompanyCategoryRepository.QueryAreaByCompany(cashHead.company);

            //2.檢查rno是否已產生流程
            bool isOngoing = CheckIsFlowOnGoing(cashHead.rno).Result;
            if (isOngoing) return errorResult(result, String.Format(L["ApprovalFlowAlreadyExists"], cashHead.rno));

            //5.取得TreeLevel資料
            List<BDTreelevel> treeLevel = (await _BDTreelevelRepository.WithDetailsAsync()).ToList();
            //增加共同營運長層級
            treeLevel.Add(new BDTreelevel
            {
                levelnum = 3.5M,
                levelname = "Co-COO",
                levelcnname = "共同營運長",
                leveltwname = "共同營運長"
            });

            List<BDSignlevel> allSignLevels = (await _BDSignlevelRepository.WithDetailsAsync())
                .Where(x => x.company == cashHead.company && x.currency == cashAmount.currency).ToList();
            //卡控是否有金额为0的最小步骤
            if (allSignLevels.Any())
            {
                List<string> companys = new List<string> { "WMX", "WTX", "WUS", "WITX", "WIMX", "WITT", "WMXUSD" };
                if (!companys.Contains(cashHead.company))//WMX和WTX不校驗
                {
                    // 新增校验：signlevel < 6 时 money 不能 <= 0
                    bool hasInvalidMoney = allSignLevels.Any(x =>
                        int.TryParse(x.signlevel, out int level) && level < 6 && x.money <= 0 && x.deptid == null && x.item != "A11");
                    if (hasInvalidMoney)
                    {
                        return errorResult(result, L["SignLeveDivisionGreaterError"]);
                    }
                }
                bool hasZeroAmount = allSignLevels.Any(x => x.money == 0);
                // hasZeroAmount 为 true 时，说明最小步骤存在金额为0的情况
                if (!hasZeroAmount)
                {
                    return errorResult(result, L["SignLeveMinNotFound"]);
                }
            }
            else
            {
                return errorResult(result, L["SignLeveNotFound"]);
            }
            AppConfig NewSignConfig = await _AppConfigRepository.GetValue("NewSign");
            bool NewSign = false;
            if (NewSignConfig != null && NewSignConfig.value == "open")
            {
                NewSign = true;
            }
            //6.取得Auditor資料
            List<ApprovalAudit> auditor = (await _EFormAuditRepository.WithDetailsAsync())
                .Where(x => x.company == cashHead.company).ToList();

            //7.取得Finreview資料
            List<FinancialApprover> finReview = (await _FinreviewRepository.WithDetailsAsync())
                .Where(x => x.company == cashHead.company).ToList();

            if (cashHead.formcode == "CASH_3A") //預支金延期衝賬
            {
                Result<List<Signs>> result1 = await GetDeferrChargeSign(cashHead);
                if (result1.status != 1)
                {
                    result.message = result1.message;
                    return result;
                }

                foreach (Signs sign in result1.data)
                {
                    newFlow = SetCash3aSignFlow(sign, cashHead);
                    totalFlow.Add(newFlow);
                }
            }
            else
            {
                //level1 *****收款人*****
                //一般報銷
                if (cashHead.cuser != cashHead.payeeId)
                {
                    step = ++step;
                    newFlow = SetPayeeFlow(false, cashHead, cashDetails[0], ref step);
                    totalFlow.Add(newFlow);
                }
                List<Guid> senarioidList = cashDetails
                    .Select(x => x.senarioid)
                    .Where(id => id.HasValue)
                    .Select(id => id.Value)
                    .Distinct()
                    .ToList();
                //level1 算出這張單需要簽核的部門及金額    expense_senario_extra_steps
                List<BDExpenseSenario> allBdSenario = (await _BDSenarioRepository.WithDetailsAsync())
                    .Where(e => e.company == cashHead.company && senarioidList.Contains(e.Id)).ToList();
                List<BDSenarioDto> allBdSenarioDto = new List<BDSenarioDto>();
                foreach (BDExpenseSenario senario in allBdSenario)
                {
                    BDSenarioDto dto = await GetBDSenarioExtraSteps(senario);
                    if (dto != null) allBdSenarioDto.Add(dto);
                }

                if (!allBdSenarioDto.Any()) return errorResult(result, L["BDSenarioNotFound"]);

                List<SignDept> signDept = new List<SignDept>();
                Result<List<SignDept>> signDeptResult = await ProcessSignDeptAsync(cashHead, cashDetails, allBdSenarioDto, allSignLevels);
                if (signDeptResult.status == 1)
                {
                    signDept = signDeptResult.data;
                    //判斷所有部門都是有效的,篩選出是否有無效的部門，去除L
                    List<string> allDeptIds = signDept.Select(s => s.deptid?.Substring(0, 6)).Distinct().ToList();
                    //不存在的查看是否在虛擬部門
                    List<string> virtualDepts = (await _BDVirtualDeptRepository.GetVirtualDeptsByCompanyAndDeptids(cashHead.company, allDeptIds))
                        .Select(v => v.deptid)
                        .ToList();
                    if (!virtualDepts.Any())//沒有虛擬部門驗證是否不在組織
                    {
                        List<string> validDeptIds = (await _EmpOrgRepository.WithDetailsAsync())
                           .Where(e => allDeptIds.Contains(e.deptid))
                           .Select(e => e.deptid)
                           .Distinct()
                           .ToList();
                        //不存在組織的部門
                        var invalidDeptIds = allDeptIds.Except(validDeptIds).ToList();
                        //不存在組織的部門才報錯
                        if (invalidDeptIds.Any())
                        {
                            result.status = -1;
                            result.message = String.Format(L["DeptNotInEmpOrg"], string.Join(", ", invalidDeptIds));
                            return result;
                        }
                    }
                }
                else
                {
                    throw new ERSBusinessException(signDeptResult.message);
                }
                decimal order = 0;
                //level1 報銷情景(主管前)
                foreach (CashDetail detail in cashDetails)
                {
                    //取得報銷情景
                    var matchedSenario = allBdSenarioDto
                        .Where(s => s.Id == detail.senarioid)
                        .FirstOrDefault();

                    List<ExpenseSenarioExtraStepsDto> addSignBefore =
                        matchedSenario != null && matchedSenario.extraSteps != null &&
                        matchedSenario.extraSteps.Count > 0
                            ? matchedSenario.extraSteps.Where(e => e.Position == "Before").ToList()
                            : new List<ExpenseSenarioExtraStepsDto>();
                    if (addSignBefore != null && addSignBefore.Count > 0)
                    {
                        var sortedBefore = addSignBefore.OrderBy(e => e.Order).ToList();
                        decimal? lastExtraOrder = null;
                        foreach (ExpenseSenarioExtraStepsDto addSign in sortedBefore)
                        {
                            if (lastExtraOrder == null || addSign.Order != lastExtraOrder.Value)
                            {
                                step = ++step;
                                order = ++order;
                                lastExtraOrder = addSign.Order;
                            }
                            bool isFlowAlreadyExists = totalFlow.Any(a =>
                                a.aassignedemplid == addSign.ApproverEmplid &&
                                a.stepname == (addSign.Name + "(BeforeFlag)")); // 增加唯一性判断
                            if (addSign.ApproverEmplid != null && addSign.ApproverEmplid != "" && !isFlowAlreadyExists)
                            {
                                newFlow = SetAddSignFlow(addSign.Name, cashHead, addSign, ref step, ref order); //填寫流程內容
                                newFlow.stepname = newFlow.stepname + "(BeforeFlag)";
                                totalFlow.Add(newFlow);
                            }
                        }
                    }
                }



                //level1 *****核决权限簽核主管*****
                bool isFirst = true;
                foreach (SignDept dept in signDept)
                {
                    //CN加簽 課級主管
                    if (isFirst && !signDept.Select(d => d.deptid).Distinct().Contains(cashHead.deptid))
                    {
                        if (area.Equals("CN") || area.Equals("VN") || area.Equals("TW"))
                        {
                            string SectionEmplid = await (await _EmpOrgRepository.WithDetailsAsync()).Where(i => i.deptid == cashHead.deptid && (i.tree_level == 10 || i.tree_level == 11)).AsNoTracking().Select(i => i.manager_id).FirstOrDefaultAsync();
                            if (!string.IsNullOrEmpty(SectionEmplid))
                            {
                                step = ++step;
                                EmployeeInfo employeeInfoSection = await _EmployeeInfoRepository.QueryByEmplid(SectionEmplid);
                                newFlow = new ApprovalFlow()
                                {
                                    rno = cashHead.rno,
                                    step = step,
                                    stepname = "Application Section",
                                    aassignedemplid = SectionEmplid,
                                    assignedname = employeeInfoSection.name_a,
                                    assigneddeptid = employeeInfoSection.deptid,
                                    status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                                    company = cashHead.company
                                };
                                totalFlow.Add(newFlow);
                            }
                            if (cashHead.formcode == "CASH_X" && (cashHead.company == "WSCQ" || area.Equals("TW")))
                            {
                                string DepartmentDeptid = await (await _EmpOrgRepository.WithDetailsAsync()).Where(i => i.deptid == cashHead.deptid && (i.tree_level == 10 || i.tree_level == 11)).AsNoTracking().Select(i => i.uporg_code_a).FirstOrDefaultAsync();
                                //直接是部级的
                                if (string.IsNullOrEmpty(DepartmentDeptid))
                                {
                                    DepartmentDeptid = cashHead.deptid;
                                }
                                //薪資加簽部級
                                string DepartmentEmplid = await (await _EmpOrgRepository.WithDetailsAsync()).Where(i => i.deptid == DepartmentDeptid && (i.tree_level == 9)).AsNoTracking().Select(i => i.manager_id).FirstOrDefaultAsync();
                                if (!string.IsNullOrEmpty(DepartmentEmplid))
                                {
                                    step = ++step;
                                    EmployeeInfo employeeInfoDepartment = await _EmployeeInfoRepository.QueryByEmplid(DepartmentEmplid);
                                    newFlow = new ApprovalFlow()
                                    {
                                        rno = cashHead.rno,
                                        step = step,
                                        stepname = "Application Department",
                                        aassignedemplid = DepartmentEmplid,
                                        assignedname = employeeInfoDepartment.name_a,
                                        assigneddeptid = employeeInfoDepartment.deptid,
                                        status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                                        company = cashHead.company
                                    };
                                    totalFlow.Add(newFlow);
                                }
                                if (cashHead.company == "WSCQ")
                                {
                                    //直接是处级
                                    string DivisionDeptid = await (await _EmpOrgRepository.WithDetailsAsync()).Where(i => i.deptid == DepartmentDeptid && i.tree_level == 9).AsNoTracking().Select(i => i.uporg_code_a).FirstOrDefaultAsync();
                                    if (string.IsNullOrEmpty(DivisionDeptid))
                                    {
                                        DivisionDeptid = cashHead.deptid;
                                    }
                                    //薪資加簽部級
                                    string DivisionEmplid = await (await _EmpOrgRepository.WithDetailsAsync()).Where(i => i.deptid == DivisionDeptid && (i.tree_level == 7)).AsNoTracking().Select(i => i.manager_id).FirstOrDefaultAsync();
                                    if (!string.IsNullOrEmpty(DivisionEmplid))
                                    {
                                        step = ++step;
                                        EmployeeInfo employeeInfoDivision = await _EmployeeInfoRepository.QueryByEmplid(DivisionEmplid);
                                        newFlow = new ApprovalFlow()
                                        {
                                            rno = cashHead.rno,
                                            step = step,
                                            stepname = "Application Division",
                                            aassignedemplid = DivisionEmplid,
                                            assignedname = employeeInfoDivision.name_a,
                                            assigneddeptid = employeeInfoDivision.deptid,
                                            status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                                            company = cashHead.company
                                        };
                                        totalFlow.Add(newFlow);
                                    }
                                }
                            }
                        }

                    }
                    isFirst = false;
                    //根據cash detail統計完的部門，設定該部門的簽核主管
                    List<SignManager> signManager = new List<SignManager>();
                    if (NewSign)
                    {
                        EmployeeInfo jenet = null;
                        EmployeeInfo applicantEmployeeInfo = await _EmployeeInfoRepository.QueryByEmplid(cashHead.cuser);
                        bool needJenet = string.Equals(cashHead.company, "Welfare", StringComparison.OrdinalIgnoreCase)
                                        && string.Equals(applicantEmployeeInfo?.site, "WIH", StringComparison.OrdinalIgnoreCase);
                        if (needJenet)
                        {
                            jenet = await _EmployeeInfoRepository.QueryByEmplid("7804123");
                            if (string.IsNullOrWhiteSpace(jenet?.emplid))
                            {
                                throw new ERSBusinessException("Mandatory approver Jenet Liu not found.");
                            }
                        }
                        signManager = await ProcessSignManagerNew(treeLevel, dept, cashHead.payeeId, cashHead.company, jenet);
                    }
                    else
                    {
                        signManager = await ProcessSignManager(dept, cashHead.payeeId, cashHead.company);
                    }
                    if (signManager != null && signManager.Count > 0)
                    {
                        foreach (SignManager manager in signManager)
                        {
                            step = ++step;
                            newFlow = SetManagerFlow(treeLevel, cashHead, manager, ref step); //設定主管簽核流程
                            totalFlow.Add(newFlow);
                        }
                    }
                }

                // 调整核决权限主管 step，同层级step一致
                if (NewSign)
                {
                    totalFlow = AdjustManagerFlowStepNew(totalFlow, treeLevel, ref step, maxStep);
                }
                else
                {
                    totalFlow = AdjustManagerFlowStep(totalFlow, treeLevel, ref step, maxStep);
                }

                //報銷情景 授權處理
                List<BDExpenseSenario> authList = allBdSenario.Where(s => !string.IsNullOrEmpty(s.authorizer) && !string.IsNullOrEmpty(s.authorized) && s.sdate <= DateTime.Now
                    && s.edate >= DateTime.Now).ToList();
                if (cashHead.formcode == ERSConsts.FormCode.CASH_X.ToString() && allBdSenario.Count != authList.Count)
                {
                    // 若為薪資請款單，且有部分情景有設定授權人，則未設定授權人的情景視為不符合條件，不進行授權人替換
                    authList = new List<BDExpenseSenario>();
                }

                var authorizedEmployeeCache = new Dictionary<string, EmployeeInfo>(StringComparer.OrdinalIgnoreCase);

                foreach (BDExpenseSenario s in authList)
                {
                    List<string> authorizerIds = (s.authorizer ?? string.Empty)
                        .Split(';', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .Where(x => !string.IsNullOrEmpty(x))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    if (!authorizerIds.Any())
                    {
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(s.authorized))
                    {
                        continue;
                    }

                    if (!authorizedEmployeeCache.TryGetValue(s.authorized, out EmployeeInfo authorizedEmployee))
                    {
                        authorizedEmployee = await _EmployeeInfoRepository.QueryByEmplid(s.authorized);
                        if (authorizedEmployee == null)
                        {
                            continue;
                        }

                        authorizedEmployeeCache[s.authorized] = authorizedEmployee;
                    }

                    var authorizerSet = authorizerIds.ToHashSet(StringComparer.OrdinalIgnoreCase);

                    foreach (ApprovalFlow flow in totalFlow)
                    {
                        List<string> emplIds = (flow.aassignedemplid ?? string.Empty)
                            .Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => x.Trim())
                            .ToList();

                        if (!emplIds.Any(id => authorizerSet.Contains(id)))
                        {
                            continue;
                        }

                        List<string> names = (flow.assignedname ?? string.Empty)
                            .Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => x.Trim())
                            .ToList();

                        List<string> deptIds = (flow.assigneddeptid ?? string.Empty)
                            .Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(x => x.Trim())
                            .ToList();

                        while (names.Count < emplIds.Count)
                        {
                            names.Add(string.Empty);
                        }

                        while (deptIds.Count < emplIds.Count)
                        {
                            deptIds.Add(string.Empty);
                        }

                        for (int i = 0; i < emplIds.Count; i++)
                        {
                            if (!authorizerSet.Contains(emplIds[i]))
                            {
                                continue;
                            }

                            emplIds[i] = authorizedEmployee.emplid;
                            names[i] = $"{names[i]}(Authorize {authorizedEmployee.name_a})";
                            deptIds[i] = authorizedEmployee.deptid;
                        }

                        flow.aassignedemplid = string.Join(';', emplIds);
                        flow.assignedname = string.Join(';', names.Take(emplIds.Count));
                        flow.assigneddeptid = string.Join(';', deptIds.Take(emplIds.Count));
                    }
                }

                //level1 加簽Autitor
                totalFlow = SetAuditorFlow(totalFlow, cashHead, auditor, ref step, ref order);

                //level1 報銷情景(主管後)
                foreach (CashDetail detail in cashDetails)
                {
                    //取得報銷情景
                    var matchedSenario = allBdSenarioDto
                        .Where(s => s.Id == detail.senarioid)
                        .FirstOrDefault();
                    //加簽BG
                    List<ExpenseSenarioExtraStepsDto> addSignBG =
                         matchedSenario != null && matchedSenario.extraSteps != null &&
                         matchedSenario.extraSteps.Count > 0
                             ? matchedSenario.extraSteps.Where(e => e.Name.ToUpper() == "BG" && e.Position == "After").ToList()
                             : new List<ExpenseSenarioExtraStepsDto>();
                    if (addSignBG != null && addSignBG.Count > 0)
                    {
                        var depts = new List<string>();
                        if (detail.deptid.StartsWith("[") && detail.deptid.EndsWith("]"))
                        {
                            List<departCost> res = JsonConvert.DeserializeObject<List<departCost>>(detail.deptid);
                            depts = res.Select(i => i.deptId).Distinct().ToList();
                        }
                        else
                        {
                            depts = new List<string>() { detail.deptid };
                        }
                        decimal BgOrder = order + 1;
                        decimal CooOrder = BgOrder + 1;
                        order = order + 2;
                        foreach (string deptid in depts)
                        {
                            //查詢此部門的BG
                            string emplid = await _EmpOrgRepository.GetBGByDeptid(deptid);
                            // 判断是否已经存在完全相同的签核流程
                            bool isFlowAlreadyExists = totalFlow.Any(a =>
                                a.aassignedemplid == emplid &&
                                a.stepname == "BG"); // 增加唯一性判断
                            if (!string.IsNullOrEmpty(emplid) && !isFlowAlreadyExists)
                            {
                                EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(emplid);
                                decimal Bgstep = step + 1;
                                newFlow = new ApprovalFlow()
                                {
                                    rno = cashHead.rno,
                                    step = Bgstep,
                                    stepname = "BG",
                                    aassignedemplid = emplid,
                                    assignedname = employeeInfo.name_a,
                                    assigneddeptid = employeeInfo.deptid,
                                    status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                                    company = cashHead.company,
                                    order = BgOrder
                                };
                                totalFlow.Add(newFlow);
                                step = Bgstep;
                                decimal COOstep = Bgstep + 1;
                                //共同營運長
                                if (new[] { "100000", "E00000", "JM0000", "JS0000", "JL0000" }.Contains(employeeInfo.deptid))
                                {
                                    EmployeeInfo employeeInfo4 = await _EmployeeInfoRepository.QueryByEmplid("9901004");
                                    newFlow = new ApprovalFlow()
                                    {
                                        rno = cashHead.rno,
                                        step = COOstep,
                                        stepname = "Co-COO",
                                        aassignedemplid = employeeInfo4.emplid,
                                        assignedname = employeeInfo4.name_a,
                                        assigneddeptid = employeeInfo4.deptid,
                                        status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                                        company = cashHead.company,
                                        order = CooOrder
                                    };
                                    totalFlow.Add(newFlow);
                                    step = COOstep;
                                }
                                else if (new[] { "C00000", "P00000", "JE0000" }.Contains(employeeInfo.deptid))
                                {
                                    EmployeeInfo employeeInfo4 = await _EmployeeInfoRepository.QueryByEmplid("8306013");
                                    newFlow = new ApprovalFlow()
                                    {
                                        rno = cashHead.rno,
                                        step = COOstep,
                                        stepname = "Co-COO",
                                        aassignedemplid = employeeInfo4.emplid,
                                        assignedname = employeeInfo4.name_a,
                                        assigneddeptid = employeeInfo4.deptid,
                                        status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                                        company = cashHead.company,
                                        order = CooOrder
                                    };
                                    totalFlow.Add(newFlow);
                                    step = COOstep;
                                }
                            }
                        }
                    }
                    //主管後
                    List<ExpenseSenarioExtraStepsDto> addSignAfter =
                        matchedSenario != null && matchedSenario.extraSteps != null &&
                        matchedSenario.extraSteps.Count > 0
                            ? matchedSenario.extraSteps.Where(e => e.Position == "After" && e.Name.ToUpper() != "BG").ToList()
                            : new List<ExpenseSenarioExtraStepsDto>();
                    if (addSignAfter != null && addSignAfter.Count > 0)
                    {
                        var sortedAfter = addSignAfter.OrderBy(e => e.Order).ToList();
                        decimal? lastExtraOrder = null;
                        foreach (ExpenseSenarioExtraStepsDto addSign in sortedAfter)
                        {
                            if (lastExtraOrder == null || addSign.Order != lastExtraOrder.Value)
                            {
                                step = ++step;
                                order = ++order;
                                lastExtraOrder = addSign.Order;
                            }
                            // 判断是否已经存在完全相同的签核流程
                            bool isFlowAlreadyExists = totalFlow.Any(a =>
                                a.aassignedemplid == addSign.ApproverEmplid &&
                                a.stepname == addSign.Name); // 增加唯一性判断

                            if (addSign.ApproverEmplid != null && addSign.ApproverEmplid != "" && !isFlowAlreadyExists)
                            {

                                newFlow = SetAddSignFlow(addSign.Name, cashHead, addSign, ref step, ref order); //填寫流程內容
                                totalFlow.Add(newFlow);
                            }
                        }
                    }
                }

                //CN 薪資請款加簽申請人
                if (area == "CN" && cashHead.formcode == "CASH_X")
                {
                    step = ++step;
                    order = ++order;
                    EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(cashHead.cuser);
                    newFlow = new ApprovalFlow()
                    {
                        rno = cashHead.rno,
                        step = step,
                        stepname = ERSConsts.FinanceSignType.Applicant.ToValue(),
                        aassignedemplid = employeeInfo.emplid,
                        assignedname = employeeInfo.name_a,
                        assigneddeptid = employeeInfo.deptid,
                        status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                        company = cashHead.company,
                        order = order
                    };
                    totalFlow.Add(newFlow);
                }

                //level1 *****會計*****
                SignDept maxAmountDept = signDept.OrderByDescending(a => a.amount).FirstOrDefault();
                Result<List<ApprovalFlow>> result1 =
                    await SetFinFlow(totalFlow, cashHead, maxAmountDept, finReview, ++step, ++order);
                if (result1.status == 1)
                {
                    totalFlow = result1.data;
                }
                else
                {
                    throw new ERSBusinessException(L["FinReviewNotFound"]);
                }

                if (!totalFlow.Any())
                {
                    return errorResult(result, L["Rv1NotExist"]);
                }
            }

            Guid lastId = Guid.Empty;
            List<ApprovalFlow> currentFlows = new List<ApprovalFlow>();
            maxCount++;

            foreach (var flow in totalFlow.OrderBy(a => a.step).ToList())
            {
                Guid newId = Guid.NewGuid();
                flow.count = maxCount;
                flow.SetId(newId);

                // 精确分割签核人
                List<string> emplIds = flow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();
                List<string> names = flow.assignedname.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();
                List<string> deptIds = flow.assigneddeptid.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();
                if (flow.stepname != ERSConsts.FinanceSignType.Finance1.ToValue() && flow.stepname != ERSConsts.FinanceSignType.Finance2.ToValue() && flow.stepname != ERSConsts.FinanceSignType.Applicant.ToValue())
                {
                    // 判断签核人是否为申请人
                    for (int i = 0; i < emplIds.Count; i++)
                    {
                        if (emplIds[i] == cashHead.cuser)
                        {
                            var applicationUser = await _EmployeeInfoRepository.QueryByEmplid(cashHead.cuser);
                            flow.status = ERSConsts.FormStatus.Approved.ToValue();
                            flow.approveremplid = applicationUser.emplid;
                            flow.approvername = applicationUser.name_a;
                            flow.approverdeptid = applicationUser.deptid;
                            flow.approvedate = DateTime.Now;
                            flow.mdate = DateTime.Now;
                            flow.comment = "By Pass";
                            break; // 已自动通过，无需再处理代理人
                        }
                    }
                }
                //收款人如果沒郵箱，by pass
                if (flow.stepname == "Payee")
                {
                    EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(flow.aassignedemplid);
                    if (!IsValidEmail(employeeInfo.email_address_a))
                    {
                        flow.status = ERSConsts.FormStatus.Approved.ToValue();
                        flow.approveremplid = employeeInfo.emplid;
                        flow.approvername = employeeInfo.name_a ?? employeeInfo.emplid;
                        flow.approverdeptid = employeeInfo.deptid;
                        flow.approvedate = DateTime.Now;
                        flow.mdate = DateTime.Now;
                        flow.comment = "Payee No Email  By Pass";
                    }
                }
            }

            // 状态流转
            decimal? minPendingStep = totalFlow
                .Where(f => f.status != ERSConsts.FormStatus.Approved.ToValue() && f.approvedate == null)
                .Select(f => (decimal?)f.step)
                .Min();

            foreach (var flow in totalFlow)
            {
                if (flow.step == minPendingStep)
                {
                    flow.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                    currentFlows.Add(flow);
                }
                else if (flow.status != ERSConsts.FormStatus.Approved.ToValue() && flow.approvedate == null)
                {
                    flow.status = ERSConsts.FormStatus.FutureApproval.ToValue();
                }
            }
            List<ApprovalFlowDto> finalFlows = _ObjectMapper.Map<List<ApprovalFlow>, List<ApprovalFlowDto>>(totalFlow);
            if (isPreview)
            {
                result.status = 1;
                result.data = finalFlows.OrderBy(w => w.step).ToList();
                result.message = L["ApplyApprovalFlowSuccess"];
                return result;
            }
            else
            {
                await _ApprovalFlowRepository.InsertManyAsync(totalFlow, true);
                //发邮件
                foreach (var flow in currentFlows)
                {
                    string[] cemplids = flow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var emplid in cemplids)
                    {
                        var proxyList = await _proxyRepository.GetValidProxy(emplid);
                        List<EmployeeInfo> employeeInfos = new List<EmployeeInfo>();
                        if (proxyList.Count > 0)
                        {
                            employeeInfos = await _EmployeeInfoRepository.QueryByEmplids(proxyList);
                        }
                        if (employeeInfos.Count > 0)//有代理人郵件發給代理人
                        {
                            foreach (var employeeInfo in employeeInfos)
                            {
                                try
                                {
                                    MailParam mailParam = new MailParam
                                    {
                                        company = cashHead.company,
                                        rno = cashHead.rno,
                                        cuser = cashHead.cuser,
                                        formcode = cashHead.formcode,
                                        NextSign = employeeInfo.emplid,
                                        finishToSign = false
                                    };
                                    await _MailDomainService.NextLevelApprovalEmail(mailParam);
                                }
                                catch (Exception ex)
                                {
                                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, employeeInfo.emplid, "ApplyUberApprovalFlow-发送代理人", "finishToSign = false");
                                }
                            }
                        }
                        else
                        {
                            try
                            {
                                MailParam mailParam = new MailParam
                                {
                                    company = cashHead.company,
                                    rno = cashHead.rno,
                                    cuser = cashHead.cuser,
                                    formcode = cashHead.formcode,
                                    NextSign = emplid,
                                    finishToSign = false
                                };
                                await _MailDomainService.NextLevelApprovalEmail(mailParam);
                            }
                            catch (Exception ex)
                            {
                                await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, emplid, "ApplyApprovalFlow-发送给下一关待签核", "finishToSign = false");
                            }
                        }
                    }
                }
                result.status = 1;
                result.message = L["ApplyApprovalFlowSuccess"];
                return result;
            }
        }
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            // 排除常见无效邮箱
            if (email.Equals("N/A@wistron.com", StringComparison.OrdinalIgnoreCase)
                || email.Equals("NA@wistron.com", StringComparison.OrdinalIgnoreCase)
                || email.Equals("NONE", StringComparison.OrdinalIgnoreCase)
                || email.Equals("N/A", StringComparison.OrdinalIgnoreCase)
                || email.Equals("NA", StringComparison.OrdinalIgnoreCase))
                return false;
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        //同意簽核
        public async Task<Result<string>> Approve(ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();
            string userId = request.approverEmplid;

            // 取得尚未簽核的步驟
            List<ApprovalFlow> allFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == request.rno && (f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                                                     || f.status ==
                                                     ERSConsts.FormStatus.FutureApproval.ToValue())) //取得正在處理和尚未處理的流程
                .ToList();

            //代理簽核也要可以，查詢當前登錄人代理了哪些人 aassignedemplid有多個值分號隔開的
            List<string> proxyUserIds = await _proxyRepository.GetProxy(userId);
            ApprovalFlow currentFlow = allFlows.FirstOrDefault(f =>
            {
                // 拆分 aassignedemplid
                var assignedIds = (f.aassignedemplid ?? "")
                    .Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                // 判断是否包含当前用户或代理人
                bool isUserOrProxy = assignedIds.Contains(userId) || assignedIds.Any(id => proxyUserIds.Contains(id));
                return isUserOrProxy && f.status == ERSConsts.FormStatus.PendingApproval.ToValue();
            });
            //入賬主管同意
            if (currentFlow.stepname == ERSConsts.FinanceSignType.PostReview.ToValue())
            {
                EntrySignParamDto signParamsDto = new EntrySignParamDto
                {
                    rnoList = new List<string> { request.rno },
                    approveRemark = request.comment,
                    userId = userId,
                    signType = ERSConsts.FinanceSignType.PostReview.ToValue()
                };
                return await BatchApprovePost(signParamsDto);
            }
            // 取單據資訊                                                                                                                                                          // 取單據cashHead資訊
            CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);
            if (currentFlow is null)
            {
                return errorResult(new Result<string>(), L["notTheCurrentSigner"]);
            }
            //判斷是否是代理簽核
            bool isProxy = !currentFlow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries).Contains(userId);
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(userId);
            //当前步骤flowId
            Guid flowId = currentFlow.Id; //取得當前流程ID
            //邀签
            if ((request.inviteMethod == -1 || request.inviteMethod == 1) &&
                !string.IsNullOrEmpty(request.inviteEmplid))
            {
                //新增邀签流程
                EmployeeInfo inviteEmployee = await _EmployeeInfoRepository.QueryByEmplid(request.inviteEmplid);
                //在我之前邀簽
                if (request.inviteMethod == -1)
                {
                    ApprovalFlow inviteByFlow = new ApprovalFlow()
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
                        approvedate = DateTime.Now,
                        approverdeptid = employeeInfo.deptid,
                        approveremplid = userId,
                        approvername = employeeInfo.name_a,
                        cdate = currentFlow.cdate,
                        cuser = employeeInfo.emplid,
                        muser = userId,
                        mdate = DateTime.Now,
                        comment = request.comment,
                        order = currentFlow.order
                    };
                    await _ApprovalFlowRepository.InsertAsync(inviteByFlow, true);
                }
                Guid inviteFlowId = Guid.NewGuid(); //生成新的邀签流程ID
                ApprovalFlow inviteFlow = new ApprovalFlow
                {
                    rno = currentFlow.rno,
                    step = currentFlow.step,
                    stepname = (request.inviteMethod == -1 ? "Invite(Before)" : "Invite(After)") + "[Invite By " + employeeInfo.name_a + "]",
                    aassignedemplid = request.inviteEmplid, //邀签人工号
                    assignedname = inviteEmployee.name_a, //邀签人姓名
                    assigneddeptid = inviteEmployee.deptid, //邀签人部门代码
                    status = ERSConsts.FormStatus.PendingApproval.ToValue(), //设置为待签核
                    company = currentFlow.company, //设置公司别
                    nextflowid = request.inviteMethod == -1 ? flowId : currentFlow.nextflowid, //设置当前流程ID为当前流程ID
                    count = currentFlow.count,
                    order = request.inviteMethod == -1 ? currentFlow.order : ++currentFlow.order//之後邀簽order+1
                };
                inviteFlow.SetId(inviteFlowId); //生成新的ID
                await _ApprovalFlowRepository.InsertAsync(inviteFlow, true);
                //当前步骤改为未来签核
                currentFlow.status = request.inviteMethod == -1
                    ? ERSConsts.FormStatus.FutureApproval.ToValue()
                    : ERSConsts.FormStatus.Approved.ToValue();
                if (request.inviteMethod == 1)
                {
                    currentFlow.approveremplid = userId; //設定簽核人工號
                    currentFlow.approvername = employeeInfo.name_a; //設定簽核人姓名
                    currentFlow.approverdeptid = employeeInfo.deptid; //設定簽核人部門代碼
                    currentFlow.mdate = DateTime.Now; //設定簽核日期
                    currentFlow.approvedate = DateTime.Now; //設定簽核日期
                    currentFlow.comment = request.comment; //設定簽核意見

                    ApprovalFlow inviteAfterByFlow = new ApprovalFlow()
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
                        approvedate = DateTime.Now.AddSeconds(10),
                        approverdeptid = employeeInfo.deptid,
                        approveremplid = userId,
                        approvername = employeeInfo.name_a,
                        cdate = currentFlow.cdate,
                        cuser = employeeInfo.emplid,
                        muser = userId,
                        mdate = DateTime.Now,
                        comment = request.comment,
                        order = currentFlow.order
                    };
                    await _ApprovalFlowRepository.InsertAsync(inviteAfterByFlow, true);
                }
                await _ApprovalFlowRepository.UpdateAsync(currentFlow, true);
                //邀签发邮件
                try
                {
                    MailParam mailParam = new MailParam
                    {
                        company = cashHead.company,
                        rno = cashHead.rno,
                        cuser = cashHead.cuser,
                        formcode = cashHead.formcode,
                        NextSign = inviteEmployee.emplid,
                        finishToSign = false
                    };
                    await _MailDomainService.NextLevelApprovalEmail(mailParam);
                }
                catch (Exception ex)
                {
                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, inviteEmployee.emplid, "Approve-发送给邀签", "finishToSign = false");
                }
            }
            else
            {
                try
                {
                    // 如果是 Finance1 簽核，先檢核入帳明細欄位長度
                    if (currentFlow.stepname == ERSConsts.FinanceSignType.Finance1.ToValue())
                    {
                        Result<string> validationResult = await _CashCarryDetailDomainService.ValidateCashCarrydetailFieldLength(request.rno);
                        if (validationResult.status != 1)
                        {
                            return errorResult(result, validationResult.message);
                        }
                    }

                    //正常签核
                    currentFlow.status = ERSConsts.FormStatus.Approved.ToValue();
                    currentFlow.approveremplid = userId; //設定簽核人工號
                    currentFlow.approvername = employeeInfo.name_a; //設定簽核人姓名
                    currentFlow.approverdeptid = employeeInfo.deptid; //設定簽核人部門代碼
                    currentFlow.mdate = DateTime.Now; //設定簽核日期
                    currentFlow.approvedate = DateTime.Now; //設定簽核日期
                    currentFlow.comment = request.comment + (isProxy ? (string.IsNullOrEmpty(request.comment) ? "Proxy Sign" : " (Proxy Sign)") : ""); //設定簽核意見
                    if (currentFlow.stepname == ERSConsts.FinanceSignType.Finance1.ToValue())
                    {
                        //下一關是申請人時，結果改為invited
                        List<ApprovalFlow> applicationCheckFlows = allFlows.Where(w => w.stepname == ERSConsts.FinanceSignType.ApplicantCheck.ToValue()
                        && w.step == (currentFlow.step + 1) && w.status == ERSConsts.FormStatus.FutureApproval.ToValue()
                        ).OrderBy(w => w.step).ToList();
                        if (applicationCheckFlows != null && applicationCheckFlows.Count > 0)
                        {
                            currentFlow.status = ERSConsts.FormStatus.Invited.ToValue();
                        }
                    }
                    await _ApprovalFlowRepository.UpdateAsync(currentFlow, true);
                    //當前關如果是會計確認補充資料，到這裡就結束
                    if (currentFlow.stepname == ERSConsts.FinanceSignType.Finance1Confirm.ToValue())
                    {
                        ApprovalFlow approvalFlow = await (await _ApprovalFlowRepository.WithDetailsAsync())
                            .Where(w => w.rno == request.rno &&
                                        w.stepname == ERSConsts.FinanceSignType.PostReview.ToValue())
                            .AsNoTracking()
                            .OrderByDescending(w => w.step)
                            .FirstOrDefaultAsync();
                        if (approvalFlow?.status == ERSConsts.FormStatus.Rejected.ToValue())
                        {
                            await OperableTypeReview(request);
                        }
                        else if (approvalFlow?.status == ERSConsts.FormStatus.Approved.ToValue())
                        {
                            CashHead cashHeadToUpdate = await _cashHeadRepository.FindAsync(c => c.rno == request.rno);
                            cashHeadToUpdate.status = ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue();
                            await _cashHeadRepository.UpdateAsync(cashHeadToUpdate);
                        }


                        //如果是入賬失敗的或已經點了重送，流程結束；Way2 且 NoNeedPost 時狀態為 ConfirmedPostedApproved
                        List<CashCarryhead> cashCarryheads = await _CashCarryheadRepository.GetByRnoList(request.rno);
                        if (cashCarryheads.Any())
                        {
                            if (request.isWay2)
                            {
                                List<CashCarryhead> headsToNormalize = cashCarryheads
                                    .Where(c => c.PostStatus != ERSConsts.CashCarryDetailStatusEnum.Posted.ToString())
                                    .ToList();

                                if (headsToNormalize.Any())
                                {
                                    headsToNormalize.ForEach(c => c.PostStatus = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString());
                                    await _CashCarryheadRepository.UpdateManyAsync(headsToNormalize);
                                }
                            }
                        }
                        if (cashCarryheads.Any())
                        {
                            CashHead cashHeadToUpdate = await _cashHeadRepository.FindAsync(c => c.rno == request.rno);
                            bool hasNoNeedPost = cashCarryheads.Any(c => c.PostStatus == ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString());
                            cashHeadToUpdate.status = request.isWay2 && hasNoNeedPost
                                ? ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue()
                                : ERSConsts.FormStatus.Approved.ToValue();
                            await _cashHeadRepository.UpdateAsync(cashHeadToUpdate);
                        }
                        return result;
                    }
                    //By Pass 排除Finance 1和Finance 2  和 總務  代理人簽核不bypass
                    List<ApprovalFlow> byPassFlows = allFlows.Where(w => w.aassignedemplid.Contains(userId) && w.Id != currentFlow.Id
                    && w.stepname != ERSConsts.FinanceSignType.Finance1.ToValue() && w.stepname != ERSConsts.FinanceSignType.Finance2.ToValue()
                    && w.stepname != ERSConsts.FinanceSignType.Finance1Confirm.ToValue()
                    && w.stepname != ERSConsts.FinanceSignType.GeneralAffairs.ToValue()
                    && w.stepname != ERSConsts.FinanceSignType.Finance1ReverseResend.ToValue()
                    ).OrderBy(w => w.step).ToList();
                    if (byPassFlows != null && byPassFlows.Count > 0)
                    {
                        foreach (var flow in byPassFlows)
                        {
                            if (flow.status == ERSConsts.FormStatus.FutureApproval.ToValue())
                            {
                                flow.status = ERSConsts.FormStatus.Approved.ToValue();
                                flow.approveremplid = userId; //設定簽核人工號
                                flow.approvername = employeeInfo.name_a; //設定簽核人姓名
                                flow.approverdeptid = employeeInfo.deptid; //設定簽核人部門代碼
                                flow.mdate = DateTime.Now; //設定簽核日期
                                flow.approvedate = DateTime.Now; //設定簽核日期
                                flow.comment = "By Pass"; //設定簽核意見
                            }
                        }
                        await _ApprovalFlowRepository.UpdateManyAsync(byPassFlows, true);
                    }
                    var byPassIds = byPassFlows.Select(f => f.Id).ToHashSet();
                    foreach (var flow in allFlows)
                    {
                        if (byPassIds.Contains(flow.Id))
                        {
                            flow.status = ERSConsts.FormStatus.Approved.ToValue();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 记录异常信息
                    Console.WriteLine($"Error in DownloadSignedDetailReport: {ex.Message}");
                    throw; // 或根据需要处理异常
                }

                result.message = L["signSucess"];

                //判断当前步骤有没有nextlowId
                if (currentFlow.nextflowid == Guid.Empty)
                {
                    //更新下一步流程為P
                    decimal flowStep = currentFlow.step; //取得當前流程步驟
                    List<ApprovalFlow>
                        sameFlow = allFlows.Where(f => f.step == flowStep && f.Id != flowId).ToList(); //取得其他的同一步驟流程
                    if (sameFlow.All(f => f.status == ERSConsts.FormStatus.Approved.ToValue()))
                    {
                        //取未来签核的最小步骤
                        var futureSteps = allFlows
                            .Where(f => f.status == ERSConsts.FormStatus.FutureApproval.ToValue())
                            .Select(f => f.step)
                            .ToList();
                        decimal minStep = futureSteps.Any() ? futureSteps.Min() : -1; // -1 表示没有未来签核

                        if (minStep == -1) //签核完了
                        {
                            //如果所有流程都已簽核，則將狀態設為已完成
                            cashHead.status = ERSConsts.FormStatus.Approved.ToValue(); //设置单据状态为已完成

                            // 如果單據類別是 Uber 同步更新日結 & 月結 狀態
                            if (cashHead.formcode == ERSConsts.FormCode.CASH_UBER.ToString())
                            {
                                await UpdateUberTransactional(request.rno, ERSConsts.FormStatus.Approved.ToValue(), employeeInfo.emplid);
                            }

                            if (request.isWay2)
                            {
                                bool iswaytwo = true;
                                bool bypassSite = false;

                                //判断是否需要By Pass
                                var companyListRaw = await _AppConfigRepository.GetValue("way2Bypass");
                                List<string> companyList = !string.IsNullOrEmpty(companyListRaw?.value)
                                    ? companyListRaw.value.Split(',').ToList()
                                    : new List<string>();

                                bypassSite = companyList.Contains(cashHead.company);

                                string headstatus = (bypassSite)
                                        ? ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue()
                                        : ERSConsts.FormStatus.Posted.ToValue();

                                //1.更新CashCarryhead
                                List<CashCarryhead> cashCarryHeadList = await _CashCarryheadRepository.GetListByRno(cashHead.rno);
                                if (cashCarryHeadList.Any())
                                {
                                    cashCarryHeadList.ForEach(carryhead => carryhead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString());
                                    await _CashCarryheadRepository.UpdateManyAsync(cashCarryHeadList);
                                }
                                //2.增加签核人
                                var adddata = await AddPostReviewer(cashHead, iswaytwo, bypassSite, "post_payment", ERSConsts.FinanceSignType.PostReview.ToValue());

                                if (adddata == null || adddata.status != 1)
                                {
                                    await sendMailExceptionLog(cashHead.rno, null, cashHead.company, cashHead.formcode, currentFlow.aassignedemplid, "Approve", "Approve-WAY2");

                                }
                                // 3.. 根据是否需要 bypass，执行后续逻辑
                                // 更新 cashHead 为 PendingApproval 状态
                                cashHead.status = headstatus;
                            }
                            await _cashHeadRepository.UpdateAsync(cashHead);
                            //todo 发邮件
                            try
                            {
                                MailParam mailParam = new MailParam
                                {
                                    company = cashHead.company,
                                    rno = cashHead.rno,
                                    cuser = cashHead.cuser,
                                    formcode = cashHead.formcode,
                                    finishToSign = true
                                };
                                await _MailDomainService.NextLevelApprovalEmail(mailParam);
                            }
                            catch (Exception ex)
                            {
                                await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "Approve-签核结束发送给申请人", "finishToSign = true");
                            }
                            //todo 入账清单抛给SAP

                        }
                        else
                        {
                            //如果同一步驟的所有流程都已簽核，則將下一個流程設為P
                            List<ApprovalFlow> nextFlows = allFlows.Where(f => f.step == minStep && f.status == ERSConsts.FormStatus.FutureApproval.ToValue()).ToList();
                            bool bypass = false;

                            // 如果使用者補完資料後面還有會計一簽核，單據狀態更改PendingApproval
                            if (currentFlow.stepname == ERSConsts.FinanceSignType.ApplicantSupplement.ToValue() &&
                                nextFlows.Any(f => f.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()))
                            {
                                cashHead.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                                await _cashHeadRepository.UpdateAsync(cashHead);
                            }

                            // 如果下一步為 會計初審 生成入帳清單
                            if ((nextFlows.Any(f => f.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()) ||
                                // 或這一步是 迴轉後須重拋
                                currentFlow.stepname == ERSConsts.FinanceSignType.Finance1ReverseResend.ToValue()) &&
                                // 這一步是邀簽申請人(之前)不重複生成
                                !(currentFlow.stepname == ERSConsts.FinanceSignType.InviteBefore.ToValue() &&
                                    currentFlow.aassignedemplid == cashHead.cuser) &&
                                // 若為會計一旦因為By pass 跳過回到會計一不重新生成
                                currentFlow.stepname != ERSConsts.FinanceSignType.Finance1.ToValue() &&
                                // 修改單據加簽申請人不重複生成
                                !allFlows.Any(f => f.stepname == ERSConsts.FinanceSignType.ApplicantCheck.ToValue())
                               )
                            {
                                // 取設定檔案的報銷情景
                                bool skipCreateCarryDetail = false;
                                AppConfig creatCarryDetailByFileConfig = await _AppConfigRepository.GetValue("CreatCarryDetailByFile");
                                if (!string.IsNullOrEmpty(creatCarryDetailByFileConfig?.value))
                                {
                                    string[] expCodesInConfig = creatCarryDetailByFileConfig.value.Split(',');
                                    List<CashDetail> details = await _cashDetailRepository.ReadCashDetailsByNo(request.rno);
                                    // 明細有特定報銷情景不產生入帳清單
                                    if (details.Any(d => !string.IsNullOrEmpty(d.expcode) && expCodesInConfig.Contains(d.expcode)))
                                        skipCreateCarryDetail = true;
                                }
                                // 特定報銷情景不生成入帳
                                if (!skipCreateCarryDetail)
                                {
                                    try
                                    {
                                        Result<string> resultMsg = await _CashCarryHeadDetailDomainService.SaveCashCarryHeadAndDetail(request.rno, userId);
                                        // resultMsg 有訊息入賬清單錯誤log
                                        if (resultMsg.status != 1)
                                        {
                                            _logger.LogWarning($"錯誤:{resultMsg.message} 單號: {request.rno} userId: {userId}");
                                        }
                                        if (nextFlows.Any(f => f.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()) && cashHead.needPaper != "Y")
                                        {
                                            //會計By pass
                                            AppConfig appConfig = await _AppConfigRepository.GetValue("FinanceByPass");
                                            if (appConfig != null)
                                            {
                                                if (appConfig.value.Contains(cashHead.company))
                                                {
                                                    //判斷報銷情景是否需要會計簽核
                                                    if (await CheckFinanceByPass(cashHead.rno))
                                                    {
                                                        bypass = true;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        // 注意：當前交易可能已經失敗，這裡的 DB 查詢也可能拋出 25P02，需降級處理。
                                        IList<string> mailTo = new List<string>();
                                        try
                                        {
                                            // 取收信人
                                            mailTo = await _AppConfigRepository.GetReplaceMailBySite(cashHead.company);
                                            // appsetting沒有改取bd_contact_window對應公司人員
                                            if (mailTo == null || mailTo.Count == 0)
                                            {
                                                mailTo = await _BDContactWindowRepository.QueryEmailByCompany(cashHead.company);
                                            }
                                        }
                                        catch (Exception fallbackEx)
                                        {
                                            _logger.LogWarning(fallbackEx, $"單號: {request.rno} userId: {userId} 查詢錯誤通知收件人失敗，改用預設收件人");
                                        }

                                        // 陣列第一筆為主旨收件人
                                        if (mailTo != null && mailTo.Count > 0)
                                        {
                                            ErrorMailTo = mailTo[0];
                                            mailTo.RemoveAt(0);
                                            // 將其他為副本收件人
                                            ErrorMailcc = string.Join(";", mailTo);
                                        }
                                        else
                                        {
                                            // 保留預設值：ErrorMailTo / ErrorMailcc
                                            ErrorMailcc = string.IsNullOrWhiteSpace(ErrorMailcc) ? "" : ErrorMailcc;
                                        }
                                        // 入賬清單失敗log
                                        _logger.LogError(ex.Message, $"單號: {request.rno} userId: {userId} 入賬清單生成失敗");
                                        // 失敗Mail
                                        _EmailHelper.SendEmail(
                                            "ESP2.0: 入賬清單生成失敗：",
                                            ErrorMailTo,
                                            ErrorMailcc,
                                            $"單號: {request.rno} userId: {userId} 錯誤訊息: {ex.Message} "
                                            );
                                    }
                                }
                                //针对台湾地区以及WMY,CN,VN，如果报销情景需要纸本签核，且发票不是电子发票，需要发送邮件给申请人交纸本
                                try
                                {
                                    if (cashHead.needPaper == "Y")
                                    {
                                        try
                                        {
                                            MailParam mailParam = new MailParam
                                            {
                                                company = cashHead.company,
                                                rno = cashHead.rno,
                                                cuser = cashHead.cuser,
                                                formcode = cashHead.formcode,
                                            };
                                            await _MailDomainService.PaperRemind(mailParam);
                                        }
                                        catch (Exception ex)
                                        {
                                            await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "Approve-签核同意提醒缴交纸本", "PaperRemind");
                                        }

                                    }
                                }
                                catch (Exception ex)
                                {
                                    // 入賬清單失敗log
                                    _logger.LogError(ex.Message, $"單號: {request.rno} userId: {userId} 发送纸本邮件提醒异常");
                                    // 失敗Mail
                                    // 可选：发送错误通知（例如通过邮件或日志）
                                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "Approve-发送纸本缴交提醒", "");
                                }

                            }
                            if (bypass)
                            {
                                List<ApprovalFlow> fiananceFlows = allFlows.Where(f => f.status == ERSConsts.FormStatus.FutureApproval.ToValue() & new string[] { ERSConsts.FinanceSignType.Finance1.ToValue(), ERSConsts.FinanceSignType.Finance2.ToValue() }.Contains(f.stepname)).ToList();
                                foreach (var flow in fiananceFlows)
                                {

                                    flow.status = ERSConsts.FormStatus.Approved.ToValue();
                                    flow.approveremplid = flow.aassignedemplid.Split(";").FirstOrDefault(); //設定簽核人工號
                                    flow.approvername = flow.assignedname.Split(";").FirstOrDefault(); //設定簽核人姓名
                                    flow.approverdeptid = flow.assigneddeptid.Split(";").FirstOrDefault(); //設定簽核人部門代碼
                                    flow.mdate = DateTime.Now; //設定簽核日期
                                    flow.approvedate = DateTime.Now; //設定簽核日期
                                    flow.comment = "By Pass"; //設定簽核意見
                                }
                                await _ApprovalFlowRepository.UpdateManyAsync(fiananceFlows, true);
                                //如果所有流程都已簽核，則將狀態設為已完成
                                cashHead.status = ERSConsts.FormStatus.Approved.ToValue(); //设置单据状态为已完成
                                cashHead.isbypass = "Y";
                                await _cashHeadRepository.UpdateAsync(cashHead);
                                try
                                {
                                    MailParam mailParam = new MailParam
                                    {
                                        company = cashHead.company,
                                        rno = cashHead.rno,
                                        cuser = cashHead.cuser,
                                        formcode = cashHead.formcode,
                                        finishToSign = true
                                    };
                                    await _MailDomainService.NextLevelApprovalEmail(mailParam);
                                }
                                catch (Exception ex)
                                {
                                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "Approve-签核结束发送给申请人", "finishToSign = true");
                                }
                            }
                            else
                            {
                                if (nextFlows.Any())
                                {
                                    nextFlows.ForEach(f =>
                                    f.status = ERSConsts.FormStatus.PendingApproval.ToValue()); //將下一step流程設為P
                                    await _ApprovalFlowRepository.UpdateManyAsync(nextFlows, true);
                                    //发邮件下一关签核人
                                    foreach (var flow in nextFlows)
                                    {
                                        string[] cemplids =
                                            flow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                                        foreach (var emplid in cemplids)
                                        {
                                            var proxyList = await _proxyRepository.GetValidProxy(emplid);
                                            List<EmployeeInfo> employeeInfos = new List<EmployeeInfo>();
                                            if (proxyList.Count > 0)
                                            {
                                                employeeInfos = await _EmployeeInfoRepository.QueryByEmplids(proxyList);
                                            }
                                            if (employeeInfos.Count > 0)//有代理人郵件發給代理人
                                            {
                                                foreach (var employeeInfo2 in employeeInfos)
                                                {
                                                    try
                                                    {
                                                        MailParam mailParam = new MailParam
                                                        {
                                                            company = cashHead.company,
                                                            rno = cashHead.rno,
                                                            cuser = cashHead.cuser,
                                                            formcode = cashHead.formcode,
                                                            NextSign = employeeInfo2.emplid,
                                                            finishToSign = false
                                                        };
                                                        await _MailDomainService.NextLevelApprovalEmail(mailParam);
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, employeeInfo2.emplid, "Approve-签核发送给下一关待签核人代理人1441", "finishToSign = false");
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                try
                                                {
                                                    MailParam mailParam = new MailParam
                                                    {
                                                        company = cashHead.company,
                                                        rno = cashHead.rno,
                                                        cuser = cashHead.cuser,
                                                        formcode = cashHead.formcode,
                                                        NextSign = emplid,
                                                        finishToSign = false
                                                    };
                                                    await _MailDomainService.NextLevelApprovalEmail(mailParam);
                                                }
                                                catch (Exception ex)
                                                {
                                                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, emplid, "Approve-签核发送给下一关待签核人1459", "finishToSign = false");
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    //不为空  (在我之前邀签才有)
                    ApprovalFlow nextFlow = allFlows.FirstOrDefault(f =>
                        f.Id == currentFlow.nextflowid && f.status == ERSConsts.FormStatus.FutureApproval.ToValue());
                    if (nextFlow != null)
                    {
                        nextFlow.status = ERSConsts.FormStatus.PendingApproval.ToValue(); // 关键：推进为待签核
                    }

                    await _ApprovalFlowRepository.UpdateAsync(nextFlow, true);
                    string[] cemplids = nextFlow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                    foreach (var emplid in cemplids)
                    {
                        var proxyList = await _proxyRepository.GetValidProxy(emplid);
                        List<EmployeeInfo> employeeInfos = new List<EmployeeInfo>();
                        if (proxyList.Count > 0)
                        {
                            employeeInfos = await _EmployeeInfoRepository.QueryByEmplids(proxyList);
                        }
                        if (employeeInfos.Count > 0)//有代理人郵件發給代理人
                        {
                            foreach (var employeeInfo3 in employeeInfos)
                            {
                                try
                                {
                                    MailParam mailParam = new MailParam
                                    {
                                        company = cashHead.company,
                                        rno = cashHead.rno,
                                        cuser = cashHead.cuser,
                                        formcode = cashHead.formcode,
                                        NextSign = employeeInfo3.emplid,
                                        finishToSign = false
                                    };
                                    await _MailDomainService.NextLevelApprovalEmail(mailParam);
                                }
                                catch (Exception ex)
                                {
                                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, employeeInfo3.emplid, "Approve-签核发送给下一关待签核人代理人1504", "finishToSign = false");
                                }
                            }
                        }
                        else
                        {
                            try
                            {
                                MailParam mailParam = new MailParam
                                {
                                    company = cashHead.company,
                                    rno = cashHead.rno,
                                    cuser = cashHead.cuser,
                                    formcode = cashHead.formcode,
                                    NextSign = emplid,
                                    finishToSign = false
                                };
                                await _MailDomainService.NextLevelApprovalEmail(mailParam);
                            }
                            catch (Exception ex)
                            {
                                await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, emplid, "Approve-签核发送给下一关待签核人1524", "finishToSign = false");
                            }
                        }

                    }
                }
            }
            try
            {
                List<CashCarryhead> headsToUpdate = null;
                List<CashCarrydetail> detailsToUpdate = null;

                // 如果是會計初審一通過壓上會計簽核人
                if (currentFlow.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()
                    && currentFlow.status == ERSConsts.FormStatus.Approved.ToValue())
                {
                    // 取入賬單據資訊
                    List<CashCarryhead> cashCarryHeadList = await _CashCarryheadRepository.GetListByRno(request.rno);
                    // 更改入帳明細資訊
                    List<CashCarrydetail> cashCarrydetailList = await _CashCarrydetailRepository.GetListByRno(request.rno);
                    // 更改所有list單據會計
                    cashCarryHeadList.ForEach(x => x.Acctant = userId);
                    // 只有 Way2 單據才同步將入帳狀態調整為 NoNeedPost
                    if (request.isWay2)
                    {
                        cashCarryHeadList.ForEach(x => x.PostStatus = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString());
                    }
                    // 更改入帳會計
                    headsToUpdate = cashCarryHeadList;
                    await RefreshCashCarryExchangeRatesIfChangedAsync(cashCarryHeadList, cashCarrydetailList, cashHead);
                    foreach (var cashCarryDetail in cashCarrydetailList)
                    {
                        cashCarryDetail.asinmnt = cashCarryDetail.PostKey == "31" ? userId : cashCarryDetail.asinmnt;
                        cashCarryDetail.ref2 = userId;
                        cashCarryDetail.mdate = DateTime.Now;
                        cashCarryDetail.muser = userId;
                    }
                    detailsToUpdate = cashCarrydetailList;
                }
                // 如果是會計一迴轉通過更改單據狀態排成拋送
                else if (currentFlow.stepname == ERSConsts.FinanceSignType.Finance1ReverseResend.ToValue()
                    && currentFlow.status == ERSConsts.FormStatus.Approved.ToValue())
                {
                    List<CashCarryhead> cashCarryHeadList = await _CashCarryheadRepository.GetListByRno(request.rno);
                    cashCarryHeadList.ForEach(x =>
                    {
                        if (x.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString())
                        {
                            x.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString();
                        }
                    });
                    headsToUpdate = cashCarryHeadList;
                }
                // 同一 API 僅各呼叫一次 Update
                if (detailsToUpdate != null)
                    await _CashCarrydetailRepository.UpdateManyAsync(detailsToUpdate);
                if (headsToUpdate != null)
                    await _CashCarryheadRepository.UpdateManyAsync(headsToUpdate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Finance1 更新失敗 rno={request.rno} user={userId}");
            }
            return result;
        }
        /// <summary>
        /// 驳回
        /// </summary>
        public async Task<Result<string>> Reject(ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();
            string userId = request.approverEmplid;
            List<ApprovalFlow> allFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == request.rno && (f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                                                     || f.status ==
                                                     ERSConsts.FormStatus.FutureApproval.ToValue())) //取得正在處理和尚未處理的流程
                .ToList();
            //代理簽核也要可以，查詢當前登錄人代理了哪些人 aassignedemplid有多個值分號隔開的
            List<string> proxyUserIds = await _proxyRepository.GetProxy(userId);
            ApprovalFlow currentFlow = allFlows.FirstOrDefault(f =>
            {
                // 拆分 aassignedemplid
                var assignedIds = (f.aassignedemplid ?? "")
                    .Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();

                // 判断是否包含当前用户或代理人
                bool isUserOrProxy = assignedIds.Contains(userId) || assignedIds.Any(id => proxyUserIds.Contains(id));
                return isUserOrProxy && f.status == ERSConsts.FormStatus.PendingApproval.ToValue();
            });
            if (currentFlow is null)
            {
                return errorResult(new Result<string>(), L["notTheCurrentSigner"]);
            }
            //判斷是否是代理簽核
            bool isProxy = !currentFlow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries).Contains(userId);
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(userId);
            //入賬駁回
            if (currentFlow.stepname == ERSConsts.FinanceSignType.PostReview.ToValue())
            {
                EntrySignParamDto signParamsDto = new EntrySignParamDto
                {
                    rnoList = new List<string> { request.rno },
                    approveRemark = request.comment,
                    userId = userId
                };
                return await BatchRejectPost(signParamsDto);
            }
            else if (currentFlow.stepname == ERSConsts.FinanceSignType.Finance2.ToValue())//會計二駁回
            {
                currentFlow.approveremplid = userId; //設定簽核人工號
                currentFlow.approvername = employeeInfo.name_a; //設定簽核人
                currentFlow.approverdeptid = employeeInfo.deptid; //設定簽核人
                currentFlow.comment = request.comment;
                currentFlow.status = ERSConsts.FormStatus.Rejected.ToValue(); //設定為已拒絕
                currentFlow.approvedate = DateTime.Now; //設定簽核日期
                await _ApprovalFlowRepository.UpdateAsync(currentFlow, true);
                //加簽會計一,將會計一改為P,會計二
                ApprovalFlow financeFlow = (await _ApprovalFlowRepository.WithDetailsAsync()).Where(f => f.rno == request.rno && f.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() && f.count == currentFlow.count).OrderByDescending(f => f.step).FirstOrDefault();
                ApprovalFlow finance1Flow = new ApprovalFlow
                {
                    rno = financeFlow.rno,
                    step = financeFlow.step + 2,
                    stepname = financeFlow.stepname,
                    aassignedemplid = financeFlow.aassignedemplid,
                    assignedname = financeFlow.assignedname,
                    assigneddeptid = financeFlow.assigneddeptid,
                    status = ERSConsts.FormStatus.PendingApproval.ToValue(), //設定為P
                    company = financeFlow.company,
                    nextflowid = Guid.Empty,
                    count = financeFlow.count,
                    approveremplid = string.Empty,
                    approvername = string.Empty,
                    approverdeptid = string.Empty,
                    cdate = DateTime.Now,
                    cuser = userId,
                    muser = userId,
                    mdate = DateTime.Now,
                    order = financeFlow.order + 2
                };
                ApprovalFlow finance2Flow = new ApprovalFlow
                {
                    rno = currentFlow.rno,
                    step = currentFlow.step + 2,
                    stepname = currentFlow.stepname,
                    aassignedemplid = currentFlow.aassignedemplid,
                    assignedname = currentFlow.assignedname,
                    assigneddeptid = currentFlow.assigneddeptid,
                    status = ERSConsts.FormStatus.FutureApproval.ToValue(), //設定為P
                    company = currentFlow.company,
                    nextflowid = Guid.Empty,
                    count = currentFlow.count,
                    approveremplid = string.Empty,
                    approvername = string.Empty,
                    approverdeptid = string.Empty,
                    cdate = DateTime.Now,
                    cuser = userId,
                    muser = userId,
                    mdate = DateTime.Now,
                    order = currentFlow.order + 2
                };
                List<ApprovalFlow> addFlows = new List<ApprovalFlow>();
                addFlows.Add(finance1Flow);
                addFlows.Add(finance2Flow);
                await _ApprovalFlowRepository.InsertManyAsync(addFlows, true);
                CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);
                //發郵件給會計一
                try
                {
                    MailParam mailParam = new MailParam
                    {
                        company = finance1Flow.company,
                        formcode = cashHead.formcode,
                        rno = request.rno,
                        NextSign = finance1Flow.aassignedemplid,
                        finishToSign = false,
                        cuser = cashHead.cuser
                    };
                    await _MailDomainService.NextLevelApprovalEmail(mailParam);
                }
                catch (Exception ex)
                {
                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, finance1Flow.aassignedemplid, "Reject-签核发送给会计1-16914", "finishToSign = false");
                }
            }
            else
            {
                foreach (ApprovalFlow flow in allFlows)
                {
                    if (flow.Id == currentFlow.Id)
                    {
                        flow.approveremplid = userId; //設定簽核人工號
                        flow.approvername = employeeInfo.name_a; //設定簽核人
                        flow.approverdeptid = employeeInfo.deptid; //設定簽核人
                        flow.comment = request.comment + (isProxy ? " (Proxy Sign)" : ""); //設定簽核意見
                        flow.status = ERSConsts.FormStatus.Rejected.ToValue(); //設定為已拒絕
                        flow.approvedate = DateTime.Now; //設定簽核日期
                    } //除当前签核人的其他流程全部改为取消
                    else
                    {
                        flow.status = ERSConsts.FormStatus.Canceled.ToValue(); //設定為已拒絕
                    }
                }

                await _ApprovalFlowRepository.UpdateManyAsync(allFlows, true);
                //修改单据状态为已驳回
                CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);
                cashHead.status = ERSConsts.FormStatus.Rejected.ToValue(); //设置单据状态为已驳回
                await _cashHeadRepository.UpdateAsync(cashHead);

                // 如果單據類別是 Uber 同步更新日結 & 月結 狀態
                if (cashHead.formcode == ERSConsts.FormCode.CASH_UBER.ToString())
                {
                    await UpdateUberTransactional(request.rno, ERSConsts.FormStatus.Unrecognized.ToValue(), employeeInfo.emplid);
                }

                // 我的发票状态变更,取消绑定单号
                await _BDInvoiceFolderRepository.CancelRno(request.rno);
                //纸本
                await _ApprovalPaperDomainService.RejectPaper(request.rno, cashHead.cuser);
                //发票状态转回待请款
                await UpdateInvoiceToUnrequested(request.rno, request.token);
                //如果有冲销的预支金，需要恢复回预支金单
                List<CashDetail> details = (await _cashDetailRepository.WithDetailsAsync()).Where(x => x.rno.Equals(request.rno)).ToList();
                if (details.Count > 0)
                {
                    foreach (CashDetail detail in details)
                    {
                        if (!string.IsNullOrEmpty(detail.advancerno))
                        {
                            CashAmount advanceAmount = (await _CashAmountRepository.WithDetailsAsync()).Where(x => x.rno.Equals(detail.advancerno)).FirstOrDefault();
                            if (advanceAmount != null)
                            {
                                advanceAmount.actamt += (decimal)detail.advanceamount;
                                await _CashAmountRepository.UpdateAsync(advanceAmount);

                            }
                        }
                    }
                }

                //查看是否有正在处理或未来签核的流程，单据驳回需要发信件给
                // 获取当前签核步骤
                var allFlowDetails = (await _ApprovalFlowRepository.WithDetailsAsync()).Where(f => f.rno == request.rno).ToList();
                decimal currentStep = currentFlow?.step ?? 0;
                // 1. 申请人
                var notifyUsers = new List<string> { cashHead.cuser };
                // 2. 当前签核步骤之前的已签核人（Approved）
                var approvedSigners = allFlowDetails
                    .Where(f => f.status == ERSConsts.FormStatus.Approved.ToValue() && f.step < currentStep)
                    .Select(f => f.approveremplid)
                    .Where(x => !string.IsNullOrEmpty(x));
                // 3. 当前待签核人（PendingApproval）
                var pendingSigners = allFlowDetails
                    .Where(f => f.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                    .Select(f => f.aassignedemplid)
                    .Where(x => !string.IsNullOrEmpty(x));
                // 合并去重
                notifyUsers.AddRange(approvedSigners);
                notifyUsers.AddRange(pendingSigners);
                notifyUsers = notifyUsers.Distinct().ToList();
                string signUsers = notifyUsers.Any() ? string.Join(",", notifyUsers) : null;
                try
                {
                    MailParam mailParam = new MailParam
                    {
                        company = cashHead.company,
                        formcode = cashHead.formcode,
                        rno = request.rno,
                        signUser = userId,
                        remark = request.comment,
                        cuser = cashHead.cuser,
                        NextSign = signUsers,
                    };
                    await _MailDomainService.RejectEmail(mailParam);
                }
                catch (Exception ex)
                {
                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, userId, "Reject-单据被签核人驳回发送给申请人", "RejectEmail");
                }
            }
            result.message = L["RejectSucess"];
            return result;
        }

        /// <summary>
        /// 財務駁回
        /// </summary>
        public async Task<Result<string>> OperableTypeReject(ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();

            // 查尋簽核人資訊
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(request.approverEmplid);
            if (employeeInfo is null)
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            // 查詢完整簽核流程
            List<ApprovalFlow> approvalFlows = await _ApprovalFlowRepository.GetApprovalFlowByRno(request.rno);
            if (approvalFlows == null || !approvalFlows.Any())
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            // 確認財務以簽核
            bool isApprovalExists = approvalFlows.Any(x =>
                x.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() &&
                x.status == ERSConsts.FormStatus.Approved.ToValue()
            );
            if (!isApprovalExists)
            {
                return ResultHelper.Error(new Result<string>(), L["ApprovalNotFoundOrNotApproved"]);
            }

            // 取得當前簽核最後一步
            ApprovalFlow lastApprovalFlow = approvalFlows.FirstOrDefault();
            CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);

            try
            {
                if (lastApprovalFlow != null && cashHead != null)
                {
                    // 手動新增一筆
                    ApprovalFlow approvalFlowData = new ApprovalFlow
                    {
                        rno = request.rno,
                        step = lastApprovalFlow.step + 1,
                        stepname = ERSConsts.FinanceSignType.Finance1.ToValue(),
                        approveremplid = employeeInfo.emplid,
                        approvername = employeeInfo.name_a,
                        approverdeptid = employeeInfo.deptid,
                        aassignedemplid = employeeInfo.emplid,
                        assignedname = employeeInfo.name_a,
                        assigneddeptid = employeeInfo.deptid,
                        status = ERSConsts.FormStatus.Rejected.ToValue(),
                        comment = request.comment,
                        approvedate = DateTime.Now,
                        count = lastApprovalFlow.count,
                        order = lastApprovalFlow.order + 1,
                        company = cashHead.company,
                    };

                    // 新增一筆駁回流程(並將資料直接帶上)
                    await _ApprovalFlowRepository.InsertAsync(approvalFlowData);

                    // ************ 下方原先駁回的設定 ******************** //

                    cashHead.status = ERSConsts.FormStatus.Rejected.ToValue(); //设置单据状态为已驳回
                    await _cashHeadRepository.UpdateAsync(cashHead);
                    // 我的发票状态变更,取消绑定单号
                    await _BDInvoiceFolderRepository.CancelRno(request.rno);
                    //纸本
                    await _ApprovalPaperDomainService.RejectPaper(request.rno, cashHead.cuser);
                    //发票状态转回待请款
                    await UpdateInvoiceToUnrequested(request.rno, request.token);
                    //如果有冲销的预支金，需要恢复回预支金单
                    List<CashDetail> details = (await _cashDetailRepository.WithDetailsAsync()).Where(x => x.rno.Equals(request.rno)).ToList();
                    if (details.Count > 0)
                    {
                        foreach (CashDetail detail in details)
                        {
                            if (!string.IsNullOrEmpty(detail.advancerno))
                            {
                                CashAmount advanceAmount = (await _CashAmountRepository.WithDetailsAsync()).Where(x => x.rno.Equals(detail.advancerno)).FirstOrDefault();
                                if (advanceAmount != null)
                                {
                                    advanceAmount.actamt += (decimal)detail.advanceamount;
                                    await _CashAmountRepository.UpdateAsync(advanceAmount);

                                }
                            }
                        }
                    }

                    //发邮件给申请人
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            formcode = cashHead.formcode,
                            rno = request.rno,
                            signUser = employeeInfo.emplid,
                            remark = request.comment,
                            cuser = cashHead.cuser,
                            mailType = 1,
                        };
                        await _MailDomainService.RejectEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, employeeInfo.emplid, "OperableTypeReject-财务驳回发信给申请人", "RejectEmail");
                    }
                }
                return ResultHelper.Success(result.data = "RejectSucess", L["RejectSucess"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.Success(result.data = ex.Message, L["signFail"]);
            }
        }

        //返回修改單據狀態，會計簽核人這一關改為返回 ，單據狀態改為返回  複製一關為未來簽核
        public async Task<Result<string>> Return(ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();
            string userId = request.approverEmplid;
            List<ApprovalFlow> allFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == request.rno && (f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                                                     || f.status ==
                                                     ERSConsts.FormStatus.FutureApproval.ToValue())) //取得正在處理和尚未處理的流程
                .ToList();
            ApprovalFlow currentFlow = allFlows.FirstOrDefault(f =>
                f.aassignedemplid.Contains(userId) &&
                f.status == ERSConsts.FormStatus.PendingApproval.ToValue()); //根據登入人，在P的流程中找到當前流程

            //判斷當前是否已經有申請人check 關
            ApprovalFlow ApplicantCheck = allFlows.FirstOrDefault(f =>
                    f.stepname == ERSConsts.FinanceSignType.ApplicantCheck.ToValue() &&
                    (f.status == ERSConsts.FormStatus.PendingApproval.ToValue() || f.status == ERSConsts.FormStatus.FutureApproval.ToValue()));
            if (ApplicantCheck != null)
            {
                return errorResult(new Result<string>(), L["ApplicantCheckExist"]);
            }

            ApprovalFlow isFinance2 = allFlows.FirstOrDefault(f =>
                f.stepname == ERSConsts.FinanceSignType.Finance2.ToValue() &&
                f.status == ERSConsts.FormStatus.FutureApproval.ToValue());

            if (currentFlow is null)
            {
                return errorResult(new Result<string>(), L["notTheCurrentSigner"]);
            }
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(userId);
            CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);
            cashHead.status = ERSConsts.FormStatus.Returned.ToValue(); //設定單據狀態為返回
            await _cashHeadRepository.UpdateAsync(cashHead);
            List<ApprovalFlow> addFlows = new List<ApprovalFlow>();

            if (currentFlow != null)
            {
                currentFlow.approveremplid = userId; //設定簽核人工號
                currentFlow.approvername = employeeInfo.name_a; //設定簽核人
                currentFlow.approverdeptid = employeeInfo.deptid; //設定簽核人
                currentFlow.comment = request.comment;
                currentFlow.status = ERSConsts.FormStatus.Returned.ToValue(); //設定為返回
                currentFlow.approvedate = DateTime.Now; //設定簽核日期

                await _ApprovalFlowRepository.UpdateAsync(currentFlow, true);

                //加簽申請人
                EmployeeInfo employeeInfoApplication = await _EmployeeInfoRepository.QueryByEmplid(cashHead.cuser);
                ApprovalFlow flow1 = new ApprovalFlow
                {
                    rno = cashHead.rno,
                    step = currentFlow.step + 1,
                    stepname = ERSConsts.FinanceSignType.ApplicantSupplement.ToValue(),
                    aassignedemplid = cashHead.cuser, //加簽申請人工號
                    assignedname = employeeInfoApplication.name_a, //加簽申請人姓名
                    assigneddeptid = employeeInfoApplication.deptid, //加簽申請人部門代碼
                    status = ERSConsts.FormStatus.PendingApproval.ToValue(), //设置为待签核
                    company = cashHead.company, //设置公司别
                    count = currentFlow.count,
                    order = currentFlow.order + 1
                };
                addFlows.Add(flow1);

                //加簽當前步驟
                ApprovalFlow flow2 = new ApprovalFlow
                {
                    rno = cashHead.rno,
                    step = currentFlow.step + 2,
                    stepname = currentFlow.stepname,
                    aassignedemplid = currentFlow.aassignedemplid, //加簽申請人工號
                    assignedname = currentFlow.assignedname, //加簽申請人姓名
                    assigneddeptid = currentFlow.assigneddeptid, //加簽申請人部門代碼
                    status = ERSConsts.FormStatus.FutureApproval.ToValue(), //设置为待签核
                    company = cashHead.company, //设置公司别
                    count = currentFlow.count,
                    order = currentFlow.order + 2
                };
                addFlows.Add(flow2);

                // 如果還有會計二的流程
                if (isFinance2 != null)
                {
                    isFinance2.step = currentFlow.step + 3;
                    isFinance2.order = currentFlow.order + 3;

                    await _ApprovalFlowRepository.UpdateAsync(isFinance2, true);
                }
            }

            await _ApprovalFlowRepository.InsertManyAsync(addFlows, true);
            //發郵件給申請人 提醒補充資料
            try
            {
                MailParam mailParam = new MailParam
                {
                    company = cashHead.company,
                    formcode = cashHead.formcode,
                    rno = request.rno,
                    signUser = userId,
                    remark = request.comment,
                    cuser = cashHead.cuser,
                };
                await _MailDomainService.ReturnEmail(mailParam);
            }
            catch (Exception ex)
            {
                await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, userId, "Return-返回给申请人补资料", "ReturnEmail");
            }
            result.message = L["ReturnSucess"];
            return result;
        }

        /// <summary>
        /// Uber 單據返回
        /// </summary>
        public async Task<Result<string>> UberReturn(ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();
            List<ApprovalFlow> addFlows = new List<ApprovalFlow>();

            // 簽核人工號
            string userId = request.approverEmplid;

            //取得正在處理和尚未處理的流程
            List<ApprovalFlow> allFlows = await _ApprovalFlowRepository.GetApprovalFlowByRno(request.rno);
            // 當前流程
            ApprovalFlow currentFlow = allFlows.FirstOrDefault(f => f.status == ERSConsts.FormStatus.PendingApproval.ToValue());
            // 未簽核流程
            List<ApprovalFlow> listApprovalFlow = allFlows.Where(f => f.status == ERSConsts.FormStatus.FutureApproval.ToValue()).ToList();
            // 簽核人資訊
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(userId);
            // CashHead 單據資訊
            CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);

            try
            {
                decimal maxCount = await GetMaxCount(request.rno);

                // 更改 cashHead 狀態為返回
                cashHead.status = ERSConsts.FormStatus.Returned.ToValue();
                await _cashHeadRepository.UpdateAsync(cashHead);
                await UpdateUberTransactional(request.rno, ERSConsts.FormStatus.Returned.ToValue(), userId);

                // 當前流程狀態改為返回
                currentFlow.approveremplid = userId;
                currentFlow.approvername = employeeInfo.name_a;
                currentFlow.approverdeptid = employeeInfo.deptid;
                currentFlow.comment = request.comment;
                currentFlow.status = ERSConsts.FormStatus.Returned.ToValue();
                currentFlow.approvedate = DateTime.Now;
                await _ApprovalFlowRepository.UpdateAsync(currentFlow);

                //加簽申請人
                EmployeeInfo employeeInfoApplication = await _EmployeeInfoRepository.QueryByEmplid(cashHead.cuser);
                ApprovalFlow flow1 = new ApprovalFlow
                {
                    rno = cashHead.rno,
                    step = currentFlow.step + 1,
                    stepname = ERSConsts.FinanceSignType.ApplicantSupplement.ToValue(),
                    aassignedemplid = cashHead.cuser, //加簽申請人工號
                    assignedname = employeeInfoApplication.name_a, //加簽申請人姓名
                    assigneddeptid = employeeInfoApplication.deptid, //加簽申請人部門代碼
                    status = ERSConsts.FormStatus.PendingApproval.ToValue(), //设置为待签核
                    company = cashHead.company, //设置公司别
                    count = 1,
                    order = currentFlow.order + 1
                };
                addFlows.Add(flow1);

                ApprovalFlow flow2 = new ApprovalFlow
                {
                    rno = currentFlow.rno,
                    step = currentFlow.step + 2,
                    stepname = currentFlow.stepname,
                    aassignedemplid = currentFlow.aassignedemplid,
                    assignedname = currentFlow.assignedname,
                    assigneddeptid = currentFlow.assigneddeptid,
                    status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                    cuser = userId,
                    cdate = DateTime.Now,
                    count = 1,
                    company = currentFlow.company,
                    order = currentFlow.order + 2
                };
                addFlows.Add(flow2);

                // 剩餘簽核流程順序修正
                if (listApprovalFlow.Count > 0)
                {
                    decimal Fuctureflow = currentFlow.step + 3;
                    foreach (var flow in listApprovalFlow)
                    {
                        flow.muser = userId;
                        flow.mdate = DateTime.Now;
                        flow.step = Fuctureflow;
                        flow.order = Fuctureflow;
                    }
                    await _ApprovalFlowRepository.UpdateManyAsync(listApprovalFlow);
                }

                await _ApprovalFlowRepository.InsertManyAsync(addFlows, true);

                //發郵件給申請人 提醒補充資料
                MailParam mailParam = new MailParam
                {
                    company = cashHead.company,
                    formcode = cashHead.formcode,
                    rno = request.rno,
                    signUser = userId,
                    remark = request.comment,
                    cuser = cashHead.cuser,
                };
                await _MailDomainService.ReturnEmail(mailParam);
                return ResultHelper.Success(result.data = "ReturnSucess", L["ReturnSucess"]);
            }
            catch (Exception ex)
            {
                await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, userId, "Return-返回给申请人补资料", "ReturnEmail");
                return ResultHelper.SystemError(result, ex.Message);
            }
        }

        /// <summary>
        /// 財務返回
        /// </summary>
        public async Task<Result<string>> OperableTypeReturn(ProcessFlowDto request)
        {

            Result<string> result = new Result<string>();

            // 查尋簽核人資訊
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(request.approverEmplid);
            if (employeeInfo is null)
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            // 查詢完整簽核流程
            List<ApprovalFlow> approvalFlows = await _ApprovalFlowRepository.GetApprovalFlowByRno(request.rno);
            if (approvalFlows == null || !approvalFlows.Any())
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            // 確認財務以簽核
            ApprovalFlow finance1Approval = approvalFlows.Where(x =>
                x.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() &&
                x.status == ERSConsts.FormStatus.Approved.ToValue()
            ).FirstOrDefault();
            if (finance1Approval == null)
            {
                return ResultHelper.Error(new Result<string>(), L["ApprovalNotFoundOrNotApproved"]);
            }
            List<ApprovalFlow> addFlows = new List<ApprovalFlow>();
            decimal maxCount = await GetMaxCount(request.rno);
            decimal maxOrder = await GetMaxOrder(request.rno);
            decimal maxStep = await GetMaxStep(request.rno);
            // 單據查詢
            CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);

            // 取得當前簽核最後一步
            ApprovalFlow lastApprovalFlow = approvalFlows.FirstOrDefault();

            //加簽申請人
            EmployeeInfo employeeInfoApplication = await _EmployeeInfoRepository.QueryByEmplid(cashHead.cuser);
            try
            {
                if (finance1Approval != null && cashHead != null)
                {
                    // 單據狀態設定為返回
                    cashHead.status = ERSConsts.FormStatus.Returned.ToValue();
                    cashHead.mdate = DateTime.Now;
                    cashHead.muser = employeeInfo.emplid;

                    // 當前最後一筆是 Finance1Confirm 的簽核狀態時
                    if (lastApprovalFlow.stepname == ERSConsts.FinanceSignType.Finance1Confirm.ToValue() &&
                        lastApprovalFlow.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                    {
                        lastApprovalFlow.status = ERSConsts.FormStatus.Returned.ToValue();
                        lastApprovalFlow.comment = request.comment;
                        lastApprovalFlow.approvername = employeeInfo.name_a;
                        lastApprovalFlow.approvedate = DateTime.Now;
                        lastApprovalFlow.approveremplid = employeeInfo.emplid;

                        await _ApprovalFlowRepository.UpdateAsync(lastApprovalFlow);

                        ApprovalFlow flow2 = new ApprovalFlow
                        {
                            rno = cashHead.rno,
                            step = maxStep + 2,
                            stepname = ERSConsts.FinanceSignType.ApplicantSupplement.ToValue(),
                            aassignedemplid = cashHead.cuser, //加簽申請人工號
                            assignedname = employeeInfoApplication.name_a, //加簽申請人姓名
                            assigneddeptid = employeeInfoApplication.deptid, //加簽申請人部門代碼
                            status = ERSConsts.FormStatus.PendingApproval.ToValue(), //设置为待签核
                            company = cashHead.company, //设置公司别
                            count = maxCount,
                            order = maxOrder + 2
                        };
                        addFlows.Add(flow2);
                        // 簽核流程 加簽會計
                        ApprovalFlow flow3 = new ApprovalFlow
                        {
                            rno = cashHead.rno,
                            step = maxStep + 3,
                            stepname = ERSConsts.FinanceSignType.Finance1Confirm.ToValue(),
                            aassignedemplid = finance1Approval.aassignedemplid, //加簽申請人工號
                            assignedname = finance1Approval.assignedname, //加簽申請人姓名
                            assigneddeptid = finance1Approval.assigneddeptid, //加簽申請人部門代碼
                            status = ERSConsts.FormStatus.FutureApproval.ToValue(), //设置为待签核
                            company = cashHead.company, //设置公司别
                            count = maxCount,
                            order = maxOrder + 3
                        };
                        addFlows.Add(flow3);
                    }
                    // 一般財務返回
                    else
                    {
                        // 簽核紀錄
                        ApprovalFlow flow1 = new ApprovalFlow
                        {
                            rno = request.rno,
                            step = maxStep + 1,
                            stepname = ERSConsts.FinanceSignType.Finance1.ToValue(),
                            approveremplid = employeeInfo.emplid,
                            approvername = employeeInfo.name_a,
                            approverdeptid = employeeInfo.deptid,
                            aassignedemplid = employeeInfo.emplid,
                            assignedname = employeeInfo.name_a,
                            assigneddeptid = employeeInfo.deptid,
                            status = ERSConsts.FormStatus.Returned.ToValue(),
                            comment = request.comment,
                            approvedate = DateTime.Now,
                            count = maxCount,
                            order = maxOrder + 1,
                            company = cashHead.company,
                        };
                        addFlows.Add(flow1);

                        ApprovalFlow flow2 = new ApprovalFlow
                        {
                            rno = cashHead.rno,
                            step = maxStep + 2,
                            stepname = ERSConsts.FinanceSignType.ApplicantSupplement.ToValue(),
                            aassignedemplid = cashHead.cuser, //加簽申請人工號
                            assignedname = employeeInfoApplication.name_a, //加簽申請人姓名
                            assigneddeptid = employeeInfoApplication.deptid, //加簽申請人部門代碼
                            status = ERSConsts.FormStatus.PendingApproval.ToValue(), //设置为待签核
                            company = cashHead.company, //设置公司别
                            count = maxCount,
                            order = maxOrder + 2
                        };
                        addFlows.Add(flow2);
                        // 簽核流程 加簽會計
                        ApprovalFlow flow3 = new ApprovalFlow
                        {
                            rno = cashHead.rno,
                            step = maxStep + 3,
                            stepname = ERSConsts.FinanceSignType.Finance1Confirm.ToValue(),
                            aassignedemplid = finance1Approval.aassignedemplid, //加簽申請人工號
                            assignedname = finance1Approval.assignedname, //加簽申請人姓名
                            assigneddeptid = finance1Approval.assigneddeptid, //加簽申請人部門代碼
                            status = ERSConsts.FormStatus.FutureApproval.ToValue(), //设置为待签核
                            company = cashHead.company, //设置公司别
                            count = maxCount,
                            order = maxOrder + 3
                        };
                        addFlows.Add(flow3);

                    }

                    await _cashHeadRepository.UpdateAsync(cashHead);
                    await _ApprovalFlowRepository.InsertManyAsync(addFlows, true);
                }
                //發郵件給申請人 提醒補充資料
                try
                {
                    MailParam mailParam = new MailParam
                    {
                        company = cashHead.company,
                        formcode = cashHead.formcode,
                        rno = request.rno,
                        signUser = employeeInfo.emplid,
                        remark = request.comment,
                        cuser = cashHead.cuser,
                    };

                    await _MailDomainService.ReturnEmail(mailParam);
                }
                catch (Exception ex)
                {
                    await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, employeeInfo.emplid, "OperableTypeReturn-财务返回给申请人", "ReturnEmail");
                }

                return ResultHelper.Success(result.data = "ReturnSucess", L["ReturnSucess"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.Success(result.data = ex.Message, L["signFail"]);
            }
        }

        /// <summary>
        /// 財務主管重簽
        /// </summary>
        public async Task<Result<string>> OperableTypeReview(ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();

            // 查尋簽核人資訊
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(request.approverEmplid);
            if (employeeInfo is null)
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            // 查詢完整簽核流程
            List<ApprovalFlow> approvalFlows = await _ApprovalFlowRepository.GetApprovalFlowByRno(request.rno);
            if (approvalFlows == null || !approvalFlows.Any())
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            // 確認財務以簽核
            ApprovalFlow finance1Approval = approvalFlows.Where(x =>
                x.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() &&
                x.status == ERSConsts.FormStatus.Approved.ToValue()
            ).FirstOrDefault();
            if (finance1Approval == null)
            {
                return ResultHelper.Error(new Result<string>(), L["ApprovalNotFoundOrNotApproved"]);
            }

            // 單據查詢
            CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);
            if (cashHead == null)
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            List<ApprovalFlow> addFlows = new List<ApprovalFlow>();
            decimal maxCount = await GetMaxCount(request.rno);
            decimal maxOrder = await GetMaxOrder(request.rno);
            decimal maxStep = await GetMaxStep(request.rno);

            // 取得當前簽核最後一步
            ApprovalFlow lastApprovalFlow = approvalFlows.FirstOrDefault();

            try
            {

                ERSConsts.checkCashStatus status = await checkSignStatus(cashHead, approvalFlows);
                ApprovalFlow newflow = null;
                if (status != ERSConsts.checkCashStatus.checkError)
                {
                    // 修改單據狀態
                    cashHead.status = ERSConsts.FormStatus.Posted.ToValue();
                    cashHead.muser = request.approverEmplid;
                    cashHead.mdate = DateTime.Now;
                    await _cashHeadRepository.UpdateAsync(cashHead);

                    if (status == ERSConsts.checkCashStatus.ConfirmedPostedRejectedFinance1ConfirmAgree)
                    {
                        // 財務主管簽核
                        ApprovalFlow flow1 = await getPostReviewApproval(cashHead, false, false, "post_payment", ERSConsts.FinanceSignType.PostReview.ToValue(), finance1Approval, maxStep + 1, maxOrder + 1);
                        addFlows.Add(flow1);
                        newflow = flow1;
                    }
                    else
                    {
                        // 簽核紀錄
                        ApprovalFlow flow1 = new ApprovalFlow
                        {
                            rno = request.rno,
                            step = maxStep + 1,
                            stepname = ERSConsts.FinanceSignType.Finance1.ToValue(),
                            approveremplid = employeeInfo.emplid,
                            approvername = employeeInfo.name_a,
                            approverdeptid = employeeInfo.deptid,
                            aassignedemplid = employeeInfo.emplid,
                            assignedname = employeeInfo.name_a,
                            assigneddeptid = employeeInfo.deptid,
                            status = ERSConsts.FormStatus.Approved.ToValue(),
                            comment = request.comment,
                            approvedate = DateTime.Now,
                            count = maxCount,
                            order = maxOrder + 1,
                            company = cashHead.company,
                        };
                        addFlows.Add(flow1);

                        // 財務主管簽核
                        ApprovalFlow flow2 = await getPostReviewApproval(cashHead, false, false, "post_payment", ERSConsts.FinanceSignType.PostReview.ToValue(), finance1Approval, maxStep + 2, maxOrder + 2);
                        addFlows.Add(flow2);
                        newflow = flow2;
                    }

                    if (newflow != null)
                    {
                        try
                        {
                            MailParam mailParam = new MailParam
                            {
                                company = cashHead.company,
                                rno = cashHead.rno,
                                cuser = cashHead.cuser,
                                formcode = cashHead.formcode,
                                NextSign = newflow.aassignedemplid,
                                signUser = employeeInfo.emplid,
                                finishToSign = false,
                                mailType = 1
                            };
                            await _MailDomainService.NextLevelApprovalEmail(mailParam);
                        }
                        catch (Exception ex)
                        {
                            await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, newflow.aassignedemplid, "OperableTypeReview-财务主管重签", "");
                        }
                    }
                    await _ApprovalFlowRepository.InsertManyAsync(addFlows, true);
                }

                return ResultHelper.Success(result.data = "PostReviewSucess", L["PostReviewSucess"]);
            }
            catch (Exception ex)
            {
                return ResultHelper.Success(result.data = ex.Message, L["signFail"]);
            }
        }

        /// <summary>
        /// 取消
        /// </summary>
        public async Task<Result<string>> Cancel(ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();
            string userId = request.approverEmplid;
            //A: 只能申请人自己取消
            CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);
            if (cashHead == null)
            {
                return errorResult(new Result<string>(), L["RnoHaveNoData"]);
            }

            if (cashHead.cuser != request.approverEmplid)
            {
                return errorResult(new Result<string>(), L["NotApplicantUser"]);
            }

            // Uber 單據單獨處理
            if (cashHead.formcode == ERSConsts.FormCode.CASH_UBER.ToString())
            {
                return await UberCancel(cashHead, request);
            }

            //新的rule：除了会计签核中或签核完成的单据，主管签核中的都可以取消
            //B: 仅待签核(主管没签核且为待签核才可以取消)的单据可取消
            //如果是暂存只需要修改状态
            if (cashHead.status == ERSConsts.FormStatus.Temporary.ToValue())
            {
                cashHead.status = ERSConsts.FormStatus.Canceled.ToValue(); //设置单据状态为已取消
                cashHead.cancelreason = request.comment;
                await _cashHeadRepository.UpdateAsync(cashHead, true); //更新单据状态
                result.message = L["CancelSucess"];
                return result;
            }

            List<ApprovalFlow> allFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == request.rno
                            && (f.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()
                            || f.stepname == ERSConsts.FinanceSignType.GeneralAffairs.ToValue()))
                .ToList();

            decimal maxCount = allFlows.Max(f => f.count);
            var maxCountFlows = allFlows.Where(f => f.count == maxCount).ToList();

            // 检查是否存在会计签核为非FutureApproval状态的记录
            bool allFutureApproval = maxCountFlows.All(f =>
                f.status == ERSConsts.FormStatus.FutureApproval.ToValue());

            if (!allFutureApproval)
            {
                return errorResult(new Result<string>(), L["NotCanCancelled"]);
            }

            //C:取消
            cashHead.status = ERSConsts.FormStatus.Canceled.ToValue(); //设置单据状态为已取消

            // 如果單據類別是 Uber 同步更新日結 & 月結 狀態
            if (cashHead.formcode == ERSConsts.FormCode.CASH_UBER.ToString())
            {
                await UpdateUberTransactional(request.rno, ERSConsts.FormStatus.Canceled.ToValue(), userId);
            }

            await _cashHeadRepository.UpdateAsync(cashHead, true); //更新单据状态
            // 我的发票状态变更
            await _BDInvoiceFolderRepository.CancelRno(request.rno);
            //纸本单据
            ApprovalPaper approvalPaper = await _ApprovalPaperRepository.FindAsync(i => i.rno == cashHead.rno);
            if (approvalPaper != null)
            {
                await _ApprovalPaperRepository.DeleteAsync(approvalPaper);
            }

            //D: 查看是否有正在处理或未来签核的流程
            List<ApprovalFlow> allFlowList = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == request.rno && (f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                                                     || f.status == ERSConsts.FormStatus.FutureApproval.ToValue()))
                .ToList();
            if (allFlowList.Count > 0) //有
            {
                foreach (ApprovalFlow flow in allFlowList)
                {
                    flow.status = ERSConsts.FormStatus.Canceled.ToValue();
                    flow.approvedate = DateTime.Now; //設定簽核日期
                    flow.comment = request.comment; //設定簽核意見
                }

                await _ApprovalFlowRepository.UpdateManyAsync(allFlowList, true); //更新所有流程狀態
                //E: 增加取消步骤
                string aname = (await _EmployeeInfoRepository.WithDetailsAsync())
                    .Where(o => o.emailid == request.approverEmplid)
                    .Select(o => o.name)
                    .FirstOrDefault();
                var assigname = string.IsNullOrWhiteSpace(aname)
                    ? request.approverEmplid
                    : aname;

                ApprovalFlow currentFlow = new ApprovalFlow();
                ApprovalFlow newFlow = new ApprovalFlow();
                Guid newId = Guid.NewGuid();
                newFlow.SetId(newId);
                newFlow.rno = cashHead.rno;
                newFlow.step = GetMaxStep(cashHead.rno).Result + 1;
                newFlow.stepname = ERSConsts.FormStatus.Canceled.ToValue();
                newFlow.status = ERSConsts.FormStatus.Canceled.ToValue(); //取消
                newFlow.company = cashHead.company;
                newFlow.comment = request.comment;
                newFlow.aassignedemplid = request.approverEmplid;
                newFlow.assignedname = assigname;
                newFlow.count = GetMaxCount(cashHead.rno).Result + 1;
                currentFlow = newFlow;
                await _ApprovalFlowRepository.InsertAsync(newFlow, true); //儲存

                //发票状态转回待请款
                await UpdateInvoiceToUnrequested(request.rno, request.token);

                //如果有冲销的预支金，需要恢复回预支金单
                List<CashDetail> details = (await _cashDetailRepository.WithDetailsAsync()).Where(x => x.rno.Equals(request.rno)).ToList();
                if (details.Count > 0)
                {
                    foreach (CashDetail detail in details)
                    {
                        if (!string.IsNullOrEmpty(detail.advancerno))
                        {
                            CashAmount advanceAmount = (await _CashAmountRepository.WithDetailsAsync()).Where(x => x.rno.Equals(detail.advancerno)).FirstOrDefault();
                            if (advanceAmount != null)
                            {
                                advanceAmount.actamt += (decimal)detail.advanceamount;
                                await _CashAmountRepository.UpdateAsync(advanceAmount);

                            }
                        }
                    }
                }

                try
                {
                    var allFlowDetails = (await _ApprovalFlowRepository.WithDetailsAsync()).Where(f => f.rno == request.rno).ToList();
                    decimal currentStep = currentFlow?.step ?? 0;
                    // 1. 申请人
                    var notifyUsers = new List<string> { cashHead.cuser };
                    // 2. 当前签核步骤之前的已签核人（Approved）
                    var approvedSigners = allFlowDetails
                        .Where(f => f.status == ERSConsts.FormStatus.Approved.ToValue() && f.step < currentStep)
                        .Select(f => f.approveremplid)
                        .Where(x => !string.IsNullOrEmpty(x));
                    // 3. 当前待签核人（PendingApproval）
                    var pendingSigners = allFlowDetails
                        .Where(f => f.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                        .Select(f => f.aassignedemplid)
                        .Where(x => !string.IsNullOrEmpty(x));
                    // 合并去重
                    notifyUsers.AddRange(approvedSigners);
                    notifyUsers.AddRange(pendingSigners);
                    notifyUsers = notifyUsers.Distinct().ToList();
                    string signUsers = notifyUsers.Any() ? string.Join(",", notifyUsers) : null;

                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            formcode = cashHead.formcode,
                            rno = request.rno,
                            signUser = signUsers,
                            remark = request.comment,
                            cuser = cashHead.cuser,
                        };
                        await _MailDomainService.CanceledEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, signUsers, "Cancel-单据取消发给签核人和带一个待签核人发送给申请人", "CanceledEmail");
                    }

                }
                catch (Exception ex)
                {
                    return errorResult(result, ex.Message);
                }
            }

            result.message = L["CancelSucess"];

            return result;
        }

        public async Task<Result<string>> UberCancel(CashHead cashHead, ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();

            try
            {
                // 查詢簽核人資訊
                EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(request.approverEmplid);
                if (employeeInfo is null)
                {
                    return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
                }

                // 簽核流程
                List<ApprovalFlow> approvalList = await _ApprovalFlowRepository.GetApprovalFlowByRno(cashHead.rno);
                ApprovalFlow pendingFlow = approvalList.Where(f => f.status == ERSConsts.FormStatus.PendingApproval.ToValue()).FirstOrDefault();
                List<ApprovalFlow> fuctureFlows = approvalList.Where(f => f.status == ERSConsts.FormStatus.FutureApproval.ToValue()).ToList();

                // CashHead 狀態改為取消
                cashHead.status = ERSConsts.FormStatus.Canceled.ToValue();
                cashHead.muser = request.approverEmplid;
                cashHead.mdate = DateTime.Now;
                await _cashHeadRepository.UpdateAsync(cashHead);

                // 當前簽核步驟修改為取消
                pendingFlow.status = ERSConsts.FormStatus.Canceled.ToValue();
                pendingFlow.approveremplid = employeeInfo.emplid;
                pendingFlow.approvername = employeeInfo.name_a;
                pendingFlow.approverdeptid = employeeInfo.deptid;
                pendingFlow.aassignedemplid = employeeInfo.emplid;
                pendingFlow.assignedname = employeeInfo.name_a;
                pendingFlow.assigneddeptid = employeeInfo.deptid;
                pendingFlow.comment = request.comment;
                pendingFlow.muser = request.approverEmplid;
                pendingFlow.mdate = DateTime.Now;
                await _ApprovalFlowRepository.UpdateAsync(pendingFlow);

                // 將未來簽核步驟修改為取消
                foreach (ApprovalFlow flow in fuctureFlows)
                {
                    flow.status = ERSConsts.FormStatus.Canceled.ToValue();
                    flow.approvedate = DateTime.Now;
                    flow.comment = request.comment;
                    flow.muser = request.approverEmplid;
                    flow.mdate = DateTime.Now;
                }
                await _ApprovalFlowRepository.UpdateManyAsync(fuctureFlows, true);

                return ResultHelper.Success(result.data, L["CancelSucess"]);
            }
            catch (Exception ex)
            {
                return errorResult(new Result<string>(), ex.Message);
            }
        }

        /// <summary>
        /// 取得目前應該簽核的流程
        /// </summary>
        public async Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlow(string rno, bool isMergeIdName = true)
        {
            Result<List<ApprovalFlowDto>> result = new Result<List<ApprovalFlowDto>>();
            result.status = 2;
            List<ApprovalFlow> flows =
                await _ApprovalFlowRepository.GetApprovalFlowByRnoAndStatus(rno,
                    ERSConsts.FormStatus.PendingApproval.ToValue());

            if (!flows.Any())
            {
                result.message = L["ApprovalFlowNotFound"];
                return result;
            }

            List<ApprovalFlowDto> finalFlows = _ObjectMapper.Map<List<ApprovalFlow>, List<ApprovalFlowDto>>(flows);
            foreach (ApprovalFlowDto flow in finalFlows)
            {
                //取得簽核人員工號名字
                string[] cemplids = flow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                string[] approvernames = flow.assignedname.Split(';', StringSplitOptions.RemoveEmptyEntries);
                var sb = new StringBuilder();
                int idx = 0;
                //合併工號和名字
                if (isMergeIdName)
                {
                    foreach (var id in cemplids)
                    {
                        if (idx > 0)
                        {
                            sb.Append(";");
                        }

                        sb.Append($"{id}/{approvernames[idx]}");
                        idx++;
                    }

                    flow.aassignedemplid = sb.ToString();
                }
            }

            result.status = 1;
            result.data = finalFlows;
            return result;
        }

        /// <summary>
        /// 取得目前完整的簽核流程列表
        /// </summary>
        public async Task<Result<List<ApprovalFlowDto>>> GetCurrentApprovalFlowList(string rno, bool isShowInvited)
        {
            var result = new Result<List<ApprovalFlowDto>> { status = 2 };

            decimal maxCount = await GetMaxCount(rno);

            // 直接在数据库层筛选、排序
            var flows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == rno && f.count == maxCount &&
                // 報表要顯示 Invited 歷程
                (isShowInvited ? true : f.status != ERSConsts.FormStatus.Invited.ToValue())
                && f.status != ERSConsts.FormStatus.Returned.ToValue())
                .OrderBy(f => f.order)
                .ThenBy(f => f.step)
                .ThenByDescending(f => f.nextflowid != Guid.Empty)
                .ThenByDescending(f => f.assigneddeptid)
                .ThenBy(f => f.cdate)
                .ToList();

            if (!flows.Any())
            {
                result.message = L["ApprovalFlowNotFound"];
                return result;
            }

            // 建议直接用Select投影到DTO，若字段多可保留Map
            var finalFlows = _ObjectMapper.Map<List<ApprovalFlow>, List<ApprovalFlowDto>>(flows);

            foreach (var flow in finalFlows)
            {
                var cemplids = flow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                var approvernames = flow.assignedname.Split(';', StringSplitOptions.RemoveEmptyEntries);

                if (cemplids.Length > 1)
                {
                    var sb = new StringBuilder();
                    sb.Append($"{cemplids[0]}/{approvernames[0]}");
                    for (int i = 1; i < cemplids.Length; i++)
                    {
                        sb.Append($";{cemplids[i]}/{approvernames[i]}");
                    }
                    flow.aassignedemplid = sb.ToString();
                }
                else
                {
                    flow.aassignedemplid = $"{flow.aassignedemplid}/{flow.assignedname}";
                }
            }

            result.status = 1;
            result.data = finalFlows;
            return result;
        }

        /// <summary>
        /// 取得歷史簽核
        /// </summary>
        public async Task<Result<List<ApprovalFlowDto>>> GetHistoryApprovalFlow(string rno)
        {
            Result<List<ApprovalFlowDto>> result = new Result<List<ApprovalFlowDto>>();
            List<string> status = new List<string>
            {
                ERSConsts.FormStatus.Returned.ToValue(),
                ERSConsts.FormStatus.Approved.ToValue(),
                ERSConsts.FormStatus.Rejected.ToValue(),
                ERSConsts.FormStatus.Invited.ToValue()
            };
            List<ApprovalFlowDto> flows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == rno && status.Contains(f.status))
                .OrderBy(f => f.approvedate) // 先依 step 排序
                .ThenBy(f => f.step) // 再依 approvedate 排序
                .Select(f => new ApprovalFlowDto
                {
                    Id = f.Id,
                    rno = f.rno,
                    step = f.step,
                    stepname = f.stepname,
                    approveremplid = f.approveremplid,
                    approvername = f.approvername,
                    approverdeptid = f.approverdeptid,
                    aassignedemplid = f.aassignedemplid,
                    assignedname = f.assignedname,
                    assigneddeptid = f.assigneddeptid,
                    status = f.status,
                    nextflowid = f.nextflowid,
                    company = f.company,
                    cdate = f.cdate,
                    comment = f.comment,
                    approvedate = f.approvedate,
                    count = f.count,
                    order = f.order
                })
                .ToList();
            if (flows == null || flows.Count == 0)
            {
                result.status = 2;
                result.message = L["ApprovalFlowNotFound"];
                return result;
            }

            result.status = 1;
            result.data = flows;
            return result;
        }

        internal Result<T> errorResult<T>(Result<T> result, string message)
        {
            result.status = 2;
            result.message = message;
            return result;
        }

        /// <summary>
        /// 設定收款人簽核流程
        /// </summary>
        internal ApprovalFlow SetPayeeFlow(bool isBatch, CashHead cashHead, CashDetail cashDetail, ref decimal step)
        {
            Result<string> result = new Result<string>();
            ApprovalFlow newFlow = new ApprovalFlow();
            string payeeId = isBatch ? cashDetail.payeeid : cashHead.payeeId;
            string payeeName =  //簽核人姓名;
            newFlow.rno = cashHead.rno; //報銷單號
            newFlow.step = step; //簽核步驟順序
            newFlow.stepname = "Payee"; //簽核步驟名稱
            newFlow.aassignedemplid = payeeId; //簽核人工號
            newFlow.assignedname = _EmployeeInfoRepository.QueryByEmplid(payeeId).Result.name_a;
            newFlow.assigneddeptid =
                _EmployeeInfoRepository.QueryByEmplidOrEngName(payeeId).Result.FirstOrDefault().deptid; //簽核人部門代碼
            newFlow.status = "P"; //處理中
            newFlow.company = cashHead.company; //簽核公司別
            return newFlow;
        }

        /// <summary>
        /// 設定按照簽核情景加簽(主管前和主管後共用)
        /// </summary>
        internal ApprovalFlow SetAddSignFlow(string afterOrBefore, CashHead cashHead,
            ExpenseSenarioExtraStepsDto addSign, ref decimal step, ref decimal order)
        {
            ApprovalFlow newFlow = new ApprovalFlow();

            newFlow.rno = cashHead.rno; //報銷單號
            newFlow.step = step; //簽核步驟順序
            newFlow.order = order; //簽核步驟順序
            newFlow.stepname = afterOrBefore; //簽核步驟名稱
            newFlow.aassignedemplid = addSign.ApproverEmplid; //簽核人工號
            newFlow.assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(addSign.ApproverEmplid).Result
                .FirstOrDefault().name_a; //簽核人姓名
            newFlow.assigneddeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(addSign.ApproverEmplid).Result
                .FirstOrDefault().deptid; //簽核人部門代碼
            newFlow.status = "P"; //處理中
            newFlow.company = cashHead.company; //簽核公司別
            return newFlow;
        }

        /// <summary>
        /// 上級部門主管簽核 (CASH_3A)
        /// </summary>
        internal ApprovalFlow SetCash3aSignFlow(Signs sign, CashHead cashHead)
        {
            ApprovalFlow newFlow = new ApprovalFlow();

            newFlow.rno = cashHead.rno; //報銷單號
            newFlow.step = sign.seq; //簽核步驟順序
            newFlow.stepname = sign.step; //簽核步驟名稱
            newFlow.aassignedemplid = sign.emplid; //簽核人工號
            newFlow.assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(sign.emplid).Result.FirstOrDefault()
                .name_a; //簽核人姓名
            newFlow.assigneddeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(sign.emplid).Result.FirstOrDefault()
                .deptid; //簽核人部門代碼
            newFlow.status = "P"; //處理中
            newFlow.company = cashHead.company; //簽核公司別
            return newFlow;
        }

        List<ApprovalFlow> AdjustManagerFlowStep(List<ApprovalFlow> totalFlow, List<BDTreelevel> treeLevel,
            ref decimal step, decimal maxStep)
        {
            //調整主管簽核的step，補上有受款人或主管簽核人的step
            decimal tempStep = maxStep; //從最大步驟開始計算
            //收款人和费用情景主管前加签不合并
            List<ApprovalFlow> fixedFlow = totalFlow
                .Where(a => (a.stepname.Contains("Payee") || a.stepname.Contains("(BeforeFlag)") || a.stepname.Contains("Application"))).ToList();
            if (fixedFlow.Any())
            {
                foreach (var item in fixedFlow)
                {
                    totalFlow.ForEach(a =>
                    {
                        if (a.stepname == item.stepname)
                        {
                            a.stepname = item.stepname.Replace("(BeforeFlag)", "");
                            tempStep = a.step;
                        }
                        ;
                    });
                }
            }
            var fixedStepNames = fixedFlow.Select(f => f.stepname).ToHashSet();
            foreach (BDTreelevel level in treeLevel.OrderByDescending(a => a.levelnum))
            {
                // 先处理 CoHead，分组后只保留每个人的第一条
                var coHeadFlows = totalFlow
                    .Where(a => !fixedStepNames.Contains(a.stepname) && a.stepname == level.levelname + "(CoHead)")
                    .ToList();

                var coHeadGrouped = coHeadFlows
                    .GroupBy(f => f.aassignedemplid)
                    .Select(g => g.First())
                    .ToList();

                // 移除多余的 CoHead flow
                foreach (var flow in coHeadFlows)
                {
                    if (!coHeadGrouped.Contains(flow))
                    {
                        totalFlow.Remove(flow);
                    }
                }
                if (coHeadGrouped.Count > 0)
                {
                    ++tempStep;
                    totalFlow.ForEach(a =>
                    {
                        if (a.stepname == level.levelname + "(CoHead)") a.step = tempStep;
                    });
                }
                // 找出当前 level 下所有 flow
                var flowsAtLevel = totalFlow
                    .Where(a => !fixedStepNames.Contains(a.stepname) && a.stepname == level.levelname)
                    .ToList();

                // 按 aassignedemplid 分组，只保留每个人的第一条
                var grouped = flowsAtLevel
                    .GroupBy(f => f.aassignedemplid)
                    .Select(g => g.First())
                    .ToList();

                // 移除多余的 flow
                foreach (var flow in flowsAtLevel)
                {
                    if (!grouped.Contains(flow))
                    {
                        totalFlow.Remove(flow);
                    }
                }
                if (flowsAtLevel != null && flowsAtLevel.Count > 0)
                {
                    // 重新赋 step
                    ++tempStep;
                    totalFlow.ForEach(a =>
                    {
                        if (a.stepname == level.levelname) a.step = tempStep;
                    });
                }
                step = tempStep;
            }
            return totalFlow;
        }

        List<ApprovalFlow> AdjustManagerFlowStepNew(List<ApprovalFlow> totalFlow, List<BDTreelevel> treeLevel,
        ref decimal step, decimal maxStep)
        {
            //調整主管簽核的step，補上有受款人或主管簽核人的step
            decimal tempStep = maxStep; //從最大步驟開始計算
                                        //收款人和费用情景主管前加签不合并
            List<ApprovalFlow> fixedFlow = totalFlow
                .Where(a => (a.stepname.Contains("Payee") || a.stepname.Contains("(BeforeFlag)") || a.stepname.Contains("Application"))).ToList();
            if (fixedFlow.Any())
            {
                foreach (var item in fixedFlow)
                {
                    totalFlow.ForEach(a =>
                    {
                        if (a.stepname == item.stepname)
                        {
                            a.stepname = item.stepname.Replace("(BeforeFlag)", "");
                            tempStep = a.step;
                        }
                        ;
                    });
                }
            }
            var fixedStepNames = fixedFlow.Select(f => f.stepname).ToHashSet();
            foreach (BDTreelevel level in treeLevel.OrderByDescending(a => a.levelnum))
            {
                //先處理(CoHead)
                // 先处理 Concurrent Reviewer，分组后只保留每个人的第一条
                var coHeadFlows = totalFlow
                    .Where(a => !fixedStepNames.Contains(a.stepname) && a.stepname == level.levelname + "(CoHead)")
                    .ToList();
                // 移除多余的 CoHead flow
                foreach (var flow in coHeadFlows)
                {
                    if (!coHeadFlows.Contains(flow))
                    {
                        totalFlow.Remove(flow);
                    }
                }
                if (coHeadFlows.Count > 0)
                {
                    tempStep = ++tempStep;
                    totalFlow.ForEach(a =>
                    {
                        if (a.stepname == level.levelname + "(CoHead)")
                        {
                            a.step = tempStep;
                            a.stepname = level.levelname + "(CoHead)";
                        }
                    });
                }
                // 先处理 Concurrent Reviewer，分组后只保留每个人的第一条
                var concurrentReviewerFlows = totalFlow
                    .Where(a => !fixedStepNames.Contains(a.stepname) && a.stepname == level.levelname + "(Concurrent Reviewer)")
                    .ToList();

                var concurrentReviewerGrouped = concurrentReviewerFlows
                    .GroupBy(f => f.aassignedemplid)
                    .Select(g => g.First())
                    .ToList();

                // 移除多余的 CoHead flow
                foreach (var flow in concurrentReviewerFlows)
                {
                    if (!concurrentReviewerGrouped.Contains(flow))
                    {
                        totalFlow.Remove(flow);
                    }
                }
                if (concurrentReviewerGrouped.Count > 0)
                {
                    //多 Concurrent Reviewer   分先後,用step排序
                    totalFlow.OrderBy(a => a.step).ToList().ForEach(a =>
                    {
                        if (a.stepname == level.levelname + "(Concurrent Reviewer)")
                        {
                            tempStep = ++tempStep;
                            a.step = tempStep;
                            a.stepname = "Concurrent Reviewer";
                        }
                    });
                }
                // 找出当前 level 下所有 flow
                var flowsAtLevel = totalFlow
                    .Where(a => !fixedStepNames.Contains(a.stepname) && a.stepname == level.levelname)
                    .ToList();

                // 按 aassignedemplid 分组，只保留每个人的第一条
                var grouped = flowsAtLevel
                    .GroupBy(f => f.aassignedemplid)
                    .Select(g => g.First())
                    .ToList();

                // 移除多余的 flow
                foreach (var flow in flowsAtLevel)
                {
                    if (!grouped.Contains(flow))
                    {
                        totalFlow.Remove(flow);
                    }
                }
                if (flowsAtLevel != null && flowsAtLevel.Count > 0)
                {
                    // 重新赋 step
                    tempStep = ++tempStep;
                    totalFlow.ForEach(a =>
                    {
                        if (a.stepname == level.levelname) a.step = tempStep;
                    });
                }
                step = tempStep;
            }
            return totalFlow;
        }

        internal List<ApprovalFlow> SetAuditorFlow(List<ApprovalFlow> totalFlow, CashHead cashHead,
            List<ApprovalAudit> auditors, ref decimal step, ref decimal order)
        {
            List<ApprovalFlow> tempFlow = new List<ApprovalFlow>();
            decimal auditStepCount = 0; //計算增加幾次Auditor
            order = 0;
            var stepGroups = totalFlow
                .OrderBy(a => a.step)
                .ThenBy(a => a.order)
                .GroupBy(a => a.step)
                .ToList();

            foreach (var stepGroup in stepGroups)
            {
                bool isFirst = true;
                decimal noAuditStep = stepGroup.Key + auditStepCount;
                foreach (ApprovalFlow currentFlow in stepGroup)
                {
                    ApprovalAudit audit = auditors.FirstOrDefault(a => (a.emplid == currentFlow.aassignedemplid) &&
                                                        (a.formcode == "ALL" ||
                                                         a.formcode == cashHead.formcode) &&
                                                        (a.deptid == "ALL" || a.deptid == cashHead.deptid) &&
                                                        (a.company == cashHead.company));
                    if (audit != null)
                    {
                        var auditorEmployee = _EmployeeInfoRepository.QueryByEmplidOrEngName(audit.auditid).Result
                            .FirstOrDefault();

                        ApprovalFlow newFlow = new ApprovalFlow();
                        newFlow.rno = cashHead.rno; //報銷單號
                        newFlow.step = noAuditStep; //簽核步驟順序
                        newFlow.stepname = "Auditor"; //簽核步驟名稱
                        newFlow.aassignedemplid = audit.auditid; //簽核人工號
                        newFlow.assignedname = auditorEmployee?.name_a ?? ""; //簽核人姓名
                        newFlow.assigneddeptid = auditorEmployee?.deptid ?? ""; //簽核人部門代碼
                        newFlow.status = ERSConsts.FormStatus.FutureApproval.ToValue(); //處理中
                        newFlow.company = cashHead.company; //簽核公司別
                        order++;
                        newFlow.order = order;
                        tempFlow.Add(newFlow);
                        if (isFirst)
                        {
                            auditStepCount++;
                        }
                        isFirst = false;
                        order++;
                        currentFlow.order = order;
                        currentFlow.step = noAuditStep + 1;
                        tempFlow.Add(currentFlow);
                    }
                    else
                    {
                        currentFlow.step = noAuditStep;
                        order++;
                        currentFlow.order = order;
                        tempFlow.Add(currentFlow);
                    }
                }
            }
            step += decimal.ToInt32(auditStepCount);
            return tempFlow;
        }

        internal ApprovalFlow SetManagerFlow(List<BDTreelevel> treeLevel, CashHead cashHead, SignManager manager, ref decimal step)
        {
            ApprovalFlow newFlow = new ApprovalFlow();
            newFlow.rno = cashHead.rno; //報銷單號
            newFlow.step = step; //簽核步驟順序

            decimal signLevelDecimal;
            if (string.IsNullOrEmpty(manager.LevelName))
            {
                if (decimal.TryParse(manager.signlevel, out signLevelDecimal))
                {
                    newFlow.stepname = treeLevel
                        .Where(l => l.levelnum == signLevelDecimal)
                        .Select(l => l.levelname)
                        .FirstOrDefault(); //簽核步驟名稱
                }
                else
                {
                    newFlow.stepname = manager.LevelName;
                }
            }
            else
            {
                newFlow.stepname = manager.LevelName;
            }
            newFlow.aassignedemplid = manager.managerid; //簽核人工號
            // 避免查不到錯誤
            newFlow.assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(manager.managerid).Result
                .FirstOrDefault()?.name_a ?? ""; //簽核人姓名
            newFlow.assigneddeptid = manager.deptid; //簽核人部門代碼
            newFlow.status = ERSConsts.FormStatus.FutureApproval.ToValue(); //處理中
            newFlow.company = cashHead.company; //簽核公司別
            return newFlow;
        }

        //設定財務簽核流程
        async Task<Result<List<ApprovalFlow>>> SetFinFlow(List<ApprovalFlow> totalFlow, CashHead cashHead,
            SignDept maxAmountDept, List<FinancialApprover> finReview, decimal step, decimal order)
        {
            Result<List<ApprovalFlow>> result = new Result<List<ApprovalFlow>>();
            result.status = 2;
            string deptPlant = (await _EmpOrgRepository.WithDetailsAsync())
                .Where(o => o.deptid == maxAmountDept.deptid.Substring(0, 6))
                .Select(o => o.plant_id_a)
                .FirstOrDefault();

            var plantFilter = string.IsNullOrWhiteSpace(deptPlant)
                ? "ALL"
                : deptPlant;
            var cacategory = ERSConsts.FinancialApproverType.ReimbursementAdvance.ToValue();
            if (cashHead.formcode.Equals("CASH_X"))
            {
                cacategory = ERSConsts.FinancialApproverType.Payroll.ToValue();
            }
            else if (cashHead.formcode.Equals("CASH_5"))
            {
                cacategory = ERSConsts.FinancialApproverType.MassReimbersement.ToValue();
            }
            // 定义明确的筛选结果类型
            var filteredResults = finReview
                .Where(w => w.company == cashHead.company
                            && w.category == cacategory
                            && w.plant.Trim().ToLower() == plantFilter.ToLower()
                            && !string.IsNullOrWhiteSpace(w.approver_emplid))
                .Select(w => new { StepName = w.step_name, FinReview = w }) // 匿名类型
                .ToList();

            if (filteredResults == null || filteredResults.Count == 0)
            {
                filteredResults = finReview
                    .Where(w => w.company == cashHead.company
                                && w.category == cacategory
                                && w.plant.Trim().ToLower() == "all"
                                && !string.IsNullOrWhiteSpace(w.approver_emplid))
                    .Select(w => new { StepName = w.step_name, FinReview = w }) // 匿名类型
                    .ToList();
            }

            // 检查是否为空
            if (filteredResults == null || filteredResults.Count == 0)
            {
                result.message = L["FinReviewNotFound"];
                return result;
            }

            List<FinancialApprover> fin1 = filteredResults
                .Where(r => r.StepName == ERSConsts.FinanceSignType.Finance1.ToValue())
                .Select(r => r.FinReview)
                .ToList();
            // 检查是否为空
            if (fin1 == null || fin1.Count == 0)
            {
                result.message = L["FinReviewNotFound"];
                return result;
            }

            List<FinancialApprover> fin2 = filteredResults
                .Where(r => r.StepName == ERSConsts.FinanceSignType.Finance2.ToValue())
                .Select(r => r.FinReview)
                .ToList();

            List<EmployeeInfo> empInfo1 = new List<EmployeeInfo>();
            List<EmployeeInfo> empInfo2 = new List<EmployeeInfo>();

            // postview >> setp1
            var rv1List = fin1 != null ? fin1.Select(f => f.approver_emplid).Distinct().ToList() : new List<string>();
            empInfo1 = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(e => rv1List.Contains(e.emplid))
                .ToList();
            var validRv1 = fin1 != null
                ? fin1.Select(f => f.approver_emplid)
                    .Where(id => empInfo1.Any(e => e.emplid == id))
                    .Distinct()
                    .ToList()
                : new List<string>();
            string allRv1 = string.Join(";", validRv1);

            // fin2 >> setp2
            var rv2List = fin2 != null ? fin2.Select(f => f.approver_emplid).Distinct().ToList() : new List<string>();
            empInfo2 = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(e => rv2List.Contains(e.emplid))
                .ToList();
            var validRv2 = fin2 != null
                ? fin2.Select(f => f.approver_emplid)
                    .Where(id => empInfo2.Any(e => e.emplid == id))
                    .Distinct()
                    .ToList()
                : new List<string>();
            string allRv2 = string.Join(";", validRv2);

            // 新增簽核流程主檔
            if (allRv1 == "")
                return null;

            if (allRv1 != "")
            {
                ApprovalFlow newFlow = new ApprovalFlow();
                var empFilter = allRv1.Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => id.Trim())
                    .ToList();
                var rv1Names = validRv1.Select(id => empInfo1.FirstOrDefault(e => e.emplid == id)).Where(e => e != null)
                    .ToList();
                string allRv1Name = rv1Names != null
                    ? string.Join(";", rv1Names.Select(f => string.IsNullOrWhiteSpace(f.name_a) ? f.name : f.name_a))
                    : "";
                string allRv1Dept = rv1Names != null ? string.Join(";", rv1Names.Select(f => f.deptid)) : "";

                newFlow.rno = cashHead.rno; //報銷單號
                newFlow.step = step; //簽核步驟順序
                newFlow.stepname = ERSConsts.FinanceSignType.Finance1.ToValue(); //簽核步驟名稱
                newFlow.aassignedemplid = allRv1; //簽核人工號
                newFlow.assignedname = allRv1Name; //簽核人姓名
                newFlow.assigneddeptid = allRv1Dept; //簽核人部門代碼
                newFlow.status = ERSConsts.FormStatus.FutureApproval.ToValue(); //處理中
                newFlow.company = cashHead.company; //簽核公司別
                newFlow.order = order;
                totalFlow.Add(newFlow);
            }

            if (allRv1 != "" && allRv2 != "")
            {
                //要有會計一才能有會計二
                ApprovalFlow newFlow = new ApprovalFlow();
                var empFilter = allRv2.Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => id.Trim())
                    .ToList();
                var rv2Names = validRv2.Select(id => empInfo2.FirstOrDefault(e => e.emplid == id)).Where(e => e != null)
                    .ToList();
                string allRv2Name = rv2Names != null
                    ? string.Join(";", rv2Names.Select(f => string.IsNullOrWhiteSpace(f.name_a) ? f.name : f.name_a))
                    : "";
                string allRv2Dept = rv2Names != null ? string.Join(";", rv2Names.Select(f => f.deptid)) : "";
                newFlow.rno = cashHead.rno; //報銷單號
                newFlow.step = step + 1; //簽核步驟順序
                newFlow.stepname = ERSConsts.FinanceSignType.Finance2.ToValue(); //簽核步驟名稱
                newFlow.aassignedemplid = allRv2; //簽核人工號
                newFlow.assignedname = allRv2Name; //簽核人姓名
                newFlow.assigneddeptid = allRv2Dept; //簽核人部門代碼
                newFlow.status = ERSConsts.FormStatus.FutureApproval.ToValue(); //處理中
                newFlow.company = cashHead.company; //簽核公司別
                newFlow.order = order + 1;
                totalFlow.Add(newFlow);
            }

            result.status = 1;
            result.data = totalFlow;
            return result;
        }

        async Task<Result<List<SignDept>>> ProcessSignDeptAsync(CashHead head, List<CashDetail> details, List<BDSenarioDto> senario, List<BDSignlevel> signLevels)
        {
            Result<List<SignDept>> result = new Result<List<SignDept>>();
            result.status = 2;
            // 1. 根據 deptid 分群並計算總金額以及統計expcode
            // 1. 将 details 转换成新的 CashDetailDto 列表，同时处理 deptid 为 JSON 的情况
            var newDetails = details.SelectMany(detail =>
            {
                // 检查 deptid 是否为 JSON 格式
                var deptInfo = detail.deptid.StartsWith("[") && detail.deptid.EndsWith("]")
                    ? JsonConvert.DeserializeObject<List<departCost>>(detail.deptid)
                    : null;

                if (deptInfo != null)
                {
                    // JSON 格式的情况：生成多个 CashDetailDto
                    return deptInfo.Select(item => new CashDetailDto()
                    {
                        formcode = detail.formcode,
                        deptid = item.deptId,
                        flag = detail.flag,
                        amount = item.amount,
                        baseamt = item.baseamount,
                        senarioid = detail.senarioid,
                        Id = Guid.NewGuid(),
                        expcode = detail.expcode
                    });
                }
                else
                {
                    // 非 JSON 格式，直接映射
                    return new[] { _ObjectMapper.Map<CashDetail, CashDetailDto>(detail) };
                }
            }).ToList();
            //折让单要认为是负数金额
            List<SignDept> signDept = newDetails
                .GroupBy(d => d.deptid)
                .Select(g => new SignDept
                {
                    deptid = g.Key,
                    amount = g.Sum(d =>
                        string.Equals(d.expcode, ERSConsts.ExpenseCodeEnum.EXP56.ToString(), StringComparison.OrdinalIgnoreCase)
                            ? -Math.Abs(d.baseamt ?? 0)
                            : (d.baseamt ?? 0)),
                    senarioLevel = g.Select(x => x.senarioid)
                        .Where(id => id.HasValue) // 過濾掉 null 的 senarioid
                        .Select(id => id.Value) // 將 Guid? 轉為 Guid
                        .Distinct()
                        .Join(senario, id => id, s => s.Id, (id, s) => s.auditlevelcode) // 假設 auditlevelcode 是 Guid 格式
                        .ToArray()
                }).ToList();
            if (head.formcode == "CASH_5")//廠商與總務報銷 核決部門用申請入的部門
            {
                var sumamount = signDept.Sum(d => d.amount);
                //修改signDept每一條金額為總金額，部門為head.deptid,
                foreach (var item in signDept)
                {
                    item.deptid = head.deptid;
                    item.amount = sumamount;
                }
            }
            else if (head.formcode == "CASH_4")//批量報銷
            {
                //查看是否是費用分攤，如果是費用分攤，走申請人的部門
                AppConfig appConfig = await _AppConfigRepository.GetValue("ExpenseSignByApplicationDept");
                BDExpenseSenario bDExpenseSenario = await _BdExpenseSenarioRepository.GetBDExpById(newDetails.FirstOrDefault().senarioid);
                if (appConfig != null && bDExpenseSenario != null)
                {
                    if (appConfig.value.Split(",").Contains(bDExpenseSenario.expensecode))
                    {
                        signDept = new List<SignDept> {
                            new SignDept {
                                deptid=head.deptid,
                                amount=signDept.Sum(d=>d.amount),
                                senarioLevel=signDept.FirstOrDefault().senarioLevel
                            }
                        };
                    }
                }
            }
            //判斷所有部門都是有效的,篩選出是否有無效的部門
            List<string> allDeptIds = signDept.Select(s => s.deptid).Distinct().ToList();
            List<BDVirtualDept> virtualDepts = await _BDVirtualDeptRepository.GetVirtualDeptsByCompanyAndDeptids(head.company, allDeptIds);
            // 虚拟部门的deptid列表
            bool isVirtual = false;
            if (virtualDepts.Any())
            {
                isVirtual = true;
                string deptid = head.deptid;
                // 廠商與總務報銷 批量報銷走申請入部門，其他走收款人部門
                if (head.formcode != "CASH_4" && head.formcode != "CASH_5")
                {
                    EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(head.payeeId);
                    deptid = employeeInfo != null ? employeeInfo.deptid : head.deptid;
                }
                var sumamount = signDept.Sum(d => d.amount);
                //修改signDept每一條金額為總金額，部門為head.deptid,
                foreach (var item in signDept)
                {
                    item.deptid = deptid;
                    item.amount = sumamount;
                }
            }
            // 2. 根據expcode，amount和signLevels計算簽核項目和簽核等級
            foreach (SignDept dept in signDept)
            {
                string bestSignItem = null;
                List<string> collectedSignLevels = new List<string>();
                decimal minSignLevel = 100;
                //判断此部门有没有设定特殊核决权限
                // 過濾 SignLevel
                List<EmpOrg> empOrgs = await _EmpOrgRepository.GetDeptidListByTreeLevel(dept.deptid, 9) ?? new List<EmpOrg>();

                foreach (var signItem in dept.senarioLevel.Distinct())
                {
                    List<BDSignlevel> deptLevels = signLevels
                    .Where(sl =>
                        sl.item == signItem && sl.money <= dept.amount && sl.company == head.company &&
                       (empOrgs.Select(w => w.deptid).Contains(sl.deptid) || sl.deptid == dept.deptid))
                    .OrderBy(sl => int.Parse(sl.signlevel))
                    .ToList();
                    if (deptLevels.Any())
                    {
                        List<EmpOrg> empOrgAll = await _EmpOrgRepository.GetDeptidListByTreeLevel(dept.deptid, 2) ?? new List<EmpOrg>();
                        deptLevels = signLevels
                        .Where(sl =>
                            sl.item == signItem && sl.money <= dept.amount && sl.company == head.company &&
                           (empOrgAll.Select(w => w.deptid).Contains(sl.deptid) || sl.deptid == dept.deptid))
                        .OrderBy(sl => int.Parse(sl.signlevel))
                        .ToList();
                        bestSignItem = signItem;
                        collectedSignLevels.AddRange(deptLevels.Select(sl => sl.signlevel));
                    }
                    else
                    {
                        // 過濾 SignLevel
                        List<BDSignlevel> applicableLevels = signLevels
                            .Where(sl => sl.item == signItem && sl.money <= dept.amount && sl.company == head.company)
                            .OrderByDescending(sl => int.Parse(sl.signlevel)) // 按照 signlevel 升序排列
                            .ToList();

                        if (applicableLevels.Any())
                        {
                            if (bestSignItem == null)
                            {
                                collectedSignLevels.AddRange(applicableLevels.Select(sl => sl.signlevel));
                                minSignLevel = applicableLevels.Min(sl => int.Parse(sl.signlevel));
                                bestSignItem = signItem;
                            }
                            else
                            {
                                if (applicableLevels.Min(sl => int.Parse(sl.signlevel)) < minSignLevel)
                                {
                                    collectedSignLevels.Clear();
                                    collectedSignLevels.AddRange(applicableLevels.Select(sl => sl.signlevel));
                                    minSignLevel = applicableLevels.Min(sl => int.Parse(sl.signlevel));
                                    bestSignItem = signItem;
                                }
                            }
                        }
                        else
                        {
                            result.message = String.Format(L["SignLevelDetailNotFound"], signItem);
                            return result;
                        }
                    }
                }
                dept.signitem = bestSignItem ?? string.Empty;
                // 預設值為 100 避免空集合錯誤
                var minValue = collectedSignLevels.Any() ? collectedSignLevels.Select(x => Convert.ToInt32(x)).Min() : 100;
                dept.signlevel = minValue.ToString();
                // 宴客交际费 不符合的情况，要签到BG
                if (head.formcode == "CASH_2A" && details.FirstOrDefault().isaccordcost == "N")
                {
                    if (int.Parse(dept.signlevel) > 4)
                    {
                        dept.signlevel = "4";
                    }
                }
            }
            if (head.formcode == "CASH_5")//廠商與總務報銷 核決部門用申請入的部門
            {
                // 取所有 signlevel 的最小值（需先转为 int 比较）
                var minSignLevel = signDept
                    .Where(x => !string.IsNullOrEmpty(x.signlevel))
                    .Select(x => int.Parse(x.signlevel))
                    .DefaultIfEmpty(100) // 防止 signDept 为空时报错
                    .Min()
                    .ToString();
                signDept = new List<SignDept> {
                            new SignDept {
                                deptid=head.deptid,
                                amount=signDept.FirstOrDefault().amount,
                                signlevel=minSignLevel
                            }
                };
            }
            //虛擬的取最高的Level
            if (isVirtual)
            {
                // 取所有 signlevel 的最小值（需先转为 int 比较）
                var minSignLevel = signDept
                    .Where(x => !string.IsNullOrEmpty(x.signlevel))
                    .Select(x => int.Parse(x.signlevel))
                    .DefaultIfEmpty(100) // 防止 signDept 为空时报错
                    .Min()
                    .ToString();
                signDept = new List<SignDept> {
                            new SignDept {
                                deptid=signDept.FirstOrDefault().deptid,
                                amount=signDept.FirstOrDefault().amount,
                                signlevel=minSignLevel
                            }
                };
            }
            result.status = 1;
            result.data = signDept;
            return result;
        }

        async internal Task<List<SignManager>> ProcessSignManager(SignDept signDept, string payeeId, string company)
        {
            List<SignManager> signManager = new List<SignManager>();
            List<OrganizationHead> organizationHeads = await GetDummyOrganizationHeadListAndCoo(signDept.deptid?.Substring(0, 6), null, 100, -99, true);
            string DefaultsignLevel = signDept.signlevel ?? "100";
            int signLevel = int.Parse(DefaultsignLevel);
            int maxLevel = organizationHeads.Max(x => x.TreeLevelNum);
            if (signLevel > maxLevel)//要簽核層級 小於核決部門最低層級時，直接取最低層級
            {
                signLevel = maxLevel;
            }
            var orderedOrgs = organizationHeads.OrderByDescending(x => x.TreeLevelNum).ToList();
            bool hasEqual = orderedOrgs.Any(x => x.TreeLevelNum == signLevel);

            if (hasEqual)
            {
                foreach (var org in organizationHeads)
                {
                    if (org.TreeLevelNum >= signLevel)
                    {
                        string managerid = org.Emplid;
                        if (company.Equals("WTX"))
                        {
                            if (signDept.deptid == "150Q00" && managerid == "9103881")
                            {
                                managerid = "9601029";//Michael Tseng授权Yayu Hsu
                            }
                            else if (signDept.deptid == "ER0000" && managerid == "9903008")
                            {
                                managerid = "8906031";//Stewart Cheng授权Eagle Lee
                            }
                        }
                        signManager.Add(new SignManager
                        { deptid = org.Deptid, signlevel = org.LevelName == "Co-COO" ? "3.5" : org.TreeLevelNum.ToString(), managerid = managerid, LevelName = org.LevelName });
                    }
                }
            }
            else
            {
                bool signedLower = false;
                bool isfirst = true;
                int lastLeavl = 100;
                foreach (var org in organizationHeads)
                {
                    //不是第一次進入 且 已經簽過低層級主管
                    if (!isfirst && lastLeavl != org.TreeLevelNum)
                    {
                        signedLower = true;
                        break;
                    }
                    string managerid = org.Emplid;
                    if (company.Equals("WTX"))
                    {
                        if (signDept.deptid == "150Q00" && managerid == "9103881")
                        {
                            managerid = "9601029";//Michael Tseng授权Yayu Hsu
                        }
                        else if (signDept.deptid == "ER0000" && managerid == "9903008")
                        {
                            managerid = "8906031";//Stewart Cheng授权Eagle Lee
                        }
                    }
                    if (org.TreeLevelNum > signLevel)
                    {
                        signManager.Add(new SignManager
                        { deptid = org.Deptid, signlevel = org.LevelName == "Co-COO" ? "3.5" : org.TreeLevelNum.ToString(), managerid = managerid, LevelName = org.LevelName });
                    }
                    else if (!signedLower && org.TreeLevelNum < signLevel)
                    {
                        if (isfirst)
                        {
                            lastLeavl = org.TreeLevelNum;
                        }
                        isfirst = false;
                        signManager.Add(new SignManager
                        { deptid = org.Deptid, signlevel = org.LevelName == "Co-COO" ? "3.5" : org.TreeLevelNum.ToString(), managerid = managerid, LevelName = org.LevelName });
                    }
                }
            }

            signManager = await AppendEscalatedManagerForLastPayee(signManager, payeeId, signLevel);
            return signManager;
        }

        async internal Task<List<SignManager>> ProcessSignManagerNew(List<BDTreelevel> treeLevel, SignDept signDept, string payeeId, string company, EmployeeInfo jenet = null)
        {
            List<SignManager> signManager = new List<SignManager>();
            List<OrganizationHead> organizationHeads = await GetOrganizationHeadListAndCoo(signDept.deptid?.Substring(0, 6), 100, -99, true, true);
            if (jenet != null && !organizationHeads.Any(head =>
                    string.Equals(head.Emplid, jenet.emplid, StringComparison.OrdinalIgnoreCase)))
            {
                organizationHeads.Add(new OrganizationHead
                {
                    Emplid = jenet.emplid,
                    Name = jenet.name,
                    NickName = jenet.name_a,
                    Deptid = jenet.deptid,
                    TreeLevelNum = 7,
                    LevelName = "Division",
                    IsCoHead = false,
                    IsVirtual = false
                });
            }
            string DefaultsignLevel = signDept.signlevel ?? "100";
            int signLevel = int.Parse(DefaultsignLevel);
            int maxLevel = organizationHeads.Max(x => x.TreeLevelNum);
            if (signLevel > maxLevel)//要簽核層級 小於核決部門最低層級時，直接取最低層級
            {
                signLevel = maxLevel;
            }
            var orderedOrgs = organizationHeads.OrderByDescending(x => x.TreeLevelNum).ToList();
            bool hasEqual = orderedOrgs.Any(x => x.TreeLevelNum == signLevel);
            //CoHead  Concurrent Reviewer
            if (hasEqual)
            {
                foreach (var org in organizationHeads)
                {
                    if (org.TreeLevelNum >= signLevel)
                    {
                        string managerid = org.Emplid;
                        if (company.Equals("WTX"))
                        {
                            if (signDept.deptid == "150Q00" && managerid == "9103881")
                            {
                                managerid = "9601029";//Michael Tseng授权Yayu Hsu
                            }
                            else if (signDept.deptid == "ER0000" && managerid == "9903008")
                            {
                                managerid = "8906031";//Stewart Cheng授权Eagle Lee
                            }
                        }
                        string levelName = org.LevelName;
                        if (org.IsVirtual)
                        {
                            string stepname = treeLevel
                                    .Where(l => l.levelnum == org.TreeLevelNum)
                                    .Select(l => l.levelname)
                                    .FirstOrDefault();
                            levelName = stepname + "(Concurrent Reviewer)";
                        }
                        if (org.IsCoHead)
                        {
                            string stepname = treeLevel.Where(l => l.levelnum == org.TreeLevelNum)
                                               .Select(l => l.levelname).FirstOrDefault();
                            levelName = stepname + "(CoHead)";
                        }
                        signManager.Add(new SignManager
                        { deptid = org.Deptid, signlevel = org.LevelName == "Co-COO" ? "3.5" : org.TreeLevelNum.ToString(), managerid = managerid, LevelName = levelName });
                    }
                }
            }
            else
            {
                bool signedLower = false;
                bool isfirst = true;
                int lastLeavl = 100;
                foreach (var org in organizationHeads)
                {
                    //不是第一次進入 且 已經簽過低層級主管
                    if (!isfirst && lastLeavl != org.TreeLevelNum)
                    {
                        signedLower = true;
                        break;
                    }
                    string managerid = org.Emplid;
                    if (company.Equals("WTX"))
                    {
                        if (signDept.deptid == "150Q00" && managerid == "9103881")
                        {
                            managerid = "9601029";//Michael Tseng授权Yayu Hsu
                        }
                        else if (signDept.deptid == "ER0000" && managerid == "9903008")
                        {
                            managerid = "8906031";//Stewart Cheng授权Eagle Lee
                        }
                    }
                    string levelName = org.IsVirtual ? org.LevelName + "(Concurrent Reviewer)" : org.LevelName;
                    if (org.IsCoHead)
                    {
                        string stepname = treeLevel.Where(l => l.levelnum == org.TreeLevelNum)
                                           .Select(l => l.levelname).FirstOrDefault();
                        levelName = stepname + "(CoHead)";
                    }
                    if (org.TreeLevelNum > signLevel)
                    {
                        signManager.Add(new SignManager
                        { deptid = org.Deptid, signlevel = org.LevelName == "Co-COO" ? "3.5" : org.TreeLevelNum.ToString(), managerid = managerid, LevelName = levelName });
                    }
                    else if (!signedLower && org.TreeLevelNum < signLevel)
                    {
                        if (isfirst)
                        {
                            lastLeavl = org.TreeLevelNum;
                        }
                        isfirst = false;
                        signManager.Add(new SignManager
                        { deptid = org.Deptid, signlevel = org.LevelName == "Co-COO" ? "3.5" : org.TreeLevelNum.ToString(), managerid = managerid, LevelName = levelName });
                    }
                }
            }

            signManager = await AppendEscalatedManagerForLastPayee(signManager, payeeId, signLevel);
            return signManager;
        }

        async Task<List<SignManager>> AppendEscalatedManagerForLastPayee(List<SignManager> signManager, string payeeId, decimal signLevel)
        {
            if (signManager == null || signManager.Count == 0 || string.IsNullOrWhiteSpace(payeeId))
            {
                return signManager;
            }

            SignManager lastManager = signManager.LastOrDefault();
            if (lastManager == null || !string.Equals(lastManager.managerid, payeeId, StringComparison.OrdinalIgnoreCase))
            {
                return signManager;
            }

            if (string.IsNullOrWhiteSpace(lastManager.deptid))
            {
                return signManager;
            }

            if (!decimal.TryParse(lastManager.signlevel, out decimal lastSignLevel) || lastSignLevel > signLevel)
            {
                return signManager;
            }

            // Co-COO last step uses direct supervisor instead of upper org manager.
            if (string.Equals(lastManager.LevelName, "Co-COO", StringComparison.OrdinalIgnoreCase))
            {
                EmployeeInfo cooEmp = await _EmployeeInfoRepository.QueryByEmplid(lastManager.managerid);
                if (!string.IsNullOrWhiteSpace(cooEmp?.supervisor_id))
                {
                    bool existedCooSupervisor = signManager.Any(x => x.deptid == lastManager.deptid && x.managerid == cooEmp.supervisor_id);
                    if (!existedCooSupervisor)
                    {
                        signManager.Add(new SignManager
                        {
                            deptid = lastManager.deptid,
                            signlevel = "3",
                            managerid = cooEmp.supervisor_id,
                            LevelName = string.Empty
                        });
                    }
                }
                return signManager;
            }

            EmpOrg emporg = (await _EmpOrgRepository.WithDetailsAsync()).FirstOrDefault(e => e.deptid == lastManager.deptid);
            if (string.IsNullOrWhiteSpace(emporg?.uporg_code_a))
            {
                return signManager;
            }

            string upDeptId = emporg.uporg_code_a;
            EmpOrg empUp = (await _EmpOrgRepository.WithDetailsAsync()).FirstOrDefault(e => e.deptid == upDeptId);
            if (empUp == null || string.IsNullOrWhiteSpace(empUp.manager_id))
            {
                return signManager;
            }

            bool existed = signManager.Any(x => x.deptid == empUp.deptid && x.managerid == empUp.manager_id);
            if (!existed)
            {
                signManager.Add(new SignManager
                {
                    deptid = empUp.deptid,
                    signlevel = empUp.tree_level.ToString(),
                    managerid = empUp.manager_id,
                    LevelName = string.Empty
                });
            }

            return signManager;
        }

        async Task<bool> CheckIsFlowOnGoing(string rno)
        {
            List<ApprovalFlow> hasFLow = (await _ApprovalFlowRepository.GetApprovalFlowByRno(rno)).Where(x =>
                x.status == ERSConsts.FormStatus.PendingApproval.ToValue() ||
                x.status == ERSConsts.FormStatus.FutureApproval.ToValue()).ToList();
            if (hasFLow.Any()) return true;
            return false;
        }

        // 查詢最大 step
        async Task<decimal> GetMaxStep(string rno)
        {
            List<ApprovalFlow> hasFLow = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
            decimal maxStep = hasFLow.Any() ? hasFLow.Max(x => x.step) : 0;
            return maxStep;
        }

        // 查詢最大 Count
        async Task<decimal> GetMaxCount(string rno)
        {
            List<ApprovalFlow> hasFLow = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
            decimal maxStep = hasFLow.Any() ? hasFLow.Max(x => x.count) : 0;
            return maxStep;
        }

        // 查詢最大 Order
        async Task<decimal> GetMaxOrder(string rno)
        {
            List<ApprovalFlow> hasFLow = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
            decimal maxOrder = hasFLow.Any() ? hasFLow.Max(x => x.order) : 0;
            return maxOrder;
        }
        //查詢最大無效step
        async Task<decimal> GetMaxStepWithX(string rno)
        {
            List<ApprovalFlow> hasFLow = (await _ApprovalFlowRepository.GetApprovalFlowByRno(rno))
                .Where(x => x.status == "X").ToList();
            decimal maxStep = hasFLow.Any() ? hasFLow.Max(x => x.step) : 0;
            return maxStep;
        }

        //獲取報銷情景額外加簽步驟
        async Task<BDSenarioDto> GetBDSenarioExtraSteps(BDExpenseSenario bDExpenseSenario)
        {
            BDSenarioDto bDSenarioDto = _ObjectMapper.Map<BDExpenseSenario, BDSenarioDto>(bDExpenseSenario);
            List<ExpenseSenarioExtraSteps> extraSteps =
                await _expenseSenarioExtraStepsRepository.GetExpenseSenarioExtraStepsByBdexpId(bDExpenseSenario.Id);
            if (extraSteps == null)
            {
                return bDSenarioDto;
            }

            bDSenarioDto.extraSteps =
                _ObjectMapper.Map<List<ExpenseSenarioExtraSteps>, List<ExpenseSenarioExtraStepsDto>>(extraSteps);
            return bDSenarioDto;
        }

        // 预支延期申请流程
        async Task<Result<List<Signs>>> GetDeferrChargeSign(CashHead list)
        {
            var result = new Result<List<Signs>> { status = 2 };
            int signLevel = list.CashDetailList.Max(i => i.delaydays) > 30 ? 7 : 9;

            var empOrgs = await GetEmpOrgs(list.deptid, signLevel);
            if (!empOrgs.Any())
            {
                result.message = "Not find approved officer(deferred sign)";
                return result;
            }

            var signs = empOrgs
                .Where(e => e.tree_level == 7 || e.tree_level == 9)
                .Select(e => new Signs(
                    e.manager_id,
                    e.tree_level == 9 ? "Department" : "Division",
                    e.tree_level == 9 ? 1 : 2))
                .ToList();

            signs.ForEach(s => s.SetCUser(list.cuser));

            result.status = 1;
            result.data = signs;
            return result;
        }

        async Task<List<EmpOrg>> GetEmpOrgs(string deptid, int signLevel)
        {
            var orgList = new List<EmpOrg>();
            var current = await (await _EmpOrgRepository.WithDetailsAsync())
                .Where(i => i.deptid == deptid)
                .AsNoTracking()
                .FirstAsync();

            if (current.tree_level == 7 || current.tree_level == 9)
                orgList.Add(current);

            if (current.tree_level > signLevel)
                orgList.AddRange(await GetEmpOrgs(current.uporg_code_a, signLevel));

            return orgList;
        }

        private static bool IsAssignedToAnyUser(string assignedEmplids, HashSet<string> userIds)
        {
            if (string.IsNullOrWhiteSpace(assignedEmplids))
            {
                return false;
            }

            return assignedEmplids
                .Split(';', StringSplitOptions.RemoveEmptyEntries)
                .Select(id => id.Trim())
                .Any(id => userIds.Contains(id));
        }

        /// <summary>
        /// 入帳清單簽核同意
        /// </summary>
        public async Task<Result<string>> BatchApprovePost(EntrySignParamDto signParamsDto)
        {
            Result<string> result = new Result<string>();

            var rnoList = signParamsDto.rnoList;
            var proxyList = await _proxyRepository.GetProxy(signParamsDto.userId);//获取代理了哪些人
            var allUserIds = new HashSet<string>(
                proxyList.Where(id => !string.IsNullOrWhiteSpace(id)).Select(id => id.Trim()),
                StringComparer.OrdinalIgnoreCase)
            {
                signParamsDto.userId
            };

            var comment = signParamsDto.approveRemark;
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(signParamsDto.userId);
            bool isReverse = false;
            //默认步骤为入账确认
            string stepname = ERSConsts.FinanceSignType.PostReview.ToValue();
            foreach (var rno in signParamsDto.rnoList)
            {


                var cashHeadupdate = (await _cashHeadRepository.WithDetailsAsync()).Where(w => w.rno == rno && (w.status == ERSConsts.FormStatus.Posted.ToValue() || w.status == ERSConsts.FormStatus.Approved.ToValue() || w.status == ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue() || w.status == ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue())).FirstOrDefault();

                if (signParamsDto.signType == ERSConsts.FinanceSignType.ReverseReview.ToValue())
                {
                    List<CashCarryhead> data = await _CashCarryheadRepository.getReversingData(rno, ERSConsts.CashCarryDetailStatusEnum.Reversing‌.ToString());
                    foreach (var CashCarryhead in data)
                    {
                        CashCarryhead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.ApprovedReversed‌.ToString();
                        await _CashCarryheadRepository.UpdateAsync(CashCarryhead);
                    }
                    stepname = ERSConsts.FinanceSignType.ReverseReview.ToValue();
                    isReverse = true;
                    //判斷是否有入账确认的流程，如果有，改為取消狀態
                    List<ApprovalFlow> approvalFlows = await (await _ApprovalFlowRepository.WithDetailsAsync()).
                        Where(w => w.rno == rno && w.stepname == ERSConsts.FinanceSignType.PostReview.ToValue()
                        && w.status == ERSConsts.FormStatus.PendingApproval.ToValue()).AsNoTracking()
                        .ToListAsync();
                    approvalFlows.ForEach(f =>
                    {
                        f.status = ERSConsts.FormStatus.Rejected.ToValue();
                        f.approveremplid = signParamsDto.userId;
                        f.approvername = employeeInfo?.name_a;
                        f.approverdeptid = employeeInfo?.deptid;
                        f.approvedate = DateTime.Now;
                        f.comment = "Reversed Approved，Post Review Auto Rejected";
                        f.mdate = DateTime.Now;
                        f.muser = signParamsDto.userId;
                    });
                    await _ApprovalFlowRepository.UpdateManyAsync(approvalFlows);

                    cashHeadupdate.status = ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue();
                    cashHeadupdate.muser = signParamsDto.userId;
                    cashHeadupdate.mdate = DateTime.Now;

                    await _cashHeadRepository.UpdateAsync(cashHeadupdate);
                }
                else
                {

                    cashHeadupdate.status = ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue();
                    cashHeadupdate.muser = signParamsDto.userId;
                    cashHeadupdate.mdate = DateTime.Now;

                    await _cashHeadRepository.UpdateAsync(cashHeadupdate);
                    isReverse = false;
                }
                var approvalFlowList = (await (await _ApprovalFlowRepository.WithDetailsAsync())
                        .Where(approvalFlow => approvalFlow.rno == rno && approvalFlow.stepname == stepname)
                        .ToListAsync())
                    .Where(approvalFlow => IsAssignedToAnyUser(approvalFlow.aassignedemplid, allUserIds))
                    .ToList();
                foreach (var item in approvalFlowList)
                {
                    item.status = ERSConsts.FormStatus.Approved.ToValue();
                    item.comment = comment;
                    item.approveremplid = signParamsDto.userId;
                    item.approvername = employeeInfo?.name_a;
                    item.approverdeptid = employeeInfo?.deptid;
                    item.approvedate = DateTime.Now;
                    item.mdate = DateTime.Now;
                    item.muser = signParamsDto.userId;
                }

                await _ApprovalFlowRepository.UpdateManyAsync(approvalFlowList);
                if (approvalFlowList != null && isReverse)//回转
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHeadupdate.company,
                            formcode = cashHeadupdate.formcode,
                            rno = cashHeadupdate.rno,
                            signUser = signParamsDto.userId,
                            remark = comment,
                            cuser = cashHeadupdate.cuser,
                            cdate = (cashHeadupdate.cdate ?? DateTime.Now).ToString("yyyy-MM-dd")
                        };
                        await _MailDomainService.ApprovedReversingEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHeadupdate.rno, ex, cashHeadupdate.company, cashHeadupdate.formcode, signParamsDto.userId, "BatchApprovePost-回转同意通知", "ApprovedReversingEmail");
                    }
                }
                else if (approvalFlowList != null && !isReverse)//入账确认同意邮件
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHeadupdate.company,
                            formcode = cashHeadupdate.formcode,
                            rno = cashHeadupdate.rno,
                            signUser = cashHeadupdate.cuser,
                            remark = comment,
                            cuser = cashHeadupdate.cuser,
                        };
                        await _MailDomainService.AgreeCreditEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHeadupdate.rno, ex, cashHeadupdate.company, cashHeadupdate.formcode, cashHeadupdate.cuser, "BatchApprovePost-入账清单签核同意", "AgreeCreditEmail");
                    }
                }
            }
            result.status = 1;
            result.message = L["signSucess"];
            return result;
        }

        /// <summary>
        /// 入帳清單簽核駁回
        /// </summary>
        public async Task<Result<string>> BatchRejectPost(EntrySignParamDto signParamsDto)
        {
            Result<string> result = new Result<string>();

            var rnoList = signParamsDto.rnoList;
            var userID = signParamsDto.userId;
            var proxyList = await _proxyRepository.GetProxy(signParamsDto.userId);
            var allUserIds = new HashSet<string>(
                proxyList.Where(id => !string.IsNullOrWhiteSpace(id)).Select(id => id.Trim()),
                StringComparer.OrdinalIgnoreCase)
            {
                signParamsDto.userId
            };
            var comment = signParamsDto.approveRemark;
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(signParamsDto.userId);
            bool isReverse = false;

            //默认步骤为入账确认
            string stepname = ERSConsts.FinanceSignType.PostReview.ToValue();
            foreach (var rno in signParamsDto.rnoList)
            {
                // 不同簽核駁回時間點狀態不同用rno直接取
                var cashHead = (await _cashHeadRepository.ReadCashHeadsByNo(rno));
                List<CashCarryhead> data = await _CashCarryheadRepository.getReversingData(rno, ERSConsts.CashCarryDetailStatusEnum.Reversing‌.ToString());
                if (data.Count > 0)
                {
                    foreach (var CashCarryhead in data)
                    {
                        CashCarryhead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
                        await _CashCarryheadRepository.UpdateAsync(CashCarryhead);
                    }
                    stepname = ERSConsts.FinanceSignType.ReverseReview.ToValue();
                    isReverse = true;
                }
                else
                {
                    //C:如果是入账确认：修改申请单状态
                    cashHead.status = ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue();
                    cashHead.muser = signParamsDto.userId;
                    cashHead.mdate = DateTime.Now;

                    await _cashHeadRepository.UpdateAsync(cashHead);
                    isReverse = false;
                }

                var approvalFlowList = (await (await _ApprovalFlowRepository.WithDetailsAsync())
                        .Where(approvalFlow => approvalFlow.rno == rno && approvalFlow.stepname == stepname)
                        .ToListAsync())
                    .Where(approvalFlow => IsAssignedToAnyUser(approvalFlow.aassignedemplid, allUserIds))
                    .ToList();
                foreach (var item in approvalFlowList)
                {
                    item.status = ERSConsts.FormStatus.Rejected.ToValue();
                    item.comment = comment;
                    item.approveremplid = signParamsDto.userId;
                    item.approvername = employeeInfo?.name_a;
                    item.approverdeptid = employeeInfo?.deptid;
                    item.approvedate = DateTime.Now;
                    item.mdate = DateTime.Now;
                    item.muser = signParamsDto.userId;
                }
                await _ApprovalFlowRepository.UpdateManyAsync(approvalFlowList);

                if (approvalFlowList != null && isReverse)//回转签核驳回
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            formcode = cashHead.formcode,
                            rno = cashHead.rno,
                            signUser = userID,
                            remark = comment,
                            cuser = cashHead.cuser,
                        };
                        await _MailDomainService.RejectReversingEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, userID, "BatchRejectPost-回转签核驳回", "RejectReversingEmail");
                    }
                }
                else if (approvalFlowList != null && !isReverse)//入账确认签核驳回
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            formcode = cashHead.formcode,
                            rno = cashHead.rno,
                            signUser = cashHead.cuser,
                            remark = comment,
                            cuser = cashHead.cuser,
                            cdate = (cashHead.cdate ?? DateTime.Now).ToString("yyyy-MM-dd")
                        };
                        await _MailDomainService.RejectCreditEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "BatchRejectPost-入账结果签核驳回", "RejectCreditEmail");
                    }
                }
            }
            result.status = 1;
            result.message = L["signSucess"];
            return result;
        }

                        public async Task<Result<ApprovalFlowDto>> GetApprovalFlowById(Guid? id)
        {
            Result<ApprovalFlowDto> result = new Result<ApprovalFlowDto>();
            ApprovalFlow appFlow = await _ApprovalFlowRepository.GetApprovalFlowById(id);
            if (appFlow == null)
            {
                result.status = 2;
                result.message = L["ApprovalFlowNotFound"];
                return result;
            }

            result.data = _ObjectMapper.Map<ApprovalFlow, ApprovalFlowDto>(appFlow);

            return result;
        }

        public async Task<Result<List<ApprovalFlowDto>>> GetApprovalFlowByRno(string rno)
        {
            //Rno是報銷單號
            Result<List<ApprovalFlowDto>> result = new Result<List<ApprovalFlowDto>>();

            List<ApprovalFlow> appFlow = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
            result.status = 1;
            if (appFlow == null || appFlow.Count == 0)
            {
                result.status = 2;
                result.message = L["ApprovalFlowNotFound"];
                return result;
            }

            result.data = _ObjectMapper.Map<List<ApprovalFlow>, List<ApprovalFlowDto>>(appFlow);
            return result;
        }
        public async Task<Result<string>> AddPostReviewer(CashHead cashHead, bool iswaytwo, bool bypassSite, string category, string type)
        {
            ApprovalFlow currentFlow = new ApprovalFlow(); //待签核流程
            Result<string> result = new Result<string>();
            ApprovalFlow newFlow = new ApprovalFlow(); //欲儲存的流程
            List<EmployeeInfo> empInfo = new List<EmployeeInfo>();

            string signstatus = (iswaytwo && bypassSite)
           ? ERSConsts.FormStatus.Approved.ToValue()
           : ERSConsts.FormStatus.PendingApproval.ToValue();

            //判断是否需要By Pass
            var companyListRaw = await _AppConfigRepository.GetValue("PostReviewBypass");
            List<string> companyList = !string.IsNullOrEmpty(companyListRaw?.value)
                ? companyListRaw.value.Split(',').ToList()
                : new List<string>();
            bool PostReviewBypass = companyList.Contains(cashHead.company);
            string signer = (await _FinreviewRepository.WithDetailsAsync()).Where(w => w.step_name == ERSConsts.FinanceSignType.Finance1.ToValue() && w.company == cashHead.company).Select(w => w.approver_emplid).AsNoTracking().FirstOrDefault();
            string signfin1 = (await _ApprovalFlowRepository.WithDetailsAsync()).Where(w => w.rno == cashHead.rno && w.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()).Select(w => w.approveremplid).AsNoTracking().FirstOrDefault();

            EmployeeInfo empinfo = await _EmployeeInfoRepository.QueryByEmplid(signfin1);
            if (empinfo != null)
            {
                signer = signfin1;
            }

            try
            {
                //如果维护了数据，先按照签核人抓取，没有签核人看是否有签核层级，如果每维护，默认抓取部门主管
                var FinApproverList = await _FinApproverDomainService.GetPostReviewApprover(cashHead.company,
                    category, cashHead.deptid, type);
                string level = "";
                string allP = "";
                //签核人有数值且level不为空
                if (FinApproverList.data == null || FinApproverList.data.Count == 0)
                {
                    EmployeeInfo employee = await _EmployeeInfoRepository.QueryByEmplid(signer);
                    EmpOrg empOrg = await _EmpOrgRepository.GetDeptid(employee.deptid);
                    while (empOrg != null && empOrg.tree_level >= 9)
                    {
                        allP = empOrg.manager_id;
                        empOrg = await _EmpOrgRepository.GetDeptid(empOrg.uporg_code_a);
                    }
                }
                else if ((FinApproverList.data != null || FinApproverList.data.Count > 0) && FinApproverList.data.Any(x => string.IsNullOrEmpty(x.approver_emplid) && !string.IsNullOrEmpty(x.signlevel)))
                {
                    EmployeeInfo employee = await _EmployeeInfoRepository.QueryByEmplid(signer);
                    EmpOrg empOrg = await _EmpOrgRepository.GetDeptid(employee.deptid);
                    allP = empOrg.manager_id;
                    if (level == "7")
                    {
                        while (empOrg.tree_level >= 7)
                        {
                            if (empOrg != null)
                            {
                                allP = empOrg.manager_id;
                            }
                            empOrg = await _EmpOrgRepository.GetDeptid(empOrg.uporg_code_a);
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
                            empOrg = await _EmpOrgRepository.GetDeptid(empOrg.uporg_code_a);
                        }
                    }
                }
                else
                {
                    level = FinApproverList.data.FirstOrDefault().signlevel;
                    allP = string.Join(";", FinApproverList.data.Select(f => f.approver_emplid));
                }

                decimal order = await GetMaxOrder(cashHead.rno) + 1;
                decimal step = await GetMaxStep(cashHead.rno) + 1;
                if (type == ERSConsts.FinanceSignType.ReverseReview.ToValue())
                {
                    step = await GetMaxStep(cashHead.rno) + 2; //簽核步驟順序
                    order = await GetMaxOrder(cashHead.rno) + 2;
                }
                Guid newId = Guid.NewGuid(); //產生新的ID
                newFlow.SetId(newId); //設定ID
                newFlow.rno = cashHead.rno; //報銷單號
                newFlow.step = step;
                newFlow.order = order;
                newFlow.stepname = type; //簽核步驟名稱
                newFlow.aassignedemplid = allP; //總務簽核人工號
                var empList = await _EmployeeInfoRepository.QueryByEmplidOrEngName(allP);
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
                if (iswaytwo && bypassSite)
                {
                    newFlow.approvername = "Way2 By Pass";
                    newFlow.approveremplid = "Way2 By Pass";
                    newFlow.comment = "Way2 By Pass";
                    newFlow.approvedate = DateTime.Now;
                }
                if (PostReviewBypass && newFlow.stepname == ERSConsts.FinanceSignType.PostReview.ToValue())
                {
                    newFlow.approvername = emp?.name_a ?? "";
                    newFlow.approveremplid = allP;
                    newFlow.comment = "Post Review By Pass";
                    newFlow.approvedate = DateTime.Now;
                    signstatus = ERSConsts.FormStatus.Approved.ToValue();
                    cashHead.status = ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue();
                    await _cashHeadRepository.UpdateAsync(cashHead, true);
                }
                newFlow.status = signstatus;
                newFlow.company = cashHead.company; //簽核公司別
                newFlow.cdate = DateTime.Now;
                newFlow.count = await GetMaxCount(cashHead.rno);
                currentFlow = newFlow;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw;
            }

            await _ApprovalFlowRepository.InsertAsync(newFlow, true); //儲存流程
            result.status = 1;
            result.message = "success";

            ////发邮件
            ///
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
                            company = cashHead.company,
                            rno = cashHead.rno,
                            cuser = cashHead.cuser,
                            formcode = cashHead.formcode,
                            NextSign = currentFlow.aassignedemplid,
                            finishToSign = false,
                            mailType = mailsigntype
                        };
                        await _MailDomainService.NextLevelApprovalEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, currentFlow.aassignedemplid, "AddPostReviewer-入账签核通知", type);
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

        public async Task<Result<string>> WaytwoAddPostReview(string rno)
        {
            Result<string> result = new Result<string>();
            bool iswaytwo = true;
            bool bypassSite = false;

            try
            {
                CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(rno);
                if (cashHead == null)
                {
                    result.status = 0;
                    result.message = "CashHead does not exist.";
                    return result;
                }
                //判断是否需要By Pass
                var companyListRaw = await _AppConfigRepository.GetValue("way2Bypass");
                List<string> companyList = !string.IsNullOrEmpty(companyListRaw?.value)
                    ? companyListRaw.value.Split(',').ToList()
                    : new List<string>();

                bypassSite = companyList.Contains(cashHead.company);

                string headstatus = (bypassSite)
                        ? ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue()
                        : ERSConsts.FormStatus.Posted.ToValue();

                //1.更新CashCarryhead
                List<CashCarryhead> cashCarryHeadList = await _CashCarryheadRepository.GetListByRno(rno);
                if (cashCarryHeadList.Any())
                {
                    cashCarryHeadList.ForEach(carryhead => carryhead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString());
                    await _CashCarryheadRepository.UpdateManyAsync(cashCarryHeadList);
                }
                //2.增加签核人
                var adddata = await AddPostReviewer(cashHead, iswaytwo, bypassSite, "post_payment", ERSConsts.FinanceSignType.PostReview.ToValue());

                if (adddata == null || adddata.status != 1)
                {
                    result.status = 0;
                    result.message = "Failed to add post reviewer.";
                    return result;
                }
                // 3.. 根据是否需要 bypass，执行后续逻辑
                // 更新 cashHead 为 PendingApproval 状态
                cashHead.status = headstatus;
                await _cashHeadRepository.UpdateAsync(cashHead);

                // 5. 设置返回结果
                result.status = 1;
                result.message = "Success.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                throw;
            }

            return result;
        }

        //超三天不签，发给主管
        public async Task<Result<List<ApprovalFlowDto>>> GetOverThreeDays()
        {
            Result<List<ApprovalFlowDto>> result = new Result<List<ApprovalFlowDto>>
            {
                status = 2,
                message = string.Empty
            };
            List<CashHead> cashheadList = await _cashHeadRepository.GetPendingData(ERSConsts.FormStatus.PendingApproval.ToValue());
            if (!cashheadList.Any())
            {

                result.message = "无待签核数据！";
                return result;
            }

            var rnoList = cashheadList.Select(q => q.rno).Distinct().ToList();
            // 放到repository查询
            var allApprovalFlows = await _ApprovalFlowRepository.GetApprovalFlowList();
            var allStepsDict = allApprovalFlows
                .Where(f => rnoList.Contains(f.rno))
                .GroupBy(f => f.rno)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 获取所有待签核的审批流
            List<ApprovalFlow> flows = allApprovalFlows
                .Where(f => f.status == ERSConsts.FormStatus.PendingApproval.ToValue() && rnoList.Contains(f.rno))
                .ToList();

            if (!flows.Any())
            {
                result.message = "无超时未签核数据！";
                return result;
            }
            var TWCompanyList = await _bDCompanyCategoryRepository.QueryCompanyByArea("TW");
            var MYCompanyList = await _bDCompanyCategoryRepository.QueryCompanyByArea("MY");

            // 只保留超过3个工作日（排除周六、周日）未签核的审批流，判断点为上一步骤的签核时间
            List<ApprovalFlow> filteredFlows = new List<ApprovalFlow>();
            foreach (var flow in flows)
            {
                //tw和MY区域需要排除finance1和finance confirm步骤的不提醒
                if ((TWCompanyList.Contains(flow.company) || MYCompanyList.Contains(flow.company)) &&
                    (flow.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() || flow.stepname == ERSConsts.FinanceSignType.Finance1Confirm.ToValue()))
                {
                    continue;
                }

                int pendingDays = 0;
                DateTime? startDate = null;
                List<ApprovalFlow> allSteps = allStepsDict.ContainsKey(flow.rno) ? allStepsDict[flow.rno] : new List<ApprovalFlow>();
                //判断是否为当前 count 下的最小 step
                var minStep = allSteps.Where(f => f.count == flow.count).Min(f => f.step);
                if (flow.step == minStep)
                {
                    // 首步骤逻辑，取 cdate
                    startDate = allSteps.FirstOrDefault(f => f.step == flow.step && f.count == flow.count)?.cdate;
                }
                else
                {
                    // 非首步骤，取上一步 approvedate
                    var prevStepFlows = allSteps
                        .Where(f => f.count == flow.count && f.step < flow.step && f.status == ERSConsts.FormStatus.Approved.ToValue())
                        .GroupBy(f => f.step)
                        .OrderByDescending(g => g.Key)
                        .FirstOrDefault();
                    if (prevStepFlows != null)
                    {
                        startDate = prevStepFlows
                            .Max(f => f.approvedate.Value)
                            .Date;
                    }
                }
                if (flow.stepname.Contains("Invite")&& flow.nextflowid != Guid.Empty)
                {
                    startDate=flow.cdate;
                }
                if (!startDate.HasValue)
                {
                    pendingDays = 0;
                }
                else
                {
                    DateTime now = DateTime.Now;
                    int workingDays = 0;
                    DateTime temp = startDate.Value.Date;
                    while (temp < now.Date)
                    {
                        if (temp.DayOfWeek != DayOfWeek.Saturday && temp.DayOfWeek != DayOfWeek.Sunday)
                            workingDays++;
                        temp = temp.AddDays(1);
                    }
                    pendingDays = workingDays;
                }
                if (pendingDays > 3)
                    filteredFlows.Add(flow);
            }

            if (!filteredFlows.Any())
            {
                result.message = "无超时未签核数据！";
                return result;
            }

            List<ApprovalFlowDto> finalFlows = _ObjectMapper.Map<List<ApprovalFlow>, List<ApprovalFlowDto>>(filteredFlows);

            // 存储主管和关联的单号，一个主管只发一次
            Dictionary<string, (List<string> Rnos, string Company)> supervisorToRnos =
                new Dictionary<string, (List<string>, string)>();
            Dictionary<string, decimal> employeeLevelCache = new Dictionary<string, decimal>();
            Dictionary<string, string> supervisorCache = new Dictionary<string, string>();
            // 遍历超时审批流
            foreach (ApprovalFlowDto flow in finalFlows)
            {
                var cashHeadList = await _cashHeadRepository.GetCashHeadsByNo(flow.rno);
                if (cashHeadList.Count == 0)
                {
                    // 如果没有对应的 cashHead 信息，跳过当前 flow
                    continue;
                }
                // 按分号拆分签核人 ID
                string[] assignedEmplIds = flow.aassignedemplid.Split(';');
                foreach (string emplId in assignedEmplIds)
                {
                    // 获取签核人工号的主管 ID，并缓存
                    string supervisorId = await GetSupervisorIdAsync(emplId, supervisorCache);
                    // 获取签核人主管的(Tree Level)，判断是否小于6，小于6的不发
                    if (!string.IsNullOrEmpty(supervisorId))
                    {
                        decimal supervisorLevel = await GetEmployeeLevelAsync(supervisorId, employeeLevelCache);
                        if (supervisorLevel <= 7)
                        {
                            // 主管层级小于6，不发邮件
                            continue;
                        }
                        // 如果当前主管 ID 不在字典中，添加到字典
                        if (!supervisorToRnos.ContainsKey(supervisorId))
                        {
                            supervisorToRnos[supervisorId] = (new List<string>(), flow.company);
                        }
                        // 如果单号尚未添加，添加到 Rnos 列表
                        if (!supervisorToRnos[supervisorId].Rnos.Contains(flow.rno))
                        {
                            supervisorToRnos[supervisorId].Rnos.Add(flow.rno);
                        }
                    }
                }
            }

            // 发送提醒邮件给主管
            await SendReminderEmails(supervisorToRnos);

            // 设置处理结果
            result.status = 1;
            result.data = finalFlows;
            return result;
        }

        // 独立方法：获取员工的级别 (TreeLevel)
        private async Task<decimal> GetEmployeeLevelAsync(string emplId, Dictionary<string, decimal> cache)
        {
            if (cache.TryGetValue(emplId, out decimal cachedLevel))
            {
                return cachedLevel;
            }

            // 查询员工级别
            decimal treeLevel =
                _EmployeeInfoRepository.QueryByEmplidOrEngName(emplId).Result.FirstOrDefault()?.tree_level ?? 0;

            // 添加到缓存
            cache[emplId] = treeLevel;
            return treeLevel;
        }

        // 独立方法：获取员工的主管 ID
        private async Task<string> GetSupervisorIdAsync(string emplId, Dictionary<string, string> cache)
        {
            if (cache.TryGetValue(emplId, out string cachedSupervisorId))
            {
                return cachedSupervisorId;
            }

            // 查询主管 ID
            string supervisorId = await _EmployeeInfoRepository.GetMangerIdByEmplid(emplId);

            // 添加到缓存
            cache[emplId] = supervisorId;
            return supervisorId;
        }

        // 独立方法：发送提醒邮件
        private async Task SendReminderEmails(Dictionary<string, (List<string> Rnos, string Company)> supervisorToRnos)
        {
            foreach (var kvp in supervisorToRnos)
            {
                string supervisorId = kvp.Key;
                List<string> rnos = kvp.Value.Rnos;
                string company = kvp.Value.Company;
                string rns = string.Join(",", rnos);

                if (rnos.Count > 0)
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            rno = string.Join(",", rnos), // 合并单号，用逗号分隔
                            signUser = supervisorId,
                            company = company,
                        };

                        await _MailDomainService.OverThreeDayRemind(mailParam);

                        // 日志记录
                        _logger.LogInformation(
                            $"Reminder email sent to supervisor={supervisorId} for RNOs={mailParam.rno}.");
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(rns, ex, company, "", supervisorId, "Job-GetOverThreeDays三天未签核发给上级主管", "GetOverThreeDays");
                    }
                }
            }
        }

        //催签
        public async Task<Result<List<ApprovalFlowDto>>> UrgeSignature()
        {
            Result<List<ApprovalFlowDto>> result = new Result<List<ApprovalFlowDto>>();
            result.status = 2;

            List<CashHead> cashheadList = await _cashHeadRepository.GetPendingData(ERSConsts.FormStatus.PendingApproval.ToValue());

            if (!cashheadList.Any())
            {
                result.message = "无待签核数据！";
                return result;
            }
            var rnoList = cashheadList.Select(q => q.rno).Distinct().ToList();

            // 处理普通单据
            if (rnoList.Count > 0)
            {
                var flows = await _ApprovalFlowRepository.GetPendingList(ERSConsts.FormStatus.PendingApproval.ToValue(), rnoList);
                if (flows.Any())
                {
                    List<ApprovalFlowDto> finalFlows = _ObjectMapper.Map<List<ApprovalFlow>, List<ApprovalFlowDto>>(flows);
                    // 创建字典存储员工ID和对应的单号列表
                    Dictionary<string, (List<string> Rnos, string Company)> employeeToRnos =
                        new Dictionary<string, (List<string>, string)>();
                    foreach (var flow in finalFlows)
                    {
                        string[] assignedEmplIds = flow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                        foreach (string emplId in assignedEmplIds)
                        {
                            if (!employeeToRnos.ContainsKey(emplId))
                                employeeToRnos[emplId] = (new List<string>(), flow.company);

                            if (!employeeToRnos[emplId].Rnos.Contains(flow.rno))
                                employeeToRnos[emplId].Rnos.Add(flow.rno);
                        }
                    }
                    foreach (var kvp in employeeToRnos)
                    {
                        if (kvp.Value.Rnos == null || kvp.Value.Company == null)
                            continue;
                        //如果有代理人
                        var proxyList = await _proxyRepository.GetValidProxy(kvp.Key);
                        List<EmployeeInfo> employeeInfos = new List<EmployeeInfo>();
                        if (proxyList.Count > 0)
                        {
                            employeeInfos = await _EmployeeInfoRepository.QueryByEmplids(proxyList);
                        }
                        if (employeeInfos.Count > 0)//有代理人郵件發給代理人
                        {
                            string rns = string.Join(",", kvp.Value.Rnos);

                            foreach (var employeeInfo in employeeInfos)
                            {
                                try
                                {
                                    MailParam mailParam = new MailParam
                                    {
                                        rno = string.Join(",", kvp.Value.Rnos),
                                        signUser = employeeInfo.emplid,
                                        company = kvp.Value.Company
                                    };
                                    await _MailDomainService.RemindMail(mailParam);
                                }
                                catch (Exception ex)
                                {
                                    await sendMailExceptionLog(rns, ex, kvp.Value.Company, "", employeeInfo.emplid, "Job-UrgeSignature催签发给代理人", "UrgeSignature");
                                }
                            }
                        }
                        else
                        {
                            string mailrno = string.Join(",", kvp.Value.Rnos);
                            try
                            {
                                MailParam mailParam = new MailParam
                                {
                                    rno = string.Join(",", kvp.Value.Rnos),
                                    signUser = kvp.Key,
                                    company = kvp.Value.Company
                                };
                                await _MailDomainService.RemindMail(mailParam);
                            }
                            catch (Exception ex)
                            {
                                await sendMailExceptionLog(mailrno, ex, kvp.Value.Company, "", kvp.Key, "Job-UrgeSignature催签", "UrgeSignature");
                            }
                        }
                    }
                }
            }




            result.status = 1;
            result.message = "邮件已发送";
            return result;

        }

        //TW和WMY.提醒申请人提交纸本，三天提醒一次
        public async Task UrgePaperApplicant()
        {
            Result<List<ApprovalFlowDto>> result = new Result<List<ApprovalFlowDto>>();
            result.status = 2;

            //筛选TW和WMY公司
            // 先获取公司列表
            List<string> TWcompanyList = await _bDCompanyCategoryRepository.QueryCompanyByArea("TW");
            List<string> WMYcompanyList = await _bDCompanyCategoryRepository.QueryCompanyByArea("MY");
            List<string> CompanyList = TWcompanyList.Union(WMYcompanyList).Distinct().ToList();

            List<CashHead> cashheadList = await _cashHeadRepository.GetFinance1PendingData(ERSConsts.FormStatus.PendingApproval.ToValue(), CompanyList);
            var rnoList = cashheadList.Select(q => q.rno).Distinct().ToList();
            if (!cashheadList.Any())
            {
                result.message = "无待签核数据！";
                return;
            }
            List<ApprovalFlow> flows =
                await _ApprovalFlowRepository.GetFinance1PendingList(rnoList);

            if (!flows.Any())
            {
                result.message = "无待签核数据！";
                return;
            }
            var rnoList2 = flows.Select(q => q.rno).Distinct().ToList();

            if (cashheadList.Count > 0 && flows.Count > 0)
            {
                foreach (var rno in rnoList2)
                {
                    CashHead head = await _cashHeadRepository.GetApprovedData(rno, ERSConsts.FormStatus.PendingApproval.ToValue());
                    if (head == null) continue;
                    try
                    {
                        if (head.needPaper == "Y")
                        {
                            try
                            {
                                MailParam mailParam = new MailParam
                                {
                                    company = head.company,
                                    rno = head.rno,
                                    cuser = head.cuser,
                                    formcode = head.formcode,
                                };
                                await _MailDomainService.PaperRemind(mailParam);
                            }
                            catch (Exception ex)
                            {
                                await sendMailExceptionLog(head.rno, ex, head.company, head.formcode, head.cuser, "Job-UrgePaperApplicant纸本缴交提醒", "UrgePaperApplicant");
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        // 入賬清單失敗log
                        _logger.LogError(ex.Message, $"單號: {head.rno} userId: {head.cuser} 发送纸本邮件提醒异常");
                        // 失敗Mail
                        // 可选：发送错误通知（例如通过邮件或日志）
                        await sendMailExceptionLog(head.rno, ex, head.company, head.formcode, head.cuser, "Jobb-发送纸本缴交提醒", "TW和WMY.提醒申请人提交纸本，三天提醒一次");
                    }

                }
            }
        }

        //待签核页面催交纸本按钮
        public async Task<Result<string>> RemindPaper(List<string> rnoList, string userId)
        {
            Result<string> result = new Result<string>();
            var cashHeadList = await _cashHeadRepository.GetCashHead(rnoList);
            if (cashHeadList == null || !cashHeadList.Any())
            {
                result.message = "未找到单据";
                return result;
            }
            List<string> successList = new List<string>();
            List<string> failList = new List<string>();
            foreach (var cashHead in cashHeadList)
            {
                if (cashHead.needPaper == "Y")
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            rno = cashHead.rno,
                            cuser = cashHead.cuser,
                            formcode = cashHead.formcode,
                        };
                        await _MailDomainService.PaperRemind(mailParam);
                        successList.Add(cashHead.rno);
                    }
                    catch (Exception ex)
                    {
                        failList.Add(cashHead.rno);
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "Approve-签核同意提醒缴交纸本", "PaperRemind");
                    }
                }
            }
            result.message = $"催缴纸本成功{successList.Count}笔，失败{failList.Count}笔" + (failList.Count > 0 ? $"，失败单号：{string.Join(",", failList)}" : "");
            return result;

        }

                /// <summary>
        /// 根据当前登录人获取待签的单子getSelfPendingList
        /// </summary>
        public async Task<Result<List<ToBeSignedDto>>> QuerySignedFormByUserId(Request<ToBeSignedDto> request,
            string userId, string timeZone)
        {
            Result<List<ToBeSignedDto>> result = new Result<List<ToBeSignedDto>>()
            {
                data = new List<ToBeSignedDto>()
            };

            if (userId == null || userId.Length == 0)
            {
                result.data = null;
                result.status = 2;
                result.message = L["NotHaveCemplid"];
                return result;
            }
            else
            {
                int pageIndex = request.pageIndex;
                int pageSize = request.pageSize;
                if (pageIndex < 1)
                    pageIndex = 1;
                if (pageSize < 10)
                    pageSize = 10;
                var normalizedRno = request.data?.rno?.Trim().ToUpper();
                // 优化：一次性查出所有相关数据，内存分组处理
                List<string> proxyUserIds = await _proxyRepository.GetProxy(userId);
                var allUserIds = new HashSet<string>(proxyUserIds) { userId };
                var flows = await _ApprovalFlowRepository.WithDetailsAsync();
                var cashHeads = await _cashHeadRepository.WithDetailsAsync();
                var cashAmounts = await _CashAmountRepository.WithDetailsAsync();
                var cashDetails = await _cashDetailRepository.WithDetailsAsync();
                var bdforms = await _BDFormRepository.GetListAsync();

                // 过滤出当前用户相关的待审批流程
                var flowsList = flows.Where(flow => flow.status == ERSConsts.FormStatus.PendingApproval.ToValue()).ToList();
                var ausersQuery = (from flow in flowsList
                                   let assignedIds = (flow.aassignedemplid ?? "")
                                       .Split(';', StringSplitOptions.RemoveEmptyEntries)
                                       .Select(x => x.Trim())
                                       .ToList()
                                   where assignedIds.Any(id => allUserIds.Contains(id))
                                   select flow).ToList();

                if (ausersQuery.Count == 0)
                {
                    result.total = 0;
                    return result;
                }

                // 取所有相关rno
                var rnoSet = ausersQuery.Select(x => x.rno).ToHashSet();
                var cashHeadDict = cashHeads.Where(x => rnoSet.Contains(x.rno)).ToDictionary(x => x.rno, x => x);
                var cashAmountDict = cashAmounts.Where(x => rnoSet.Contains(x.rno)).ToList().GroupBy(x => x.rno).ToDictionary(g => g.Key, g => g.FirstOrDefault());
                var cashDetailDict = cashDetails.Where(x => rnoSet.Contains(x.rno)).ToList().GroupBy(x => x.rno).ToDictionary(g => g.Key, g => g.ToList());
                var flowGroupDict = flows.Where(x => rnoSet.Contains(x.rno)).ToList().GroupBy(x => x.rno).ToDictionary(g => g.Key, g => g.ToList());

                // 增加 cashHead 相关的查询条件过滤
                var filteredAusersQuery = ausersQuery.Where(ausers =>
                {
                    if (!cashHeadDict.TryGetValue(ausers.rno, out var cashheads)) return false;
                    // startdate
                    if (request.data != null && request.data.startdate.HasValue)
                    {
                        if (cashheads.cdate == null || cashheads.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date < request.data.startdate.Value.Date)
                            return false;
                    }
                    // enddate
                    if (request.data != null && request.data.enddate.HasValue)
                    {
                        if (cashheads.cdate == null || cashheads.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date > request.data.enddate.Value.Date)
                            return false;
                    }
                    // rno
                    if (!string.IsNullOrEmpty(normalizedRno))
                    {
                        if (!cashheads.rno.Contains(normalizedRno))
                            return false;
                    }
                    // cemplid
                    if (request.data != null && !string.IsNullOrEmpty(request.data.cemplid))
                    {
                        if (string.IsNullOrEmpty(cashheads.cuser) || cashheads.cuser.ToUpper() != request.data.cemplid.ToUpper())
                            return false;
                    }
                    // company
                    if (request.data != null && !string.IsNullOrEmpty(request.data.company))
                    {
                        if (string.IsNullOrEmpty(cashheads.company) || cashheads.company.ToUpper() != request.data.company.ToUpper())
                            return false;
                    }
                    // needpaper
                    if (request.data != null && !string.IsNullOrEmpty(request.data.requirespaperattachment))
                    {
                        if (string.IsNullOrEmpty(cashheads.needPaper) || cashheads.needPaper.ToUpper() != request.data.requirespaperattachment.ToUpper())
                            return false;
                    }
                    // status
                    if (!(cashheads.status == ERSConsts.FormStatus.PendingApproval.ToValue() || cashheads.status == ERSConsts.FormStatus.Returned.ToValue()))
                        return false;
                    // step > 0
                    if (ausers.step <= 0)
                        return false;
                    return true;
                }).ToList();

                if (filteredAusersQuery.Count == 0)
                {
                    result.total = 0;
                    return result;
                }

                List<ToBeSignedDto> resultQuery = new();
                foreach (var flow in filteredAusersQuery)
                {
                    if (!cashHeadDict.TryGetValue(flow.rno, out var cashHead)) continue;
                    ToBeSignedDto toBeSignedDto = new ToBeSignedDto();
                    toBeSignedDto.rno = cashHead.rno;
                    toBeSignedDto.formcode = cashHead.formcode;
                    toBeSignedDto.company = cashHead.company;
                    toBeSignedDto.formname = bdforms.FirstOrDefault(w => w.FormCode == cashHead.formcode)?.FormName;
                    toBeSignedDto.apid = bdforms.FirstOrDefault(w => w.FormCode == cashHead.formcode)?.SignMenuKey;
                    toBeSignedDto.applicantDeptId = cashHead.deptid;
                    // senarioname
                    if (cashDetailDict.TryGetValue(cashHead.rno, out var detailList))
                    {
                        toBeSignedDto.scenarioTypeName = string.Join(",",
                            detailList.Where(w => !string.IsNullOrWhiteSpace(w.senarioname))
                                .Select(w => w.senarioname)
                                .Distinct(StringComparer.OrdinalIgnoreCase)
                                .OrderBy(w => w));
                    }
                    var cashamounts = cashAmountDict.ContainsKey(cashHead.rno) ? cashAmountDict[cashHead.rno] : null;
                    toBeSignedDto.currency = cashHead.formcode == ERSConsts.FormCode.CASH_5.ToString()
                        ? (cashamounts != null ? cashamounts.forex : null)
                        : (cashamounts != null ? cashamounts.currency : null);
                    toBeSignedDto.actamt = cashHead.formcode == ERSConsts.FormCode.CASH_5.ToString()
                        ? (cashamounts != null ? cashamounts.forexactamt : null)
                        : (cashamounts != null ? cashamounts.actamt : null);
                    toBeSignedDto.cuser = cashHead.cuser;
                    toBeSignedDto.mdate = flow.mdate == null ? cashHead.cdate : flow.mdate;
                    toBeSignedDto.cdate = cashHead.cdate;
                    toBeSignedDto.cname = cashHead.cname;
                    toBeSignedDto.step = flow.step;
                    toBeSignedDto.formcategory = cashHead.rno.ToString().Substring(0, 1) == "N"
                        ? "電子發票"
                        : (cashHead.rno.ToString().Substring(0, 1) == "H"
                            ? "其他發票"
                            : bdforms.FirstOrDefault(w => w.FormCode == cashHead.formcode)?.FormName);
                    toBeSignedDto.stepname = flow.stepname;
                    if (string.IsNullOrEmpty(toBeSignedDto.stepname)) toBeSignedDto.stepname = "Invite";
                    toBeSignedDto.vendor = cashHead.vendor;
                    toBeSignedDto.requirespaperattachment = cashHead.needPaper;

                    // pendingDays 逻辑优化：判断是否为当前 rno 下的最小 step
                    int pendingDays = 0;
                    DateTime? startDate = null;
                    if (flowGroupDict.TryGetValue(flow.rno, out var flowList))
                    {
                        var minStep = flowList.Min(w => w.step);
                        if (flow.step == minStep)
                        {
                            if (cashHead.cdate.HasValue)
                            {
                                startDate = cashHead.cdate.Value.Date;
                            }
                        }
                        else
                        {
                            var prevStepFlows = flowList
                                .Where(w => w.step < flow.step && w.approvedate.HasValue)
                                .GroupBy(w => w.step)
                                .OrderByDescending(g => g.Key)
                                .FirstOrDefault();
                            if (prevStepFlows != null)
                            {
                                startDate = prevStepFlows
                                    .Max(w => w.approvedate.Value)
                                    .Date;
                            }
                        }
                    }
                    if (startDate.HasValue)
                    {
                        DateTime temp = startDate.Value;
                        DateTime now = DateTime.Now.Date;
                        int days = 0;
                        while (temp < now)
                        {
                            if (temp.DayOfWeek != DayOfWeek.Saturday && temp.DayOfWeek != DayOfWeek.Sunday)
                                days++;
                            temp = temp.AddDays(1);
                        }
                        pendingDays = days;
                    }
                    else
                    {
                        pendingDays = 0;
                    }
                    toBeSignedDto.pendingDays = pendingDays;
                    resultQuery.Add(toBeSignedDto);
                }
                resultQuery = resultQuery.OrderByDescending(dto => dto.pendingDays).ToList();
                result.total = resultQuery.Count;
                result.data = resultQuery.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return result;
            }
        }

        /// <summary>
        /// 获取是否为会计一签核
        /// </summary>
        public async Task<bool> GetIsAccountant1Sign(string rno, string cuser)
        {
            return await (from a in await _ApprovalFlowRepository.WithDetailsAsync()
                          where a.rno == rno && a.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() &&
                                a.aassignedemplid.Contains(cuser) && a.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                          select new
                          {
                              a.rno
                          }).AsNoTracking().CountAsync() > 0;
        }

        /// <summary>
        /// uber 總務簽核
        /// </summary>
        public async Task<bool> IsGeneralAffairsSign(string rno, string cuser)
        {
            return await _ApprovalFlowRepository.CheckCanEdit(rno,
                new List<string> { ERSConsts.FormStatus.PendingApproval.ToValue() },
                new List<string> { ERSConsts.FinanceSignType.UberApplyer.ToValue(), ERSConsts.FinanceSignType.ApplicantSupplement.ToValue() });
        }

        public async Task<bool> CheckIsSignMember(string rno, string user)
        {
            // 組合當前用戶與所有代理用戶的集合
            var proxyUserIds = await _proxyRepository.GetProxy(user);
            var allUserIds = new HashSet<string>(proxyUserIds) { user };

            // 獲取 CashHead
            var cashhead = await _cashHeadRepository.GetByNo(rno);
            if (cashhead == null)
            {
                return false;
            }

            // 查詢最小步驟的待簽核流程
            ApprovalFlow minStepFlow = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(x => x.rno.Equals(rno) && x.status.Equals(ERSConsts.FormStatus.PendingApproval.ToValue()))
                .OrderBy(x => x.step).FirstOrDefault();
            if (minStepFlow == null)
            {
                return false;
            }

            var CanOperableType = new[] {
                ERSConsts.FinanceSignType.ApplicantSupplement.ToValue(),
                ERSConsts.FinanceSignType.ApplicantCheck.ToValue(),
                ERSConsts.FinanceSignType.Finance1Confirm.ToValue(),
                ERSConsts.FinanceSignType.Finance1.ToValue(),
                ERSConsts.FinanceSignType.PostReview.ToValue(),
                ERSConsts.FinanceSignType.Finance2.ToValue(),
            };

            if (cashhead.status == ERSConsts.FormStatus.PendingApproval.ToValue() || cashhead.status == ERSConsts.FormStatus.Returned.ToValue()
            || cashhead.status == ERSConsts.FormStatus.Posted.ToValue())
            {
                List<ApprovalFlow> flows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(x => x.rno.Equals(rno)
                            && x.approvedate == null
                            && x.status.Equals(ERSConsts.FormStatus.PendingApproval.ToValue())
                            && x.step.Equals(minStepFlow.step))
                .ToList();
                List<string> memberList = flows.Select(f => f.aassignedemplid?.ToUpper()).ToList();
                // 根據分號拆分成多個工號

                memberList = memberList.SelectMany(f => f.Split(';', StringSplitOptions.RemoveEmptyEntries)).Distinct()
                    .ToList();

                return memberList.Any(id => allUserIds.Contains(id));
            }

            return false;
        }




        public async Task<bool> CheckIsPaperSignMember(string rno, string user)
        {
            bool isPaperSignMember = false;
            //获取纸本签核的工号是否跟user匹配
            ApprovalPaper approvalPaper = (await _ApprovalPaperRepository.WithDetailsAsync()).Where(x =>
                x.rno.Equals(rno) && x.status.Equals(ERSConsts.FormStatus.PendingApproval.ToValue())).FirstOrDefault();
            if (approvalPaper != null)
            {
                isPaperSignMember = approvalPaper.emplid.ToUpper().Equals(user.ToUpper());
            }

            return isPaperSignMember;
        }

        /// <summary>
        /// Job 驳回 (uber)
        /// </summary>
        public async Task<Result<string>> ProgramJobReject(ProcessFlowDto request)
        {
            Result<string> result = new Result<string>();
            List<ApprovalFlow> allFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == request.rno && (f.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                                                     || f.status ==
                                                     ERSConsts.FormStatus.FutureApproval.ToValue())) //取得正在處理和尚未處理的流程
                .ToList();

            // 修改单据謙和狀態为已驳回
            ApprovalFlow currentFlow =
                allFlows.FirstOrDefault(f => f.status == ERSConsts.FormStatus.PendingApproval.ToValue());
            if (currentFlow is null)
            {
                return errorResult(new Result<string>(), L["notTheCurrentSigner"]);
            }

            foreach (ApprovalFlow flow in allFlows)
            {
                if (flow.Id == currentFlow.Id)
                {
                    flow.approveremplid = request.approverEmplid; //設定簽核人工號
                    flow.approvername = request.approverEmplid;
                    flow.comment = request.comment;
                    flow.status = ERSConsts.FormStatus.Rejected.ToValue(); //設定為已拒絕
                    flow.approvedate = DateTime.Now; //設定簽核日期
                } //除当前签核人的其他流程全部改为取消
                else
                {
                    flow.status = ERSConsts.FormStatus.Canceled.ToValue(); //設定為已拒絕
                }
            }

            await _ApprovalFlowRepository.UpdateManyAsync(allFlows, true);

            //修改单据状态为已驳回
            CashHead cashHead = await _cashHeadRepository.GetCashHeadByNo(request.rno);
            cashHead.status = ERSConsts.FormStatus.Rejected.ToValue();
            await _cashHeadRepository.UpdateAsync(cashHead);

            //纸本
            await _ApprovalPaperDomainService.RejectPaper(request.rno, cashHead.cuser);

            //发邮件给申请人
            MailParam mailParam = new MailParam
            {
                company = "WHQ",
                formcode = cashHead.formcode,
                rno = request.rno,
                signUser = "system",
                remark = request.comment,
                cuser = "system",
            };

            await _MailDomainService.JobRejectEmail(mailParam);
            result.message = L["RejectSucess"];

            return result;
        }

        public async Task<Result<string>> checkAreaAndHoliday(string rno)
        {
            Result<string> result = new Result<string>();
            List<CashDetail> detailList = await _cashDetailRepository.GetCashDetailsByNo(rno);
            if (detailList.Count != 0)
            {
                var cashdetail = detailList.FirstOrDefault();
                if (cashdetail != null || !string.IsNullOrEmpty(cashdetail.company) || cashdetail.rate.HasValue)
                {
                    string areData = (await _CompanyRepository.WithDetailsAsync())
                        .Where(w => w.company == cashdetail.company).Select(w => w.Area).FirstOrDefault();
                    if (!string.IsNullOrEmpty(areData) && areData == "TW")
                    {
                        var holidays =
                            await _holidayRepository.CheckIsHoliday(cashdetail.company, cashdetail.rdate.Value.Date);
                        string holidayDescrs = "";
                        if (holidays.Count == 0)
                        {
                            var defaultholiday =
                                await _holidayRepository.CheckIsHoliday("WHQ", cashdetail.rdate.Value.Date);
                            if (defaultholiday == null || defaultholiday.Count == 0)
                            {
                                holidayDescrs = string.Join(",",
                                    defaultholiday.Select(h => h.HolidayDescr).Where(d => !string.IsNullOrEmpty(d)));
                            }
                        }
                        else
                        {
                            holidayDescrs = string.Join(",",
                                holidays.Select(h => h.HolidayDescr).Where(d => !string.IsNullOrEmpty(d)));
                        }

                        result.data = holidayDescrs;
                    }
                }
            }

            return result;
        }

        public async Task<Result<List<ConsecutiveInvoiceNo>>> CheckInvoiceNo(ConsecutiveInvoiceNo request)
        {
            Result<List<ConsecutiveInvoiceNo>> result = new Result<List<ConsecutiveInvoiceNo>>()
            {
                data = new List<ConsecutiveInvoiceNo>()
            };
            //           目標申請單： 一般交際 / 宴客交際(跨申請單)
            // 卡控條件：1.相同Project code & 費用部門,2.連號

            //            目標申請單：一般費用報銷(費用類別：工具書 / 文具用品 / 影印裝訂費 / 延展費用化材料)
            //卡控條件：1.相同Project code & 費用部門
            //        2.連號且發票連號加總金額超過含稅2千元

            //A:查询需要卡空的公司consecutive_InvoiceNo
            AppConfig generalAffair = (await _AppConfigRepository.WithDetailsAsync())
                .FirstOrDefault(a => a.key == "consecutive_InvoiceNo" && a.company.Trim().Contains(request.company));
            if (generalAffair != null && !string.IsNullOrEmpty(generalAffair.value))
            {
                var excludedformcode = generalAffair.value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(c => c.Trim())
                    .ToList();
                if (excludedformcode.Contains(request.formcode, StringComparer.OrdinalIgnoreCase))
                {
                    //B:查询发票号码是否连号

                    //C:查询需要卡空的费用类别
                    if (request.expcode != null)
                    {
                        if (request.formcode == "CASH_1")
                        {
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 於指定單號新增兩個未來簽核步驟：
        /// Applicant Check 指派給申請人
        /// 複製目前最小 Pending 的簽核步驟為未來簽核（再次送出使用）
        /// </summary>
        public async Task<Result<string>> AddApplicantCheckStep(string rno, string stepMsg)
        {
            var result = new Result<string>();

            // 檢查是否已存在 Applicant Check 且不是 approved 狀態
            var existingApplicantCheck = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == rno
                            && f.stepname == "Applicant Check"
                            && f.status != ERSConsts.FormStatus.Approved.ToValue())
                .FirstOrDefault();
            // 如果有就不重複增加了
            if (existingApplicantCheck != null)
            {
                result.status = 1;
                result.message = L["SaveSuccessMsg"];
                return result;
            }

            // 取申請單
            var cashHead = await _cashHeadRepository.GetCashHeadByNo(rno);
            if (cashHead == null)
            {
                return errorResult(result, L["RnoHaveNoData"]);
            }

            // 目前流程的最大 step 與最大 count
            decimal pendingStep = -1;
            decimal pendingOrder = -1;
            List<ApprovalFlow> hasFLow = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
            foreach (ApprovalFlow approvalFlow in hasFLow)
            {
                if (approvalFlow.status.Equals(ERSConsts.FormStatus.PendingApproval.ToValue()))
                {
                    pendingStep = approvalFlow.step;
                    pendingOrder = approvalFlow.order;
                    break;
                }
            }

            var maxCount = await GetMaxCount(rno);
            // 申請人資訊
            var empl = (await _EmployeeInfoRepository.WithDetailsAsync())
                .FirstOrDefault(e => e.emplid == cashHead.cuser);
            var applicantName = empl?.name_a ?? empl?.name ?? cashHead.cuser;
            var applicantDept = empl?.deptid ?? string.Empty;
            pendingStep++;
            pendingOrder++;

            // 新增 Applicant Check（未來簽核）
            var applicantCheck = new ApprovalFlow
            {
                rno = rno,
                step = pendingStep++,
                stepname = "Applicant Check",
                aassignedemplid = cashHead.cuser,
                assignedname = applicantName,
                assigneddeptid = applicantDept,
                status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                company = cashHead.company,
                cdate = DateTime.Now,
                count = maxCount,
                order = pendingOrder++
            };
            applicantCheck.SetId(Guid.NewGuid());

            // 複製目前最小 Pending 的簽核步驟為未來簽核
            var pendingFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == rno && f.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                .ToList();

            // 找到 Finance 1 步驟並更新 comment
            var finance1Flow = pendingFlows.FirstOrDefault(f => f.stepname == ERSConsts.FinanceSignType.Finance1.ToValue());
            if (finance1Flow != null)
            {
                finance1Flow.comment = stepMsg;
                await _ApprovalFlowRepository.UpdateAsync(finance1Flow);
            }

            var toInsert = new List<ApprovalFlow> { applicantCheck };

            if (pendingFlows.Any())
            {
                var minPendingStep = pendingFlows.Min(f => f.step);
                var currentStepFlows = pendingFlows.Where(f => f.step == minPendingStep).ToList();

                foreach (var cur in currentStepFlows)
                {
                    var clone = new ApprovalFlow
                    {
                        rno = rno,
                        step = pendingStep++,
                        stepname = cur.stepname, // 保留原步驟名稱
                        aassignedemplid = cur.aassignedemplid, // 保留原簽核人員
                        assignedname = cur.assignedname,
                        assigneddeptid = cur.assigneddeptid,
                        status = ERSConsts.FormStatus.FutureApproval.ToValue(),
                        company = cur.company,
                        cdate = DateTime.Now,
                        count = maxCount,
                        order = pendingOrder++
                    };
                    clone.SetId(Guid.NewGuid());
                    toInsert.Add(clone);
                }
            }

            if (!toInsert.Any())
            {
                return errorResult(result, L["ApprovalFlowNotFound"]);
            }

            //加签之后发信通知申请人
            try
            {
                MailParam mailParam = new MailParam
                {
                    company = cashHead.company,
                    rno = cashHead.rno,
                    cuser = cashHead.cuser,
                    formcode = cashHead.formcode,
                    NextSign = cashHead.cuser,
                    finishToSign = false,
                    remark = L["ApplicantDoubleCheckForFinanceUpdateCashAmount"]
                };
                //比当前签核Step大的，因为有2笔加签加入，所以原Step要加2保持连贯
                // 同時更新 order，保持與 step 一致
                List<ApprovalFlow> needUpdate = new List<ApprovalFlow>();
                foreach (ApprovalFlow approvalFlow in hasFLow)
                {
                    if (approvalFlow.status.Equals(ERSConsts.FormStatus.FutureApproval.ToValue()))
                    {
                        approvalFlow.step = approvalFlow.step + 2;
                        approvalFlow.order = approvalFlow.order + 2;
                        needUpdate.Add(approvalFlow);
                    }
                }
                // 更新原有流程的 step 和 order
                if (needUpdate.Count > 0)
                {
                    await _ApprovalFlowRepository.UpdateManyAsync(needUpdate);
                }
                // 发送邮件
                await _MailDomainService.NextLevelApprovalEmail(mailParam);
            }
            catch (Exception ex)
            {
                await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, cashHead.cuser, "AddApplicantCheckStep-指定單號新增兩個未來簽核步驟", "AddApplicantCheckStep");
            }
            // 儲存新增的流程
            await _ApprovalFlowRepository.InsertManyAsync(toInsert, true);

            result.status = 1;
            result.message = L["SaveSuccessMsg"];
            return result;
        }

        /// <summary>
        /// 刪除邀簽申請人
        /// </summary>
        public async Task<Result<string>> DeleteApplicantCheckStep(string rno)
        {
            var result = new Result<string>();
            var applicantStepName = ERSConsts.FinanceSignType.ApplicantCheck.ToValue();
            var futureStatus = ERSConsts.FormStatus.FutureApproval.ToValue();
            var pendingStatus = ERSConsts.FormStatus.PendingApproval.ToValue();

            List<ApprovalFlow> hasFlow = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
            var applicantFuture = hasFlow
                .Where(f => f.rno == rno
                            && f.status == futureStatus
                            && f.stepname == applicantStepName)
                .OrderBy(f => f.step)
                .ThenBy(f => f.order)
                .FirstOrDefault();

            if (applicantFuture == null)
            {
                result.status = 1;
                result.message = L["SaveSuccessMsg"];
                return result;
            }

            var pendingFlows = hasFlow.Where(f => f.rno == rno && f.status == pendingStatus).ToList();
            // 與 AddApplicantCheckStep 一致：無 Pending 時仍可能只插入 Applicant Check 一筆
            var deleteCount = pendingFlows.Any()
                ? 1 + pendingFlows.Count(f => f.step == pendingFlows.Min(p => p.step))
                : 1;
            var startStep = applicantFuture.step;
            var endStep = startStep + deleteCount - 1;

            var toDelete = new List<ApprovalFlow> { applicantFuture };
            for (var i = 1; i < deleteCount; i++)
            {
                var expectedStep = startStep + i;
                var row = hasFlow.FirstOrDefault(f =>
                    f.rno == rno
                    && f.status == futureStatus
                    && f.step == expectedStep);
                if (row == null)
                {
                    return errorResult(result, L["ApprovalFlowNotFound"]);
                }

                toDelete.Add(row);
            }

            var finance1StepName = ERSConsts.FinanceSignType.Finance1.ToValue();
            var finance1Pending = hasFlow
                .Where(f => f.rno == rno && f.status == pendingStatus && f.stepname == finance1StepName)
                .ToList();
            foreach (var f in finance1Pending)
            {
                f.comment = null;
            }

            if (finance1Pending.Any())
            {
                await _ApprovalFlowRepository.UpdateManyAsync(finance1Pending);
            }

            await _ApprovalFlowRepository.DeleteManyAsync(toDelete);

            var toShift = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(f => f.rno == rno
                            && f.status == futureStatus
                            && f.step > endStep)
                .ToList();
            foreach (var f in toShift)
            {
                f.step -= deleteCount;
                f.order -= deleteCount;
            }

            if (toShift.Any())
            {
                await _ApprovalFlowRepository.UpdateManyAsync(toShift);
            }

            result.status = 1;
            result.message = L["SaveSuccessMsg"];
            return result;
        }

        /// <summary>
        /// 返回後申請人提交
        /// </summary>
        public async Task<Result<string>> ApplicantSupplementApprove(string rno, string userId, CashHead cashHead)
        {
            Result<string> result = new Result<string>();
            List<ApprovalFlow> allFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                        .Where(f => f.rno == rno && f.status ==
                                         ERSConsts.FormStatus.FutureApproval.ToValue()).ToList();
            //// 取單據資訊                                                                                                                                                          // 取單據cashHead資訊
            //= await _cashHeadRepository.GetCashHeadByNo(rno);
            //取未来签核的最小步骤
            var futureSteps = allFlows
                      .Where(f => f.status == ERSConsts.FormStatus.FutureApproval.ToValue())
                      .Select(f => f.step)
                      .ToList();
            decimal minStep = futureSteps.Any() ? futureSteps.Min() : -1; // -1 表示没有未来签核
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(cashHead.cuser);
            //如果同一步驟的所有流程都已簽核，則將下一個流程設為P
            List<ApprovalFlow> nextFlows = allFlows.Where(f => f.step == minStep).ToList();
            //增加申請人簽核同意
            ApprovalFlow ApplicantSupplementFlow = new ApprovalFlow
            {
                rno = cashHead.rno,
                step = minStep - 0.1m,
                stepname = "Applicant Supplement",
                aassignedemplid = employeeInfo.emplid,
                assignedname = employeeInfo.name_a,
                assigneddeptid = employeeInfo.deptid,
                status = ERSConsts.FormStatus.Approved.ToValue(),
                company = nextFlows.FirstOrDefault().company, //设置公司别
                nextflowid = Guid.NewGuid(), //设置当前流程ID为当前流程ID
                count = nextFlows.FirstOrDefault().count,
                order = nextFlows.FirstOrDefault().order,
                approvedate = DateTime.Now,
                approverdeptid = employeeInfo.deptid,
                approveremplid = employeeInfo.emplid,
                approvername = employeeInfo.name_a,
                comment = "Applicant Supplement"
            };
            await _ApprovalFlowRepository.InsertAsync(ApplicantSupplementFlow);
            nextFlows.ForEach(f => f.status = ERSConsts.FormStatus.PendingApproval.ToValue()); //將下一step流程設為P
            await _ApprovalFlowRepository.UpdateManyAsync(nextFlows);
            //发邮件下一关
            foreach (var flow in nextFlows)
            {
                string[] cemplids =
                    flow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                foreach (var emplid in cemplids)
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            rno = cashHead.rno,
                            cuser = cashHead.cuser,
                            formcode = cashHead.formcode,
                            NextSign = emplid,
                            finishToSign = false
                        };
                        await _MailDomainService.NextLevelApprovalEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, emplid, "ApplicantSupplementApprove-返回后申请人提交", "ApplicantSupplementApprove");
                    }
                }
            }
            return result;
        }

        public async Task<List<OrganizationHead>> GetDummyOrganizationHeadList(
                      string deptid,
                      string coHeadId,
                      int levelFrom,
                      int levelTo,
                      bool coHeadRequired, bool crossRequired = true)
        {
            var organizationHeadList = new List<OrganizationHead>();
            EmpOrg org = (await _EmpOrgRepository.WithDetailsAsync()).FirstOrDefault(e => e.deptid == deptid);

            // 1. 若超過指定層級則不繼續遞歸
            if (org == null || org.tree_level < levelTo)
            {
                return organizationHeadList;
            }

            // 2. 取得單位主管
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(org.manager_id);

            // 3. 取得單位層級
            var treeLevel = await _BDTreelevelRepository.GetBDTreelevelByLevelnum(org.tree_level);

            // 3. 若為指定開始層級之上，則加入此層級
            if (org.tree_level <= levelFrom)
            {
                // 3.1. 取得此單位的副主管
                if (coHeadRequired)
                {
                    List<EmpOrgCohead> coHeads = await _EmpOrgCoheadRepository.GeEmpOrgCoheadList(deptid);
                    var coOrganizationHeadList = new List<OrganizationHead>();

                    foreach (var departmentCohead in coHeads.Where(x => x.manager_id == coHeadId))
                    {
                        EmployeeInfo coHeadEmployeeInfo = await _EmployeeInfoRepository.QueryByEmplid(departmentCohead.manager_id);

                        coOrganizationHeadList.Add(new OrganizationHead
                        {
                            Emplid = departmentCohead.manager_id,
                            Deptid = org.deptid,
                            TreeLevelNum = (int)treeLevel.levelnum,
                            LevelName = treeLevel.levelname + "(CoHead)",
                            LevelCnName = treeLevel.levelcnname,
                            IsCoHead = true,
                            Name = coHeadEmployeeInfo.name,
                            NickName = coHeadEmployeeInfo.name_a
                        });
                    }

                    organizationHeadList.AddRange(coOrganizationHeadList);
                }

                // 3.2. 取得此單位的正主管
                organizationHeadList.Add(new OrganizationHead
                {
                    Emplid = org.manager_id,
                    Deptid = org.deptid,
                    TreeLevelNum = (int)treeLevel.levelnum,
                    LevelName = treeLevel.levelname,
                    LevelCnName = treeLevel.levelcnname,
                    IsCoHead = false,
                    Name = employeeInfo.name,
                    NickName = employeeInfo.name_a
                });
            }
            //// 4. 迭代取得上層單位
            //// 4.1. 根據矩陣關係往上層組織串
            if (crossRequired)
            {
                List<EmpOrgCross> crosses = await _EmpOrgCrossRepository.GeEmpOrgCrossListByDeptidAndRelationshipOn(deptid, new List<string> { "X", "V" });
                var upperOrganizationHeadList = new List<OrganizationHead>();

                foreach (var departmentCross in crosses)
                {
                    var result = await GetDummyOrganizationHeadList(
                        departmentCross.uporg_code_a,
                        employeeInfo.supervisor_id,
                        levelFrom,
                        levelTo,
                        coHeadRequired);
                    upperOrganizationHeadList.AddRange(result);
                }

                // 4.2. 根據組織樹往上層組織串
                if (!upperOrganizationHeadList.Any())
                {
                    var result = await GetDummyOrganizationHeadList(
                        org.uporg_code_a,
                        employeeInfo.supervisor_id,
                        levelFrom,
                        levelTo,
                        coHeadRequired);
                    upperOrganizationHeadList.AddRange(result);
                }

                organizationHeadList.AddRange(upperOrganizationHeadList);
            }

            return organizationHeadList;
        }

        public async Task<List<OrganizationHead>> GetDummyOrganizationHeadListAndCoo(string deptid, string coHeadId, int levelFrom, int levelTo, bool coHeadRequired, bool crossRequired = true)
        {
            List<OrganizationHead> organizationHeads = await GetDummyOrganizationHeadList(deptid, coHeadId, levelFrom, levelTo, coHeadRequired, crossRequired);
            //WIH  JL 部門有授權,不受層級限制，直接回傳組織架構內的主管清單
            if (new List<string>() { "JL0000", "JLL000", "JLL100" }.Contains(deptid))
            {
                return organizationHeads;
            }
            EmpOrg empOrg = await _EmpOrgRepository.GetDeptid(deptid);
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(empOrg.manager_id);
            if (levelTo <= 4 && employeeInfo != null)
            {
                string bg = employeeInfo.bg;
                string str_bg_cm = "CPBG,ENBG,GMAP,SCM,GLSM;SRBG,IABG,GMEA";
                if (str_bg_cm.Contains(bg))
                {
                    string bg_robort = "CPBG,ENBG,GMAP,SCM,GLSM";
                    string strEmpId = bg_robort.Contains(bg) ? "9901004" : "8306013";//CPBG單位,核決層級到BG時,增加Robert(9901004)簽核; IABG單位,增加Christine(8306013)簽核;
                    EmployeeInfo empInfo = await _EmployeeInfoRepository.QueryByEmplid(strEmpId);

                    OrganizationHead organizationHeadAdd = new OrganizationHead()
                    {
                        Emplid = strEmpId,
                        Deptid = empInfo.deptid,
                        TreeLevelNum = 4,
                        LevelName = "Co-COO",
                        LevelCnName = "共同營運長",
                        IsCoHead = false,
                        Name = empInfo.name,
                        NickName = empInfo.name_a
                    };
                    organizationHeads.Add(organizationHeadAdd);
                }
            }
            return organizationHeads;
        }

        public async Task<Result<string>> ReturnFinance1(string rno, string reason, string userId)
        {
            try
            {
                //先加入reject记录
                //再加入finance待签核
                Result<string> result = new Result<string>();
                ApprovalFlow currentFlow = new ApprovalFlow(); //待签核流程

                var query = (await _CashFileRepository.WithDetailsAsync()).Where(b => b.rno == rno && b.isDeanWay == true);
                if (query == null)
                {
                    result.status = 1;
                    result.message = L["NoWay2Record"];
                    return result;
                }
                CashHead cashHead = await _cashHeadRepository.GetByNo(rno);

                // ApprovalFlow allFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                //    .Where(f => f.rno == rno && f.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()).FirstOrDefault();
                //string finance = allFlows.aassignedemplid;
                //string assignedname = allFlows.assignedname;
                //string assigneddeptid = allFlows.assigneddeptid;
                //if (allFlows == null)
                //{
                //    //取出薪资请款的签核人
                //var FinApproverList = await _FinApproverDomainService.GetPostReviewApprover(cashHead.company,
                //                   "payroll", cashHead.deptid, ERSConsts.FinanceSignType.Finance1.ToValue());
                //    finance = string.Join(";", FinApproverList.data.Select(f => f.approver_emplid));
                //}
                var FinApproverList = await _FinApproverDomainService.GetFinApprover(cashHead.company,
                       "payroll", cashHead.deptid, ERSConsts.FinanceSignType.Finance1.ToValue());
                var approverIds = FinApproverList.data.Select(f => f.approver_emplid).ToList();
                string finance = string.Join(";", approverIds);

                // 查询所有签核人信息
                var empInfos = await _EmployeeInfoRepository.QueryByEmplidOrEngName(string.Join(";", approverIds));
                string financename = string.Join(";", empInfos.Select(e => e.name_a));
                string fianncedept = string.Join(";", empInfos.Select(e => e.deptid));

                decimal step = GetMaxStep(cashHead.rno).Result + 1;

                ApprovalFlow returnFlow = new ApprovalFlow();
                Guid return1Id = Guid.NewGuid(); //生成新的ID
                returnFlow.SetId(return1Id); //设置ID
                returnFlow.rno = cashHead.rno; // 报销单号
                returnFlow.step = step; // 步骤号递增
                returnFlow.stepname = ERSConsts.FinanceSignType.Way2ReturnFinance1.ToValue(); // 设置步骤名称为 Return
                returnFlow.status = ERSConsts.FormStatus.Returned.ToValue(); // 设置状态为 Return
                returnFlow.comment = "Return Reason:" + reason;
                returnFlow.aassignedemplid = userId; // 设置为当前处理人的用户ID
                returnFlow.assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.name_a; // 设置签核人姓名
                returnFlow.assigneddeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.deptid; // 设置签核人部门编号
                returnFlow.approveremplid = userId;
                returnFlow.approvername = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.name_a;
                returnFlow.approverdeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.deptid;
                returnFlow.approvedate = DateTime.Now;
                returnFlow.company = cashHead.company; // 签核公司别
                returnFlow.cdate = DateTime.Now; // 设置创建时间
                returnFlow.mdate = DateTime.Now;
                returnFlow.muser = userId;
                returnFlow.cuser = userId;

                returnFlow.count = GetMaxCount(cashHead.rno).Result; // 设置计数（分组批次号）
                returnFlow.order = GetMaxOrder(cashHead.rno).Result + 1;
                // 将 reject 记录保存到数据库中
                await _ApprovalFlowRepository.InsertAsync(returnFlow);

                ApprovalFlow newFlow = new ApprovalFlow();
                Guid newId = Guid.NewGuid(); //產生新的ID
                newFlow.SetId(newId); //設定ID
                newFlow.rno = cashHead.rno; //報銷單號
                newFlow.step = step + 1; //簽核步驟順序
                newFlow.stepname = ERSConsts.FinanceSignType.Finance1.ToValue(); //簽核步驟名稱
                newFlow.status = ERSConsts.FormStatus.PendingApproval.ToValue(); // 设置状态为 Reject
                newFlow.aassignedemplid = finance; //總務簽核人工號
                newFlow.assignedname = financename; //簽核人姓名
                newFlow.assigneddeptid = fianncedept; //簽核人部門代碼
                newFlow.company = cashHead.company; //簽核公司別
                newFlow.cdate = DateTime.Now;
                newFlow.count = GetMaxCount(cashHead.rno).Result;
                newFlow.order = GetMaxOrder(cashHead.rno).Result + 2;
                currentFlow = newFlow;
                await _ApprovalFlowRepository.InsertAsync(newFlow);

                cashHead.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                await _cashHeadRepository.UpdateAsync(cashHead);

                List<CashCarryhead> cashCarryHeadList = await _CashCarryheadRepository.GetListByRno(rno);
                if (cashCarryHeadList.Any())
                {
                    cashCarryHeadList.ForEach(carryhead =>
                        carryhead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString());
                    await _CashCarryheadRepository.UpdateManyAsync(cashCarryHeadList);
                }

                ////发邮件
                if (newFlow != null)
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            rno = cashHead.rno,
                            cuser = cashHead.cuser,
                            formcode = cashHead.formcode,
                            NextSign = currentFlow.aassignedemplid,
                            finishToSign = false
                        };
                        await _MailDomainService.NextLevelApprovalEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, currentFlow.aassignedemplid, "ReturnFinance1-返回会计", "ReturnFinance1");
                    }
                }
                result.message = L["ReturnFi1Success"];
                return result;

            }
            catch (Exception ex)
            {
                // 记录异常信息
                Console.WriteLine($"Error: {ex.Message}");
                throw; // 或根据需要处理异常
            }

        }

        public async Task<Result<string>> UpdateInvoiceToUnrequested(string rno, string token)
        {
            List<UpdatePayStatDto> invs = await (await _InvoiceRepository.WithDetailsAsync()).Where(x => x.rno == rno).Select(i => new UpdatePayStatDto() { invno = i.invno, invcode = i.invcode }).AsNoTracking().ToListAsync();
            return await UpdateInvStatToUnrequested(invs, token);
        }

        public async Task<Result<string>> UpdateInvStatToUnrequested(List<UpdatePayStatDto> invList, string token)
        {
            ERSApplyDto eRSApplyDto = new()
            {
                Paymentstat = "P01",
                Invoices = _ObjectMapper.Map<List<UpdatePayStatDto>, List<ERSInvDto>>(invList)
            };
            return await UpdatePaInvoiceStat(eRSApplyDto, token);
        }

        private async Task<Result<string>> UpdatePaInvoiceStat(ERSApplyDto ersApplyDto, string token)
        {
            Result<string> result = new Result<string>();
            string url = this._Configuration.GetSection("AutoPA:UpdatePaInvoiceStat").Value;
            HttpClient httpClient = _HttpClient.CreateClient();
            token = await _iAuthDomainService.GetIDMToken();
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogError("AutoPA:变更发票状态({Paymentstat})失败。无法取得 IDM token。", ersApplyDto.Paymentstat);
                return result;
            }
            httpClient.DefaultRequestHeaders.Add("Authorization", token);
            string datas = JsonConvert.SerializeObject(ersApplyDto);
            PaResult<string> response = await httpClient.PostHelperAsync<PaResult<string>>(url, datas);
            if (response == null)
            {
                _logger.LogError("AutoPA:变更发票状态({Paymentstat})失败。status:fail。入参: {Datas}", ersApplyDto.Paymentstat, datas); ;
            }
            else if (response.data == "success")
            {
                _logger.LogInformation("AutoPA:变更发票状态({Paymentstat})。status: {ResponseData}。入参: {Datas}", ersApplyDto.Paymentstat, response.data, datas);
            }
            return result;
        }

        public async Task<Result<List<ApprovalFlowDto>>> SaveApprovalFlow(CashHead cashHead, List<ApprovalFlow> approvalFlows)
        {
            Result<List<ApprovalFlowDto>> result = new Result<List<ApprovalFlowDto>>();
            //賦值rno到approvalFlows每一行數據
            foreach (var flow in approvalFlows)
            {
                flow.rno = cashHead.rno;
                flow.company = cashHead.company;
                flow.cuser = cashHead.cuser;
                flow.cdate = DateTime.Now;
                flow.count = await GetMaxCount(cashHead.rno) + 1;
                flow.approvedate = null;
                if (flow.status == ERSConsts.FormStatus.Approved.ToValue())
                {
                    flow.approvedate = DateTime.Now;
                    flow.comment = "By Pass";
                }

            }
            await _ApprovalFlowRepository.InsertManyAsync(approvalFlows, autoSave: true);
            List<ApprovalFlow> currentFlows = approvalFlows.Where(w => w.status == ERSConsts.FormStatus.PendingApproval.ToValue()).ToList();
            //发邮件
            foreach (var flow in currentFlows)
            {
                string[] cemplids = flow.aassignedemplid.Split(';', StringSplitOptions.RemoveEmptyEntries);
                foreach (var emplid in cemplids)
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            rno = cashHead.rno,
                            cuser = cashHead.cuser,
                            formcode = cashHead.formcode,
                            NextSign = emplid,
                            finishToSign = false
                        };
                        await _MailDomainService.NextLevelApprovalEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, emplid, "SaveApprovalFlow", "SaveApprovalFlow");
                    }
                }
            }
            return result;
        }

        //单据全部回转，入账会计reject
        public async Task<Result<string>> AllReverseReject(string rno, string comment, string userId, string token)
        {
            try
            {
                Result<string> result = new Result<string>();

                CashHead cashHead = await _cashHeadRepository.GetByNo(rno);

                decimal step = GetMaxStep(cashHead.rno).Result + 1;

                ApprovalFlow rejectFlow = new ApprovalFlow();
                Guid rejectId = Guid.NewGuid(); //生成新的ID
                rejectFlow.SetId(rejectId); //设置ID
                rejectFlow.rno = cashHead.rno; // 报销单号
                rejectFlow.step = step; // 步骤号递增
                rejectFlow.stepname = ERSConsts.FinanceSignType.Finance1ReverseReject.ToValue();// "Finance1 Reverse Reject"; // 设置步骤名称为 Reject
                rejectFlow.status = ERSConsts.FormStatus.Rejected.ToValue(); // 设置状态为 Reject
                rejectFlow.aassignedemplid = userId; // 设置为当前处理人的用户ID
                rejectFlow.assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.name_a; // 设置签核人姓名
                rejectFlow.assigneddeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.deptid; // 设置签核人部门编号
                rejectFlow.approveremplid = userId;
                rejectFlow.approvername = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.name_a;
                rejectFlow.approverdeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.deptid;
                rejectFlow.approvedate = DateTime.Now;
                rejectFlow.company = cashHead.company; // 签核公司别
                rejectFlow.cdate = DateTime.Now; // 设置创建时间
                rejectFlow.mdate = DateTime.Now;
                rejectFlow.muser = userId;
                rejectFlow.cuser = userId;
                rejectFlow.comment = comment;
                rejectFlow.count = GetMaxCount(cashHead.rno).Result; // 设置计数（分组批次号）
                rejectFlow.order = GetMaxOrder(cashHead.rno).Result + 1;

                // 将 reject 记录保存到数据库中
                await _ApprovalFlowRepository.InsertAsync(rejectFlow);
                cashHead.status = ERSConsts.FormStatus.Rejected.ToValue();
                await _cashHeadRepository.UpdateAsync(cashHead);
                // 我的发票状态变更,取消绑定单号
                await _BDInvoiceFolderRepository.CancelRno(cashHead.rno);
                //纸本
                await _ApprovalPaperDomainService.RejectPaper(cashHead.rno, cashHead.cuser);
                //发票状态转回待请款
                await UpdateInvoiceToUnrequested(cashHead.rno, token);
                //如果有冲销的预支金，需要恢复回预支金单
                List<CashDetail> details = (await _cashDetailRepository.WithDetailsAsync()).Where(x => x.rno.Equals(cashHead.rno)).ToList();
                if (details.Count > 0)
                {
                    foreach (CashDetail detail in details)
                    {
                        if (!string.IsNullOrEmpty(detail.advancerno))
                        {
                            CashAmount advanceAmount = (await _CashAmountRepository.WithDetailsAsync()).Where(x => x.rno.Equals(detail.advancerno)).FirstOrDefault();
                            if (advanceAmount != null)
                            {
                                advanceAmount.actamt += (decimal)detail.advanceamount;
                                await _CashAmountRepository.UpdateAsync(advanceAmount);

                            }
                        }
                    }
                }

                ////发邮件
                if (rejectFlow != null)
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            formcode = cashHead.formcode,
                            rno = cashHead.rno,
                            signUser = userId,
                            remark = comment,
                            cuser = cashHead.cuser,
                        };
                        await _MailDomainService.ReverseRejectEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, userId, "AllReverseReject-单据回转入帐会计reject", "ReverseRejectEmail");
                    }
                }

                result.message = L["RejectSucess"];
                return result;

            }
            catch (Exception ex)
            {
                // 记录异常信息
                Console.WriteLine($"Error: {ex.Message}");
                throw; // 或根据需要处理异常
            }

        }

        //单据部分回转，需要返回给申请人，增加一个步骤给申请人待签核
        public async Task<Result<string>> PartReverseReturn(string rno, string comment, string userId)
        {
            try
            {
                //先加入会计的返回记录
                //再加入申请人待签核
                Result<string> result = new Result<string>();
                ApprovalFlow currentFlow = new ApprovalFlow(); //待签核流程
                CashHead cashHead = await _cashHeadRepository.GetByNo(rno);
                //判断是不是全部回转的reverse
                List<CashCarryhead> list = await _CashCarryheadRepository.GetListByRno(rno);
                bool hasNotReverse = list.Any(x => !string.Equals(x.PostStatus, ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString(), StringComparison.OrdinalIgnoreCase));
                string reversestepname = ERSConsts.FinanceSignType.Finance1ReverseReturn.ToValue();
                if (hasNotReverse)
                {
                    reversestepname = ERSConsts.FinanceSignType.Finance1ReverseReturn.ToValue();
                }
                else
                {
                    // 全部都是reverse
                    reversestepname = ERSConsts.FinanceSignType.Finance1AllReverseReturn.ToValue();
                }
                //判斷是否已經有待簽核，有就刪掉
                List<ApprovalFlow> pendApprovalFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                      .Where(f => f.rno == rno && f.stepname == ERSConsts.FinanceSignType.Finance1ReverseResend.ToValue() && f.status ==
                                       ERSConsts.FormStatus.PendingApproval.ToValue()).ToList();
                if (pendApprovalFlows.Any())
                {
                    await _ApprovalFlowRepository.DeleteManyAsync(pendApprovalFlows);
                }

                //申请人信息
                EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(userId);
                decimal step = GetMaxStep(cashHead.rno).Result + 1;

                ApprovalFlow returnFlow = new ApprovalFlow();
                Guid rejectId = Guid.NewGuid(); //生成新的ID
                returnFlow.SetId(rejectId); //设置ID
                returnFlow.rno = cashHead.rno; // 报销单号
                returnFlow.step = step; // 步骤号递增
                returnFlow.stepname = reversestepname; //"Finance1 Reverse Return"; // TODEO
                returnFlow.status = ERSConsts.FormStatus.Approved.ToValue(); // TODO
                returnFlow.aassignedemplid = userId; // 设置为当前处理人的用户ID
                returnFlow.assignedname = employeeInfo?.name_a; // 设置签核人姓名
                returnFlow.assigneddeptid = employeeInfo?.deptid; // 设置签核人部门编号
                returnFlow.approveremplid = userId;
                returnFlow.approvername = employeeInfo?.name_a;
                returnFlow.approverdeptid = employeeInfo?.deptid;
                returnFlow.approvedate = DateTime.Now;
                returnFlow.company = cashHead.company; // 签核公司别
                returnFlow.cdate = DateTime.Now; // 设置创建时间
                returnFlow.mdate = DateTime.Now;
                returnFlow.muser = userId;
                returnFlow.cuser = userId;
                returnFlow.comment = comment;
                returnFlow.count = GetMaxCount(cashHead.rno).Result;
                returnFlow.order = GetMaxOrder(cashHead.rno).Result + 1;
                // 将 reject 记录保存到数据库中
                await _ApprovalFlowRepository.InsertAsync(returnFlow);

                ApprovalFlow newFlow = new ApprovalFlow();
                Guid newId = Guid.NewGuid(); //產生新的ID
                newFlow.SetId(newId); //設定ID
                newFlow.rno = cashHead.rno; //報銷單號
                newFlow.step = step + 1; //簽核步驟順序
                newFlow.stepname = ERSConsts.FinanceSignType.ReverseReturnApplicant.ToValue(); //TODO
                newFlow.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                newFlow.aassignedemplid = cashHead.cuser; //簽核人工號
                newFlow.assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(cashHead.cuser)
                    .Result.FirstOrDefault()?.name_a; //簽核人姓名
                newFlow.assigneddeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(cashHead.cuser)
                    .Result.FirstOrDefault()?.name_a; //簽核人部門代碼
                newFlow.company = cashHead.company; //簽核公司別
                newFlow.cdate = DateTime.Now;
                newFlow.count = GetMaxCount(cashHead.rno).Result;
                newFlow.order = GetMaxOrder(cashHead.rno).Result + 1;
                currentFlow = newFlow;
                await _ApprovalFlowRepository.InsertAsync(newFlow);

                //返回还需要加签finance1
                ApprovalFlow finance1Flow = new ApprovalFlow();
                Guid newId2 = Guid.NewGuid(); //產生新的ID
                finance1Flow.SetId(newId2); //設定ID
                finance1Flow.rno = cashHead.rno; //報銷單號
                finance1Flow.step = step + 2; //簽核步驟順序
                finance1Flow.stepname = ERSConsts.FinanceSignType.Finance1ReverseResend.ToValue(); //TODO
                finance1Flow.status = ERSConsts.FormStatus.FutureApproval.ToValue();
                finance1Flow.aassignedemplid = userId; //簽核人工號
                finance1Flow.assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.name_a; //簽核人姓名
                finance1Flow.assigneddeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.name_a; //簽核人部門代碼
                finance1Flow.company = cashHead.company; //簽核公司別
                finance1Flow.cdate = DateTime.Now;
                finance1Flow.count = GetMaxCount(cashHead.rno).Result;
                finance1Flow.order = GetMaxOrder(cashHead.rno).Result + 1;
                currentFlow = finance1Flow;
                await _ApprovalFlowRepository.InsertAsync(finance1Flow);
                returnFlow.cuser = userId;

                cashHead.status = ERSConsts.FormStatus.PendingApproval.ToValue();
                await _cashHeadRepository.UpdateAsync(cashHead);

                ////发邮件
                if (finance1Flow != null)
                {
                    try
                    {
                        MailParam mailParam = new MailParam
                        {
                            company = cashHead.company,
                            formcode = cashHead.formcode,
                            rno = cashHead.rno,
                            signUser = userId,
                            remark = comment,
                            cuser = cashHead.cuser,
                        };
                        await _MailDomainService.ReverseReturnEmail(mailParam);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(cashHead.rno, ex, cashHead.company, cashHead.formcode, userId, "PartReverseReturn-部分回转，返回给申请人", "ReverseReturnEmail");
                    }
                }
                result.message = L["ReturnSucess"];
                return result;

            }
            catch (Exception ex)
            {
                // 记录异常信息
                Console.WriteLine($"Error: {ex.Message}");
                throw; // 或根据需要处理异常
            }
        }

        /// <summary>
        /// 會計初審通過時，依 Head.BaseCurr 與該 head 下第一筆明細之 basecurr 重查匯率；
        /// 與第一筆明細既有 rate 相同則略過；否則更新 head 與該 head 下所有明細之 rate，並重算本位幣金額。
        /// TW 地區且單據為 CASH_5 且本位幣為 NTD／TWD／VND 時，Actamt2／TaxAmt2／wtaxamt2 四捨五入至整數；其餘為小數兩位。
        /// </summary>
        private async Task RefreshCashCarryExchangeRatesIfChangedAsync(List<CashCarryhead> heads, List<CashCarrydetail> details, CashHead cashHead)
        {
            if (heads == null || heads.Count == 0 || details == null || details.Count == 0 || cashHead == null)
                return;

            string area = await _bDCompanyCategoryRepository.QueryAreaByCompany(cashHead.company);
            bool isTw = string.Equals(area, "TW", StringComparison.OrdinalIgnoreCase);
            bool isVn = string.Equals(area, "VN", StringComparison.OrdinalIgnoreCase);
            bool isTwOrVn = isTw || isVn;
            if (!isTwOrVn)
                return;
            bool isCash5 = string.Equals(cashHead.formcode, ERSConsts.FormCode.CASH_5.ToString(), StringComparison.OrdinalIgnoreCase);

            foreach (CashCarryhead head in heads)
            {
                List<CashCarrydetail> linesForHead = details.Where(d => d.seq == head.Seq).OrderBy(d => d.item).ToList();
                if (linesForHead.Count == 0)
                    continue;

                CashCarrydetail firstLine = linesForHead[0];
                string docCurr = head.BaseCurr;
                if (string.IsNullOrWhiteSpace(docCurr) || string.IsNullOrWhiteSpace(firstLine.basecurr))
                    continue;

                var (actualRate, rawRate, _) = await _currencyDomainService.queryRate3(docCurr, firstLine.basecurr);
                if (CashCarrySapRateEquals(firstLine.rate, rawRate))
                    continue;

                int amountDecimals = (isTwOrVn && isCash5 && IsNtdOrVndCurrency(firstLine.basecurr)) ? 0 : 2;

                head.Rate = rawRate;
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


        public async Task<bool> CheckFinanceByPass(string rno)
        {
            List<CashDetail> cashDetails = await _cashDetailRepository.GetCashDetailsByNo(rno);
            List<Guid?> senarioids = cashDetails.Select(w => w.senarioid).Distinct().ToList();
            List<BDExpenseSenario> bDExpenseSenarios = (await _BdExpenseSenarioRepository.WithDetailsAsync()).Where(w => senarioids.Contains(w.Id)).AsNoTracking().ToList();
            List<BDExpenseSenario> notCanbypassfinanceapproval = bDExpenseSenarios.Where(w => w.canbypassfinanceapproval == false).ToList();
            if (notCanbypassfinanceapproval.Any())
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        /// <summary>
        /// 判斷財務可操作類型
        /// </summary>
        public async Task<Result<string>> CanOperableType(string rno, string userId)
        {
            var result = new Result<string>();

            // 查詢完整簽核流程
            List<ApprovalFlow> approvalFlows = await _ApprovalFlowRepository.GetApprovalFlowByRno(rno);
            if (approvalFlows == null || !approvalFlows.Any())
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            // 簽核流程會計一定要有簽核紀錄
            ApprovalFlow financeapprovalFlow = approvalFlows
                .FirstOrDefault(w => w.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() && w.status == ERSConsts.FormStatus.Approved.ToValue());
            if (financeapprovalFlow == null || !financeapprovalFlow.approveremplid.Equals(userId))
            {
                return ResultHelper.Error(new Result<string>(), "error");
            }

            // 取得當前簽核最後一步
            ApprovalFlow lastApprovalFlow = approvalFlows.FirstOrDefault();

            // 簽核狀態
            List<string> signStatus = new List<string>() {
                ERSConsts.FormStatus.PendingApproval.ToValue(),
                ERSConsts.FormStatus.FutureApproval.ToValue(),
            };

            // CashHead
            CashHead cashHead = await _cashHeadRepository.GetByNo(rno);
            if (cashHead == null)
            {
                return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
            }

            // 單據狀態
            List<string> rnoStatus = new List<string> {
                    ERSConsts.FormStatus.Approved.ToValue(),//簽核完成
                    ERSConsts.FormStatus.Posted.ToValue(),//已入賬
                    ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue(),//已確認入賬
                    ERSConsts.FormStatus.PaymentApproved.ToValue(),
                    ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue(),//財務主管駁回
                    ERSConsts.FormStatus.Rejected.ToValue(),//財務主管再次駁回
                    ERSConsts.FormStatus.Returned.ToValue() // 返回
            };

            // 單據狀態確認是否吻合
            if (rnoStatus.Contains(cashHead.status))
            {
                List<CashCarryhead> cashCarryheads = await _CashCarryheadRepository.GetListByRno(rno);

                // 入帳狀態如果有以下狀態，都不能有 財務返回 & 財務駁回
                if (cashCarryheads != null && cashCarryheads.Any() && cashCarryheads.Any(x =>
                    x.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString() ||
                    x.PostStatus == ERSConsts.CashCarryDetailStatusEnum.ApprovedReversed‌.ToString() ||
                    x.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Posting.ToString()))
                {
                    return ResultHelper.Error(new Result<string>(), "error");
                }

                // 駁回&返回 : 入帳狀態全部 PostFail
                if (cashCarryheads != null && cashCarryheads.Any() && cashCarryheads.All(x => x.PostStatus == ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString()))
                {
                    //增加判斷是否已經有返回了
                    if (approvalFlows.Any(w => signStatus.Contains(w.status)))
                    {
                        // 返回 : 財務簽核 Finance1 Confirm - pending_approval
                        if (lastApprovalFlow.stepname == ERSConsts.FinanceSignType.Finance1Confirm.ToValue() && lastApprovalFlow.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                        {
                            return ResultHelper.Success(result.data = ERSConsts.Button_ReturnAndReject);
                        }
                    }
                    else
                    {
                        return ResultHelper.Success(result.data = ERSConsts.Button_ReturnAndReject);
                    }
                }

                // 判斷簽核流程裡有沒有待簽或未來簽核，簽核中的不可再返回駁回，除了以下例外
                if (approvalFlows.Any(w => signStatus.Contains(w.status)))
                {
                    // 返回 : 財務簽核 Finance1 Confirm - pending_approval
                    if (lastApprovalFlow.stepname == ERSConsts.FinanceSignType.Finance1Confirm.ToValue() && lastApprovalFlow.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                    {
                        return ResultHelper.Success(result.data = ERSConsts.Button_Return);
                    }

                    return ResultHelper.Error(new Result<string>(), L["NoDataFound"]);
                }
                // 若單據有駁回判斷是否為 入帳主管駁回
                else if (approvalFlows.Any(w => w.status == ERSConsts.FormStatus.Rejected.ToValue()))
                {
                    // 返回&重新簽核 : 財務主管駁回 PostReview - Rejected
                    if ((lastApprovalFlow.stepname == ERSConsts.FinanceSignType.PostReview.ToValue() && lastApprovalFlow.status == ERSConsts.FormStatus.Rejected.ToValue()))
                    {
                        return ResultHelper.Success(result.data = ERSConsts.Button_ReturnAndReview);
                    }
                }
                else
                {
                    // 返回 : 已無任何的簽核流程
                    return ResultHelper.Success(result.data = ERSConsts.Button_Return);
                }
            }

            return ResultHelper.Error(new Result<string>(), "error");
        }

        /// <summary>
        /// 判斷單據狀態，和簽核流程最後一步的狀態，來決定財務可以執行的操作類型
        /// </summary>
        private async Task<ERSConsts.checkCashStatus> checkSignStatus(CashHead head, List<ApprovalFlow> approvalFlows)
        {
            // 取得當前簽核最後一步
            ApprovalFlow lastApprovalFlow = approvalFlows.FirstOrDefault();

            // 財務主管是否有駁回紀錄
            ApprovalFlow PostReviewApprovalFlow = approvalFlows.FirstOrDefault(w =>
                w.stepname == ERSConsts.FinanceSignType.PostReview.ToValue() &&
                w.status == ERSConsts.FormStatus.Rejected.ToValue());

            // 當前最後一筆是 財務主管審核 的簽核狀態時，且財務主管審核為駁回，單據狀態為已駁回，才可以重簽
            if (lastApprovalFlow.stepname == ERSConsts.FinanceSignType.PostReview.ToValue() &&
                lastApprovalFlow.status == ERSConsts.FormStatus.Rejected.ToValue() &&
                head.status == ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue())
            {
                return ERSConsts.checkCashStatus.ConfirmedPostedRejected;
            }

            // 財務主管有簽核紀錄，並且當前最後一筆簽核是 財務審核 的簽核狀態時，才可以重簽
            if (PostReviewApprovalFlow != null &&
                lastApprovalFlow.stepname == ERSConsts.FinanceSignType.Finance1Confirm.ToValue() &&
                lastApprovalFlow.status == ERSConsts.FormStatus.Approved.ToValue() &&  // 這邊用 Approved 是因為同意時會先更改狀態才到這個 service 中
                head.status == ERSConsts.FormStatus.Returned.ToValue() ||
                head.status == ERSConsts.FormStatus.Rejected.ToValue())
            {
                return ERSConsts.checkCashStatus.ConfirmedPostedRejectedFinance1ConfirmAgree;
            }

            return ERSConsts.checkCashStatus.checkError;

        }

        /// <summary>
        ///  財務主管重新簽核簽核人邏輯：如果有維護簽核人，先按照簽核人抓取，如果沒有簽核人看是否有簽核層級，如果每維護，預設抓取部門主管
        /// </summary>
        public async Task<ApprovalFlow> getPostReviewApproval(CashHead cashHead, bool iswaytwo, bool bypassSite, string category, string type, ApprovalFlow finance1Approval, decimal step, decimal order)
        {
            string signstatus = (iswaytwo && bypassSite)
                ? ERSConsts.FormStatus.Approved.ToValue()
                : ERSConsts.FormStatus.PendingApproval.ToValue();

            //如果维护了数据，先按照签核人抓取，没有签核人看是否有签核层级，如果每维护，默认抓取部门主管
            var FinApproverList = await _FinApproverDomainService.GetPostReviewApprover(cashHead.company, category, cashHead.deptid, type);
            string level = "";
            string allP = "";
            //签核人有数值且level不为空
            if (FinApproverList.data == null || FinApproverList.data.Count == 0)
            {
                EmployeeInfo employee = await _EmployeeInfoRepository.QueryByEmplid(finance1Approval.approveremplid);
                EmpOrg empOrg = await _EmpOrgRepository.GetDeptid(employee.deptid);
                while (empOrg != null && empOrg.tree_level >= 9)
                {
                    allP = empOrg.manager_id;
                    empOrg = await _EmpOrgRepository.GetDeptid(empOrg.uporg_code_a);
                }
            }
            else if ((FinApproverList.data != null || FinApproverList.data.Count > 0) && FinApproverList.data.Any(x => string.IsNullOrEmpty(x.approver_emplid) && !string.IsNullOrEmpty(x.signlevel)))
            {
                EmployeeInfo employee = await _EmployeeInfoRepository.QueryByEmplid(finance1Approval.approveremplid);
                EmpOrg empOrg = await _EmpOrgRepository.GetDeptid(employee.deptid);
                allP = empOrg.manager_id;
                if (level == "7")
                {
                    while (empOrg.tree_level >= 7)
                    {
                        if (empOrg != null)
                        {
                            allP = empOrg.manager_id;
                        }
                        empOrg = await _EmpOrgRepository.GetDeptid(empOrg.uporg_code_a);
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
                        empOrg = await _EmpOrgRepository.GetDeptid(empOrg.uporg_code_a);
                    }
                }
            }
            else
            {

                level = FinApproverList.data.FirstOrDefault().signlevel;
                allP = string.Join(";", FinApproverList.data.Select(f => f.approver_emplid));
            }

            ApprovalFlow newFlow = new ApprovalFlow();
            Guid newId = Guid.NewGuid(); //產生新的ID
            newFlow.SetId(newId); //設定ID
            newFlow.rno = cashHead.rno; //報銷單號
            newFlow.step = step;
            newFlow.order = order;
            newFlow.stepname = type; //簽核步驟名稱
            newFlow.aassignedemplid = allP; //總務簽核人工號
            if (!string.IsNullOrEmpty(allP))
            {
                var empList = await _EmployeeInfoRepository.QueryByEmplidOrEngName(allP);
                var emp = empList.FirstOrDefault();
                newFlow.assignedname = emp?.name_a ?? "";
                newFlow.assigneddeptid = emp?.deptid ?? "";
            }
            else
            {
                newFlow.assignedname = "";
                newFlow.assigneddeptid = "";
            }
            if (iswaytwo && bypassSite)
            {
                newFlow.approvername = "Way2 By Pass";
                newFlow.approveremplid = "Way2 By Pass";
                newFlow.comment = "Way2 By Pass";
                newFlow.approvedate = DateTime.Now;
            }
            newFlow.status = signstatus;
            newFlow.company = cashHead.company; //簽核公司別
            newFlow.cdate = DateTime.Now;
            newFlow.count = await GetMaxCount(cashHead.rno);

            return newFlow;
        }





        private async Task sendMailExceptionLog(string rno, Exception ex, string company, string formcode, string aassignedemplid, string apiService, string apiRemark)
        {
            // 记录日志
            _logger.LogError(ex, $"Mail Error failed for RNO: {rno}");

            // 获取接收邮件的收件人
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
            await _MailLogRepository.InsertAsync(mailLog);

            // 获取接收邮件的收件人
            var mailTo = new List<string> { "K8SWHQERS@wistron.com" };

            if (mailTo != null && mailTo.Any())
            {
                var primaryRecipient = mailTo.First();
                var ccRecipients = string.Join(";", mailTo.Skip(1));

                // 发送错误邮件
                _EmailHelper.SendEmail($"{apiService} {apiRemark} Failed for {rno}", primaryRecipient, ccRecipients, ex.ToString());
            }
        }
        /// <summary>
        /// 用orgchart串的
        /// </summary>
        public async Task<List<OrganizationHead>> GetOrganizationHeadList(string deptid, int levelFrom, int levelTo, bool coHeadRequired, bool crossRequired = true)
        {
            List<EmpOrgchart> empOrgcharts = await _EmpOrgchartRepository.GetDeptid(deptid);
            //先取出，再看99是哪一級的
            List<EmpOrgchart> level99List = empOrgcharts.Where(w => w.tree_level_num == 99).ToList();
            //找到開始部門
            EmpOrgchart nowEmpOrgchart = empOrgcharts.FirstOrDefault(w => w.path_to_root == deptid);
            if (nowEmpOrgchart == null)
            {
                return new List<OrganizationHead>();
            }
            List<OrganizationHead> organizationHeads = new List<OrganizationHead>();
            int nowTreeLevelNum = 0;
            while ((nowEmpOrgchart.tree_level_num <= levelFrom || nowEmpOrgchart.tree_level_num == 99) && nowEmpOrgchart.tree_level_num >= levelTo)
            {
                OrganizationHead organizationHead = new OrganizationHead()
                {
                    Emplid = nowEmpOrgchart.managerid,
                    Deptid = nowEmpOrgchart.path_to_root,
                    DeptName = nowEmpOrgchart.descr,
                    TreeLevelNum = (int)nowEmpOrgchart.tree_level_num,
                    IsCoHead = nowEmpOrgchart.cohead_dept.Equals("Y"),
                    IsVirtual = nowEmpOrgchart.cross_dept_type.Equals("VIRTUAL ")
                };
                if (organizationHead.TreeLevelNum != 99)
                {
                    nowTreeLevelNum = (int)nowEmpOrgchart.tree_level_num;
                }
                if (organizationHead.TreeLevelNum == 99)
                {
                    organizationHead.TreeLevelNum = nowTreeLevelNum - 1;
                }
                organizationHeads.Add(organizationHead);
                if (nowEmpOrgchart.parent_deptid == null)
                {
                    break;
                }
                nowEmpOrgchart = empOrgcharts.FirstOrDefault(w => w.path_to_root == nowEmpOrgchart.parent_deptid);

            }
            return organizationHeads;
        }

        /// <summary>
        /// 用orgchart串的
        /// </summary>
        public async Task<List<OrganizationHead>> GetOrganizationHeadListAndCoo(string deptid, int levelFrom, int levelTo, bool coHeadRequired, bool crossRequired = true)
        {
            List<OrganizationHead> organizationHeads = await GetOrganizationHeadList(deptid, levelFrom, levelTo, coHeadRequired, crossRequired);
            if (!organizationHeads.Any() || organizationHeads.Min(x => x.TreeLevelNum) > 4)
            {
                return organizationHeads;
            }

            //WIH  JL 部門有授權,不受層級限制，直接回傳組織架構內的主管清單
            if (new List<string>() { "JL0000", "JLL000", "JLL100" }.Contains(deptid))
            {
                return organizationHeads;
            }
            EmpOrg empOrg = await _EmpOrgRepository.GetDeptid(deptid);
            if (empOrg == null)
            {
                return organizationHeads;
            }
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(empOrg.manager_id);
            if (levelTo <= 4 && employeeInfo != null)
            {
                string bg = employeeInfo.bg;
                string str_bg_cm = "CPBG,ENBG,GMAP,SCM,GLSM;SRBG,IABG,GMEA,BG1,BG2,BG3,BG5,GSCM";//2026-3-3 BG名称有调整,BG1取代CPBG；BG2取代ENBG；BG3取代IABG；BG5取代SRBG；GSCM取代SCM
                if (str_bg_cm.Contains(bg))
                {
                    string bg_robort = "CPBG,ENBG,GMAP,SCM,GLSM,BG1,BG2,GSCM";
                    string strEmpId = bg_robort.Contains(bg) ? "9901004" : "8306013";//CPBG單位,核決層級到BG時,增加Robert(9901004)簽核; IABG單位,增加Christine(8306013)簽核;
                    EmployeeInfo empInfo = await _EmployeeInfoRepository.QueryByEmplid(strEmpId);

                    OrganizationHead organizationHeadAdd = new OrganizationHead()
                    {
                        Emplid = strEmpId,
                        Deptid = empInfo.deptid,
                        TreeLevelNum = 4,
                        LevelName = "Co-COO",
                        LevelCnName = "共同營運長",
                        IsCoHead = false,
                        IsVirtual = false,
                        Name = empInfo.name,
                        NickName = empInfo.name_a
                    };
                    organizationHeads.Add(organizationHeadAdd);
                }
            }
            return organizationHeads;
        }

        //待签核页面的公司下拉框用待签核数据的公司
        //type: 待签核表单，入账待签核，reverse待签核
        public async Task<Result<List<string>>> GetPendingApprovalCompany(string userId, string type)
        {
            var flows = await _ApprovalFlowRepository.WithDetailsAsync();

            var flowsList = flows.Where(flow => flow.status == ERSConsts.FormStatus.PendingApproval.ToValue()).ToList();

            if (type == "PostReview")
            {
                flowsList = flows.Where(flow => flow.status == ERSConsts.FormStatus.PendingApproval.ToValue() && flow.stepname == ERSConsts.FinanceSignType.PostReview.ToValue()).ToList();
            }
            else if (type == "ReverseReview")
            {
                flowsList = flows.Where(flow => flow.status == ERSConsts.FormStatus.PendingApproval.ToValue() && flow.stepname == ERSConsts.FinanceSignType.ReverseReview.ToValue()).ToList();
            }
            var ausersQuery = (from flow in flowsList
                               let assignedIds = (flow.aassignedemplid ?? "")
                                   .Split(';', StringSplitOptions.RemoveEmptyEntries)
                                   .Select(x => x.Trim())
                                   .ToList()
                               where assignedIds.Any(id => userId.Contains(id))
                               select flow).ToList();
            var companyList = ausersQuery
                .Where(e => !string.IsNullOrWhiteSpace(e.company))
                .Select(e => e.company)
                .Distinct()
                .OrderBy(a => a)
                .ToList();

            return new Result<List<string>>
            {
                data = companyList,
                total = companyList.Count,
            };
        }

        public async Task<Result<string>> UpdateUberTransactional(string rno, string status, string userid)
        {
            Result<string> result = new Result<string>();

            try
            {
                var now = DateTime.Now;

                if (string.IsNullOrEmpty(rno))
                {
                    return ResultHelper.Error(result, L["RnoHaveNoData"]);
                }

                var day = await _UberTransactionalDayRepository.GetUberTransactionalDayListByRno(rno);
                if (day.Count > 0)
                {
                    day.ForEach(x =>
                    {
                        x.SignStatus = status;
                        x.muser = userid;
                        x.mdate = now;
                    });

                    await _UberTransactionalDayRepository.UpdateManyAsync(day);
                }

                var monthly = await _UberMonthlyStatusDetailRepository.GetUberMonthlyDetailByRno(rno);
                if (monthly.Count > 0)
                {
                    monthly.ForEach(x =>
                    {
                        x.signStatus = status;
                        x.muser = userid;
                        x.mdate = now;
                    });

                    await _UberMonthlyStatusDetailRepository.UpdateManyAsync(monthly);
                }

                return ResultHelper.Success(result.data = string.Empty);
            }
            catch
            {
                return ResultHelper.SystemError(result);
            }
        }
        public async Task<Result<List<string>>> GetSignedApprovalCompany(string userId)
        {
            var flows = await _ApprovalFlowRepository.WithDetailsAsync();
            var companyList = flows.Where(flow => flow.aassignedemplid == userId)
                .Select(e => e.company)
                .Distinct()
                .OrderBy(a => a)
                .ToList();

            return new Result<List<string>>
            {
                data = companyList,
                total = companyList.Count,
            };
        }

        //1.抓取自动入账，但是未启用付款的的单据，把confirmapproved的单据更新为close
        //2.抓取所有启动付款的公司，当状态为paymentapproved的资料更新为closed
        //3.抓取未启动抛送sap,且未开启付款的单据，把approved更新为closed
        public async Task CloseStatus()
        {
            //抓取时间范围内的单据才处理
            var timeRange = await _AppConfigRepository.GetValue("CloseStatus_TimeRange");

            //先抓取不自动入账和不启动付款的公司
            var nottoSapcompanyList = await _AppConfigRepository.GetValue("not_toSap");
            var NoNeedPaymentcompanyList = await _AppConfigRepository.GetValue("Payment_not_enabled");
            List<string> nottoSapcompany = !string.IsNullOrEmpty(nottoSapcompanyList?.value)
                ? nottoSapcompanyList.value.Split(',').ToList()
                : new List<string>();

            List<string> noNeedPaymentCompany = !string.IsNullOrEmpty(NoNeedPaymentcompanyList?.value)
                ? NoNeedPaymentcompanyList.value.Split(',').ToList()
                : new List<string>();
            //Case1.抓取自动入账（不在not_toSap），但是未启用付款（在Payment_not_enabled）的单据，把confirmapproved的单据更新为close

            List<CashHead> cashheadList1 =
            await _cashHeadRepository.GetPendingData(ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue());

            cashheadList1 = cashheadList1
                .Where(w =>
                    noNeedPaymentCompany.Contains(w.company, StringComparer.OrdinalIgnoreCase) &&
                    !nottoSapcompany.Contains(w.company, StringComparer.OrdinalIgnoreCase))
                .ToList();
            if (cashheadList1 != null && cashheadList1.Any())
            {
                foreach (var cashHead in cashheadList1)
                {
                    cashHead.status = ERSConsts.FormStatus.Closed.ToValue();
                    await _cashHeadRepository.UpdateAsync(cashHead);
                }
            }

            List<CashHead> cashheadList2 =
            await _cashHeadRepository.GetPendingData(ERSConsts.FormStatus.PaymentApproved.ToValue());
            cashheadList2 = cashheadList2
               .Where(w => !noNeedPaymentCompany.Contains(w.company, StringComparer.OrdinalIgnoreCase))
               .ToList();
            if (cashheadList2 != null && cashheadList2.Any())
            {
                foreach (var cashHead in cashheadList2)
                {
                    cashHead.status = ERSConsts.FormStatus.Closed.ToValue();
                    await _cashHeadRepository.UpdateAsync(cashHead);
                }
            }

            List<string> zeroActamtRnoList = await _CashAmountRepository.GetZeroActamtRnoList();

            if (zeroActamtRnoList.Any())
            {
                List<CashHead> cashheadList22 = await _cashHeadRepository.GetPendingData(ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue());
                cashheadList22 = cashheadList22
                   .Where(w => !noNeedPaymentCompany.Contains(w.company, StringComparer.OrdinalIgnoreCase)
                   && zeroActamtRnoList.Contains(w.rno))
                   .ToList();
                if (cashheadList22.Any())
                {
                    foreach (var cashHead in cashheadList22)
                    {
                        cashHead.status = ERSConsts.FormStatus.Closed.ToValue();
                        await _cashHeadRepository.UpdateAsync(cashHead);
                    }
                }
            }


            //Case3.抓取未启动抛送sap,且未开启付款的单据，把approved更新为closed
            List<string> allNoCompany = nottoSapcompany
                .Intersect(noNeedPaymentCompany, StringComparer.OrdinalIgnoreCase)
                .ToList();

            List<CashHead> cashheadList3 = await _cashHeadRepository.GetFinance1PendingData(ERSConsts.FormStatus.Approved.ToValue(), allNoCompany);
            if (cashheadList3 != null && cashheadList3.Any())
            {
                foreach (var cashHead in cashheadList3)
                {
                    cashHead.status = ERSConsts.FormStatus.Closed.ToValue();
                    await _cashHeadRepository.UpdateAsync(cashHead);
                }
            }

        }

        private List<string> GetDeptIds(string? deptIdValue)
        {
            if (string.IsNullOrWhiteSpace(deptIdValue))
                return new List<string>();

            if (deptIdValue.TrimStart().StartsWith("["))
            {
                return JsonConvert.DeserializeObject<List<DeptInfo>>(deptIdValue)?
                    .Select(x => x.deptId)
                    .OrderBy(x => x)
                    .ToList()
                    ?? new List<string>();
            }

            return new List<string> { deptIdValue };
        }

        public async Task<XSSFWorkbook> DownloadSelfPendingList(Request<ToBeSignedDto> request, string timeZone, string userId)
        {
            var cashHeadCount = (await _cashHeadRepository.WithDetailsAsync()).AsNoTracking().Count();

            request.pageIndex = 1;
            request.pageSize = cashHeadCount;
            Result<List<ToBeSignedDto>> result = await QuerySignedFormByUserId(request, timeZone, userId);
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet");
            if (result != null && result.data.Count() > 0)
            {
                for (int i = 0; i < result.data.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 1);
                    dataRow.CreateCell(0).SetCellValue(result.data[i].company);
                    dataRow.CreateCell(1).SetCellValue(result.data[i].rno);
                    dataRow.CreateCell(2).SetCellValue(result.data[i].formname);
                    dataRow.CreateCell(3).SetCellValue(result.data[i].scenarioTypeName);
                    dataRow.CreateCell(4).SetCellValue(result.data[i].requirespaperattachment);
                    dataRow.CreateCell(5).SetCellValue(result.data[i].currency);
                    dataRow.CreateCell(6).SetCellValue(result.data[i].actamt.ToString());
                    dataRow.CreateCell(7).SetCellValue(result.data[i].cuser);
                    dataRow.CreateCell(8).SetCellValue(result.data[i].cname);
                    dataRow.CreateCell(9).SetCellValue(result.data[i].applicantDeptId);
                    dataRow.CreateCell(10).SetCellValue(result.data[i].cdate.ToString());
                    dataRow.CreateCell(11).SetCellValue(result.data[i].stepname);
                    dataRow.CreateCell(12).SetCellValue(result.data[i].pendingDays);
                    dataRow.CreateCell(13).SetCellValue(result.data[i].vendor);

                }
            }
            else
            {
                IRow dataRow = sheet.CreateRow(0);
            }
            return workbook;
        }


        internal class SignDept
        {
            public string deptid { get; set; }
            public string signitem { get; set; }
            public string signlevel { get; set; }

            public decimal amount { get; set; } = 0;

            public string[] senarioLevel { get; set; }
        }

        internal class SignManager
        {
            public string deptid { get; set; }
            public string signlevel { get; set; }
            public string managerid { get; set; }
            public string LevelName { get; set; }
        }
    }
}
