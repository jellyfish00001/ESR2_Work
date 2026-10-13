﻿using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Approval;
using ERS.DTO.DataDictionary;
using ERS.DTO.Finreview;
using ERS.DTO.MobileSign;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class ApprovalDomainService : CommonDomainService, IApprovalDomainService
    {
        private IBDExpRepository _BDExpRepository;
        private IHttpClientFactory _HttpClient;
        private IConfiguration _configuration;
        private IFinreviewRepository _FinreviewRepository;
        private IEmpOrgRepository _EmpOrgRepository;
        private ILogger<ApprovalDomainService> _logger;
        private IApprovalAuditRepository _EFormAuditRepository;
        private IAppConfigRepository _AppConfigRepository;
        private IMailtemplateRepository _MailtemplateRepository;
        private IEmployeeDomainService _IEmployeeDomainService;
        private IConfiguration _Configuration;
        private ICashDetailRepository _CashDetailRepository;
        private IBDFormRepository _BDFormRepository;
        private ICashHeadRepository _CashHeadRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IBDCashReturnRepository _bdcashreturnRepository;
        private IBPMDomainService _BPMDomainService;
        private IApprovalPaperRepository _ApprovalPaperRepository;
        private ICompanyDomainService _CompanyDomainService;
        private IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private ICashFileRepository _CashFileRepository;
        private IInvoiceDomainService _InvoiceDomainService;
        private IApprovalPaperDomainService _EFormPaperDomainService;
        private IAccountDomainService _AccountDomainService;
        private IObjectMapper _objectMapper;
        private IMinioDomainService _MinioDomainService;
        private IMobileSignService _mobileSignService;
        private Common.EmailHelper _EmailHelper;
        private IFinreviewRepository _finreviewRepository;
        private IApprovalAssignedApproverRepository _ApprovalAssignedApproverRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private IDataDictionaryDomainService _DataDictionaryDomainService;
        private IEmployeeInfoRepository _EmployeeInfoRepository;

        public ApprovalDomainService(IMobileSignService mobileSignService,
            IBDExpRepository BDExpRepository,
            IHttpClientFactory HttpClient,
            IConfiguration configuration,
            IFinreviewRepository FinreviewRepository,
            IEmpOrgRepository EmpOrgRepository,
            ILogger<ApprovalDomainService> logger,
            IApprovalAuditRepository EFormAuditRepository,
            IAppConfigRepository AppConfigRepository,
            IMailtemplateRepository MailtemplateRepository,
            IEmployeeDomainService EmployeeDomainService,
            IConfiguration Configuration,
            IObjectMapper ObjectMapper,
            ICashDetailRepository CashDetailRepository,
            IBDFormRepository BDFormRepository,
            ICashHeadRepository CashHeadRepository,
            ICashAmountRepository CashAmountRepository,
            IApprovalPaperDomainService EFormPaperDomainService,
            IAccountDomainService AccountDomainService,
            IBDCashReturnRepository BDCashReturnRepository,
            IBPMDomainService BPMDomainService,
            IApprovalPaperRepository ApprovalPaperRepository,
            ICompanyDomainService CompanyDomainService,
            IBDInvoiceFolderRepository BDInvoiceFolderRepository,
            IInvoiceDomainService InvoiceDomainService,
            ICashFileRepository CashFileRepository,
            IMinioDomainService MinioDomainService,
            Common.EmailHelper emailHelper,
            IFinreviewRepository finreviewRepository,
            IApprovalAssignedApproverRepository approvalAssignedApproverRepository,
            IApprovalFlowRepository approvalFlowRepository,
            IDataDictionaryDomainService dataDictionaryDomainService,
            IEmployeeInfoRepository employeeInfoRepository
            )
        {
            _mobileSignService = mobileSignService;
            _BDExpRepository = BDExpRepository;
            _HttpClient = HttpClient;
            _configuration = configuration;
            _FinreviewRepository = FinreviewRepository;
            _EmpOrgRepository = EmpOrgRepository;
            _logger = logger;
            _EFormAuditRepository = EFormAuditRepository;
            _AppConfigRepository = AppConfigRepository;
            _MailtemplateRepository = MailtemplateRepository;
            _IEmployeeDomainService = EmployeeDomainService;
            _Configuration = Configuration;
            _objectMapper = ObjectMapper;
            _CashDetailRepository = CashDetailRepository;
            _BDFormRepository = BDFormRepository;
            _CashHeadRepository = CashHeadRepository;
            _CashAmountRepository = CashAmountRepository;
            _EFormPaperDomainService = EFormPaperDomainService;
            _AccountDomainService = AccountDomainService;
            _bdcashreturnRepository = BDCashReturnRepository;
            _BPMDomainService = BPMDomainService;
            _ApprovalPaperRepository = ApprovalPaperRepository;
            _CompanyDomainService = CompanyDomainService;
            _BDInvoiceFolderRepository = BDInvoiceFolderRepository;
            _InvoiceDomainService = InvoiceDomainService;
            _CashFileRepository = CashFileRepository;
            _MinioDomainService = MinioDomainService;
            _EmailHelper = emailHelper;
            _finreviewRepository = finreviewRepository;
            _ApprovalAssignedApproverRepository = approvalAssignedApproverRepository;
            _ApprovalFlowRepository = approvalFlowRepository;
            _DataDictionaryDomainService = dataDictionaryDomainService;
            _EmployeeInfoRepository = employeeInfoRepository;
        }
        /// <summary>
        /// 获取是否为会计一签核
        /// </summary>
        public async Task<bool> GetIsAccountant1Sign(string rno, string cuser)
        {
            return await (from a in await _ApprovalFlowRepository.WithDetailsAsync()
                          where a.rno == rno && a.step == 99 && a.aassignedemplid.Contains(cuser) && a.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                          select new
                          {
                              a.rno
                          }).AsNoTracking().CountAsync() > 0;
        }
        public async Task<bool> SendMail(string msg, string subject)
        {
            _EmailHelper.SendEmail(subject, "samsong_zhang@wistron.com", "wiwi_wei@wistron.com", msg);
            return true;
        }
        /// <summary>
        /// 获取签核全部会计
        /// </summary>
        public async Task<Result<IList<FinSignerDto>>> GetFinance(string user, string company)
        {
            Result<IList<FinSignerDto>> result = new();
            result.status = 2;
            List<string> stepnames = new List<string>
            {
                 ERSConsts.FinanceSignType.Finance1.ToValue(),
                 ERSConsts.FinanceSignType.Finance2.ToValue()
             };
            IList<FinancialApprover> finreviews = await _FinreviewRepository.ReadOnlyByCompany(company, stepnames);

            // 按plant、company、category分组
            var groupedData = finreviews.GroupBy(f => new { f.plant, f.company, f.category });

            var finsignerDtos = new List<FinSignerDto>();

            foreach (var group in groupedData)
            {
                var dto = new FinSignerDto
                {
                    Id = Guid.NewGuid(),
                    plant = group.Key.plant,
                    company = group.Key.company,
                    category = group.Key.category
                };

                Result<List<QueryDataDictionaryDto>> financeCategeryList = await _DataDictionaryDomainService.GetDictionaryByCategory(ERSConsts.DataDictionaryEnum.FinanceApproverCategory.ToValue(), null);
                var dictionaryData = financeCategeryList?.data ?? new List<QueryDataDictionaryDto>();

                var matchingCategory = dictionaryData.FirstOrDefault(o => o.Value != null && o.Value == group.Key.category);

                dto.category = matchingCategory != null ? System.Globalization.CultureInfo.CurrentCulture.Name switch
                {
                    "zh-TW" => matchingCategory.NameZhtw ?? group.Key.category, // 中文繁体
                    "vn" => matchingCategory.NameVn ?? group.Key.category,   // 越南语
                    "es-MX" => matchingCategory.NameEs ?? group.Key.category,   // 西班牙语
                    "en" => matchingCategory.Name ?? group.Key.category,   // 英语
                    "cz" => matchingCategory.NameCz ?? group.Key.category,   // 捷克语
                    "zh-CN" => matchingCategory.NameZhcn ?? group.Key.category,   // 捷克语
                    _ => matchingCategory.NameZhcn ?? group.Key.category,        // 默认语言（例如英文）
                } : group.Key.category; // 如果没有找到匹配字典项，设为空字符串
                // 查找会计1和会计2的记录
                var accountant1 = group.FirstOrDefault(f => f.step_name == ERSConsts.FinanceSignType.Finance1.ToValue());
                var accountant2 = group.FirstOrDefault(f => f.step_name == ERSConsts.FinanceSignType.Finance2.ToValue());

                dto.ref1 = accountant1?.approver_emplid ?? string.Empty;
                dto.ref2 = accountant2?.approver_emplid ?? string.Empty;
                finsignerDtos.Add(dto);
            }

            result.data = finsignerDtos;
            result.status = 1;
            return result;
        }
        /// <summary>
        /// 会计1转单(没邮件通知)
        /// </summary>
        public async Task<Result<string>> Transform(SignDto data, string cuser, string token)
        {
            Result<string> result = new Result<string>();
            List<string> stepnames = new List<string>
            {
                 ERSConsts.FinanceSignType.Finance1.ToValue(),
                 ERSConsts.FinanceSignType.Finance2.ToValue()
             };
            bool isfinance1 = await _EmployeeInfoRepository.EmpIsExist(data.toEmplid1);
            bool isfinance2 = await _EmployeeInfoRepository.EmpIsExist(data.toEmplid2);
            if (!isfinance1 && data.toEmplid1 == null)
            {
                result.message = "Finance1(" + data.toEmplid1 + ")  is Invalid";
                return result;
            }
            List<ApprovalFlow> auser = (await _ApprovalFlowRepository.WithDetailsAsync()).Where(i => i.rno == data.rno && i.aassignedemplid.Contains(cuser) && stepnames.Contains(i.stepname)).ToList();
            if (auser.Count == 0)
            {
                result.message = "此流程无会计签核步骤";
                return result;
            }
            ApprovalFlow approvalFlow1 = (await _ApprovalFlowRepository.WithDetailsAsync()).Where(i => i.rno == data.rno && i.aassignedemplid.Contains(cuser) && i.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()).FirstOrDefault();
            if (approvalFlow1 != null && !string.IsNullOrEmpty(data.toEmplid1) && data.toEmplid1 != "*" && isfinance1)
            {
                approvalFlow1.aassignedemplid = data.toEmplid1;
                var emplInfo1 = _EmployeeInfoRepository.QueryByEmplidOrEngName(data.toEmplid1).Result.FirstOrDefault();
                approvalFlow1.assignedname = emplInfo1?.name_a ?? string.Empty;
                approvalFlow1.assigneddeptid = emplInfo1?.deptid ?? string.Empty;
                await _ApprovalFlowRepository.UpdateAsync(approvalFlow1);
            }
            ApprovalFlow approvalFlow2 = (await _ApprovalFlowRepository.WithDetailsAsync()).Where(i => i.rno == data.rno && i.aassignedemplid.Contains(cuser) && i.stepname == ERSConsts.FinanceSignType.Finance2.ToValue()).FirstOrDefault();
            if (approvalFlow2 != null && !string.IsNullOrEmpty(data.toEmplid2) && data.toEmplid2 != "*" && isfinance2)
            {
                approvalFlow2.aassignedemplid = data.toEmplid2;
                var emplInfo2 = _EmployeeInfoRepository.QueryByEmplidOrEngName(data.toEmplid2).Result.FirstOrDefault();
                approvalFlow2.assignedname = emplInfo2?.name_a ?? string.Empty;
                approvalFlow2.assigneddeptid = emplInfo2?.deptid ?? string.Empty;
                await _ApprovalFlowRepository.UpdateAsync(approvalFlow2);
            }
            result.message = L["TransformSuccess"];
            return result;
        }
        /// <summary>
        /// BPM转单签核(没邮件通知)
        /// </summary>
        async Task<Result<string>> BPMTransform(SignDto data, string cuser, string token)
        {
            Result<string> result = new();
            result.status = 2;
            CreateSign sign = new()
            {
                formCode = data.formCode,
                formno = data.rno,
                reason = "transform",
                fromEmplid = data.fromEmplid,
                toEmplid = data.toEmplid,
                userid = cuser
            };
            string datas = JsonConvert.SerializeObject(sign);
            HttpClient httpClient = _HttpClient.CreateClient();
            _logger.LogInformation("转单入参： {Datas}", datas);
            BPMResult<SignResult> response = await httpClient.PostHelperAsync<BPMResult<SignResult>>(_configuration.GetSection("BPM:transformsign").Value, datas, token: token);
            if (response == null)
            {
                throw new ERS.Common.BPMException("BPM:转单签核请求失败。 status: !200； data: " + datas);
            }
            else if (response.status == "success")
            {
                result.status = 1;
            }
            else
            {
                _logger.LogError("BPM:转单签核请求失败。 status: {Status}; msg: {Msg}; data: {Datas}", response.status, response.msg, datas);
                throw new ERS.Common.BPMException("BPM:转单签核请求失败。 status:" + response.status + "; " + response.msg);
            }
            return result;
        }
        /// <summary>
        /// 取消签核
        /// </summary>
        public async Task<Result<string>> Cancel(string rno, string cuser, string token)
        {
            Result<string> result = new();
            result.status = 2;
            CashHead cashHead = await _CashHeadRepository.GetByNo(rno);
            if (cashHead == null)
            {
                result.message = "Not exist";
                return result;
            }
            if (cashHead.cuser != cuser)
            {
                result.message = L["NotSelfToCancel"];
                return result;
            }
            if (cashHead.status == "canceled")
            {
                result.message = L["HaveBeenCancelled"];
                return result;
            }
            if (cashHead.status == "temporary")
            {
                result.message = L["HaveBeenTemperatory"];
                return result;
            }

            SignDto data = new()
            {
                formCode = cashHead.formcode,
                rno = rno,
            };
            await _BDInvoiceFolderRepository.CancelRno(rno);
            cashHead.ChangeStatus("canceled");
            cashHead.mdate = DateTime.Now;
            cashHead.muser = cuser;
            cashHead.status = "canceled";
            await _CashHeadRepository.UpdateAsync(cashHead);
            ApprovalFlow approval = new()
            {
                rno = rno,
                status = "canceled",
                step = 1,
                company = cashHead.company,
                assignedname = "",
                aassignedemplid = ""
            };
            ApprovalPaper approvalPaper = await _ApprovalPaperRepository.FindAsync(i => i.rno == rno);
            if (approvalPaper != null)
                await _ApprovalPaperRepository.DeleteAsync(approvalPaper);
            await _ApprovalFlowRepository.InsertAsync(approval);
            await _CashAmountRepository.Kickback(rno);
            await _InvoiceDomainService.UpdateInvoiceToUnrequested(rno, token);
            //抽单
            await _mobileSignService.recalllForm(data.rno);
            result.status = 1;
            return result;
        }
        /// <summary>
        /// 驳回
        /// </summary>
        public async Task<Result<string>> Reject(SignDto data, string cuser, string token, string devicetype)
        {
            Result<string> result = new();
            return result;
        }
        /// <summary>
        /// 签核
        /// </summary>
        public async Task<Result<string>> Approval(SignDto data, string cuser, string token, string devicetype)
        {
            Result<string> result = new();
            return result;
        }
        /// <summary>
        /// BPM邀签api
        /// </summary>
        async Task<Result<string>> BPMInviteSign(SignDto data, string cuser, string token)
        {
            Result<string> result = new();
            result.status = 2;
            CreateSign sign = new();
            sign.SetFormCode(data.formCode);
            sign.SetRno(data.rno);
            sign.SetRemark(data.remark);
            sign.SetSignUser(cuser);
            sign.SetInvite(data.inviteMethod, data.inviteUser);
            await AddEmailContent(sign, data.company, cuser, data.rno, data.inviteUser);
            string datas = JsonConvert.SerializeObject(sign);
            HttpClient httpClient = _HttpClient.CreateClient();
            _logger.LogInformation("邀签入参： {Datas}", datas);
            BPMResult<string> response = await httpClient.PostHelperAsync<BPMResult<string>>(_configuration.GetSection("BPM:invitesign").Value, datas, token: token);
            if (response == null)
            {
                throw new ERS.Common.BPMException("BPM:邀签签核请求失败。 status: !200； data: " + datas);
            }
            else if (response.info == "success")
            {
                result.status = 1;
            }
            else
            {
                _logger.LogError("BPM:邀签签核请求失败。 status: {Info}; msg: {Msg}; data: {Datas}", response.info, response.msg, datas);
                throw new ERS.Common.BPMException("BPM:邀签签核请求失败。 status:" + response.info + "; " + response.msg);
            }
            return result;
        }
        /// <summary>
        /// BPM签核
        /// </summary>
        async Task<Result<string>> BPMApproval(SignDto data, string cuser, string token, string NextSign)
        {
            Result<string> result = new();
            result.status = 2;
            CreateSign sign = new();
            sign.SetFormCode(data.formCode);
            sign.SetRno(data.rno);
            sign.SetRemark(data.remark);
            sign.SetSignUser(cuser);
            await AddEmailContent(sign, data.company, cuser, data.rno, NextSign);
            string datas = JsonConvert.SerializeObject(sign);
            HttpClient httpClient = _HttpClient.CreateClient();
            _logger.LogInformation("签核入参： {Datas}", datas);
            BPMResult<SignResult> response = await httpClient.PostHelperAsync<BPMResult<SignResult>>(_configuration.GetSection("BPM:approvalsign").Value, datas, token: token);
            if (response == null)
            {
                throw new ERS.Common.BPMException("BPM:同意签核请求失败。 status: !200； data: " + datas);
            }
            else if (response.info == "success")
            {
                result.status = 1;
            }
            else
            {
                _logger.LogError("BPM:同意签核请求失败。 status: {Info}; msg: {Msg}; data: {Datas}", response.info, response.msg, datas);
                throw new ERS.Common.BPMException("BPM:同意签核请求失败。 status:" + response.info + "; " + response.msg);
            }
            return result;
        }
        /// <summary>
        /// BPM驳回
        /// </summary>
        async Task<Result<string>> BPMReturn(SignDto data, string cuser, string token)
        {
            Result<string> result = new();
            result.status = 2;
            CreateSign sign = new();
            sign.SetFormCode(data.formCode);
            sign.SetRno(data.rno);
            sign.SetRemark(data.remark);
            sign.SetSignUser(cuser);
            await AddRejectEmailContent(sign, data.company, cuser, data.rno, data.remark);
            string datas = JsonConvert.SerializeObject(sign);
            HttpClient httpClient = _HttpClient.CreateClient();
            _logger.LogInformation("驳回入参： {Datas}", datas);
            BPMResult<SignResult> response = await httpClient.PostHelperAsync<BPMResult<SignResult>>(_configuration.GetSection("BPM:returnsign").Value, datas, token: token);
            if (response == null)
            {
                throw new ERS.Common.BPMException("BPM:拒绝签核请求失败。 status: !200； data: " + datas);
            }
            else if (response.info == "success")
            {
                _logger.LogInformation("BPM驳回。入参： {Datas}。出参：{Response}", datas, JsonConvert.SerializeObject(response));
                result.status = 1;
            }
            else
            {
                _logger.LogError("BPM:拒绝签核请求失败。 status: {Info}; msg: {Msg}; data: {Datas}", response.info, response.msg, datas);
                throw new ERS.Common.BPMException("BPM:拒绝签核请求失败。 status:" + response.info + "; " + response.msg);
            }
            return result;
        }
        /// <summary>
        /// 产生ers的签核
        /// </summary>
        public async Task<Result<string>> CreateSignSummary(CashHead list, bool invoiceAbnormal, string token)
        {
            Result<string> result = new();
            return result;
        }
        /// <summary>
        /// add课级
        /// </summary>
        async Task<IList<Signs>> AddSectionSign(string deptid, int seq)
        {
            IList<Signs> result = new List<Signs>();
            string emplid = await (await _EmpOrgRepository.WithDetailsAsync()).Where(i => i.deptid == deptid && (i.tree_level == 10 || i.tree_level == 11)).AsNoTracking().Select(i => i.manager_id).FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(emplid))
                result.Add(new Signs(emplid, "Section", seq));
            return result;
        }
        /// <summary>
        /// 预支延期申请流程
        /// </summary>
        async Task<Result<List<Signs>>> GetDeferrChargeSign(CashHead list)
        {
            Result<List<Signs>> result = new();
            result.status = 2;
            int signLevel = 9;
            int maxday = list.CashDetailList.Max(i => i.delaydays);
            if (maxday > 30) signLevel = 7;
            List<EmpOrg> empOrgs = new();
            empOrgs = await GetEmpOrgs(empOrgs, list.deptid, signLevel);
            if (empOrgs.Count == 0)
            {
                result.message = "Not find approved officer(deferred sign)";
                return result;
            }
            List<Signs> signs = new();
            foreach (EmpOrg empOrg in empOrgs)
            {
                if (empOrg.tree_level == 9) signs.Add(new Signs(empOrg.manager_id, "Department", 1));
                if (empOrg.tree_level == 7) signs.Add(new Signs(empOrg.manager_id, "Division", 2));
            }
            foreach (var item in signs) item.SetCUser(list.cuser);
            result.status = 1;
            result.data = signs;
            return result;
            async Task<List<EmpOrg>> GetEmpOrgs(List<EmpOrg> orgList, string deptid, int signLevel)
            {
                EmpOrg _temp = await (await _EmpOrgRepository.WithDetailsAsync()).Where(i => i.deptid == deptid).AsNoTracking().FirstAsync();
                if (_temp.tree_level == 7 || _temp.tree_level == 9)
                    orgList.Add(_temp);
                if (_temp.tree_level > signLevel)
                    orgList = await GetEmpOrgs(orgList, _temp.uporg_code_a, signLevel);
                return orgList;
            }
        }
        /// <summary>
        /// 预支金申请人加签（报销别人的预支金时）
        /// </summary>
        async Task<IList<Signs>> AddAdvanceRequestSign(CashHead list)
        {
            IList<Signs> data = new List<Signs>();
            if (list.formcode != "CASH_1") return data;
            List<string> advanceRnoList = list.CashDetailList.Where(i => !string.IsNullOrEmpty(i.advancerno)).Select(i => i.advancerno).Distinct().ToList();
            if (advanceRnoList.Count == 0) return data;
            List<string> userList = await _CashHeadRepository.ReadCuserByRno(advanceRnoList);
            int seq = -10;
            foreach (string item in userList)
            {
                if (item != list.cuser)
                {
                    Signs _data = new();
                    _data.SetCurrSign(item, L["addAdvanceApplicant"], seq);
                    seq += 1;
                    _data.SetCUser(list.cuser);
                    data.Add(_data);
                }
            }
            return data;
        }
        /// <summary>
        /// 添加收款人
        /// </summary>
        public Signs AddPayeeSign(string cuser, string payeeid)
        {
            if (cuser == payeeid) return null;
            Signs data = new();
            data.SetCurrSign(payeeid, L["addPayeeStep"], 1);
            return data;
        }
        /// <summary>
        /// 添加申请人
        /// </summary>
        public Signs AddApplicantSign(string cuser, int seq)
        {
            Signs data = new();
            data.SetCurrSign(cuser, L["Applicant"], seq);
            return data;
        }
        /// <summary>
        /// 费用情景加签（前）
        /// </summary>
        public async Task<IList<Signs>> AddCostSignBefore(CashHead list, int category = 1)
        {
            IList<Signs> data = new List<Signs>();
            if (list.formcode == "CASH_3A") return data;
            IList<string> expcodes = list.CashDetailList.Select(i => i.expcode).Distinct().ToList();
            if (expcodes.Count == 0) return data;
            // 走BG
            var exp = await _BDExpRepository.GetAddSignBefore(expcodes, list.company, category);
            if (exp == null || exp.Count == 0) return data;
            int seq = 2;
            foreach (var item in exp)
            {
                if (!string.IsNullOrEmpty(item.addsign) && !string.IsNullOrEmpty(item.addsignstep))
                {
                    Signs _data = new();
                    _data.SetCurrSign(item.addsign, item.addsignstep, seq);
                    seq += 1;
                    _data.SetCUser(list.cuser);
                    data.Add(_data);
                }
            }
            return data;
        }
        /// <summary>
        /// 财务加签
        /// </summary>
        public async Task<IList<Signs>> AddFinanceSign(CashHead list, bool invoiceAbnormal)
        {
            IList<Signs> data = new List<Signs>();
            string deptid = "";
            // 取最大金额的deptid
            if (list.formcode == "CASH_1")
            {
                List<signCost> signCosts = new();
                List<departCost> _signCosts = new();
                foreach (var item in list.CashDetailList)
                {
                    List<departCost> res = JsonConvert.DeserializeObject<List<departCost>>(item.deptid);
                    _signCosts = _signCosts.Union(res).ToList();
                }
                List<string> depts = _signCosts.Select(i => i.deptId).Distinct().ToList();
                foreach (string dept in depts)
                    signCosts.Add(new signCost() { deptid = dept, cost = _signCosts.Where(i => i.deptId == dept).Sum(i => i.baseamount).Value });
                deptid = signCosts.OrderByDescending(i => i.cost).FirstOrDefault()?.deptid;
            }
            else
                deptid = list.CashDetailList.OrderByDescending(i => i.baseamt).FirstOrDefault()?.deptid;
            if (list.formcode == "CASH_5") deptid = "CASH_5";
            if (string.IsNullOrEmpty(deptid)) deptid = "*";
            if ((list.formcode == "CASH_2" && list.CashDetailList.Where(i => !string.IsNullOrEmpty(i.treattime)).Select(i => i.flag).FirstOrDefault() == 2) ||
                invoiceAbnormal || (list.formcode == "CASH_1" && await IsHaveReverseDocument(list.cuser)))
            {
                data = await GetFinance(deptid);
                foreach (var f in data)
                    f.SetCUser(list.cuser);
            }
            return data;
            async Task<IList<Signs>> GetFinance(string deptid)
            {
                IList<Signs> data = new List<Signs>();
                string plant = await _EmpOrgRepository.GetPlantByDeptid(deptid);
                var fins = await _FinreviewRepository.GetFinanceByPlant(list.company, plant);
                if (fins.Any(i => i.plant == plant))
                {
                    var tmp1 = fins.Where(i => i.plant == plant).FirstOrDefault();
                    if (tmp1.approver_emplid != "*" && !string.IsNullOrEmpty(tmp1.approver_emplid))
                    {
                        await CheckFinIsLeftAndThrowException(tmp1.approver_emplid);
                        data.Add(new Signs(tmp1.approver_emplid, L["finance1"], 10));
                    }
                }
                else if (fins.Any(i => i.plant == "OTHERS"))
                {
                    var tmp1 = fins.Where(i => i.plant == "OTHERS").FirstOrDefault();
                    if (tmp1.approver_emplid != "*" && !string.IsNullOrEmpty(tmp1.approver_emplid))
                    {
                        await CheckFinIsLeftAndThrowException(tmp1.approver_emplid);
                        data.Add(new Signs(tmp1.approver_emplid, L["finance1"], 10));
                    }
                }
                return data;
            }
        }
        async Task CheckFinIsLeftAndThrowException(string emplid)
        {

        }
        //判断申请人是否有预支金未冲账
        public async Task<bool> IsHaveReverseDocument(string cuser)
        {
            bool result = false;
            return result;
        }
        /// <summary>
        /// 核决权限加签
        /// </summary>
        public async Task<IList<Signs>> AddDefinePermissionSign(CashHead list, string token)
        {
            IList<Signs> data = new List<Signs>();
            List<signCost> signCosts = new();
            if (list.formcode != "CASH_1")
            {
                List<string> depts = list.CashDetailList.Select(i => i.deptid).Distinct().ToList();
                foreach (string dept in depts)
                {
                    if (list.formcode == "CASH_2" && list.CashDetailList.FirstOrDefault()?.flag != 0)
                        signCosts.Add(new signCost() { deptid = dept, cost = list.CashDetailList.Where(i => i.deptid == dept).Sum(i => i.amount).Value });
                    else
                        signCosts.Add(new signCost() { deptid = dept, cost = list.CashDetailList.Where(i => i.deptid == dept).Sum(i => i.baseamt).Value });
                }
            }
            else
            {
                List<departCost> _signCosts = new();
                foreach (var item in list.CashDetailList)
                {
                    List<departCost> res = JsonConvert.DeserializeObject<List<departCost>>(item.deptid);
                    _signCosts = _signCosts.Union(res).ToList();
                }
                List<string> depts = _signCosts.Select(i => i.deptId).Distinct().ToList();
                foreach (string dept in depts)
                    signCosts.Add(new signCost() { deptid = dept, cost = _signCosts.Where(i => i.deptId == dept).Sum(i => i.baseamount).Value });
            }
            int seq = 14;
            bool isFirst = true;
            foreach (signCost dept in signCosts)
            {
                if (isFirst)
                {
                    if (list.formcode == "CASH_3" && dept.deptid == list.deptid)
                    {
                        // Add specific logic for CASH_3 if needed
                    }
                    else if (list.formcode == "CASH_X" && dept.deptid == list.deptid)
                    {
                        // Add specific logic for CASH_X if needed
                    }
                    else
                    {
                        var _data = await AddSectionSign(list.deptid, seq);
                        if (_data.Count > 0)
                        {
                            data = data.Union(_data).ToList();
                            seq += 1;
                        }
                    }
                }
                isFirst = false;
                data = data.Union(await GetBPMSigns(list.payeeId, dept.cost, dept.deptid)).ToList();
            }
            return data;
            async Task<List<Signs>> GetBPMSigns(string payeeid, decimal? cost, string deptid, bool selectFirst = false)
            {
                List<Signs> data = new List<Signs>();
                DirectorSign para = new DirectorSign()
                {
                    project = list.dtype.Substring(0, 1),
                    project_num = list.dtype.Substring(1, list.dtype.Length - 1),
                    money = Convert.ToDecimal(cost),
                    currency = list.currency,
                    emplid = payeeid,
                    deptid = deptid,
                    key = list.company
                };
                string datas = JsonConvert.SerializeObject(para);
                HttpClient httpClient = _HttpClient.CreateClient();
                BPMResult<VerificationAuthorityResult> response = await httpClient.PostHelperAsync<BPMResult<VerificationAuthorityResult>>(_configuration.GetSection("BPM:directorsign").Value, datas, token: token);
                if (response == null)
                {
                    throw new ERS.Common.BPMException("BPM:获取核决权限请求失败。 status: !200； data: " + datas);
                }
                else if (response.info == "success")
                {
                    _logger.LogInformation("BPM核决权限。入参： {Datas}。出参：{Response}", datas, JsonConvert.SerializeObject(response));
                    foreach (var item in response.data?.signUsers)
                    {
                        Signs sign = await AddAuditSign(item.emplid, list.company, list.formcode, seq, list.cuser);
                        if (sign != null && !string.IsNullOrEmpty(sign.emplid))
                        {
                            data.Add(sign);
                            seq += 1;
                        }
                        Signs _data = new();
                        _data.SetCurrSign(item.emplid, item.levelDescA, seq);
                        _data.SetCUser(list.cuser);
                        data.Add(_data);
                        seq += 1;
                        if (selectFirst) break;
                    }
                }
                else
                {
                    _logger.LogError("BPM:获取核决权限请求失败。 status: {Info}; msg: {Msg}; data: {Datas}", response.info, response.msg, datas);
                    throw new ERS.Common.BPMException("BPM:获取核决权限请求失败。 status:" + response.info + ";  msg:" + response.msg);
                }
                return data;
            }
        }
        /// <summary>
        /// 费用情景加签（后）
        /// </summary>
        public async Task<IList<Signs>> AddCostSignAfter(CashHead list, int category = 1)
        {
            IList<Signs> data = new List<Signs>();
            if (list.formcode == "CASH_3A") return data;
            IList<string> expcodes = list.CashDetailList.Select(i => i.expcode).Distinct().ToList();
            if (expcodes.Count == 0) return data;
            // BG
            var exp = await _BDExpRepository.GetAddSignAfter(expcodes, list.company, category);
            if (exp == null || exp.Count == 0) return data;
            int seq = 35;
            var temp = list.CashDetailList.Where(i => exp.Select(i => i.expcode).ToList().Contains(i.expcode)).ToList();
            var depts = new List<string>();
            if (list.formcode == "CASH_1")
            {
                List<departCost> _signCosts = new();
                foreach (var item in list.CashDetailList)
                {
                    List<departCost> res = JsonConvert.DeserializeObject<List<departCost>>(item.deptid);
                    _signCosts = _signCosts.Union(res).ToList();
                }
                depts = _signCosts.Select(i => i.deptId).Distinct().ToList();
            }
            else
                depts = temp.Select(i => i.deptid).Distinct().ToList();
            foreach (var item in depts)
            {
                string emplid = await _EmpOrgRepository.GetBGByDeptid(item);
                Signs _data = new();
                _data.SetCurrSign(emplid, exp[0].addsignstep, seq);
                seq += 1;
                _data.SetCUser(list.cuser);
                data.Add(_data);
            }
            return data;
        }
        /// <summary>
        /// audit邀签加签
        /// </summary>
        async Task<Signs> AddAuditSign(string user, string company, string formcode, int step, string cuser)
        {
            Signs _data = new();
            string emplid = await _EFormAuditRepository.GetAudit(user, company, formcode);
            if (!string.IsNullOrEmpty(emplid))
            {
                _data.SetCurrSign(emplid, "Audit", step);
                _data.SetCUser(cuser);
            }
            return _data;
        }
        async Task<IList<string>> GetReplaceMail(string company) => await _AppConfigRepository.GetReplaceMailBySite(company);
        /// <summary>
        /// 获取邮件通知人
        /// </summary>
        async Task AddMailTo(CreateSign data, string mailtouser, string company)
        {
            IList<string> mails = await GetReplaceMail(company);
            if (mails.Count > 0)
            {
                data.SetMailTo(mails);
                return;
            }
            data.SetMailTo(new List<string>() { mailtouser });
        }
        /// <summary>
        /// 添加邮件内容
        /// </summary>
        async Task AddEmailContent(CreateSign data, string company, string cuser, string rno, string NextSign = "", bool firstCreate = false)
        {
        }
        async Task AddRejectEmailContent(CreateSign data, string company, string cuser, string rno, string remark = "")
        {
        }
        /// <summary>
        /// 获取某单的签核历史
        /// </summary>
        public async Task<Result<SignProcessAndLogDto>> GetSignLogs(string rno, string token)
        {
            Result<SignProcessAndLogDto> result = new();
            return result;
        }
        /// <summary>
        /// 获取某单的签核历史
        /// </summary>
        [Obsolete]
        public async Task<Result<List<SignlogDto>>> QueryHistoricalSignRecords(string rno)
        {
            Result<List<SignlogDto>> result = new();
            return result;
        }
        /// <summary>
        /// 获取某单的签核流程
        /// </summary>
        public async Task<Result<List<AlistDto>>> QuerySignedData(string rno)
        {
            Result<List<AlistDto>> result = new();
            return result;
        }
        /// <summary>
        /// 根据当前登录人获取待签的单子api（分页），按申请时间升序排序
        /// </summary>
        public async Task<Result<List<ToBeSignedDto>>> QuerySignedFormByUserId(Request<string> parameters, string userId)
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
                int pageIndex = parameters.pageIndex;
                int pageSize = parameters.pageSize;
                if (pageIndex < 1)
                    pageIndex = 1;
                if (pageSize < 10)
                    pageSize = 10;
                var ausersQuery = (from flow in (await _ApprovalFlowRepository.WithDetailsAsync())
                                   where flow.aassignedemplid.Contains(userId)
                                       && flow.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                                   orderby flow.cdate descending
                                   select new
                                   {
                                       Id = flow.Id,
                                       aassignedemplid = flow.aassignedemplid,
                                       flow_status = flow.status,
                                       flow_cdate = flow.cdate,
                                       rno = flow.rno,
                                       step = flow.step,
                                       stename = flow.stepname,
                                   }).ToList();

                result.total = ausersQuery.Count;
                if (ausersQuery.Count == 0)
                {
                    return result;
                }

                //A：HEAD_cash
                var existQuery = (from ausers in ausersQuery
                                  join cashheads in (await _CashHeadRepository.WithDetailsAsync())
                                  on ausers.rno equals cashheads.rno
                                  select new
                                  {
                                      rno = cashheads.rno,
                                      formcode = cashheads.formcode,
                                      comany = cashheads.company,
                                      cuser = cashheads.cuser,
                                      cdate = cashheads.cdate,
                                      cname = cashheads.cname,
                                      step = ausers.step,
                                      stepname = ausers.stename,
                                      nemplid = ausers.aassignedemplid,
                                      status = cashheads.status,
                                      cemplid = ausers.aassignedemplid,
                                  }).Where(w => w.status == ERSConsts.FormStatus.PendingApproval.ToValue() && w.step > 0).OrderBy(w => w.cdate).ToList();
                if (existQuery.Count > 0)
                {
                    List<ToBeSignedDto> resultQuery = new();
                    var bdforms = await _BDFormRepository.GetListAsync();
                    // 待簽列表報銷情景
                    var aQuery = (await _CashDetailRepository.WithDetailsAsync())
                        .Where(w => existQuery.Select(w => w.rno).Contains(w.rno))
                        .Select(w => new { w.rno, w.senarioname, w.formcode, w.baseamt })
                        .Distinct()
                        .AsNoTracking()
                        .ToList();

                    var FQuery = (from aq in aQuery
                                  group aq by new { aq.rno } into model
                                  select new
                                  {
                                      scenarioTypeName = string.Join(",", model.OrderBy(w => w.senarioname).Select(w => w.senarioname)),
                                      rno = model.FirstOrDefault().rno,
                                      formcode = model.FirstOrDefault().formcode
                                  }).ToList();
                    foreach (var item in existQuery)
                    {
                        ToBeSignedDto toBeSignedDto = new ToBeSignedDto();
                        toBeSignedDto.rno = item.rno;
                        toBeSignedDto.formcode = item.formcode;
                        toBeSignedDto.company = item.comany;
                        toBeSignedDto.formname = bdforms.Where(w => w.FormCode == item.formcode).FirstOrDefault().FormName;
                        toBeSignedDto.apid = bdforms.Where(w => w.FormCode == item.formcode).FirstOrDefault().SignMenuKey;
                        toBeSignedDto.scenarioTypeName = FQuery.Where(w => w.rno == item.rno).FirstOrDefault()?.scenarioTypeName;

                        var detailQuery = (await _CashDetailRepository.WithDetailsAsync()).Where(w => w.rno == item.rno).Select(w => new { currency = w.basecurr, actamt = w.baseamt });
                        toBeSignedDto.currency = detailQuery.Select(w => w.currency).FirstOrDefault();
                        toBeSignedDto.actamt = detailQuery.Sum(w => w.actamt ?? 0);

                        toBeSignedDto.cuser = item.cuser;
                        toBeSignedDto.cdate = item.cdate;
                        toBeSignedDto.cname = item.cname;
                        toBeSignedDto.step = item.step;
                        toBeSignedDto.formcategory = item.rno.ToString().Substring(0, 1) == "N" ? "電子發票" : (item.rno.ToString().Substring(0, 1) == "H" ? "其他發票" : bdforms.Where(w => w.FormCode == item.formcode).FirstOrDefault().FormName);
                        toBeSignedDto.stepname = item.stepname;
                        if (string.IsNullOrEmpty(toBeSignedDto.stepname)) toBeSignedDto.stepname = "Invite";
                        resultQuery.Add(toBeSignedDto);
                    }
                    result.total = resultQuery.Count;
                    result.data = resultQuery.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                    return result;
                }
                else
                {
                    result.data = null;
                    result.message = L["NoRequiredSignedDoc"];
                    result.status = 2;
                    return result;
                }
            }
        }
        /// <summary>
        /// 获取个人待签核单据
        /// </summary>
        public async Task<Result<List<ToBeSignedDto>>> QuerySignedFormByUserId(Request<string> parameters, string userId, string token)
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
                int pageIndex = parameters.pageIndex;
                int pageSize = parameters.pageSize;
                if (pageIndex < 1)
                    pageIndex = 1;
                if (pageSize < 10)
                    pageSize = 10;
                var ausersQuery = await _BPMDomainService.GetBPMSelfPendingForm(userId, token);
                if (ausersQuery.status == 1 && ausersQuery.data.Count == 0)
                {
                    return result;
                }
                var pendingSignList = ausersQuery.data;
                List<string> pendingSignRno = pendingSignList.Select(i => i.formno).ToList();
                var existQuery = await (await _CashHeadRepository.WithDetailsAsync()).Where(i => pendingSignRno.Contains(i.rno)).OrderBy(i => i.cdate).Skip((pageIndex - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
                if (existQuery.Count > 0)
                {
                    List<ToBeSignedDto> resultQuery = new();
                    //B：E_FORM 获取表单类型名
                    var eforms = await _BDFormRepository.GetListAsync();
                    //E：cash_amount
                    var cashamounts = (await _CashAmountRepository.WithDetailsAsync()).Where(w => existQuery.Select(w => w.rno).Contains(w.rno)).AsNoTracking().ToList();
                    // 待簽列表報銷情景
                    var aQuery = (await _CashDetailRepository.WithDetailsAsync())
                        .Where(w => existQuery.Select(w => w.rno).Contains(w.rno))
                        .Select(w => new { w.rno, w.senarioname, w.formcode })
                        .Distinct()
                        .AsNoTracking()
                        .ToList();
                    var FQuery = (from aq in aQuery
                                  group aq by new { aq.rno } into model
                                  select new
                                  {
                                      scenarioTypeName = string.Join(",", model.OrderBy(w => w.senarioname).Select(w => w.senarioname)),
                                      rno = model.FirstOrDefault().rno,
                                      formcode = model.FirstOrDefault().formcode
                                  }).ToList();
                    foreach (var item in existQuery)
                    {
                        ToBeSignedDto toBeSignedDto = new ToBeSignedDto();
                        toBeSignedDto.rno = item.rno;
                        toBeSignedDto.formcode = item.formcode;
                        toBeSignedDto.company = item.company;
                        toBeSignedDto.formname = eforms.Where(w => w.FormCode == item.formcode).FirstOrDefault().FormName;
                        toBeSignedDto.scenarioTypeName = FQuery.Where(w => w.rno == item.rno).FirstOrDefault()?.scenarioTypeName;
                        if (item.formcode == "CASH_3A")
                        {
                            var detailQuery = (await _CashDetailRepository.WithDetailsAsync()).Where(w => w.rno == item.rno).Select(w => new { currency = w.currency, actamt = w.amount1 });
                            toBeSignedDto.currency = detailQuery.Select(w => w.currency).FirstOrDefault();
                            toBeSignedDto.actamt = detailQuery.Select(w => w.actamt).FirstOrDefault();
                        }
                        else
                        {
                            toBeSignedDto.currency = cashamounts.Where(w => w.rno == item.rno).FirstOrDefault().currency;
                            toBeSignedDto.actamt = cashamounts.Where(w => w.rno == item.rno).FirstOrDefault().actamt;
                        }
                        toBeSignedDto.cuser = item.cuser;
                        toBeSignedDto.cdate = item.cdate;
                        toBeSignedDto.cname = item.cname;
                        toBeSignedDto.formcategory = item.rno.ToString().Substring(0, 1) == "N" ? "電子發票" : (item.rno.ToString().Substring(0, 1) == "H" ? "其他發票" : eforms.Where(w => w.FormCode == item.formcode).FirstOrDefault().FormName);
                        toBeSignedDto.stepname = pendingSignList.Where(w => w.formno == item.rno).FirstOrDefault()?.step;
                        if (string.IsNullOrEmpty(toBeSignedDto.stepname)) toBeSignedDto.stepname = "Invite";
                        resultQuery.Add(toBeSignedDto);
                    }
                    result.total = pendingSignRno.Count;
                    result.data = resultQuery.ToList();
                    return result;
                }
                else
                {
                    result.data = null;
                    result.message = L["NoRequiredSignedDoc"];
                    result.status = 2;
                    return result;
                }
            }
        }
        //当前登录人工号，判断这个人是不是会计。 finreview存在这个人返回TRUE
        public async Task<Result<bool>> IsAccountantOrNot(string user)
        {
            Result<bool> result = new Result<bool>();
            FinancialApprover finData = (await _finreviewRepository.WithDetailsAsync()).Where(i => i.approver_emplid == user || i.step_name == ERSConsts.FinanceSignType.Finance1.ToValue() || i.step_name == ERSConsts.FinanceSignType.Finance1.ToValue()).FirstOrDefault();
            if (finData != null)
            {
                result.data = true;
            }
            else
            {
                result.data = false;
            }
            return result;
        }
        /// <summary>
        /// 判断当前签核人是否是申请人
        /// </summary>
        public async Task<Result<int>> IsApplicant(string rno, string user, string token)
        {
            var result = new Result<int>();
            // 取單據Head，確認當前單據的申請人
            var head = await _CashHeadRepository.GetByNo(rno);
            string cuser = head.cuser;
            // 直接從 approval_flow 取得目前待簽核的流程，確認當前簽核人是否為 user
            var pendingFlows = (await _ApprovalFlowRepository.WithDetailsAsync())
                    .Where(f => f.rno == rno && f.aassignedemplid == cuser && f.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                    .ToList();

            if (pendingFlows.Any())
            {
                result.data = 1;
                result.status = 1;
                return result;
            }
            else
            {
                result.data = 0;
                result.status = 1;
                return result;
            }

        }
        public async Task<IList<Signs>> CreateCashXSigns(CashHead list, string token)
        {
            IList<Signs> signs = new List<Signs>();
            IList<Signs> t_signs = new List<Signs>();
            Signs t_sign = new();
            t_signs = await AddCostSignBefore(list, 3);
            if (t_signs.Count > 0) signs = signs.Union(t_signs).ToList();
            t_signs = await AddDefinePermissionSign(list, token);
            if (t_signs.Count > 0) signs = signs.Union(t_signs).ToList();
            t_sign = AddApplicantSign(list.cuser, signs.Max(w => w.seq) + 1);
            if (t_sign != null) signs.Add(t_sign);
            t_signs = await AddCashXFinanceSign(list.CashDetailList.FirstOrDefault()?.companycode, 50);
            if (t_signs.Count > 0) signs = signs.Union(t_signs).ToList();
            t_signs = await AddCostSignAfter(list, 3);
            if (t_signs.Count > 0) signs = signs.Union(t_signs).ToList();
            return signs;
        }
        /// <summary>
        /// 薪资请款财务加签
        /// </summary>
        /// <param name="companycode">公司别代码</param>
        /// <param name="currseq">当前签核步骤</param>
        public async Task<IList<Signs>> AddCashXFinanceSign(string companycode, int currseq)
        {
            IList<Signs> data = new List<Signs>();
            var fins = await _FinreviewRepository.GetCashXFinanceByCompany(companycode);
            if (fins.Any())
            {
                var tmp1 = fins.FirstOrDefault();
                if (tmp1.approver_emplid != "*" && !string.IsNullOrEmpty(tmp1.approver_emplid))
                {
                    data.Add(new Signs(tmp1.approver_emplid, L["finance1"], currseq + 1));
                    await CheckFinIsLeftAndThrowException(tmp1.approver_emplid);
                }
            }
            return data;
        }
        /// <summary>
        /// 薪资请款签核 额外添加保存附件及实际金额
        /// </summary>
        public async Task<Result<string>> CashXApproval(IFormCollection formCollection, string cuser, string token, string devicetype)
        {
            string signData = formCollection["sign"];
            string fileData = formCollection["file"];
            SignDto data = JsonConvert.DeserializeObject<SignDto>(signData);
            IList<CashFile> reuploadFiles = null;
            if (!String.IsNullOrEmpty(fileData))
            {
                var fData = JsonConvert.DeserializeObject<IList<CashFileDto>>(fileData);
                reuploadFiles = _objectMapper.Map<IList<CashFileDto>, IList<CashFile>>(fData);
            }
            Result<string> result = new();return result;
        }
        /// <summary>
        /// 重新上传附件
        /// </summary>
        async Task SaveReuploadFile(IFormCollection formCollection, IList<CashFile> cashFiles)
        {
            foreach (var file in formCollection.Files)
            {
                string path = "";
                string type = "";
                if (!string.IsNullOrEmpty(_Configuration.GetSection("UnitTest")?.Value))
                    type = "image/jpeg";
                else
                    type = file.ContentType;
                var temp = cashFiles.Where(i => i.key == file.Name).FirstOrDefault();
                if (temp != null) temp.SetSavePath(path);
                if (temp != null) temp.SetOriginalFileName(file.FileName);
            }
        }
    }
}

