﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Application;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.Employee;
using ERS.DTO.Report;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NUglify.Helpers;
using Volo.Abp.ObjectMapping;

namespace ERS.DomainServices
{
    public class Cash3ADomainService : CommonDomainService, ICash3ADomainService
    {
        private IBDCashReturnRepository _bdcashreturnRepository;
        private IObjectMapper _objectMapper;
        private ICashDetailRepository _CashDetailRepository;
        private ICashHeadRepository _CashHeadRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IBDashReturnRepository _BDashReturnRepository;
        private IApprovalDomainService _ApprovalDomainService;
        private ICashFileRepository _CashFileRepository;
        private IMinioRepository _MinioRepository;
        private IAutoNoRepository _AutoNoRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IEmpOrgRepository _EmpOrgRepository;
        private IConfiguration _configuration;
        private IProxyCashRepository _ProxyCashRepository;
        private IMinioDomainService _minioDomainService;
        private IAppConfigRepository _appConfigRepository;
        private IApprovalFlowDomainService _iApprovalFlowDomainService;
        private ISubBankinfoRepository _SubBankInfoRepository;
        private IBankinfoRepository _bankinfoRepository;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;
        private IEmployeeDomainService _employeeDomainService;
        private ICashCarrydetailRepository _iCashCarrydetailRepository;

        public Cash3ADomainService(
            IBDCashReturnRepository bDCashReturnRepository,
            IObjectMapper ObjectMapper,
            ICashDetailRepository CashDetailRepository,
            ICashHeadRepository CashHeadRepository,
            ICashAmountRepository CashAmountRepository,
            IBDashReturnRepository BDashReturnRepository,
            IAutoNoRepository AutoNoRepository,
            IApprovalDomainService ApprovalDomainService,
            ICashFileRepository CashFileRepository,
            IEmployeeInfoRepository EmployeeInfoRepository,
            IMinioRepository MinioRepository,
            IProxyCashRepository proxyCashRepository,
            IMinioDomainService minioDomainService,
            IEmpOrgRepository EmpOrgRepository, IConfiguration configuration,
            IAppConfigRepository appConfigRepository,
            IApprovalFlowDomainService ApprovalFlowDomainService,
            ISubBankinfoRepository SubBankInfoRepository,
            IBankinfoRepository bankinfoRepository,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository,
            IEmployeeDomainService employeeDomainService,
            ICashCarrydetailRepository cashCarrydetailRepository
            )
        {
            _bdcashreturnRepository = bDCashReturnRepository;
            _objectMapper = ObjectMapper;
            _CashDetailRepository = CashDetailRepository;
            _CashHeadRepository = CashHeadRepository;
            _CashAmountRepository = CashAmountRepository;
            _BDashReturnRepository = BDashReturnRepository;
            _AutoNoRepository = AutoNoRepository;
            _ApprovalDomainService = ApprovalDomainService;
            _CashFileRepository = CashFileRepository;
            _MinioRepository = MinioRepository;
            _EmployeeInfoRepository = EmployeeInfoRepository;
            _EmpOrgRepository = EmpOrgRepository;
            _configuration = configuration;
            _ProxyCashRepository = proxyCashRepository;
            _minioDomainService = minioDomainService;
            _appConfigRepository = appConfigRepository;
            _iApprovalFlowDomainService = ApprovalFlowDomainService;
            _SubBankInfoRepository = SubBankInfoRepository;
            _bankinfoRepository = bankinfoRepository;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
            _employeeDomainService = employeeDomainService;
            _iCashCarrydetailRepository = cashCarrydetailRepository;
        }
        /// <summary>
        /// 向上递归找出部级部门代码
        /// </summary>
        private async Task<EmpOrg> GetMinisterialDeptid(string deptid)
        {
            var empOrg = (await _EmpOrgRepository.WithDetailsAsync())
                .AsNoTracking()
                .FirstOrDefault(b => b.deptid == deptid);

            if (empOrg == null || empOrg.tree_level <= 9)
                return empOrg;

            return await GetMinisterialDeptid(empOrg.uporg_code_a);
        }
        /// <summary>
        /// 获取所有下级部门
        /// </summary>
        public async Task<List<string>> GetAllLowerDepts(string deptid, List<string> list)
        {
            List<string> empOrg = (await _EmpOrgRepository.WithDetailsAsync()).Where(b => b.uporg_code_a == deptid).Select(i => i.deptid).AsNoTracking().Distinct().ToList();
            list.Add(deptid);
            foreach (string item in empOrg)
            {
                list = await GetAllLowerDepts(item, list);
            }
            return list;
        }
        /// <summary>
        /// 获取所有下级部门
        /// </summary>
        public async Task<Result<List<DeferredDto>>> DeferredQuery(string user, string company, string category)
        {
            Result<List<DeferredDto>> result = new();
            //所有预支金明细
            List<DeferredDto> deferredlist = new List<DeferredDto>();
            //申请人信息
            EmployeeInfo employee = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => w.emplid == user).AsNoTracking().FirstOrDefault();
            // 申請人管理部門
            EmpOrg managerDeptInfo = (await _EmpOrgRepository.WithDetailsAsync()).Where(w => w.manager_id == user).AsNoTracking().FirstOrDefault();
            // 判斷部門
            string dept = (managerDeptInfo != null && managerDeptInfo.tree_level >= 9)
                ? managerDeptInfo.deptid
                : employee?.deptid ?? "";

            EmpOrg deptInfo = (await _EmpOrgRepository.WithDetailsAsync()).Where(w => w.deptid == dept).AsNoTracking().FirstOrDefault();
            // 判斷是否為部級以上
            bool isManagerDeptBelowMinisterial = managerDeptInfo != null ? (managerDeptInfo?.tree_level) < 9 : false;
            bool isDeptBelowMinisterial = (deptInfo?.tree_level ?? 0) < 9;

            List<string> userList = new List<string>();
            if (isManagerDeptBelowMinisterial || isDeptBelowMinisterial)
            {
                userList.Add(user); // 只查自己
            }
            else
            {
                var ministerialDept = await GetMinisterialDeptid(dept);
                var allDeptList = (await GetAllLowerDepts(ministerialDept.deptid, new List<string>()))
                    .Distinct()
                    .ToList();

                userList = (await _EmployeeInfoRepository.WithDetailsAsync())
                    .Where(w => allDeptList.Contains(w.deptid))
                    .Select(s => s.emplid)
                    .ToList();

                userList.Add(user); // 加上自己
            }

            //(20240809修改为同时带出代理人)
            userList = userList.Concat(await _ProxyCashRepository.ReadProxyByAmplid(user)).Distinct().ToList();
            string senarioname = string.Empty;
            if (!string.IsNullOrEmpty(category))
            {
                //一般交际填单默认带报销情境里面该公司别下的交际费一项，后面起单时需要用到报销情境的ID
                BDExpenseSenario senario = (await _bDExpenseSenarioRepository.WithDetailsAsync()).Where(s => s.company == company && s.category == ERSConsts.SenarioCategoryEnum.DefaultEntertainment1.ToValue()).FirstOrDefault();
                if (senario != null)
                {
                    senarioname = senario.senarioname;
                }
                else
                {
                    result.message = L["ExpenseSenarioNotExist"];
                    return result;
                }
            }
            // 取得所有符合條件的 CashDetail
            var allCashDetails = (await _CashDetailRepository.WithDetailsAsync())
                .Where(w => userList.Contains(w.cuser) && w.formcode == "CASH_3" && w.company == company)
                .WhereIf(!string.IsNullOrEmpty(category), w => w.senarioname == senarioname)
                .WhereIf(string.IsNullOrEmpty(category), w => w.senarioname != senarioname)
                .AsNoTracking()
                .ToList();

            // 建立 rno 清單供後續查詢使用
            var rnoList = allCashDetails.Select(s => s.rno).Distinct().ToList();

            // 批次取得相關資料
            var allCashHeads = (await _CashHeadRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno))
                .AsNoTracking()
                .ToList();

            var allCashReturns = (await _bdcashreturnRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno))
                .AsNoTracking()
                .ToList();

            var allCashFiles = (await _CashFileRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno) && w.ishead == "N")
                .AsNoTracking()
                .ToList();

            var allCashAmounts = (await _CashAmountRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno))
                .AsNoTracking()
                .ToList();

            // 建立 DeferredDto 清單
            foreach (var detail in allCashDetails)
            {
                var head = allCashHeads.FirstOrDefault(w => w.rno == detail.rno);
                var bDCash = allCashReturns.Where(w => w.rno == detail.rno).ToList();
                var amount = allCashAmounts.FirstOrDefault(b => b.rno == detail.rno);
                var cashFiles = allCashFiles.Where(w => w.rno == detail.rno).ToList();

                if (head == null || amount == null) continue;

                if (bDCash.Any())
                    amount.actamt -= bDCash.Sum(i => i.amount);

                if (amount.actamt == 0) continue;

                var today = DateTime.Today;
                var cdate = Convert.ToDateTime(detail.cdate).Date;
                var revsdate = Convert.ToDateTime(detail.revsdate).Date;

                var dto = new DeferredDto
                {
                    expcode = detail.expcode,
                    expname = detail.expname,
                    company = head.company,
                    cuser = head.cuser,
                    cname = head.cname,
                    payeeid = head.payeeId,
                    payeename = head.payeename,
                    rno = detail.rno,
                    remark = detail.summary,
                    amount = Convert.ToDecimal(detail.baseamt),
                    actamt = amount.actamt,
                    opendays = (today - cdate).Days,
                    delaydays = Math.Max(0, (today - revsdate).Days),
                    delay = head.overduesum,
                    revsdate = revsdate,
                    cdate = cdate,
                    file = _objectMapper.Map<List<CashFile>, List<CashFileDto>>(cashFiles),
                    senarioid = detail.senarioid,
                    scenarioTypeName = detail.senarioname,
                    currency = amount.currency
                };

                deferredlist.Add(dto);
            }

            // 過濾交際費並去重
            deferredlist = deferredlist
                .Where(w => w.expcode != "EXP02")
                .GroupBy(s => s.rno)
                .Select(g => g.First())
                .ToList();

            var approvedRnos = new List<string>();
            //判斷是否是未啟用付款功能的公司別
            //check
            string paymentNotEnabledCompanyInfo = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == "Payment_not_enabled").FirstOrDefault().value;
            if (paymentNotEnabledCompanyInfo.Contains(company))
            {
                //如果是未啟用付款功能的公司別，則不過濾單據，直接顯示
                approvedRnos = (await _CashHeadRepository.WithDetailsAsync())
                    .Where(w => deferredlist.Select(s => s.rno).Contains(w.rno) &&
                        (w.status == ERSConsts.FormStatus.Approved.ToValue()
                        || w.status == ERSConsts.FormStatus.Posted.ToValue()
                        || w.status == ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue()
                        || w.status == ERSConsts.FormStatus.ConfirmedPostedRejected.ToValue()
                        || w.status == ERSConsts.FormStatus.PendingPaymentApproval.ToValue())
                        || w.status == ERSConsts.FormStatus.Closed.ToValue())
                    .Select(w => w.rno)
                    .ToList();
            }
            else
            {
                approvedRnos = (await _CashHeadRepository.WithDetailsAsync())
                    .Where(w => deferredlist.Select(s => s.rno).Contains(w.rno) &&
                        w.status == ERSConsts.FormStatus.PaymentApproved.ToValue()
                        || w.status == ERSConsts.FormStatus.Closed.ToValue())
                    .Select(w => w.rno)
                    .ToList();
            }

            deferredlist = deferredlist
            .Where(w => approvedRnos.Contains(w.rno))
            .ToList();

            result.data = deferredlist;
            result.total = deferredlist.Count;
            return result;
        }

        public async Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status = "P")
        {
            var result = new Result<CashResult> { status = 2 };
            var cash = new CashResult();

            var list = TransformAndSetData(formCollection, user);
            string Applicationstatus = list.status;
            if (status == "T")
                list.SetKeepStatus("RQ401A");

            if (!list.CheckIsExistRno())
            {
                list.SetRno(await _AutoNoRepository.CreateCash3ANo());
            }
            else
            {
                await DeleteData(list);
                list.SetRno(list.rno);
            }
            //纸本需求预设为否
            list.needPaper = "N";
            // 設定 status 狀態
            if (status.Equals("P"))
            {
                list.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            }
            else
            {
                list.status = ERSConsts.FormStatus.Temporary.ToValue();
            }
            //check
            string noNeedCheckBankCompanyInfo = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == ERSConsts.AppconfigKeyEnum.no_needBankInfo.ToString()).FirstOrDefault().value;
            if (!noNeedCheckBankCompanyInfo.Contains(list.company))
            {
                BankInfoDto data = await _employeeDomainService.GetBankByEmpIdAndCompany(list.payeeId, list.company);
                list.SetPayeeBank(data);
            }
            // 改变延期次数
            var delayResult = await ChangeDelayNum(list, status);
            if (delayResult.status == 2)
                return delayResult;

            // 將資料存取到 Head & Detail 如果送出則繼續往下執行 簽核流程
            if (status.Equals("P") && !CashDetailExpenseFieldValidator.TryValidate(list.CashDetailList, result, L))
            {
                return result;
            }

            if (await InsertData(list) && status == "P")
            {
                if (Applicationstatus == ERSConsts.FormStatus.Returned.ToValue())
                {
                    Result<string> signFlowResult = await _iApprovalFlowDomainService.ApplicantSupplementApprove(list.rno, user, list);
                    if (signFlowResult.status != 1)
                    {
                        result.message = signFlowResult.message;
                        result.status = 2;
                        throw new ERSBusinessException(result.message);
                    }
                }
                else
                {
                    Result<List<ApprovalFlowDto>> signFlowResult = await _iApprovalFlowDomainService.ApplyApprovalFlow(list, list.CashDetailList.ToList(), list.CashAmount);
                    if (signFlowResult.status != 1)
                    {
                        result.message = signFlowResult.message;
                        result.status = 2;
                        throw new ERSBusinessException(result.message);
                    }
                }

            }

            cash.rno = list.rno;
            cash.Stat = false;

            result.data = cash;
            result.status = 1;

            return result;
        }

        async Task<Result<CashResult>> ChangeDelayNum(CashHead cashHead, string status)
        {
            var result = new Result<CashResult> { status = 2 };

            var rnolist = cashHead.CashDetailList.Select(i => i.advancerno).ToList();
            var headlist = await _CashHeadRepository.GetCashHead(rnolist);

            var delayedItem = headlist.FirstOrDefault(item => item.overduesum > 0);
            if (delayedItem != null)
            {
                result.message = string.Format(L["rnoIsDelayed"], delayedItem.rno);
                return result;
            }

            if (status == "P")
            {
                headlist.ForEach(item => item.overduesum = 1);
                await _CashHeadRepository.UpdateManyAsync(headlist);
            }

            result.status = 1;
            return result;
        }

        public CashHead TransformAndSetData(IFormCollection formCollection, string user)
        {
            string head = formCollection["head"];
            string detail = formCollection["detail"];
            string amount = formCollection["amount"];

            CashHeadDto hData = JsonConvert.DeserializeObject<CashHeadDto>(head);
            IList<CashDetailDto> dData = JsonConvert.DeserializeObject<IList<CashDetailDto>>(detail);
            CashHead list = _objectMapper.Map<CashHeadDto, CashHead>(hData);
            IList<CashDetail> detailData = _objectMapper.Map<IList<CashDetailDto>, IList<CashDetail>>(dData);

            foreach (var detailItem in detailData)
            {
                detailItem.rdate ??= detailItem.cdate ?? DateTime.Now;
            }

            CashAmountDto aData = JsonConvert.DeserializeObject<CashAmountDto>(amount);
            CashAmount amountData = _objectMapper.Map<CashAmountDto, CashAmount>(aData);

            list.AddCashAmount(amountData);
            list.SetCash3A(list, user);
            list.AddCash3ADetail(detailData);
            return list;
        }
        async Task DeleteData(CashHead list)
        {
            await _CashHeadRepository.DeleteAsync(await _CashHeadRepository.GetByNo(list.rno));
            await _CashDetailRepository.DeleteManyAsync(await _CashDetailRepository.GetByNo(list.rno));
        }
        async Task<bool> InsertData(CashHead list)
        {
            try
            {
                await _CashHeadRepository.InsertAsync(list);
                await _CashDetailRepository.InsertManyAsync(list.CashDetailList);
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Result<string>> GetAdvanceRemindCompanyInfo()
        {
            Result<string> result = new Result<string>();
            string companyInfo = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == ERSConsts.AppconfigKeyEnum.Advanced_Cash_Control.ToString()).FirstOrDefault().value;
            result.data = companyInfo;
            result.status = 1;
            return result;
        }

        public async Task<Result<List<DeferredDto>>> GetAdvancePaymentList(Request<ReportQueryDto> request, string timeZone)
        {
            Result<List<DeferredDto>> result = new();
            //所有预支金明细
            List<DeferredDto> deferredlist = new List<DeferredDto>();
            List<string> approved = FormStatusHelper.ApprovedStatuses;

            var allCashDetails = (await _CashDetailRepository.WithDetailsAsync())
                .WhereIf(request.data.company.Count > 0, x => request.data.company.Contains(x.company))
                .WhereIf(!string.IsNullOrEmpty(request.data.rno), x => request.data.rno.Contains(x.rno))
                .WhereIf(!string.IsNullOrEmpty(request.data.cemplid), x => request.data.cemplid.Equals(x.cuser))
                 .WhereIf(request.data.startdate.HasValue, w => w.cdate != null && w.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8) >= request.data.startdate.Value)
                 .WhereIf(request.data.enddate.HasValue, w => w.cdate != null && w.cdate.Value.AddHours(Convert.ToInt32(timeZone) - 8) <= request.data.enddate.Value)
               .Where(w => /*userList.Contains(w.cuser) &&*/ w.formcode == "CASH_3")
               .AsNoTracking()
               .ToList();

            // 建立 rno 清單供後續查詢使用
            var rnoList = allCashDetails.Select(s => s.rno).Distinct().ToList();

            // 批次取得相關資料
            var allCashHeads = (await _CashHeadRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno))
                .AsNoTracking()
                .ToList();

            var allCashReturns = (await _bdcashreturnRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno))
                .AsNoTracking()
                .ToList();

            foreach (var cashReturn in allCashReturns)
            {
                EmployeeInfo userInfo = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(x => x.emplid.Equals(cashReturn.cuser)).FirstOrDefault();
                if (userInfo != null)
                {
                    cashReturn.cuser = userInfo.name;
                }
;
            }

            //获取使用了预支金的单据
            var usedAdvanceDetails = (await _CashDetailRepository.WithDetailsAsync())
                .Where(x => rnoList.Contains(x.advancerno) && !x.rno.StartsWith("T")).AsNoTracking().ToList();//加状态

            // 補齊明細資料
            foreach (var detail in usedAdvanceDetails)
            {
                detail.advancebaseamount = detail.advanceamount * detail.rate;
            }

            var usedAdvRnoList = usedAdvanceDetails.Select(s => s.rno).Distinct().ToList();

            var usedAdvCashHeads = (await _CashHeadRepository.WithDetailsAsync())
                .Where(w => usedAdvRnoList.Contains(w.rno) && w.status != ERSConsts.FormStatus.Canceled.ToValue() && w.status != ERSConsts.FormStatus.Rejected.ToValue() && w.status != ERSConsts.FormStatus.Temporary.ToValue())
                .AsNoTracking()
                .ToList();
            foreach (var item in usedAdvCashHeads)
            {
                item.CashDetailList = usedAdvanceDetails.Where(d => d.rno == item.rno).ToList();
            }

            var allCashFiles = (await _CashFileRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno) && w.ishead == "N")
                .AsNoTracking()
                .ToList();

            var allCashAmounts = (await _CashAmountRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno))
                .AsNoTracking()
                .ToList();

            // 建立 DeferredDto 清單
            foreach (var detail in allCashDetails)
            {
                var head = allCashHeads.FirstOrDefault(w => w.rno == detail.rno);
                var bDCash = allCashReturns.Where(w => w.rno == detail.rno).ToList();
                var amount = allCashAmounts.FirstOrDefault(b => b.rno == detail.rno);
                var cashFiles = allCashFiles.Where(w => w.rno == detail.rno).ToList();
                var usedDetails = usedAdvanceDetails.Where(w => w.advancerno == detail.rno).ToList();
                var usedRnoList = usedDetails.Select(x => x.rno).ToList();
                var cashCarryDetails = (await _iCashCarrydetailRepository.WithDetailsAsync()).Where(x => usedRnoList.Contains(x.rno)).ToList();
                var usedHeads = usedAdvCashHeads.Where(x => usedRnoList.Contains(x.rno)).ToList();
                //没有mapping到cash head代表这个单据是cancel、reject、temp的,不需要显示
                if (usedHeads.Count != usedDetails.Count)
                {
                    // 移除在usedHeads中的rno的usedDetails
                    var usedDetailsToRemove = usedDetails.Where(x => !usedHeads.Any(y => y.rno == x.rno)).ToList();
                    foreach (var usedDetailToRemove in usedDetailsToRemove)
                    {
                        usedDetails.Remove(usedDetailToRemove);
                    }
                }
                foreach (var usedDetail in usedDetails)
                {
                    usedDetail.payeename = usedHeads.Where(x => x.rno == usedDetail.rno).FirstOrDefault()?.payeename;
                    //明细里的冲销日期用入账里面的posting date
                    var mapCarryDetails = cashCarryDetails.Where(x => x.rno.Equals(usedDetail.rno)).ToList();
                    usedDetail.rdate = mapCarryDetails.Count > 0 ? mapCarryDetails[0].postdate : null;
                }

                if (head == null || amount == null) continue;

                if (bDCash.Any())
                    amount.actamt -= bDCash.Sum(i => i.amount);

                var reversalType = "";
                if (bDCash.Count == 0 && usedDetails.Count > 0)
                {
                    reversalType = "reversalType-Entry";
                }
                else if (bDCash.Count > 0 && usedDetails.Count == 0)
                {
                    reversalType = "reversalType-Manual";
                }
                else if (bDCash.Count == 0 && usedDetails.Count == 0)
                {
                    reversalType = "";
                }
                else if (bDCash.Count > 0 && usedDetails.Count > 0)
                {
                    reversalType = "reversalType-Entry,reversalType-Manual";
                }

                foreach (var cashReturn in bDCash)
                {
                    var cashDetail = new CashDetail
                    {
                        baseamt = cashReturn.amount,
                        payeename = cashReturn.cuser,
                        rdate = cashReturn.cdate,
                        advancebaseamount = cashReturn.amount
                    };
                    usedDetails.Add(cashDetail);
                }


                var today = DateTime.Today.AddHours(Convert.ToInt32(timeZone) - 8);
                var cdate = Convert.ToDateTime(detail.cdate).Date;
                var revsdate = Convert.ToDateTime(detail.revsdate).Date;

                var usedDetailsrno = usedDetails.Where(w => w.advancerno == detail.rno).FirstOrDefault();

                var dto = new DeferredDto
                {
                    expcode = detail.expcode,
                    expname = detail.expname,
                    company = head.company,
                    cuser = head.cuser,
                    cname = head.cname,
                    payeeid = head.payeeId,
                    payeename = head.payeename,
                    rno = detail.rno,
                    remark = detail.summary,
                    amount = Convert.ToDecimal(detail.baseamt),
                    actamt = amount.actamt,
                    opendays = (today - cdate).Days,
                    delaydays = usedDetailsrno == null ? Math.Max(0, (today - revsdate).Days) : usedDetailsrno.delaydays,
                    delay = head.overduesum,
                    revsdate = usedDetailsrno == null ? revsdate : revsdate.AddDays(usedDetailsrno.delaydays),
                    cdate = cdate,
                    file = _objectMapper.Map<List<CashFile>, List<CashFileDto>>(cashFiles),
                    senarioid = detail.senarioid,
                    reversalRno = string.Join(";", usedHeads.Select(x => x.rno).ToList()),
                    reversalType = reversalType,
                    reversalAmount = usedDetails.Sum(x =>
                    {
                        // 如果是報銷單明細（有 advancerno），使用預支金(申請*匯率)本位幣金額
                        if (!string.IsNullOrEmpty(x.advancerno))
                        {
                            return (x.advanceamount * x.rate) ?? 0m;
                        }
                        // 如果是手動回轉（沒有 advancerno），使用 baseamt
                        return x.baseamt ?? 0m;
                    }),
                    reversalDate = string.Join(";", usedDetails.Select(x => Convert.ToDateTime(x.rdate).ToString("yyyy/MM/dd")).ToList()),
                    reversalPIC = string.Join(";", usedHeads.Select(x => x.payeename).ToList()),
                    scenarioTypeName = detail.senarioname,
                    usedAdvanceDetails = _objectMapper.Map<List<CashDetail>, List<CashDetailDto>>(usedDetails),
                    currency = head.currency
                };

                deferredlist.Add(dto);
            }

            // 過濾交際費並去重
            deferredlist = deferredlist
                .Where(w => w.expcode != "EXP02")
                .GroupBy(s => s.rno)
                .Select(g => g.First())
                .ToList();

            // 篩選已簽核完成的單據
            var approvedRnos = (await _CashHeadRepository.WithDetailsAsync())
                .Where(w => deferredlist.Select(s => s.rno).Contains(w.rno) && approved.Contains(w.status))
                .Select(w => w.rno)
                .ToList();

            deferredlist = deferredlist
                .Where(w => approvedRnos.Contains(w.rno))
            .ToList();

            result.data = deferredlist;
            result.total = deferredlist.Count;
            return result;
        }

        public async Task<XSSFWorkbook> DownloadAdvancePaymentList(Request<ReportQueryDto> request, string timeZone)
        {
            var cashHeadCount = (await _CashHeadRepository.WithDetailsAsync()).AsNoTracking().Count();

            request.pageSize = cashHeadCount;
            Result<List<DeferredDto>> result = await GetAdvancePaymentList(request, timeZone);

            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet");
            if (result != null && result.data.Count() > 0)
            {
                IRow rowHeader = sheet.CreateRow(0);
                rowHeader.CreateCell(0).SetCellValue(L["company"]);
                rowHeader.CreateCell(1).SetCellValue(L["rno"]);
                rowHeader.CreateCell(2).SetCellValue(L["expname"]);
                rowHeader.CreateCell(3).SetCellValue(L["cdate"]);
                rowHeader.CreateCell(4).SetCellValue(L["Applyamount"]);
                rowHeader.CreateCell(5).SetCellValue(L["remainingReversalAmount"]);
                rowHeader.CreateCell(6).SetCellValue(L["currency"]);
                rowHeader.CreateCell(7).SetCellValue(L["advance-charge-against-date"]);
                rowHeader.CreateCell(8).SetCellValue(L["delay-charge-against-days"]);
                rowHeader.CreateCell(9).SetCellValue(L["reversalType"]);
                rowHeader.CreateCell(10).SetCellValue(L["reversalDocNo"]);
                rowHeader.CreateCell(11).SetCellValue(L["reversalAmount"]);
                rowHeader.CreateCell(12).SetCellValue(L["reversalDate"]);
                rowHeader.CreateCell(13).SetCellValue(L["reversalPIC"]);
                for (int i = 0; i < result.data.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 1);
                    dataRow.CreateCell(0).SetCellValue(result.data[i].company);
                    dataRow.CreateCell(1).SetCellValue(result.data[i].rno);
                    dataRow.CreateCell(2).SetCellValue(result.data[i].scenarioTypeName);
                    dataRow.CreateCell(3).SetCellValue(Convert.ToDateTime(result.data[i].cdate).ToString("yyyy/MM/dd"));
                    dataRow.CreateCell(4).SetCellValue(result.data[i].amount.ToString());
                    dataRow.CreateCell(5).SetCellValue(result.data[i].actamt.ToString());
                    dataRow.CreateCell(6).SetCellValue(result.data[i].currency);
                    dataRow.CreateCell(7).SetCellValue(Convert.ToDateTime(result.data[i].revsdate).ToString("yyyy/MM/dd"));
                    dataRow.CreateCell(8).SetCellValue(result.data[i].delaydays);

                    var reversalType = result.data[i].reversalType;
                    if (!string.IsNullOrEmpty(reversalType) && reversalType.Contains(","))
                    {
                        reversalType = L["reversalType-Entry"] + "," + L["reversalType-Manual"];
                    }
                    if (!string.IsNullOrEmpty(reversalType) && reversalType.Equals("reversalType-Entry"))
                    {
                        reversalType = L["reversalType-Entry"];
                    }
                    if (!string.IsNullOrEmpty(reversalType) && reversalType.Equals("reversalType-Manual"))
                    {
                        reversalType = L["reversalType-Manual"];
                    }
                    dataRow.CreateCell(9).SetCellValue(reversalType);
                    dataRow.CreateCell(10).SetCellValue(result.data[i].reversalRno);
                    dataRow.CreateCell(11).SetCellValue(result.data[i].reversalAmount.ToString());
                    dataRow.CreateCell(12).SetCellValue(result.data[i].reversalDate);
                    dataRow.CreateCell(13).SetCellValue(result.data[i].reversalPIC);
                }
            }
            else
            {
                IRow dataRow = sheet.CreateRow(0);
            }
            return workbook;
        }
    }
}

