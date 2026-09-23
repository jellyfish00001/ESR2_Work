﻿using Abp.Extensions;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Account;
using ERS.DTO.Application;
using ERS.DTO.CashCarryDetail;
using ERS.DTO.Payment;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.International.Converters.TraditionalChineseToSimplifiedConverter;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using Volo.Abp.Uow;
namespace ERS.DomainServices
{
    /// <summary>
    /// PY001
    /// </summary>
    public class AccountDomainService : CommonDomainService, IAccountDomainService
    {
        private IBankinfoRepository _bankinfoRepository;
        private IAutoNoRepository _AutoNoRepository;
        private ICashCarrydetailRepository _CashCarrydetailRepository;
        private ICashCarryheadRepository _CashCarryheadRepository;
        private IBDVenderCodeRepository _BDVenderCodeRepository;
        private IAppConfigRepository _AppConfigRepository;
        private ICashHeadRepository _CashHeadRepository;
        private IProxyRepository _proxyRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private ICashPaymentDetailRepository _CashPaylistRepository;
        private ICashDetailRepository _CashDetailRepository;
        private ICompanyRepository _CompanyRepository;
        private IComtaxcodeRepository _ComtaxcodeRepository;
        private ICashDetailPstRepository _CashDetailPstRepository;
        private ICashAmountRepository _CashAmountRepository;
        private IBDFormRepository _BDFormRepository;
        private IBDExpRepository _BDExpRepository;
        private IEmpOrgRepository _EmpOrgRepository;
        private IInvoiceRepository _InvoiceRepository;
        private IBDInvoiceTypeRepository _BDInvoiceTypeRepository;
        private IBDTaxRateRepository _BDTaxRateRepository;
        private IBDExpIDRepository _BDExpIDRepository;
        private IObjectMapper _objectMapper;
        private ICurrencyDomainService _CurrencyDomainService;
        private ICashPaymentDetailRepository _CashPaymentDetailRepository;
        private IApprovalFlowRepository _ApprovalFlowRepository;
        private Lazy<IApprovalFlowDomainService> _ApprovalFlowDomainService;
        private IFinApproverDomainService _FinApproverDomainService;
        private Volo.Abp.Uow.IUnitOfWorkManager _unitOfWorkManager;
        private ICashFileRepository _cashFileRepository;

        public AccountDomainService(
            IBankinfoRepository bankinfoRepository,
            IAutoNoRepository AutoNoRepository,
            ICashCarrydetailRepository CashCarrydetailRepository,
            ICashCarryheadRepository CashCarryheadRepository,
            IBDVenderCodeRepository BDVenderCodeRepository,
            IAppConfigRepository AppConfigRepository,
            ICashHeadRepository CashHeadRepository,
            IProxyRepository proxyRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            ICashPaymentDetailRepository CashPaylistRepository,
            ICashDetailRepository CashDetailRepository,
            ICompanyRepository CompanyRepository,
            IComtaxcodeRepository ComtaxcodeRepository,
            ICashDetailPstRepository CashDetailPstRepository,
            ICashAmountRepository CashAmountRepository,
            IBDFormRepository BDFormRepository,
            IBDExpRepository BDExpRepository,
            IEmpOrgRepository EmpOrgRepository,
            IInvoiceRepository InvoiceRepository,
            IBDTaxRateRepository BDTaxRateRepository,
            IBDExpIDRepository BDExpIDRepository,
            ICurrencyDomainService CurrencyDomainService,
            IObjectMapper ObjectMapper,
            ICashPaymentDetailRepository cashPaymentDetailRepository,
            IApprovalFlowRepository approvalFlowRepository,
            IApprovalAssignedApproverRepository approvalAssignedApproverRepository,
            Lazy<IApprovalFlowDomainService> approvalFlowDomainService,
            IFinApproverDomainService finApproverDomainService,
            Volo.Abp.Uow.IUnitOfWorkManager unitOfWorkManager,
            ICashFileRepository cashFileRepository,
            IBDInvoiceTypeRepository BDInvoiceTypeRepository
            )
        {
            _bankinfoRepository = bankinfoRepository;
            _AutoNoRepository = AutoNoRepository;
            _CashCarrydetailRepository = CashCarrydetailRepository;
            _CashCarryheadRepository = CashCarryheadRepository;
            _BDVenderCodeRepository = BDVenderCodeRepository;
            _AppConfigRepository = AppConfigRepository;
            _CashHeadRepository = CashHeadRepository;
            _proxyRepository = proxyRepository;
            _CashPaylistRepository = CashPaylistRepository;
            _CashDetailRepository = CashDetailRepository;
            _CompanyRepository = CompanyRepository;
            _ComtaxcodeRepository = ComtaxcodeRepository;
            _CashDetailPstRepository = CashDetailPstRepository;
            _CashAmountRepository = CashAmountRepository;
            _BDFormRepository = BDFormRepository;
            _BDExpRepository = BDExpRepository;
            _EmpOrgRepository = EmpOrgRepository;
            _InvoiceRepository = InvoiceRepository;
            _BDTaxRateRepository = BDTaxRateRepository;
            _BDExpIDRepository = BDExpIDRepository;
            _objectMapper = ObjectMapper;
            _CurrencyDomainService = CurrencyDomainService;
            _EmployeeInfoRepository = employeeInfoRepository;
            _CashPaymentDetailRepository = cashPaymentDetailRepository;
            _ApprovalFlowRepository = approvalFlowRepository;
            _ApprovalFlowDomainService = approvalFlowDomainService;
            _FinApproverDomainService = finApproverDomainService;
            _unitOfWorkManager = unitOfWorkManager;
            _cashFileRepository = cashFileRepository;
            _BDInvoiceTypeRepository = BDInvoiceTypeRepository;
        }
        public async Task<Result<List<string>>> QueryBanks(string company)
        {
            Result<List<string>> result = new();
            var combankQuery = (await _BDVenderCodeRepository.WithDetailsAsync()).Where(w => w.company == company && !String.IsNullOrEmpty(w.name)).Select(s => s.name).ToList();
            var cashaccountQuery = (await _bankinfoRepository.WithDetailsAsync()).Where(s => !String.IsNullOrEmpty(s.bankDesc)).Select(w => w.bankDesc).Distinct().ToList();
            var query = combankQuery.Intersect(cashaccountQuery, StringComparer.OrdinalIgnoreCase);
            result.data = query.ToList();
            return result;
        }

        /// <summary>
        /// 依公司查詢銀行清單（含 code、name），供 MY 地區以 VCF account_number 對應銀行名稱
        /// </summary>
        public async Task<Result<List<BankCodeNameDto>>> QueryBanksWithCode(string company)
        {
            Result<List<BankCodeNameDto>> result = new();
            var cashaccountNames = (await _bankinfoRepository.WithDetailsAsync())
                .Where(s => !String.IsNullOrEmpty(s.bankDesc))
                .ToList();
            return result;
        }
        /// <summary>
        /// 入账清单维护（新增查询）
        /// </summary>
        public async Task<Result<List<QueryPostingDto>>> QueryPageAccountReceipts(Request<QueryFormParamDto> parameters)
        {
            Result<List<QueryPostingDto>> result = new Result<List<QueryPostingDto>>();

            // 公司必填：若沒帶公司清單，直接回傳空
            if (parameters?.data?.companyList == null || !parameters.data.companyList.Any())
            {
                result.data = new List<QueryPostingDto>();
                result.total = 0;
                return result;
            }

            // 获取 Cash Head 数据并过滤
            List<CashHead> cashHeadList = (await _CashHeadRepository.WithDetailsAsync())
                .Where(w => !w.isdeleted && w.status == ERSConsts.FormStatus.Approved.ToValue())
                .ToList();

            // 获取 _CashCarryheadRepository 中有效的 RNO 集合
            var carryheadRNOs = (await _CashCarryheadRepository.WithDetailsAsync())
                .Select(ch => ch.Rno)
                .ToHashSet();

            // 获取 BDForm 数据并转换为字典，用于快速查询 `FormName`
            var dbformNameDict = (await _BDFormRepository.WithDetailsAsync())
                .ToDictionary(n => n.FormCode, n => n.FormName);

            // 筛选只保留两边都有的 RNO，并将 FormName 直接映射到结果
            var finalList = cashHeadList
                .Where(ch => carryheadRNOs.Contains(ch.rno))
                .Select(ch => new QueryPostingDto
                {
                    rno = ch.rno,
                    formname = dbformNameDict.TryGetValue(ch.formcode, out var formName) ? formName : null,
                    cuser = ch.cuser,
                    cname = ch.cname,
                    cdate = ch.cdate,
                    actamt = ch.requestamount.GetValueOrDefault(),
                    currency = ch.currency,
                    company = ch.company,
                    cemplid = ch.payeeId, //待確認
                    bank = ch.bank,
                })
                .ToList();

            // 数据筛选
            bool hasCompanyListData = parameters.data.companyList != null && parameters.data.companyList.Any();

            result.data = finalList
                .Where(w => parameters.data.companyList.Contains(w.company))
                .WhereIf(!string.IsNullOrEmpty(parameters.data.cemplid),
                         w => w.cemplid == parameters.data.cemplid)
                .WhereIf(!string.IsNullOrEmpty(parameters.data.bank),
                         w => w.bank == parameters.data.bank)
                .ToList();

            // 分页
            int pageIndex = parameters.pageIndex > 0 ? parameters.pageIndex : 1;
            int pageSize = parameters.pageSize > 0 ? parameters.pageSize : 10;

            result.total = result.data.Count;
            result.data = result.data.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            return result;
        }

        /// <summary>
        /// 生成入账清单 (舊版新增)
        /// </summary>
        /// <param name="queryFormDtos">选中的单据</param>
        /// <param name="parameters">查询的参数</param>
        public async Task<Result<string>> GenerateAccountList(QueryFormDto queryFormDto, string userId)
        {
            Result<string> result = new();
            var xzFormCount = queryFormDto.rno.Count(w => w.StartsWith("XZ")); //薪資請款
            //不同種單據不可並行
            if (xzFormCount != queryFormDto.rno.Count && xzFormCount != 0)
            {
                result.data = null;
                result.status = 2;
                result.message = L["AccountCheck"];
                return result;
            }
            //若都為薪資走薪資流程
            if (queryFormDto.rno.All(w => w.StartsWith("XZ")))
            {
                return await GenerateCashXAccountList(queryFormDto, userId);
            }
            int count = 0;
            //取新單號
            string sAutoNo = await _AutoNoRepository.CreateAccountNo();
            List<CashCarryhead> cashCarryheads = new();
            List<CashCarrydetail> cashCarrydetails = new();
            CashCarryhead cashCarryhead = new()
            {
                CarryNo = sAutoNo,
                PostDate = DateTime.Now,
                Acctant = userId,//入账会计
                company = queryFormDto.company,//选中的公司别
                CompanyCode = queryFormDto.company,
                Bank = queryFormDto.bank,
                cuser = userId,
                cdate = DateTime.Now,
                Stat = "Y"
            };
            cashCarryheads.Add(cashCarryhead);
            //主表
            var cashHeadQuery = await (await _CashHeadRepository.WithDetailsAsync())
                .Where(w => queryFormDto.rno.Contains(w.rno)).AsNoTracking().ToListAsync();

            //明細表
            var cashDetailQuery = await (await _CashDetailRepository.WithDetailsAsync())
                .Where(w => queryFormDto.rno.Contains(w.rno)).AsNoTracking().ToListAsync();

            //發票明細
            var invoiceQuery = await (await _InvoiceRepository.WithDetailsAsync())
                .Where(w => queryFormDto.rno.Contains(w.rno)).AsNoTracking().ToListAsync();

            //會計費用情境
            var bdexpQuery = await (await _BDExpRepository.WithDetailsAsync())
                .Where(w => cashHeadQuery.Select(x => x.company).Contains(w.company)).AsNoTracking().ToListAsync();

            //初簽入帳明細
            var cashdetailpstQuery = await (await _CashDetailPstRepository.WithDetailsAsync())
                .Where(w => queryFormDto.rno.Contains(w.rno)).AsNoTracking().ToListAsync();

            //公司資料
            var companyQuery = await (await _CompanyRepository.WithDetailsAsync()).AsNoTracking().ToListAsync();

            var pmcsCodeCheck = await _AppConfigRepository.GetIsPMCSCodeCHK("PY001_PrCode", "Y");
            decimal selfRate = 0.25M;//个人承担税率
            //记录上一条入账信息的单号
            string preRno = String.Empty;
            int itemFlag = 0;
            foreach (var qf in queryFormDto.rno)
            {
                //單據主表資訊
                var chquery = cashHeadQuery.FirstOrDefault(w => w.rno == qf);
                var cdquery = cashDetailQuery.Where(w => w.rno == qf).DistinctBy(g => g.bank).ToList();
                int category = 1;
                if (chquery.formcode == "CASH_3")
                {
                    category = 2;
                }
                string accountant = queryFormDto.cemplid; // accountant 签核会计
                var postingdetail = (from t in cashdetailpstQuery.Where(w => w.rno == qf)
                                     select new PostingdetailDto
                                     {
                                         ddate = t.ddate,
                                         basecurr = t.basecurr,
                                         postkey = t.postkey,
                                         acctcode = t.acctcode,
                                         baseamt = t.baseamt,
                                         txtcode = t.txtcode,
                                         costcenter = t.costcenter,
                                         lintext = t.lintext,
                                         asinmnt = t.asinmnt,
                                         payeeid = t.payeeid,
                                         rno = t.rno,
                                         formcode = t.formcode,
                                         pstitem = t.pstitem,
                                         companysap = companyQuery.FirstOrDefault(w => w.company == t.company)?.CompanySap,
                                         company = chquery.company,
                                         expcode = t.expcode,
                                         lctaxbase = t.lctaxbase,
                                         taxbase = t.taxbase,
                                         detailitem = t.detailitem
                                     })
                                     .OrderBy(w => w.detailitem)
                                     .ThenBy(w => w.postkey)
                                     .ThenBy(s => s.ddate)
                                     .ToList();
                decimal amount1 = 0;
                decimal amount2 = 0;
                //不为税金抵扣的入账信息
                var accountInfoList = postingdetail.Where(w => w.acctcode != "15033100").ToList();
                foreach (var item1 in accountInfoList)
                {
                    //序號規則
                    if (preRno != item1.rno)
                    {
                        count += 1;
                    }
                    if (item1.formcode == "CASH_4" && item1.detailitem != itemFlag && preRno == item1.rno)
                    {
                        count += 1;
                    }
                    preRno = item1.rno;
                    itemFlag = item1.detailitem;
                    //情境
                    string bdexporder = bdexpQuery.Where(w => w.expcode == item1.expcode && w.category == category && w.company == cashHeadQuery.FirstOrDefault()?.company).FirstOrDefault()?.pjcode;
                    //贏行
                    string bankid = chquery.formcode == "CASH_4" ? cdquery.FirstOrDefault().bank : chquery.bank;
                    //SAP供應商邊
                    string vendercode = await _BDVenderCodeRepository.GetVenderCode(chquery.company, bankid);
                    CashCarrydetail cashCarrydetail = new CashCarrydetail();
                    decimal? baseAmount = 0;//报销金额（本位币）
                    //40表示向公司报销的, 31表示公司给员工的,50表示预支金
                    if (item1.formcode == "CASH_1")
                    {
                        //Cash1特殊处理取baseamt
                        var deptid = cashDetailQuery.FirstOrDefault(w => w.seq == item1.detailitem && w.rno == qf)?.deptid;
                        int index1 = deptid.IndexOf("[");
                        int arr = deptid.IndexOf("]") + 1 - deptid.IndexOf("[");
                        var res = JsonConvert.DeserializeObject<List<departCost>>(deptid.Substring(index1, arr));
                        baseAmount = res.Count > 0 ? res.Sum(w => w.baseamount) : 0;
                    }
                    else
                    {
                        baseAmount = Convert.ToDecimal(cashDetailQuery.FirstOrDefault(w => w.seq == item1.detailitem && w.rno == qf)?.baseamt);
                    }
                    if (item1.postkey == "40")
                    {
                        amount1 += Convert.ToDecimal(baseAmount);
                    }
                    if (item1.postkey == "50")
                    {
                        //若cash1的单据选择了预支金报销，baseamt取入账信息当中的baseamt
                        amount2 += item1.baseamt;
                    }
                    int orer = 0;
                    if (pmcsCodeCheck && item1.postkey != "31" && item1.acctcode != "Z800003")
                    {
                        cashCarrydetail.order = String.IsNullOrEmpty(bdexporder) ? cashHeadQuery.Where(w => w.rno == item1.rno).FirstOrDefault()?.projectcode : bdexporder;
                        orer = +1;
                    }
                    if (orer == 0)
                    {
                        //優先抓會計維護的project code，再抓取報銷單中申請人填寫的Project code
                        cashCarrydetail.order = string.IsNullOrEmpty(bdexporder) ? cashHeadQuery.FirstOrDefault(w => w.rno == item1.rno)?.projectcode : bdexporder;
                    }
                    cashCarrydetail.CarryNo = sAutoNo;
                    cashCarrydetail.seq = count;
                    cashCarrydetail.docdate = DateTime.Now;//改成跟posting date一致
                    cashCarrydetail.postdate = DateTime.Now;
                    cashCarrydetail.companysap = item1.companysap;
                    cashCarrydetail.basecurr = item1.basecurr;
                    cashCarrydetail.rate = 1;
                    cashCarrydetail.company = queryFormDto.company;
                    if (item1.formcode == "CASH_4")
                    {
                        cashCarrydetail.@ref = item1.rno + "-" + item1.detailitem.ToString();
                    }
                    else
                    {
                        cashCarrydetail.@ref = item1.rno;
                    }
                    cashCarrydetail.DocTyp = "KR";
                    cashCarrydetail.PostKey = item1.postkey;
                    cashCarrydetail.AcctCode = item1.acctcode;
                    cashCarrydetail.SpecGl = string.Empty;
                    //有预支金金额且报销金额小于预支金金额
                    if (amount2 > 0 && (amount1 - amount2 < 0))
                    {
                        cashCarrydetail.Actamt1 = amount1;
                        cashCarrydetail.Actamt2 = amount1;
                    }
                    else
                    {
                        //如果使用预支金进行报销 postkey为40的金额：填写报销金额 - 个人承担税金 - 费用情景可抵扣税金
                        if (accountInfoList.Any(w => w.postkey == "50"))
                        {
                            //如果选了预支金进行冲账 入账信息里postkey为50的金额 = 冲账金额
                            if (item1.postkey == "50")
                            {
                                cashCarrydetail.Actamt1 = Convert.ToDecimal(item1.baseamt);
                                cashCarrydetail.Actamt2 = Convert.ToDecimal(item1.baseamt);
                            }
                            else
                            {
                                cashCarrydetail.Actamt1 = Convert.ToDecimal(baseAmount) - invoiceQuery.Where(w => w.rno == item1.rno && w.seq == item1.detailitem && w.undertaker == "self").Sum(s => s.taxloss) - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                                cashCarrydetail.Actamt2 = Convert.ToDecimal(baseAmount) - invoiceQuery.Where(w => w.rno == item1.rno && w.seq == item1.detailitem && w.undertaker == "self").Sum(s => s.taxloss) - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                            }
                        }
                        else
                        {
                            cashCarrydetail.Actamt1 = Convert.ToDecimal(item1.baseamt) - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                            cashCarrydetail.Actamt2 = Convert.ToDecimal(item1.baseamt) - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                        }
                        //CASH4要再特殊处理
                        if (item1.formcode == "CASH_4" && invoiceQuery.Where(w => w.rno == item1.rno && w.underwriter == item1.payeeid && w.undertaker == "self").Sum(s => s.taxloss) > 0)
                        {
                            cashCarrydetail.Actamt1 = item1.baseamt - item1.baseamt * selfRate - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                            cashCarrydetail.Actamt2 = item1.baseamt - item1.baseamt * selfRate - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                        }
                    }
                    cashCarrydetail.PayTyp = string.Empty;
                    cashCarrydetail.BasLinDate = DateTime.Now;
                    cashCarrydetail.TxtCode = item1.txtcode;
                    cashCarrydetail.costcenter = item1.acctcode.StartsWith("7") ? item1.costcenter : String.Empty;//GL account為7開頭的科目需帶costcenter
                    cashCarrydetail.linetext = item1.lintext;
                    cashCarrydetail.asinmnt = item1.asinmnt;//assignment：預支金統一：申請人部門/工號，報銷優先抓會計維護的assignment，若白單備註欄位有信息則抓取該信息
                    cashCarrydetail.ref1 = item1.payeeid;
                    cashCarrydetail.ref3 = string.Empty;
                    cashCarrydetail.formcode = item1.formcode;
                    cashCarrydetail.rno = item1.rno;
                    cashCarrydetail.pstitem = item1.pstitem;
                    cashCarrydetail.cuser = userId;
                    cashCarrydetail.cdate = DateTime.Now;
                    cashCarrydetail.acctant = accountant;
                    cashCarrydetail.bank = bankid;
                    cashCarrydetail.CarryItem = item1.detailitem;
                    cashCarrydetails.Add(cashCarrydetail);
                    //還款分錄
                    if (amount1 - amount2 > 0)
                    {
                        // 不是CASH_4且是最後一條
                        if (item1.formcode != "CASH_4" && accountInfoList.IndexOf(item1) == accountInfoList.Count - 1)
                        {
                            var selectpost = postingdetail.Where(w => w.postkey == "40" && w.rno == item1.rno && w.acctcode != "15033100").OrderBy(w => w.pstitem).ToList();
                            CashCarrydetail cashCarrydetail1 = new()
                            {
                                company = queryFormDto.company,
                                CarryNo = sAutoNo,
                                seq = count,
                                docdate = System.DateTime.Now,//改成跟posting date一致
                                postdate = System.DateTime.Now,
                                companysap = selectpost.FirstOrDefault().companysap,
                                basecurr = selectpost.FirstOrDefault().basecurr,
                                rate = 1,
                                @ref = selectpost.FirstOrDefault().rno,
                                DocTyp = "KR",
                                PostKey = "31",
                                AcctCode = !string.IsNullOrEmpty(vendercode) ? vendercode : "Z800003",
                                SpecGl = string.Empty,
                                Actamt1 = accountInfoList.Sum(w => w.baseamt) - amount2,
                                Actamt2 = accountInfoList.Sum(w => w.baseamt) - amount2,
                                PayTerm = "YTTP",
                                PayTyp = "T",
                                BasLinDate = System.DateTime.Now,
                                TxtCode = string.Empty,
                                costcenter = string.Empty,//
                                linetext = selectpost.FirstOrDefault().lintext,
                                asinmnt = string.Empty,
                                ref1 = item1.payeeid,
                                ref3 = string.Empty,
                                formcode = selectpost.FirstOrDefault().formcode,
                                rno = selectpost.FirstOrDefault().rno,
                                pstitem = selectpost.FirstOrDefault().pstitem,
                                cuser = userId,
                                cdate = System.DateTime.Now,
                                acctant = accountant,
                                bank = bankid
                            };
                            if (pmcsCodeCheck && item1.postkey != "31" && item1.acctcode != "Z800003")
                            {
                                cashCarrydetail1.order = String.IsNullOrEmpty(bdexporder) ? cashHeadQuery.Where(w => w.rno == item1.rno).FirstOrDefault()?.projectcode : bdexporder;
                                orer = +1;
                            }
                            if (orer == 0)
                            {
                                cashCarrydetail1.order = "";
                            }
                            cashCarrydetails.Add(cashCarrydetail1);
                        }
                        //是CASH_4且未使用預支金
                        else if (item1.formcode == "CASH_4" && amount2 == 0)
                        {
                            CashCarrydetail cashCarrydetail2 = new()
                            {
                                company = queryFormDto.company,
                                CarryNo = sAutoNo,
                                seq = count,
                                docdate = System.DateTime.Now,
                                postdate = System.DateTime.Now,
                                companysap = item1.companysap,
                                basecurr = item1.basecurr,
                                rate = 1,
                                @ref = item1.rno + "-" + item1.detailitem.ToString(),
                                DocTyp = "KR",
                                PostKey = "31",
                                AcctCode = vendercode,
                                SpecGl = string.Empty
                            };
                            //如果有个人承担税金，特殊处理
                            if ((invoiceQuery.Where(w => w.rno == item1.rno && w.underwriter == item1.payeeid && w.undertaker == "self").Sum(s => s.taxloss)) > 0)
                            {
                                //金额 = 实际支付金额amount（cash4的amount未扣除个人承担税额） - 个人承担税额（暂以25%计算） - 可抵扣税额（入账信息生成时计算放入lctaxbase当中）
                                cashCarrydetail2.Actamt1 = item1.baseamt - item1.baseamt * selfRate - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                                cashCarrydetail2.Actamt2 = item1.baseamt - item1.baseamt * selfRate - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                            }
                            else
                            {
                                cashCarrydetail2.Actamt1 = item1.baseamt - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                                cashCarrydetail2.Actamt2 = item1.baseamt - (item1.lctaxbase.HasValue ? Convert.ToDecimal(item1.lctaxbase) : 0);
                            }
                            cashCarrydetail2.PayTerm = "YTTP";
                            cashCarrydetail2.PayTyp = "T";
                            cashCarrydetail2.BasLinDate = System.DateTime.Now;
                            cashCarrydetail2.TxtCode = string.Empty;
                            cashCarrydetail2.costcenter = string.Empty;
                            cashCarrydetail2.linetext = item1.lintext;
                            cashCarrydetail2.asinmnt = string.Empty;
                            cashCarrydetail2.ref1 = item1.payeeid;
                            cashCarrydetail2.ref3 = string.Empty;
                            cashCarrydetail2.formcode = item1.formcode;
                            cashCarrydetail2.rno = item1.rno;
                            cashCarrydetail2.pstitem = item1.pstitem;
                            cashCarrydetail2.cuser = userId;
                            cashCarrydetail2.cdate = System.DateTime.Now;
                            cashCarrydetail2.acctant = accountant;
                            cashCarrydetail2.bank = bankid;
                            int orer2 = 0;
                            if (pmcsCodeCheck && item1.postkey != "31" && item1.acctcode != "Z800003")
                            {
                                cashCarrydetail2.order = String.IsNullOrEmpty(bdexporder) ? cashHeadQuery.Where(w => w.rno == item1.rno).FirstOrDefault()?.projectcode : bdexporder;
                                orer2 = +1;
                            }
                            if (orer2 == 0)
                            {
                                cashCarrydetail2.order = "";
                            }
                            cashCarrydetails.Add(cashCarrydetail2);
                        }
                    }
                }
                var invTaxPostingDetail = postingdetail.Where(w => w.acctcode == "15033100").FirstOrDefault();
                if (invTaxPostingDetail != null)
                {
                    CashCarrydetail invTaxDetail = new()
                    {
                        CarryNo = sAutoNo,
                        seq = cashCarrydetails.FirstOrDefault(w => w.rno == invTaxPostingDetail.rno).seq,
                        docdate = DateTime.Now,
                        postdate = DateTime.Now,
                        companysap = invTaxPostingDetail.companysap,
                        basecurr = invTaxPostingDetail.basecurr,
                        DocTyp = "KR",
                        PostKey = invTaxPostingDetail.postkey,
                        AcctCode = invTaxPostingDetail.acctcode,
                        BasLinDate = DateTime.Now,
                        linetext = invTaxPostingDetail.lintext,
                        ref1 = invTaxPostingDetail.payeeid,
                        rno = invTaxPostingDetail.rno,
                        pstitem = invTaxPostingDetail.pstitem,
                        company = invTaxPostingDetail.company,
                        @ref = invTaxPostingDetail.rno,
                        Actamt1 = Convert.ToDecimal(invTaxPostingDetail.lctaxbase),
                        Actamt2 = Convert.ToDecimal(invTaxPostingDetail.lctaxbase),
                        TxtCode = invTaxPostingDetail.txtcode,
                        cuser = userId,
                        cdate = DateTime.Now,
                        PayTyp = string.Empty,
                        TaxAmt1 = invTaxPostingDetail.taxbase,
                        CarryItem = invTaxPostingDetail.detailitem
                    };
                    cashCarrydetails.Add(invTaxDetail);
                }
            }
            if (count != 0)
            {
                result.data = sAutoNo;
                //根据是否有31的line进行拆分
                var da = cashCarrydetails.Where(w => w.PostKey == "31" && w.AcctCode != "15033100").Select(s => s.@ref).ToList();
                if (da.Count > 0)
                {
                    var dt = cashCarrydetails.Where(w => w.PostKey != "31" && w.AcctCode != "15033100").Select(s => s.@ref).Distinct().ToList();
                    dt = dt.Except(da).ToList();
                    int newCount = 0;
                    string newCarryNo = sAutoNo + "-" + "1";
                    for (int i = 0; i < dt.Count; i++)
                    {
                        if (newCount == 0)
                        {
                            CashCarryhead newCashCarryHead = new()
                            {
                                CarryNo = newCarryNo,
                                PostDate = cashCarryhead.PostDate,
                                Acctant = cashCarryhead.Acctant,
                                CompanyCode = cashCarryhead.CompanyCode,
                                Bank = cashCarryhead.Bank,
                                Stat = cashCarryhead.Stat,
                                cuser = cashCarryhead.cuser,
                                cdate = cashCarryhead.cdate,
                                muser = cashCarryhead.muser,
                                mdate = cashCarryhead.mdate,
                                company = queryFormDto.company
                            };
                            cashCarryheads.Add(newCashCarryHead);
                            newCount += 1;
                            // update 40,50 line 找到cashCarryDetail40 50 的lines
                            var updateLines = cashCarrydetails.Where(w => w.@ref == dt[i]).ToList();
                            foreach (var item in updateLines)
                            {
                                item.CarryNo = newCarryNo;
                                item.seq = i + 1;
                            }
                        }
                    }
                    if (newCount > 0 && da.Count > 0)
                    {
                        // update 31,40 和 31,40,50 line
                        for (int j = 0; j < da.Count; j++)
                        {
                            var updateLines1 = cashCarrydetails.Where(w => w.CarryNo == sAutoNo && w.@ref == da[j]).ToList();
                            foreach (var line in updateLines1)
                            {
                                line.seq = j + 1;
                            }
                        }
                        result.data = result.data + " " + newCarryNo;
                    }
                }
                var batchRefList = cashCarrydetails.Where(w => w.rno.Contains('B')).OrderBy(s => s.rno).ThenBy(g => g.seq).ToList();
                string strflag = string.Empty;
                if (batchRefList.Count > 0)
                {
                    string strrno = string.Empty;
                    int scount = 1;
                    for (int i = 0; i < batchRefList.Count; i++)
                    {
                        string seq = batchRefList[i].seq.ToString().Trim();
                        string rno = batchRefList[i].rno.ToString().Trim();
                        if (strflag == string.Empty && strrno == string.Empty)
                        {
                            strflag = seq;
                            strrno = rno;
                        }
                        else
                        {
                            if (strflag != seq && strrno == rno)
                            {
                                strflag = seq;
                                strrno = rno;
                                scount += 1;
                            }
                            if (strflag != seq && strrno != rno)
                            {
                                strflag = seq;
                                strrno = rno;
                                scount = 1;
                            }
                        }
                        rno += "-" + scount.ToString();
                        var updateList = batchRefList.Where(w => w.CarryNo == sAutoNo && w.seq.ToString() == seq).ToList();
                        for (int j = 0; j < updateList.Count; j++)
                        {
                            updateList[j].@ref = rno;
                        }
                    }
                }
                await _CashCarryheadRepository.InsertManyAsync(cashCarryheads);
                await _CashCarrydetailRepository.InsertManyAsync(cashCarrydetails);
            }
            else
            {
                result.data = null;
                result.status = 2;
            }
            return result;
        }

        /// <summary>
        /// 入帳清單新增更新
        /// </summary>
        public async Task<Result<string>> UpdateAccountList(QueryFormDto queryFormDto, string userId)
        {
            // 新流水號
            string sAutoNo = await _AutoNoRepository.CreateAccountNo();
            // 增加西元年月日
            sAutoNo = DateTime.Now.ToString("yyMMdd") + sAutoNo;

            // 報銷主表
            var cashHeadQuery = await (await _CashHeadRepository.WithDetailsAsync())
                .Where(w => queryFormDto.rno.Contains(w.rno) && w.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                .AsNoTracking()
                .ToListAsync();

            // 入賬主表
            var cashCarryHeadQuery = await (await _CashCarryheadRepository.WithDetailsAsync())
                .Where(w => queryFormDto.rno.Contains(w.Rno) &&
                            (w.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString() || w.PostStatus == null) &&
                            !w.isdeleted)
                .AsNoTracking()
                .ToListAsync();

            // 確認是否有對應入賬資訊
            if (!(cashHeadQuery?.Any() ?? false) && !(cashCarryHeadQuery?.Any() ?? false))
            {
                return new Result<string>
                {
                    status = 2,
                    message = L["Unable to find corresponding account information"]
                };
            }

            // 入賬主表明細
            var cashCarryDetailQuery = await (await _CashCarrydetailRepository.WithDetailsAsync())
                .Where(w => queryFormDto.rno.Contains(w.rno) &&
                            cashCarryHeadQuery.Select(x => x.CarryNo).Contains(w.CarryNo) &&
                            !w.isdeleted)
                .AsNoTracking()
                .ToListAsync();

            // 確認是否有入賬明細資訊
            if (!(cashCarryDetailQuery?.Any() ?? false))
            {
                return new Result<string>
                {
                    status = 2,
                    message = L["Unable to find payment details"]
                };
            }

            // 統一封裝更新操作
            await UpdateCashHead(cashHeadQuery, userId);
            await UpdateCashCarryHead(cashCarryHeadQuery, sAutoNo, userId);
            await UpdateCashCarryDetails(cashCarryDetailQuery, sAutoNo, userId);

            return new Result<string>
            {
                status = 1,
                data = sAutoNo,
                message = L["Update completed successfully"]
            };
        }

        /// <summary>
        /// 薪資請款生成入賬清單
        /// </summary>
        async Task<Result<string>> GenerateCashXAccountList(QueryFormDto queryFormDto, string userId)
        {
            Result<string> result = new();
            string sAutoNo = await _AutoNoRepository.CreateAccountNo();
            List<CashCarryhead> addCarryHeadList = new();
            List<CashCarrydetail> addCarryDetailList = new();
            CashCarryhead cashCarryhead = new()
            {
                CarryNo = sAutoNo,
                PostDate = System.DateTime.Now,
                Acctant = userId,
                company = queryFormDto.company,
                CompanyCode = queryFormDto.company,
                Bank = queryFormDto.bank,
                cuser = userId,
                cdate = System.DateTime.Now,
                Stat = "Y"
            };
            addCarryHeadList.Add(cashCarryhead);
            var cashdetailpstQuery = await (await _CashDetailPstRepository.WithDetailsAsync()).Where(w => queryFormDto.rno.Contains(w.rno)).AsNoTracking().ToListAsync();
            var comBaseData = await (await _CompanyRepository.WithDetailsAsync()).Select(w => new { w.company, w.CompanyCategory, w.CompanySap }).AsNoTracking().ToListAsync();
            var cashdetailQuery = await (await _CashDetailRepository.WithDetailsAsync()).Where(w => queryFormDto.rno.Contains(w.rno)).AsNoTracking().ToListAsync();
            var ExpIdBaseData = await (await _BDExpIDRepository.WithDetailsAsync()).Where(w => cashdetailpstQuery.Select(s => s.expcode).Contains(w.expcode)).ToListAsync();
            string preRno = string.Empty;
            int itemFlag = 0;
            int count = 0;
            for (int i = 0; i < queryFormDto.rno.Count; i++)
            {
                var accountInfoList = (from t in cashdetailpstQuery.Where(w => w.rno == queryFormDto.rno[i])
                                       select new PostingdetailDto
                                       {
                                           ddate = t.ddate,
                                           basecurr = t.basecurr,
                                           postkey = t.postkey,
                                           acctcode = t.acctcode,
                                           baseamt = t.baseamt,
                                           txtcode = t.txtcode,
                                           costcenter = t.costcenter,
                                           lintext = t.lintext,
                                           asinmnt = t.asinmnt,
                                           payeeid = t.payeeid,
                                           rno = t.rno,
                                           formcode = t.formcode,
                                           pstitem = t.pstitem,
                                           companysap = comBaseData.Where(w => w.company == t.company).Distinct().FirstOrDefault().CompanySap,
                                           company = t.company,
                                           expcode = t.expcode,
                                           lctaxbase = t.lctaxbase,
                                           taxbase = t.taxbase,
                                           detailitem = t.detailitem
                                       })
                                     .OrderBy(w => w.detailitem)
                                     .ThenBy(w => w.postkey)
                                     .ThenBy(s => s.ddate)
                                     .ToList();

                for (int j = 0; j < accountInfoList.Count; j++)
                {
                    if (accountInfoList[j].detailitem != itemFlag && preRno == accountInfoList[j].rno)
                    {
                        count += 1;
                    }
                    if (preRno != accountInfoList[j].rno)
                    {
                        count += 1;
                    }
                    preRno = accountInfoList[j].rno;
                    itemFlag = accountInfoList[j].detailitem;
                    var tempDetail = cashdetailQuery.FirstOrDefault(w => w.seq == accountInfoList[j].detailitem && w.rno == accountInfoList[j].rno);
                    string identification = ExpIdBaseData.FirstOrDefault(w => w.acctcode == tempDetail.acctcode && w.bank == tempDetail.bank && w.expcode == tempDetail.expcode && w.companycode == tempDetail.companycode)?.identification;
                    //postkey 40
                    CashCarrydetail cashCarrydetail = new()
                    {
                        CarryNo = sAutoNo,
                        CarryItem = accountInfoList[j].detailitem,
                        seq = count,
                        docdate = System.DateTime.Now,
                        postdate = System.DateTime.Now,
                        companysap = accountInfoList[j].companysap,
                        basecurr = accountInfoList[j].basecurr,
                        rate = 1,
                        DocTyp = "KR",
                        PostKey = accountInfoList[j].postkey,
                        Actamt1 = accountInfoList[j].baseamt,
                        Actamt2 = accountInfoList[j].baseamt,
                        BasLinDate = System.DateTime.Now,
                        linetext = accountInfoList[j].lintext,
                        asinmnt = accountInfoList[j].asinmnt,
                        @ref = accountInfoList[j].rno + "-" + (j + 1),
                        AcctCode = accountInfoList[j].acctcode,
                        ref1 = accountInfoList[j].payeeid,
                        rno = accountInfoList[j].rno,
                        company = accountInfoList[j].company,
                        cuser = userId,
                        cdate = System.DateTime.Now
                    };
                    addCarryDetailList.Add(cashCarrydetail);
                    //postkey 31
                    CashCarrydetail cashCarrydetail2 = (CashCarrydetail)cashCarrydetail.Clone();
                    cashCarrydetail2.PostKey = "31";
                    cashCarrydetail2.AcctCode = "Z800001";
                    cashCarrydetail2.PayTerm = "YTTP";
                    cashCarrydetail2.PayTyp = "T";
                    var postKeyConfig = await _AppConfigRepository.GetPostKeyBySite(accountInfoList[0].company);
                    if (postKeyConfig != null)
                    {
                        var postKeyConfigList = postKeyConfig.ToString().Split(",");
                        cashCarrydetail2.PostKey = postKeyConfigList[0];
                        cashCarrydetail2.AcctCode = postKeyConfigList[1];
                        if (postKeyConfigList.Length > 2)
                        {
                            cashCarrydetail2.SpecGl = postKeyConfigList[2];
                        }
                    }
                    cashCarrydetail2.linetext = accountInfoList[j].lintext + "-" + identification;
                    addCarryDetailList.Add(cashCarrydetail2);
                }
            }
            if (addCarryHeadList.Count > 0 && addCarryDetailList.Count > 0)
            {
                result.data = sAutoNo;
                await _CashCarryheadRepository.InsertManyAsync(addCarryHeadList);
                await _CashCarrydetailRepository.InsertManyAsync(addCarryDetailList);
            }
            else
            {
                result.status = 2;
                result.data = null;
            }
            return result;
        }
        /// <summary>
        /// 入账清单维护（查询）
        /// </summary>
        public async Task<Result<List<GenerateFormDto>>> QueryPageAccountList(Request<GenerateFormParamDto> parameters)
        {
            Result<List<GenerateFormDto>> result = new Result<List<GenerateFormDto>>();
            // 取入帳已入帳或是要手動入帳資料
            List<CashCarryhead> cashCarryHeadList = (await _CashCarryheadRepository.WithDetailsAsync())
                .Where(w => !w.isdeleted)
                .GroupBy(w => w.CarryNo)
                .Select(g => g.FirstOrDefault(w => w.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Posting.ToString() ||
                    w.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString()) ?? g.First())
                .ToList();

            // 获取关联的员工信息
            var employeeInfo = await _EmployeeInfoRepository.WithDetailsAsync();

            // 整理并合并表数据
            var resultQuery = cashCarryHeadList
                .Select(b => new GenerateFormDto
                {
                    carryno = b.CarryNo,
                    postdate = b.PostDate,
                    acctant = b.Acctant
                })
                .Distinct()
                .OrderByDescending(w => w.postdate)
                .ToList();

            // 會計名稱合併
            foreach (var item in resultQuery)
            {
                var acctantNames = cashCarryHeadList
                    .Where(w => w.CarryNo == item.carryno)
                    .Select(s => $"{s.Acctant}/{employeeInfo.FirstOrDefault(e => e.emplid == s.Acctant)?.name}/{employeeInfo.FirstOrDefault(e => e.emplid == s.Acctant)?.name_a}")
                    .ToList();
                // 排除重複的會計名稱
                acctantNames = acctantNames.Distinct().ToList();
                item.acctantanme = string.Join("; ", acctantNames);
            }

            // 数据筛选
            result.data = resultQuery
            .WhereIf(!string.IsNullOrEmpty(parameters.data.carryno), w => w.carryno == parameters.data.carryno)
            .WhereIf(!string.IsNullOrEmpty(parameters.data.acctant), w => w.acctant == parameters.data.acctant)
            .WhereIf(parameters.data.startpostdate.HasValue, w => w.postdate >= parameters.data.startpostdate.Value.ToLocalTime().Date)
            .WhereIf(parameters.data.endpostdate.HasValue, w => w.postdate <= parameters.data.endpostdate.Value.ToLocalTime().Date)
            .Where(w => parameters.data.companyList.Contains(w.company))
            .ToList();

            // 分页
            int pageIndex = parameters.pageIndex > 0 ? parameters.pageIndex : 1;
            int pageSize = parameters.pageSize > 0 ? parameters.pageSize : 10;

            result.total = result.data.Count;
            result.data = result.data.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            return result;
        }

        /// <summary>
        /// 批量删除入账清单
        /// </summary>
        public async Task<Result<string>> BatchDeleteAccountlist(List<string> carryno)
        {
            Result<string> result = new Result<string>();
            foreach (var item in carryno)
            {
                List<CashCarryhead> cashCarryheads = await _CashCarryheadRepository.GetListByCarryNo(item);
                List<CashCarrydetail> cashCarrydetails = await _CashCarrydetailRepository.GetListByCarryNo(item);
                if (cashCarryheads.Count > 0 && cashCarrydetails.Count > 0)
                {
                    await _CashCarryheadRepository.DeleteManyAsync(cashCarryheads);
                    await _CashCarrydetailRepository.DeleteManyAsync(cashCarrydetails);
                    result.message += item + ", " + L["DeleteSuccess"];
                }
                else
                {
                    result.status = 2;
                    result.message = L["CarrynoNotFound"] + "：" + item;
                    return result;
                }
            }
            return result;
        }
        /// <summary>
        /// 下载入账清单
        /// </summary>
        public async Task<byte[]> DownloadAccountList([FromBody] Request<QueryPaymentDto> request, string userId, string allPage)
        {
            byte[] buffer = null;
            if (allPage == "Y") { 
                    request.pageIndex = 1;
                    request.pageSize = int.MaxValue;
            }
            Result<List<CashCarryDto>> result = await HeadReportAll(request,  userId);

            var rnoList = result.data.Select(q => q.Rno).Distinct().ToList();

            // 查询所有相关 cashcarryhead，构建字典 (rno, reference) => basecurr
            var headList = (await _CashCarryheadRepository.WithDetailsAsync())
                .Where(h => rnoList.Contains(h.Rno))
                .ToList();
            var headBaseCurrMap = headList
                .GroupBy(h => new { h.Rno, h.Reference })
                .ToDictionary(g => g.Key, g => g.FirstOrDefault()?.BaseCurr);

            IList<CashCarrydetail> cashCarrydetails = (await _CashCarrydetailRepository.WithDetailsAsync())
                                                     .Where(w => rnoList.Contains(w.rno))
                                                     .OrderBy(w => w.rno)
                                                     .ThenBy(w => w.@ref)
                                                     .ThenBy(w => w.CarryItem)
                                                     .ThenBy(w => w.PostKey)
                                                     .ThenBy(w => w.AcctCode)
                                                     .AsNoTracking()
                                                     .ToList();

            // reference 相同的 seq 相同，reference 变化时 seq+1
            int seq = 0;
            string lastRef = null;
            foreach (var detail in cashCarrydetails.OrderBy(x => x.@ref).ThenBy(x => x.CarryItem).ThenBy(x => x.PostKey).ThenBy(x => x.AcctCode))
            {
                if (lastRef == null || detail.@ref != lastRef)
                {
                    seq++;
                    lastRef = detail.@ref;
                }
                detail.seq = seq;
            }

            // 用 cashcarryhead 的 basecurr 覆盖 cashCarrydetails 的 basecurr
            foreach (var detail in cashCarrydetails)
            {
                var key = new { Rno = detail.rno, Reference = detail.@ref };
                if (headBaseCurrMap.ContainsKey(key) && !string.IsNullOrEmpty(headBaseCurrMap[key]))
                {
                    detail.basecurr = headBaseCurrMap[key];
                }
            }

            IList<CarryDetailReportDto> carryDetailReportDtos = _objectMapper.Map<IList<CashCarrydetail>, IList<CarryDetailReportDto>>(cashCarrydetails);
            IList<SACarryDetailReportDto> saCarryDetailReportDtos = _objectMapper.Map<IList<CashCarrydetail>, IList<SACarryDetailReportDto>>(cashCarrydetails);
            IList<CashCarryHeadDto> carryHeadReportDtos = result.data
                .Select(x => new CashCarryHeadDto {
                    Rno = x.Rno,
                    formname = x.formname,
                    scenarioTypeName = x.scenarioTypeName,
                    cuser = x.cuser,
                    cname = x.cname,
                    SysNo = x.SysNo,
                    Reference = x.Reference,
                    DocNo = x.DocNo,
                    PostStatus = x.PostStatus,
                    Acctant = x.Acctant,
                    signtime = x.signtime,
                    CompanyCode = x.CompanyCode,
                    Bank = x.Bank,
                    Actamt = (decimal)x.Actamt,
                    BaseCurr = x.BaseCurr,
                    Rate = (decimal)x.Rate,
                }).ToList();
            // Define header columns for head data (CashCarryhead)
            string headHeaderColumns = "Request No, Form Type, Reimbursement Scene, Applicant ID, Applicant Name, Payment list batch number, Reference, Docno, Status, Account entry, Sign Date, Company, Bank, Actual Amount, Base Currency, Exchange Rate";
            int[] headNumericColumns = { 13, 15 }; // Actual Amount, Exchange Rate

            if (carryDetailReportDtos.Any(w => w.postkey == "31"))
            {
                // AP excel表头
                string APheaderColumns = @"Sequence No, Document date, Posting Date, Company Code, Currency key, Exchange Rate, Reference, Document Header Text, Document Type, Posting Key, AccountNumber (GL/ customer/ vendor), Special G/L Indicator, Amount In Document Currency (include tax amount), Amount In Local Currency (include tax amount), Payment Term, Payment Method, Base line date, Tax code, Tax Base Amount, LC Tax Base Amount, Withholding tax type, Withholding tax code, Withholding tax base amount, Withholding tax amount, Cost Center, Order, Line Text, Assignment number, Profit Center, Partner Profit Center, Customer Code (ie. Bill-to Party), Plant, Business Type, End customer, Material Division, Sales Division, Reference 1, Reference 2, Reference 3, UnifyCode, Certificate";
                int[] APnumbericColumns = { 5, 12, 13, 18, 19, 22, 23 };
                int[] CommaColumns = null;
                if (carryDetailReportDtos.All(w => w.@ref.StartsWith("XZ")))
                {
                    CommaColumns = new int[] { 12, 13 };
                }

                // Create multi-sheet Excel with head and detail data
                MemoryStream ms = NPOIHelper.RenderToExcelMultiSheet<CashCarryHeadDto, CarryDetailReportDto>(
                    carryHeadReportDtos, headHeaderColumns, "head", headNumericColumns, null, null, null,
                    carryDetailReportDtos, APheaderColumns, "detail", APnumbericColumns, null, null, CommaColumns);
                ms.Seek(0, SeekOrigin.Begin);
                buffer = ms.ToArray();
            }
            else
            {
                foreach (var item in saCarryDetailReportDtos)
                {
                    item.doctyp = "SA";
                }
                string SAheaderColumns = @"*Sequence No., Company Code, Document date, Posting Date, Document Type, Currency key, Exchange Rate Direct Quotation, Reference, Document Header Text, Posting Key, Account, Amount in document currency, Amount in document currency, Cost Center, Profit Center, Assignment number, Tax Code, ItemText, Order Number, Customer Group/Code, Plant, Business Type, Reference 1, Reference 2, Reference 3, Excel Line Item No., Trading Partner (at header level), Partner Profit Center";
                int[] SAnumbericColumns = { 6 };

                // Create multi-sheet Excel with head and SA detail data
                MemoryStream ms = NPOIHelper.RenderToExcelMultiSheet<CashCarryHeadDto, SACarryDetailReportDto>(
                    carryHeadReportDtos, headHeaderColumns, "CashCayyHead", headNumericColumns, null, null, null,
                    saCarryDetailReportDtos, SAheaderColumns, "CashCarryDetail", SAnumbericColumns, null, null, null);
                ms.Seek(0, SeekOrigin.Begin);
                buffer = ms.ToArray();
            }
            return buffer;
        }
        public async Task<byte[]> DownloadAccountListold(List<string> rnoList)
        {
            byte[] buffer = null;
            IList<CashCarrydetail> cashCarrydetails = (await _CashCarrydetailRepository.WithDetailsAsync())
                                                     .Where(w => rnoList.Contains(w.rno))
                                                     .OrderBy(w => w.seq)
                                                     .ThenBy(w => w.CarryItem)
                                                     .ThenBy(w => w.PostKey)
                                                     .ThenBy(w => w.AcctCode)
                                                     .AsNoTracking()
                                                     .ToList();
            string uCompany = await (await _AppConfigRepository.WithDetailsAsync()).Where(i => i.key == "Account_EXCH_TO_USD").Select(i => i.value).AsNoTracking().FirstOrDefaultAsync();
            string iCompany = await (await _AppConfigRepository.WithDetailsAsync()).Where(i => i.key == "Account_Curr_To_Integer").Select(i => i.value).AsNoTracking().FirstOrDefaultAsync();
            foreach (var item in cashCarrydetails)
            {
                if (item.AcctCode != "Z800003" && (item.company == "WZS" || item.company == "WTZS"))
                {
                    item.ref1 = string.Empty;
                }
                if (item.PostKey == "40" || item.PostKey == "50")
                {
                    item.ref1 = string.Empty;
                }
                if (!string.IsNullOrEmpty(uCompany) && uCompany.Split(",").Contains(item.company))
                {
                    if (item.basecurr == "USD")
                    {
                        item.rate = 1;
                    }
                    else
                    {
                        item.rate = await _CurrencyDomainService.queryRate2(item.basecurr, "USD");
                    }
                    item.Actamt2 = Math.Round(item.Actamt2 * item.rate, 2, MidpointRounding.AwayFromZero);
                }
                if (!string.IsNullOrEmpty(iCompany) && iCompany.Split(",").Contains(item.company))
                {
                    item.Actamt1 = Math.Round(item.Actamt1, 0, MidpointRounding.AwayFromZero);
                }
            }
            IList<CarryDetailReportDto> carryDetailReportDtos = _objectMapper.Map<IList<CashCarrydetail>, IList<CarryDetailReportDto>>(cashCarrydetails);
            IList<SACarryDetailReportDto> saCarryDetailReportDtos = _objectMapper.Map<IList<CashCarrydetail>, IList<SACarryDetailReportDto>>(cashCarrydetails);
            if (carryDetailReportDtos.Any(w => w.postkey == "31"))
            {
                //excel表头
                string APheaderColumns = @"Sequence No, Document date, Posting Date, Company Code, Currency key, Exchange Rate, Reference, Document Header Text, Document Type, Posting Key, AccountNumber (GL/ customer/ vendor), Special G/L Indicator, Amount In Document Currency (include tax amount), Amount In Local Currency (include tax amount), Payment Term, Payment Method, Base line date, Tax code, Tax Base Amount, LC Tax Base Amount, Withholding tax type, Withholding tax code, Withholding tax base amount, Withholding tax amount, Cost Center, Order, Line Text, Assignment number, Profit Center, Partner Profit Center, Customer Code (ie. Bill-to Party), Plant, Business Type, End customer, Material Division, Sales Division, Reference 1, Reference 2, Reference 3, UnifyCode, Certificate";
                int[] APnumbericColumns = { 5, 12, 13, 18, 19, 22, 23 };
                int[] CommaColumns = null;
                if (carryDetailReportDtos.All(w => w.@ref.StartsWith("XZ")))
                {
                    CommaColumns = new int[] { 12, 13 };
                }
                MemoryStream ms = NPOIHelper.RenderToExcel<CarryDetailReportDto>(carryDetailReportDtos, APheaderColumns, APnumbericColumns, null, null, CommaColumns);
                ms.Seek(0, SeekOrigin.Begin);
                buffer = ms.ToArray();
            }
            else
            {
                foreach (var item in saCarryDetailReportDtos)
                {
                    item.doctyp = "SA";
                }
                string SAheaderColumns = @"*Sequence No., Company Code, Document date, Posting Date, Document Type, Currency key, Exchange Rate Direct Quotation, Reference, Document Header Text, Posting Key, Account, Amount in document currency, Amount in document currency, Cost Center, Profit Center, Assignment number, Tax Code, ItemText, Order Number, Customer Group/Code, Plant, Business Type, Reference 1, Reference 2, Reference 3, Excel Line Item No., Trading Partner (at header level), Partner Profit Center";
                int[] SAnumbericColumns = { 6 };
                MemoryStream ms = NPOIHelper.RenderToExcel<SACarryDetailReportDto>(saCarryDetailReportDtos, SAheaderColumns, SAnumbericColumns, null, null);
                ms.Seek(0, SeekOrigin.Begin);
                buffer = ms.ToArray();
            }
            return buffer;
        }

        //獲取入賬清單Excel數據
        public async Task<Result<ExcelDto<CarryDetailDto>>> GetCarryDetailExcelData(string carryno)
        {
            Result<ExcelDto<CarryDetailDto>> result = new Result<ExcelDto<CarryDetailDto>>();
            ExcelDto<CarryDetailDto> excelData = new ExcelDto<CarryDetailDto>();
            List<CashCarrydetail> cashCarrydetails = (await _CashCarrydetailRepository.WithDetailsAsync())
                                                     .Where(w => w.CarryNo == carryno)
                                                     .OrderBy(w => w.seq)
                                                     .ThenBy(w => w.@ref)
                                                     .ThenBy(w => w.PostKey)
                                                     .ToList();
            List<CarryDetailDto> carryDetailDtos = _objectMapper.Map<List<CashCarrydetail>, List<CarryDetailDto>>(cashCarrydetails);
            string[] header = new string[]
            {
                L["CarryDetail-SequenceNo"],
                L["CarryDetail-Documentdate"],
                L["CarryDetail-PostingDate"],
                L["CarryDetail-CompanyCode"],
                L["CarryDetail-Currencykey"],
                L["CarryDetail-ExchangeRate"],
                L["CarryDetail-Reference"],
                L["CarryDetail-DocHeaderTxt"],
                L["CarryDetail-DocumentType"],
                L["CarryDetail-PostingKey"],
                L["CarryDetail-AccountNumber"],
                L["CarryDetail-Special G/L Indicator"],
                L["CarryDetail-AmtInDocCurr"],
                L["CarryDetail-AmtInLocalCurr"],
                L["CarryDetail-PaymentTerm"],
                L["CarryDetail-PaymentMethod"],
                L["CarryDetail-BaseLineDate"],
                L["CarryDetail-Taxcode"],
                L["CarryDetail-TaxBaseAm"],
                L["CarryDetail-LCTaxBaseAmt"],
                L["CarryDetail-WithholdingTaxType"],
                L["CarryDetail-WithholdingTaxCode"],
                L["CarryDetail-WithholdingTaxBaseAmt"],
                L["CarryDetail-WithholdingTaxAmount"],
                L["CarryDetail-CostCenter"],
                L["CarryDetail-Order"],
                L["CarryDetail-LineText"],
                L["CarryDetail-AssignmentNumber"],
                L["CarryDetail-ProfitCenter"],
                L["CarryDetail-PartnerProfitCenter"],
                L["CarryDetail-CustomerCode"],
                L["CarryDetail-Plant"],
                L["CarryDetail-BusinessType"],
                L["CarryDetail-EndCustomer"],
                L["CarryDetail-MaterialDivision"],
                L["CarryDetail-SalesDivision"],
                L["CarryDetail-Reference1"],
                L["CarryDetail-Reference2"],
                L["CarryDetail-Reference3"]
            };
            excelData.header = header;
            excelData.body = carryDetailDtos;
            result.data = excelData;
            return result;
        }
        /// <summary>
        /// 入账信息生成
        /// </summary>
        public async Task<Result<string>> SaveAccountInfo(string rno, string userId)
        {
            Result<string> result = new Result<string>();
            // 是否有初簽紀錄(去重)
            var checkpst = (await _CashDetailPstRepository.WithDetailsAsync()).Where(w => w.rno == rno).ToList();
            if (checkpst.Count > 0)
            {
                result.status = 2;
                result.message = L["AccountInfoSaveFail"] + "," + L["AccountInfoExist"];
                return result;
            }
            //1.查询信息
            // 主表
            var cashheads = await _CashHeadRepository.ReadCashHeadsByNo(rno);
            // 明細
            var cashdetails = await _CashDetailRepository.ReadCashDetailsByNo(rno);
            // 發票明細
            var invoicelist = await _InvoiceRepository.ReadDetailsByNo(rno);
            // 預支金沖帳
            var advanceInfoList = (await _CashAmountRepository.WithDetailsAsync()).Where(w => cashdetails.Select(s => s.advancerno).Contains(w.rno)).ToList();
            var advanceDetails = (await _CashDetailRepository.WithDetailsAsync()).Where(w => cashdetails.Select(s => s.advancerno).Contains(w.rno)).ToList();
            var advanceHeads = (await _CashHeadRepository.WithDetailsAsync()).Where(w => cashdetails.Select(s => s.advancerno).Contains(w.rno)).ToList();
            // 是否有主表或明細資料(去重)
            if (cashdetails.Count <= 0 || cashheads == null)
            {
                result.message = L["RnoHaveNoData"];
                result.status = 2;
                return result;
            }
            // 表單型態
            string formcode = cashheads.formcode;
            string company = cashheads.company;
            // 本位幣
            string baseCurr = cashdetails.Select(w => w.basecurr).FirstOrDefault();
            var bdexpQuery = (await _BDExpRepository.WithDetailsAsync()).Where(w => w.company == company).AsNoTracking().ToList();
            string starwith = await _CompanyRepository.GetStarwith(company);
            var comtaxcode = await _ComtaxcodeRepository.GetComtaxcode(company);
            //申请人
            string cuser = cashheads.cuser;
            var cuserInfo = await (await _EmployeeInfoRepository.WithDetailsAsync()).Where(s => s.emplid == cuser).Select(w => new { w.deptid, w.company }).AsNoTracking().FirstOrDefaultAsync();
            if (cuserInfo == null)
                cuserInfo = await (await _EmployeeInfoRepository.WithDetailsAsync()).Where(s => s.emplid == cuser.ToUpper()).Select(w => new { w.deptid, w.company }).AsNoTracking().FirstOrDefaultAsync();
            //申請人所在部門的挂账部门
            string costDeptid = await _EmpOrgRepository.GetCostDeptid(cuserInfo.deptid, cuserInfo.company);
            //費用類型
            int category = 1;
            if (formcode == "CASH_3")
            {
                category = 2;
            }
            var bdexpListInfo = bdexpQuery.Where(w => cashdetails.Select(s => s.expcode).Contains(w.expcode) && w.category == category).ToList();
            List<AccountInfoDto> strposting = new List<AccountInfoDto>();
            if (formcode != "CASH_3")
            {
                //2023.3.21 cashdetail有多少条明细就拆分多少条入账信息，不再进行分组
                var tempStrposting = (from t in cashdetails
                                      select new
                                      {
                                          rno = t.rno,
                                          acctcode = t.acctcode,
                                          deptid = t.deptid,
                                          expcode = t.expcode,
                                          baseamt = t.amount,//t.amount(扣除个人承担税金的金额)
                                          payeeid = !String.IsNullOrEmpty(t.payeeid) ? t.payeeid : cashheads.payeeId,
                                          rdate = t.rdate,
                                          company = t.company,
                                          seq = t.seq,
                                          expname = t.expname,
                                          lctaxbase = 0,
                                          taxexpense = t.taxexpense//会计填的可抵扣税额
                                      }).ToList();
                foreach (var item in tempStrposting)
                {
                    decimal? taxAmount = 0;
                    var bdexp = bdexpListInfo.Where(w => w.expcode == item.expcode && w.company == item.company).FirstOrDefault();
                    //取出detail的该条item当中的所有发票
                    var invoices = invoicelist.Where(w => w.seq == item.seq).ToList();
                    //若有允許稅金抵扣
                    if (bdexp != null && bdexp.isdeduction == "Y" && !String.IsNullOrEmpty(bdexp.invoicecategory))
                    {
                        //找出明細對應發票
                        var invcategory = ChineseConverter.Convert(bdexp.invoicecategory, ChineseConversionDirection.TraditionalToSimplified)
                        .Split(";")
                        .Select(s => Regex.Replace(s, "[()]", ""))
                        .Select(s => Regex.Replace(s, "[（）]", ""))
                        .ToList();
                        //累加可抵稅金
                        foreach (var inv in invoices)
                        {
                            if (inv.invoiceid != null && !String.IsNullOrEmpty(inv.invtype) && invcategory.Contains(ChineseConverter.Convert(Regex.Replace(inv.invtype, "[()]", ""), ChineseConversionDirection.TraditionalToSimplified)))
                            {
                                taxAmount += item.taxexpense.HasValue ? Convert.ToDecimal(item.taxexpense) : inv.taxamount;
                            }
                        }
                    }
                    AccountInfoDto accountInfoDto = new();
                    accountInfoDto.deptid = item.deptid;
                    accountInfoDto.postkey = "40";
                    accountInfoDto.acctcode = item.acctcode;
                    accountInfoDto.baseamt = item.baseamt;
                    accountInfoDto.txtcode = "M0";
                    accountInfoDto.costcenter = item.deptid;
                    accountInfoDto.asinmnt = "";
                    accountInfoDto.payeeid = item.payeeid;
                    accountInfoDto.invoice = "";
                    accountInfoDto.taxbase = 0;//存发票的不含税金额
                    accountInfoDto.lctaxbase = taxAmount;
                    accountInfoDto.rdate = item.rdate;
                    accountInfoDto.unifycode = "";
                    accountInfoDto.certificate = "";
                    accountInfoDto.item = item.seq;//cashdetailpst的detailitem来自这里
                    accountInfoDto.ref1 = "";
                    accountInfoDto.expcode = item.expcode;
                    accountInfoDto.lintext = GetSummary(cashdetails, cashheads, rno, item.acctcode, item.payeeid, item.deptid, item.seq).Result;
                    strposting.Add(accountInfoDto);
                }
                if (strposting.Count > 0)
                {
                    for (int i = 0; i < strposting.Count; i++)
                    {
                        if (strposting[i].costcenter != string.Empty)
                        {
                            if (formcode == "CASH_1")
                            {
                                // 解析JSON 每一個部門
                                List<departCost> res = new List<departCost>();
                                if (!string.IsNullOrEmpty(strposting[i].deptid))
                                {
                                    int index1 = strposting[i].deptid.IndexOf("[");
                                    int arr = strposting[i].deptid.IndexOf("]") + 1 - strposting[i].deptid.IndexOf("[");
                                    res = JsonConvert.DeserializeObject<List<departCost>>(strposting[i].deptid.Substring(index1, arr));
                                }
                                //每個部門對應公司
                                for (int j = 0; j < res.Count; j++)
                                {
                                    //查出deptid当中的部门公司别
                                    string companycode = await _EmpOrgRepository.GetCompanyCodeByDeptid(res[j].deptId);
                                    string deptCompany = (await _CompanyRepository.WithDetailsAsync()).Where(w => w.CompanyCategory == companycode).AsNoTracking().FirstOrDefault()?.company;
                                    //detail當中的部門與head的公司別不一致的話，costcenter取申請人所在的掛賬部門（加縮寫）
                                    if (company != deptCompany)
                                    {
                                        res[j].deptId = starwith + costDeptid;
                                    }
                                    else
                                    {
                                        string deptStarwith = await _CompanyRepository.GetStarwith(deptCompany);
                                        res[j].deptId = deptStarwith + res[j].deptId;
                                    }
                                }
                                strposting[i].costcenter = JsonConvert.SerializeObject(res);
                            }
                            else
                            {
                                string companycode = await _EmpOrgRepository.GetCompanyCodeByDeptid(strposting[i].deptid);
                                string deptCompany = (await _CompanyRepository.WithDetailsAsync()).Where(w => w.CompanyCategory == companycode).AsNoTracking().FirstOrDefault()?.company;
                                string deptStarwith = await _CompanyRepository.GetStarwith(deptCompany);
                                //detail當中的部門與head的公司別不一致的話，costcenter取申請人所在的掛賬部門（加縮寫）
                                if (company != deptCompany)
                                {
                                    strposting[i].costcenter = starwith + strposting[i].costcenter;
                                }
                                else
                                {
                                    strposting[i].costcenter = deptStarwith + strposting[i].costcenter;
                                }
                            }
                        }
                        if (comtaxcode.Count > 0)
                        {
                            strposting[i].txtcode = comtaxcode[0].taxcode;
                        }
                    }
                }
            }
            else
            {
                var tempAccountInfo = (from t in cashdetails
                                       select new
                                       {
                                           rno = t.rno,
                                           postkey = "40",
                                           acctcode = t.acctcode,
                                           baseamt = t.baseamt,
                                           txtcode = "",
                                           costcenter = "",
                                           asinmnt = cashheads.deptid + cashheads.cname + cashheads.rno.Substring(3, 4),
                                           expname = t.expname,
                                           payeeid = t.payeeid == null ? cashheads.payeeId : t.payeeid,
                                           invoice = "",
                                           taxbase = "0",
                                           lctaxbase = "0",
                                           rdate = t.rdate,
                                           unifycode = "",
                                           certificate = "",
                                           item = t.seq,
                                           ref1 = "",
                                           expcode = t.expcode,
                                           deptid = t.deptid,
                                           seq = t.seq,
                                           company = t.company,
                                           taxepense = t.taxexpense
                                       }).ToList();
                foreach (var item in tempAccountInfo)
                {
                    decimal? taxAmount = 0;
                    var bdexp = bdexpListInfo.Where(w => w.expcode == item.expcode && w.expname == item.expname && w.company == item.company).FirstOrDefault();
                    //取出detail的该条item当中的所有发票
                    var invoices = invoicelist.Where(w => w.seq == item.seq).ToList();
                    //若有允許稅金抵扣
                    if (bdexp != null && bdexp.isdeduction == "Y" && !string.IsNullOrEmpty(bdexp.invoicecategory))
                    {
                        //找出明細對應發票
                        var invcategory = ChineseConverter.Convert(bdexp.invoicecategory, ChineseConversionDirection.TraditionalToSimplified)
                        .Split(";")
                        .Select(s => Regex.Replace(s, "[()]", ""))
                        .Select(s => Regex.Replace(s, "[（）]", ""))
                        .ToList();
                        //累加可抵稅金
                        foreach (var inv in invoices)
                        {
                            if (inv.invoiceid != null && !string.IsNullOrEmpty(inv.invtype) &&
                                invcategory.Contains(ChineseConverter.Convert(Regex.Replace(inv.invtype, "[（）]", ""), ChineseConversionDirection.TraditionalToSimplified)))
                            {
                                taxAmount += item.taxepense.HasValue ? Convert.ToDecimal(item.taxepense) : inv.taxamount;
                            }
                        }
                    }
                    AccountInfoDto accountInfoDto = new();
                    accountInfoDto.deptid = item.deptid;
                    accountInfoDto.postkey = item.postkey;
                    accountInfoDto.acctcode = item.acctcode;
                    accountInfoDto.baseamt = item.baseamt;
                    accountInfoDto.txtcode = item.txtcode;
                    accountInfoDto.costcenter = item.costcenter;
                    accountInfoDto.asinmnt = item.asinmnt;
                    accountInfoDto.expname = item.expname;
                    accountInfoDto.expcode = item.expcode;
                    accountInfoDto.payeeid = item.payeeid;
                    accountInfoDto.invoice = "";
                    accountInfoDto.taxbase = 0;
                    accountInfoDto.lctaxbase = taxAmount;
                    accountInfoDto.rdate = item.rdate;
                    accountInfoDto.unifycode = item.unifycode;
                    accountInfoDto.certificate = item.certificate;
                    accountInfoDto.item = item.seq;
                    accountInfoDto.ref1 = "";
                    accountInfoDto.lintext = GetSummary(cashdetails, cashheads, rno, item.acctcode, item.payeeid, item.deptid, item.seq).Result;
                    strposting.Add(accountInfoDto);
                }
                if (strposting.Count > 0)
                {
                    for (int i = 0; i < strposting.Count; i++)
                    {
                        // 預支金補部門縮寫（部門只有一個）
                        if (strposting[i].costcenter != string.Empty)
                        {
                            string companycode = await _EmpOrgRepository.GetCompanyCodeByDeptid(strposting[i].deptid);
                            string deptCompany = (await _CompanyRepository.WithDetailsAsync()).Where(w => w.CompanyCategory == companycode).AsNoTracking().FirstOrDefault()?.company;
                            string deptStarwith = await _CompanyRepository.GetStarwith(deptCompany);
                            strposting[i].costcenter = deptStarwith + strposting[i].costcenter;
                        }
                        if (comtaxcode.Count > 0)
                        {
                            strposting[i].txtcode = comtaxcode[0].taxcode;
                        }
                    }
                }
            }
            //是否有预支金
            if (cashheads.amount.ToString() != string.Empty && cashheads.amount != 0)
            {
                //如果选择了预支金作报销
                var advanceDetailItems = cashdetails.Where(w => !String.IsNullOrEmpty(w.advancerno)).ToList();
                foreach (var item in advanceDetailItems)
                {
                    var advanceAmountInfo = advanceInfoList.Where(w => w.rno == item.advancerno).ToList();//预支金cashamount的数据
                    var advanceHead = advanceHeads.Where(w => w.rno == item.advancerno).ToList();//预支金cashhead的数据
                    var advanceDetail = advanceDetails.Where(w => w.rno == item.advancerno).ToList();//预支金cashdetail的数据
                    if (advanceAmountInfo.Count > 0 && advanceHead.Count > 0 && advanceDetail.Count > 0)
                    {
                        AccountInfoDto accountInfoDto = new AccountInfoDto();
                        accountInfoDto.psitem = Convert.ToInt32(strposting.Count.ToString() + 1);
                        accountInfoDto.postkey = "50";
                        accountInfoDto.acctcode = "15039000";
                        accountInfoDto.baseamt = cashheads.amount;
                        accountInfoDto.txtcode = string.Empty;
                        accountInfoDto.costcenter = string.Empty;
                        accountInfoDto.lintext = GetSummary(advanceDetails, advanceHead.FirstOrDefault(), item.advancerno, advanceDetail.FirstOrDefault().acctcode, advanceHead.FirstOrDefault().payeeId, advanceHead.FirstOrDefault().deptid, advanceDetail.FirstOrDefault().seq).Result;
                        accountInfoDto.asinmnt = advanceHead.FirstOrDefault().deptid + "/" + advanceHead.FirstOrDefault().cuser;//取预支金的申请人/工号
                        accountInfoDto.payeeid = strposting[0].payeeid;
                        accountInfoDto.item = strposting[0].item;
                        strposting.Add(accountInfoDto);
                    }
                }
            }
            for (int i = 0; i < strposting.Count; i++)
            {
                if (!string.IsNullOrEmpty(strposting[i].acctcode))
                {
                    int acctcode = Convert.ToInt32(strposting[i].acctcode.ToString());
                    if (acctcode < 71100000 || acctcode == 71100000)
                    {
                        strposting[i].txtcode = string.Empty;
                    }
                }
            }
            //分錄序號
            for (int i = 0; i < strposting.Count; i++)
            {
                strposting[i].psitem = Convert.ToInt32(i.ToString());
            }
            //2.赋值插入数据库
            if (strposting.Count > 0)
            {
                List<CashDetailPst> cashDetailPsts = new List<CashDetailPst>();
                CashDetailPst invTaxDetailPst = new CashDetailPst();
                //有可抵扣稅金
                if (bdexpListInfo.Where(w => w.isdeduction == "Y").ToList().Count > 0)
                {
                    List<string> taxCodeList = new List<string>();//存放taxcode
                    //發票明細
                    var invListInfo = (await _InvoiceRepository.GetByNo(rno)).Where(w => !String.IsNullOrEmpty(w.invtype)).ToList();
                    var taxCodeInfo = (await _BDTaxRateRepository.WithDetailsAsync()).AsNoTracking().ToList();
                    //總金額(未含稅)
                    decimal unTaxAmount = 0;
                    //稅額總和
                    decimal taxAmount = 0;
                    //可抵扣稅金
                    decimal detailTaxAmount = 0;
                    List<string> invoiceNums = new();
                    DateTime? invdate = null;
                    foreach (var detailitem in cashdetails)
                    {
                        //检查费用情景是否税金抵扣
                        var bdexp = bdexpListInfo.Where(w => w.expcode == detailitem.expcode && w.expname == detailitem.expname && w.company == detailitem.company).FirstOrDefault();
                        if (bdexp != null && bdexp.isdeduction == "Y" && !String.IsNullOrEmpty(bdexp.invoicecategory))
                        {
                            var invcategory = ChineseConverter.Convert(bdexp.invoicecategory, ChineseConversionDirection.TraditionalToSimplified)
                            .Split(";")
                            .Select(s => Regex.Replace(s, "[()]", ""))
                            .Select(s => Regex.Replace(s, "[（）]", ""))
                            .ToList();
                            //取出detail的该条item当中的所有符合该报销情景的发票类型的所有发票
                            var invoices = invListInfo.Where(w => w.seq == detailitem.seq)
                            .Where(w =>
                                invcategory.Contains(ChineseConverter.Convert(Regex.Replace(w.invtype, "[()]", ""), ChineseConversionDirection.TraditionalToSimplified)) ||
                                invcategory.Contains(ChineseConverter.Convert(Regex.Replace(w.invtype, "[（）]", ""), ChineseConversionDirection.TraditionalToSimplified))
                            ).ToList();
                            if (invoices.Count > 0)
                            {
                                invdate = invoices.Where(w => w.invdate.HasValue)?.FirstOrDefault()?.invdate;
                                invoiceNums.AddRange(invoices.Select(w => w.invno));
                                if (detailitem.taxexpense != null)
                                {
                                    detailTaxAmount += Convert.ToDecimal(detailitem.taxexpense);
                                }
                                else
                                {
                                    taxAmount += invoices.Sum(w => w.taxamount) ?? 0;
                                }
                                unTaxAmount += invoices.Sum(w => w.amount) ?? 0;
                                foreach (var inv in invoices)
                                {
                                    //有資料且金額、稅金都有
                                    if (inv.amount > 0 && inv.taxamount > 0 && taxCodeList.Count == 0)
                                    {
                                        decimal taxRate = Math.Round(Convert.ToDecimal(inv.taxamount) / Convert.ToDecimal(inv.amount), 2, MidpointRounding.AwayFromZero);
                                        string sapcode = taxCodeInfo.Where(w => w.taxrate == taxRate).FirstOrDefault()?.sapcode;
                                        taxCodeList.Add(sapcode);
                                    }
                                }
                            }
                        }
                    }
                    //若有資料補稅金分錄
                    if (invoiceNums.Count > 0)
                    {
                        invTaxDetailPst.ddate = invdate.HasValue ? invdate : System.DateTime.Now;
                        invTaxDetailPst.asinmnt = String.Empty;
                        invTaxDetailPst.postkey = "40";
                        invTaxDetailPst.acctcode = "15033100";
                        invTaxDetailPst.basecurr = baseCurr;
                        invTaxDetailPst.company = company;
                        invTaxDetailPst.lctaxbase = taxAmount + detailTaxAmount;
                        invTaxDetailPst.txtcode = taxCodeList.FirstOrDefault();
                        invTaxDetailPst.taxbase = unTaxAmount;
                        invTaxDetailPst.costcenter = String.Empty;
                        invTaxDetailPst.formcode = formcode;
                        invTaxDetailPst.rno = rno;
                        invTaxDetailPst.detailitem = 1;
                        invTaxDetailPst.ref1 = "";
                        invTaxDetailPst.payeeid = "";
                        invTaxDetailPst.cdate = System.DateTime.Now;
                        invTaxDetailPst.cuser = userId;
                        invTaxDetailPst.lintext = "零用金税金" + string.Join(";", invoiceNums);
                        cashDetailPsts.Add(invTaxDetailPst);
                    }
                }
                //每筆入帳明細轉DB物件
                for (int i = 0; i < strposting.Count; i++)
                {
                    string assignment = cashdetails.Where(w => w.company == company && w.expcode == strposting[i].expcode).FirstOrDefault()?.assignment;
                    //會計維護的assignment
                    string bdexpAsinmnt = bdexpQuery.Where(w => w.company == company && w.expcode == strposting[i].expcode && w.category == category).FirstOrDefault()?.assignment;
                    //會計維護的costcenter
                    string bdexpCostcenter = bdexpQuery.Where(w => w.company == company && w.expcode == strposting[i].expcode && w.category == category).FirstOrDefault()?.costcenter;
                    //如果为一般费用报销，
                    if (formcode == "CASH_1")
                    {
                        List<departCost> res = new();
                        if (!string.IsNullOrEmpty(strposting[i].costcenter))
                        {
                            int index1 = strposting[i].costcenter.IndexOf("[");
                            int arr = strposting[i].costcenter.IndexOf("]") + 1 - strposting[i].costcenter.IndexOf("[");
                            res = JsonConvert.DeserializeObject<List<departCost>>(strposting[i].costcenter.Substring(index1, arr));
                            for (int j = 0; j < res.Count; j++)
                            {
                                CashDetailPst cashDetailPst = new CashDetailPst();
                                cashDetailPst.formcode = formcode;
                                cashDetailPst.rno = rno;
                                cashDetailPst.pstitem = i;
                                cashDetailPst.postkey = strposting[i].postkey;
                                cashDetailPst.basecurr = baseCurr;
                                cashDetailPst.baseamt = Convert.ToDecimal(strposting[i].baseamt * res[j].percent) / 100;
                                cashDetailPst.postkey = strposting[i].postkey;
                                cashDetailPst.acctcode = strposting[i].acctcode;
                                cashDetailPst.txtcode = strposting[i].txtcode;
                                //cost center：優先抓會計維護的cctr，如沒有維護即抓報銷單據掛賬部門
                                cashDetailPst.costcenter = !String.IsNullOrEmpty(bdexpCostcenter) ? bdexpCostcenter : (res[j].deptId);
                                cashDetailPst.lintext = strposting[i].lintext;
                                cashDetailPst.cuser = userId;
                                cashDetailPst.payeeid = strposting[i].payeeid;
                                cashDetailPst.invoice = strposting[i].invoice;
                                cashDetailPst.taxbase = strposting[i].taxbase;
                                cashDetailPst.lctaxbase = strposting[i].lctaxbase;
                                cashDetailPst.rdate = strposting[i].rdate.ToString();
                                cashDetailPst.unifycode = strposting[i].unifycode;
                                cashDetailPst.certificate = strposting[i].certificate;
                                cashDetailPst.detailitem = strposting[i].item;
                                cashDetailPst.ref1 = strposting[i].ref1;
                                cashDetailPst.expcode = strposting[i].expcode;
                                cashDetailPst.company = company;
                                cashDetailPst.ddate = strposting[i].rdate;
                                //assignment：預支金統一：申請人部門/工號，報銷抓情景維護的assignment+白單備註，無白單則抓情景維護的assignment或無
                                cashDetailPst.asinmnt = bdexpAsinmnt + assignment;
                                cashDetailPst.cdate = System.DateTime.Now;
                                cashDetailPsts.Add(cashDetailPst);
                            }
                        }
                        if (String.IsNullOrEmpty(strposting[i].costcenter) && strposting[i].postkey == "50")
                        {
                            CashDetailPst cashDetailPst = new CashDetailPst();
                            cashDetailPst.pstitem = strposting.Count + 1;
                            cashDetailPst.postkey = strposting[i].postkey;
                            cashDetailPst.acctcode = strposting[i].acctcode;
                            cashDetailPst.baseamt = Convert.ToDecimal(strposting[i].baseamt);
                            cashDetailPst.txtcode = strposting[i].txtcode;
                            cashDetailPst.costcenter = strposting[i].costcenter;
                            cashDetailPst.lintext = strposting[i].lintext;
                            cashDetailPst.asinmnt = strposting[i].asinmnt;
                            cashDetailPst.payeeid = strposting[i].payeeid;
                            cashDetailPst.detailitem = strposting[i].item;
                            cashDetailPst.formcode = formcode;
                            cashDetailPst.rno = rno;
                            cashDetailPst.basecurr = baseCurr;
                            cashDetailPst.company = company;
                            cashDetailPsts.Add(cashDetailPst);
                        }
                    }
                    else
                    {
                        //預支金assignment
                        string cash3Asinmnt = cashheads.deptid + "/" + cashheads.cuser;
                        CashDetailPst cashDetailPst = new CashDetailPst();
                        cashDetailPst.formcode = formcode;
                        cashDetailPst.rno = rno;
                        cashDetailPst.pstitem = i;
                        cashDetailPst.postkey = strposting[i].postkey;
                        cashDetailPst.basecurr = baseCurr;
                        cashDetailPst.baseamt = Convert.ToDecimal(strposting[i].baseamt);
                        cashDetailPst.postkey = strposting[i].postkey;
                        cashDetailPst.acctcode = strposting[i].acctcode;
                        cashDetailPst.txtcode = strposting[i].txtcode;
                        //cost center：優先抓會計維護的cctr，如沒有維護即抓報銷單據掛賬部門
                        cashDetailPst.costcenter = !String.IsNullOrEmpty(bdexpCostcenter) ? bdexpCostcenter : strposting[i].costcenter;
                        cashDetailPst.lintext = strposting[i].lintext;
                        cashDetailPst.cuser = userId;
                        cashDetailPst.muser = userId;
                        cashDetailPst.payeeid = strposting[i].payeeid;
                        cashDetailPst.invoice = strposting[i].invoice;
                        cashDetailPst.taxbase = strposting[i].taxbase;
                        cashDetailPst.lctaxbase = strposting[i].lctaxbase;
                        cashDetailPst.rdate = strposting[i].rdate.ToString();
                        cashDetailPst.unifycode = strposting[i].unifycode;
                        cashDetailPst.certificate = strposting[i].certificate;
                        cashDetailPst.detailitem = strposting[i].item;
                        cashDetailPst.ref1 = strposting[i].ref1;
                        cashDetailPst.expcode = strposting[i].expcode;
                        cashDetailPst.company = company;
                        cashDetailPst.ddate = strposting[i].rdate;
                        //assignment：預支金統一：申請人部門/工號，報銷抓情景維護的assignment+白單備註，無白單則抓情景維護的assignment或無
                        cashDetailPst.asinmnt = formcode == "CASH_3" ? cash3Asinmnt : (bdexpAsinmnt + assignment);
                        cashDetailPst.cdate = System.DateTime.Now;
                        cashDetailPsts.Add(cashDetailPst);
                    }
                }
                //統一批量寫入 CashDetailPst
                await _CashDetailPstRepository.InsertManyAsync(cashDetailPsts);
                result.message = L["AccountInfoSaveSuccess"];
            }
            else
            {
                result.status = 2;
                result.message = L["AccountInfoSaveFail"];
                return result;
            }
            return result;
        }
        public async Task<string> GetSummary(List<CashDetail> cashDetails, CashHead cashhead, string srno, string sacctcode, string semplid, string sdeptid, int seq)
        {
            var bdexps = (await _BDExpRepository.WithDetailsAsync()).Where(w => cashDetails.Select(s => s.expcode).Contains(w.expcode)).ToList();
            var unionquery = (from t in cashDetails
                              where (t.seq == seq && t.rno == cashhead.rno && t.rno == srno && t.acctcode == sacctcode && t.deptid == sdeptid && (t.payeeid == semplid || cashhead.payeeId == semplid))
                              select new
                              {
                                  relst = t.summary,
                                  obj = t.@object,
                                  nemplid = semplid,
                                  expcode = t.expcode,
                                  expname = t.expname,
                                  company = t.company,
                                  formcode = t.formcode
                              }).FirstOrDefault();
            string ymth = System.DateTime.Now.ToString("yy/MM");
            string cash3YMTH = System.DateTime.Now.ToString("yyyyMM");
            string sname = string.Empty;
            if (unionquery?.nemplid != null)
            {
                sname = (await _EmployeeInfoRepository.QueryByEmplid(unionquery.nemplid.ToString())).name;
            }
            string suffname = string.Empty;
            if (srno.Substring(0, 1) == "A")
            {
                suffname = "預支";
            }
            else if (srno.Substring(0, 1) == "E")
            {
                suffname = "報銷招待";
            }
            else
            {
                suffname = "報銷";
            }
            string relst = string.Empty;
            if (srno.Substring(0, 1) == "E")
            {
                relst = ymth + sname + suffname + unionquery.obj + unionquery.relst + "客人費用";
            }
            //預支金申請Line Text統一修改：年月+申請人所在部門+申請人工號+申請人+預支內容，即202303-MZF350-Z15103067-張焯雅-預支出差費用；
            else if (srno.Substring(0, 1) == "A")
            {
                EmployeeInfo employee = await (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => w.emplid == unionquery.nemplid).FirstOrDefaultAsync();
                relst = cash3YMTH + "-" + employee.deptid + "-" + unionquery.nemplid + "-" + sname + "-" + suffname + unionquery.obj + unionquery.relst + "費用";
            }
            //2023.6.6 返台会议的linetext改为 日期（年/月）+ 收款人 + 单据类型（报销/预支） + 费用情景 + 费用
            else if (srno.Substring(0, 1) == "H")
            {
                string expname = bdexps.Where(w => w.expcode == unionquery.expcode && w.company == unionquery.company && w.category == 1).FirstOrDefault()?.expname;
                if (expname != null)
                {
                    expname = ChineseConverter.Convert(expname, ChineseConversionDirection.TraditionalToSimplified);
                    if (expname.Contains("返台车资"))
                    {
                        //2023.06.07 返臺車資類型寫死“定期返台會議車資”
                        relst = ymth + sname + suffname + unionquery.obj + "定期返台會議車資" + "费用";
                    }
                    else
                    {
                        relst = ymth + sname + suffname + unionquery.obj + unionquery.relst + "費用";
                    }
                }
                else
                {
                    relst = ymth + sname + suffname + unionquery.obj + unionquery.relst + "費用";
                }
            }
            else
            {
                relst = ymth + sname + suffname + unionquery.obj + unionquery.relst + "費用";
            }
            return relst;
        }

        /// <summary>
        /// HeadReport「實際金額」：依該 (rno, ref) 下入帳明細，優先取 PostKey 為 31／39／21 之金額合計；
        /// 若皆無則改取 PostKey 50（預支金）之金額合計。
        /// 單筆金額：當 payCurrency（與主查詢 acurrency／畫面「付款幣別」相同規則）與入帳明細 basecurr（本位幣）相同時取 Actamt2，
        /// 否則取 Actamt1（單據幣），使幣別與加總金額一致。
        /// </summary>
        private static decimal ComputeHeadReportActualAmountFromPostingLines(
            IEnumerable<(string PostKey, decimal Actamt1, decimal Actamt2, string BaseCurr)> lines,
            string payCurrency)
        {
            if (lines == null)
                return 0m;
            var list = lines
                .Select(x =>
                {
                    var useLocal = !string.IsNullOrWhiteSpace(payCurrency)
                        && string.Equals(
                            payCurrency.Trim(),
                            (x.BaseCurr ?? string.Empty).Trim(),
                            StringComparison.OrdinalIgnoreCase);
                    var amt = useLocal ? x.Actamt2 : x.Actamt1;
                    return (x.PostKey, amt);
                })
                .ToList();
            static bool IsPrimaryCredit(string pk) =>
                pk == ERSConsts.SAPPostingKeyEnum.Credit.ToValue()
                || pk == ERSConsts.SAPPostingKeyEnum.Credit2.ToValue()
                || pk == "21";

            var primary = list.Where(x => IsPrimaryCredit(x.PostKey ?? string.Empty)).ToList();
            if (primary.Count > 0)
                return primary.Sum(x => x.amt);

            return list
                .Where(x => string.Equals(x.PostKey, ERSConsts.SAPPostingKeyEnum.Advance.ToValue(), StringComparison.Ordinal))
                .Sum(x => x.amt);
        }

        /// <summary>
        /// 待簽核入賬清單(主查詢)
        /// </summary>
        public async Task<Result<AccountHeadReportDataDto>> HeadReport([FromBody] Request<QueryPaymentDto> request, string userId, string timeZone)
        {
            Result<AccountHeadReportDataDto> result = new Result<AccountHeadReportDataDto>()
            {
                data = new AccountHeadReportDataDto()
            };
            
            if (userId == null || userId.Length == 0)
            {
                result.data = null;
                result.status = 2;
                result.message = L["NotHaveCemplid"];
                return result;
            }
            //校验分页参数
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            var normalizedRno = request.data?.rno?.Trim().ToUpper();

            //// 查詢表單定義檔
            string languageField = System.Globalization.CultureInfo.CurrentCulture.Name switch
            {
                "zh-TW" => "FormName",   // 繁體中文
                "zh-CN" => "FormNameCN", // 簡體中文
                "en-US" => "FormNameEN", // 英文
                "vi" => "FormNameVN", // 越南語
                "es_ES" => "FormNameES", // 西班牙語
                "cs" => "FormNameCS", // 捷克語
                _ => "FormNameEN",
            };
            //代理人
            List<string> proxyUserIds = await _proxyRepository.GetProxy(userId);
            var allUserIds = new HashSet<string>(proxyUserIds) { userId };
            var normalizedAllUserIds = allUserIds
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var cashheadQuery1 = from cashHead in (await _CashHeadRepository.WithDetailsAsync())
                                 join bdForm in (await _BDFormRepository.WithDetailsAsync())
                                     on cashHead.formcode equals bdForm.FormCode into bdFormGroup
                                 from bdForm in bdFormGroup.DefaultIfEmpty()
                                 join cashAmount in (await _CashAmountRepository.WithDetailsAsync())
                                     on cashHead.rno equals cashAmount.rno into cashAmountGroup
                                 from cashAmount in cashAmountGroup.DefaultIfEmpty()
                                 join cashcarryhead in (await _CashCarryheadRepository.WithDetailsAsync())
                                     on cashHead.rno equals cashcarryhead.Rno into cashcarryheadGroup
                                 from cashcarryhead in cashcarryheadGroup.DefaultIfEmpty()
                                 join approflow in (await _ApprovalFlowRepository.WithDetailsAsync())
                                     on cashHead.rno equals approflow.rno
                                 where (
                                 (!request.data.startdate.HasValue || (cashcarryhead.PostDate != null && cashcarryhead.PostDate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date >= request.data.startdate.Value.Date))
                                 && (!request.data.enddate.HasValue || (cashcarryhead.PostDate != null && cashcarryhead.PostDate.Value.AddHours(Convert.ToInt32(timeZone) - 8).Date <= request.data.enddate.Value.Date))
                                 // 如果有 carryStatus 條件篩選 cashcarryhead 的 PostStatus，沒有則不篩選
                                 && (request.data.carryStatus == null || request.data.carryStatus.Count == 0 || (cashcarryhead != null && request.data.carryStatus.Contains(cashcarryhead.PostStatus)))
                                 && (string.IsNullOrEmpty(request.data.identification) || (!string.IsNullOrEmpty(cashcarryhead.Acctant) && cashcarryhead.Acctant.ToUpper() == request.data.identification.ToUpper()))
                                 && (request.data.formcode == null || request.data.formcode.Count == 0 || request.data.formcode.Contains(cashHead.formcode))
                                 && (request.data.bank == null || request.data.bank.Count == 0 || request.data.bank.Contains(cashHead.bank))
                                 && (request.data.company == null || request.data.company.Count == 0 || request.data.company.Contains(cashHead.company))
                                 && (string.IsNullOrEmpty(normalizedRno) || (!string.IsNullOrEmpty(cashHead.rno) && cashHead.rno.Contains(normalizedRno)))
                                 && (request.data.requirespaperattachment == null || request.data.requirespaperattachment.Contains(cashHead.needPaper))
                                 && (request.data.isbypass == null || request.data.isbypass.Contains(cashHead.isbypass))
                                 && (approflow.stepname == request.data.signType)
                                 && (approflow.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                                 && (!string.IsNullOrEmpty(approflow.aassignedemplid))
                                 && (string.IsNullOrEmpty(request.data.signAccount) || (!string.IsNullOrEmpty(request.data.signAccount) && cashcarryhead.Acctant.Contains(request.data.signAccount)))
                                 )
                                 select new
                                 {
                                     cashHead.rno,
                                     cashHead.formcode,
                                     cashHead.cuser,
                                     cashHead.cdate,
                                     cashHead.cname,
                                     cashHead.deptid,
                                     cashHead.status,
                                     cashHead.company,
                                     cashHead.payment,
                                     cashHead.paymentdate,
                                     cashHead.payeeId,
                                     cashHead.payeename,
                                     acurrency =
                                        cashHead.formcode == ERSConsts.FormCode.CASH_5.ToString() ||
                                        cashHead.formcode == ERSConsts.FormCode.CASH_X.ToString()
                                        ? (cashAmount != null && cashAmount.forex != null ? cashAmount.forex : cashHead.currency)
                                        : (cashAmount != null ? cashAmount.currency : cashHead.currency),
                                     bdForm.ApplicationMenuKey,
                                     bdForm.SignMenuKey,
                                     bdForm.FormName,
                                     bdForm.FormNameES,
                                     bdForm.FormNameVN,
                                     bdForm.FormNameEN,
                                     bdForm.FormNameCS,
                                     cashcarryhead.Acctant,
                                     cashcarryhead.Reference,
                                     cashcarryhead.PostDate,
                                     cashcarryhead.PostStatus,
                                     cashcarryhead.Bank,
                                     approflow.aassignedemplid
                                 };
            if (cashheadQuery1 == null)
            {
                return result;
            }
            var cashheadQuery = cashheadQuery1
                .ToList()
                .Where(q =>
                {
                    if (string.IsNullOrWhiteSpace(q.aassignedemplid))
                    {
                        return false;
                    }

                    var assignedApproverIds = q.aassignedemplid
                        .Split(';', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x));

                    return assignedApproverIds.Any(id => normalizedAllUserIds.Contains(id));
                })
                .GroupBy(q => new { q.rno, q.Reference }) // 按 rno 和 reference 分组
                .Select(g => g.FirstOrDefault())         // 在每组中选取第一条记录
                .ToList();
            // 获取单据编号列表
            var rnoList = cashheadQuery.Select(q => q.rno).Distinct().ToList();
                // 如果rnoList为空，直接返回空结果
                if (rnoList == null || rnoList.Count == 0)
                {
                    result.data = new AccountHeadReportDataDto
                    {
                        Records = new List<AccountReportDto>(),
                        ScenarioTypeOptions = new List<string>()
                    };
                    result.total = 0;
                    return result;
                }
            // 根據傳票拆分
            var referenceList = cashheadQuery.Select(q => q.Reference).Distinct().ToList();
            // 批次查詢 CashCarryDetail，取得每個 Ref 的 CarryItem 列表
            var refPairs = cashheadQuery.Select(q => new { q.rno, q.Reference }).Distinct().ToList();
            var refPairsSet = refPairs.Select(p => (p.rno, p.Reference)).ToHashSet();
            var allCadetails = (await _CashCarrydetailRepository.WithDetailsAsync())
                .Where(d => rnoList.Contains(d.rno))
                .Select(d => new { d.rno, d.@ref, d.CarryItem, d.PostKey, d.Actamt1, d.Actamt2, d.basecurr })
                .AsNoTracking()
                .ToList();
            var refPayCurrencyMap = cashheadQuery
                .Where(q => !string.IsNullOrEmpty(q.rno))
                .ToDictionary(
                    q => (q.rno, Ref: q.Reference),
                    q => q.acurrency ?? string.Empty);
            var refDetailSeqsMap = allCadetails
                .Where(d => refPairsSet.Contains((d.rno, d.@ref)))
                .GroupBy(d => (d.rno, d.@ref))
                .ToDictionary(g => g.Key, g => g.Select(x => x.CarryItem).Distinct().OrderBy(x => x).ToList());
            var refActualAmtMap = allCadetails
                .Where(d => refPairsSet.Contains((d.rno, d.@ref)))
                .GroupBy(d => (d.rno, Ref: d.@ref))
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var payCurr = refPayCurrencyMap.GetValueOrDefault(g.Key, string.Empty);
                        return ComputeHeadReportActualAmountFromPostingLines(
                            g.Select(x => (x.PostKey, x.Actamt1, x.Actamt2, x.basecurr)),
                            payCurr);
                    });
            // 查詢費用明細
            var carryItemSeqs = allCadetails
                .Select(d => d.CarryItem)
                .Distinct()
                .ToList();

            var cashdetaiQuery = (await _CashDetailRepository.WithDetailsAsync())
                // 用seq 比對 CarryItem
                .Where(w => carryItemSeqs.Contains(w.seq))
                .WhereIf(!request.data.expcode.IsNullOrEmpty(), q => request.data.expcode.Contains(q.expcode))
                 .Select(w => new
                 {
                     rno = w.rno,
                     // reimbursement-scene：以 cash_detail.senarioname 為準（expname 會回到費用類別語意）
                     scenarioTypeName = w.senarioname,
                     expcode = w.expcode,
                     reference = w.Reference,
                     payType = w.paytyp,
                     payCurr = w.basecurr
                 })
                .AsNoTracking()
                .ToList();

            // 報銷情景篩選：前端以逗號分隔傳入，任一命中即保留
            if (!string.IsNullOrWhiteSpace(request.data?.scenarioTypeName))
            {
                var scenarioTypeNameFilters = request.data.scenarioTypeName
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToHashSet();

                if (scenarioTypeNameFilters.Count > 0)
                {
                    cashdetaiQuery = cashdetaiQuery
                        .Where(x => !string.IsNullOrWhiteSpace(x.scenarioTypeName) && scenarioTypeNameFilters.Contains(x.scenarioTypeName.Trim()))
                        .ToList();
                }
            }

            if((!request.data.expcode.IsNullOrEmpty() || !string.IsNullOrWhiteSpace(request.data?.scenarioTypeName)) && cashdetaiQuery.Count == 0)
            {
                result.data = new AccountHeadReportDataDto
                {
                    Records = new List<AccountReportDto>(),
                    ScenarioTypeOptions = new List<string>()
                };
                result.total = 0;
                return result;
            }
            //处理费用类型
            var expNameQuery = cashdetaiQuery.Select(w => new
            {
                scenarioTypeName = w.scenarioTypeName,
                payType = w.payType,
                payCurr = w.payCurr,
                rno = w.rno
            })
            .GroupBy(s => s.rno)
            .Select(g => new
            {
                rno = g.Key,
                scenarioTypeName = string.Join(",", g.Select(i => i.scenarioTypeName).Distinct()),
                // 为只取第一个有值的参数
                payType = g.Select(i => i.payType).FirstOrDefault(v => !string.IsNullOrEmpty(v)),
                payCurr = g.Select(i => i.payCurr).FirstOrDefault(v => !string.IsNullOrEmpty(v)),
            })
            .ToList();

            // Invoice 清單
            var invoiceList = (await _InvoiceRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno))
                .WhereIf(!request.data.voucherType.IsNullOrEmpty(), q => request.data.voucherType.Contains(q.invTypeCode))
                .Select(w => new { w.rno, w.seq, invtype = w.invtype, invtypecode = w.invTypeCode })
                .AsNoTracking()
                .ToList();
            if ((!request.data.voucherType.IsNullOrEmpty()) && invoiceList.Count == 0)
            {
                result.data = new AccountHeadReportDataDto
                {
                    Records = new List<AccountReportDto>(),
                    ScenarioTypeOptions = new List<string>()
                };
                result.total = 0;
                return result;
            }
            // 合併費用類型（依各 ref 的 CarryItem 對應 Invoice.seq 計算）
            var AQuery = expNameQuery.Select(c => new
            {
                c.rno,
                c.scenarioTypeName,
                c.payCurr,
                c.payType
            }).ToList();

            // 查询FinanceReverse签核意见
            var financeReverseComments = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(w => rnoList.Contains(w.rno) && w.stepname == ERSConsts.FinanceSignType.FinanceReverse.ToValue())
                .GroupBy(w => w.rno)
                .Select(g => new { rno = g.Key, comment = g.OrderByDescending(x => x.cdate).FirstOrDefault().comment })
                .ToList();

            // 筛选 cashheadQuery 只包含 expNameQuery 和 invoiceList 中 rno 的数据
            var expRnoSet = expNameQuery.Select(x => x.rno).ToHashSet();
            var invRnoSet = invoiceList.Select(x => x.rno).ToHashSet();
            var hasExpenseFilter = !request.data.expcode.IsNullOrEmpty() || !string.IsNullOrWhiteSpace(request.data?.scenarioTypeName);

            if (!request.data.voucherType.IsNullOrEmpty() && hasExpenseFilter)
            {
                // 两个参数都传了，取交集
                cashheadQuery = cashheadQuery.Where(x => expRnoSet.Contains(x.rno) && invRnoSet.Contains(x.rno)).ToList();
            }
            else if (!request.data.voucherType.IsNullOrEmpty())
            {
                // voucherType，按发票筛
                cashheadQuery = cashheadQuery.Where(x => invRnoSet.Contains(x.rno)).ToList();
            }
            else if (hasExpenseFilter)
            {
                // expcode/expname，按费用筛
                cashheadQuery = cashheadQuery.Where(x => expRnoSet.Contains(x.rno)).ToList();
            }

            // 合併單據主檔（依該 ref 的 CashCarryDetail.CarryItem 對應 Invoice.seq 篩選發票後計算）
            var BQuery = (from b in cashheadQuery
                              join c in AQuery on b.rno equals c.rno into cGroup
                              from c in cGroup.DefaultIfEmpty()
                              join f in financeReverseComments on b.rno equals f.rno into fGroup
                              from f in fGroup.DefaultIfEmpty()
                              let refKey = b.Reference
                              let refSeqList = refDetailSeqsMap.GetValueOrDefault((b.rno, refKey), new List<int>())
                              let refInvoices = invoiceList.Where(inv => inv.rno == b.rno && refSeqList.Contains(inv.seq)).ToList()
                              select new
                              {
                                  rno = b.rno,
                                  reference = b.Reference,
                                  status = b.status,
                                  cuser = b.cuser,
                                  cname = b.cname,
                                  cdate = b.cdate,
                                  voucherType = refInvoices.Any() ? string.Join(",", refInvoices.Select(i => i.invtype).Where(x => !string.IsNullOrEmpty(x)).Distinct()) : null,
                                  invtypecode = refInvoices.Any() ? string.Join(",", refInvoices.Select(i => i.invtypecode).Where(x => !string.IsNullOrEmpty(x)).Distinct()) : null,
                                  scenarioTypeName = c != null ? c.scenarioTypeName : null,
                                  formcode = b.formcode,
                                  postdate = b.PostDate,
                                  PostStatus = b.PostStatus,
                                  bank = b.Bank,
                                  acurrency = b.acurrency,
                                  aactamt = refActualAmtMap.GetValueOrDefault((b.rno, refKey), 0m),
                                  payeename = b.payeename,
                                  payeeId = b.payeeId,
                                  formname = b.FormName,
                                  formnameEs = b.FormNameES,
                                  formnameVn = b.FormNameVN,
                                  formnameEn = b.FormNameEN,
                                  formnameCs = b.FormNameCS,
                                  apid = b.SignMenuKey,
                                  company = b.company,
                                  acct = b.Acctant,
                                  paymethod = c != null ? c.payType : null,
                                  paycurrency = c != null ? c.payCurr : null,
                                  reverseReason = f != null ? f.comment : string.Empty
                              }).ToList();

            // 報銷情景篩選清單：依目前查詢條件下之全部 BQuery 列彙總（未分頁）
            var scenarioTypeOptionsList = BQuery
                .SelectMany(b => (b.scenarioTypeName ?? string.Empty)
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim()))
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.Ordinal)
                .OrderBy(s => s, StringComparer.Ordinal)
                .ToList();

            // 人員資訊
            var employeeIds = cashheadQuery.Select(x => x.payeeId).Distinct().ToList();
            var employeeInfo = await _EmployeeInfoRepository.WithDetailsAsync();
            var employeeNameMap = employeeInfo
                .Where(e => employeeIds.Contains(e.emplid))
                .ToDictionary(e => e.emplid, e => e.name);

            var resultQuery1 = (from head in BQuery
                                select new AccountReportDto
                                {
                                    bank = head.bank ?? string.Empty,
                                    company = head.company ?? string.Empty,
                                    rno = head.rno ?? string.Empty,
                                    reference = head.reference ?? string.Empty,
                                    formCode = head.formcode,
                                    voucherType = head.invtypecode ?? string.Empty,
                                    scenarioTypeName = head.scenarioTypeName ?? string.Empty,
                                    postdate = head.postdate,
                                    paymethod = head?.paymethod ?? string.Empty,
                                    paycurrency = head?.acurrency ?? string.Empty,
                                    actualAmount = (decimal)head.aactamt,
                                    entryAct = head.acct,
                                    payeeId = head?.payeeId ?? string.Empty,
                                    payeename = head != null
                                                && employeeNameMap.ContainsKey(head.payeeId ?? string.Empty)
                                                ? employeeNameMap[head.payeeId]
                                                : string.Empty,
                                    applicant = head.cuser ?? string.Empty,
                                    appliedDate = head.cdate,
                                    applicantName = head.cname,
                                    status = head.PostStatus,
                                    apid = head.apid ?? string.Empty,
                                    formType = languageField switch
                                    {
                                        "FormName" => head.formname ?? head.formnameEn,
                                        "FormNameCN" => head.formname ?? head.formnameEn,
                                        "FormNameEN" => head.formnameEn ?? head.formnameEn,
                                        "FormNameVN" => head.formnameVn ?? head.formnameEn,
                                        "FormNameES" => head.formnameEs ?? head.formnameEn,
                                        "FormNameCS" => head.formnameCs ?? head.formnameEn,
                                        _ => head.formnameEn ?? ""
                                    },
                                    reverseReason = head.reverseReason ?? string.Empty
                                }).ToList();

            // 1. 收集所有 invtypecode
            var allInvtypecodes = resultQuery1.Select(x => x.voucherType)
                .Where(x => !string.IsNullOrEmpty(x))
                .SelectMany(x => x.Split(','))
                .Distinct()
                .ToList();

            // 2. 批量查 bdinvoice
            var invoiceNames = await _BDInvoiceTypeRepository.WithDetailsAsync();
            var invtypeNameMap = invoiceNames
                .Where(x => allInvtypecodes.Contains(x.InvTypeCode))
                .ToDictionary(x => x.InvTypeCode, x => x.InvType);

            foreach (var item in resultQuery1)
            {

                List<string> vouchers = item.voucherType.Split(',').Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
                List<string> expenses = item.scenarioTypeName.Split(',').Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
                string paymethod = item.paymethod;

                // 只取当前 item 的報銷情景列表
                var scenarioNameList = cashdetaiQuery
                    .Where(b => !string.IsNullOrWhiteSpace(b.scenarioTypeName)
                        && b.rno == item.rno
                        && b.reference == item.reference)
                    .Select(b => b.scenarioTypeName.Trim())
                    .Distinct()
                    .ToList();

                var mappedVoucherNames = vouchers
                    .Where(code => invtypeNameMap.ContainsKey(code))
                    .Select(code => invtypeNameMap[code])
                    .Distinct()
                    .ToList();
                if (mappedVoucherNames.Count > 3)
                {
                    item.voucherType = string.Join(",", mappedVoucherNames.Take(3)) + "...";
                }else{
                    item.voucherType = string.Join(",", mappedVoucherNames);
                }
                if (request.data.signType == ERSConsts.FinanceSignType.ReverseReview.ToValue())
                {
                    item.scenarioTypeName = string.Join(",", scenarioNameList);
                }
                else if (expenses.Count > 3)
                {
                    expenses = expenses.Take(3).ToList();
                    item.scenarioTypeName = String.Join(",", expenses) + "...";
                }
                else
                {
                    item.scenarioTypeName = String.Join(",", expenses);
                }
                // Ref 的 CashCarryDetail.CarryItem 列表後續用 rno + seq 取得該 ref 的 invoice
                item.refSeqs = refDetailSeqsMap.GetValueOrDefault((item.rno, item.reference), new List<int>());
                List<CashCarrydetail> cadetailList = await _CashCarrydetailRepository.GetListByRnoAndRef(item.rno, item.reference);
                if (cadetailList.Count > 0)
                {
                    // 查询paymenthod不为空的第一笔
                    CashCarrydetail cadetail = cadetailList.FirstOrDefault(x => !string.IsNullOrEmpty(x.PayTyp));
                    if (cadetail != null)
                    {
                        item.paymethod = cadetail.PayTyp;
                    }
                }
            }
            var resultQuery = resultQuery1
                .GroupBy(c => c.rno) // 按 rno 分组
                .Select(g => g.FirstOrDefault());

            var pagedRecords = resultQuery
                .OrderByDescending(x => x.rno)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            int count = resultQuery.Count();

            result.data = new AccountHeadReportDataDto
            {
                Records = pagedRecords,
                ScenarioTypeOptions = scenarioTypeOptionsList
            };
            result.total = count;
            return result;
        }
        /// <summary>
        /// 點開單據查詢明細
        /// </summary>
        public async Task<Result<List<AccountDetailDto>>> DetailReport([FromBody] AccountQueryDto request)
        {
            // 初始化返回结果
            Result<List<AccountDetailDto>> result = new Result<List<AccountDetailDto>>()
            {
                data = new List<AccountDetailDto>()
            };

            // 校验分页参数
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }

            // 获取请求中的筛选条件
            var RnoList = request.RnoList;
            var filteredRnoList = RnoList?.Where(r => !string.IsNullOrEmpty(r)).ToList() ?? new List<string>();
            if (filteredRnoList.Count == 0)
            {
                return result;
            }
            // 若有 carryHeadStatus：先依 rno + PostStatus 查 CashCarryHead，取得 (rno, Reference)，再只查這些 ref 的 CarryDetail
            HashSet<(string rno, string refKey)> refSet = null;
            if (!string.IsNullOrEmpty(request.carryHeadStatus))
            {
                var carryHeads = (await _CashCarryheadRepository.WithDetailsAsync())
                    .Where(h => filteredRnoList.Contains(h.Rno) && h.PostStatus == request.carryHeadStatus && !h.isdeleted)
                    .Select(h => new { h.Rno, h.Reference })
                    .AsNoTracking()
                    .ToList();
                refSet = carryHeads.Select(h => (h.Rno, h.Reference ?? string.Empty)).ToHashSet();
                if (refSet.Count == 0)
                {
                    return result;
                }
            }
            // 查询 CarryDetail 数据
            var carrydetailQueryRaw = (await _CashCarrydetailRepository.WithDetailsAsync())
                .Where(w => filteredRnoList.Contains(w.rno))
                .Select(w => new
                {
                    w.rno,
                    w.docno,
                    w.docdate,
                    w.postdate,
                    w.companysap,
                    w.basecurr,
                    w.rate,
                    w.@ref,
                    w.linetext,
                    w.DocTyp,
                    w.PostKey,
                    w.AcctCode,
                    w.SpecGl,
                    w.Actamt1,
                    w.Actamt2,
                    w.PayTerm,
                    w.PayTyp,
                    w.BasLinDate,
                    w.TxtCode,
                    w.TaxAmt1,
                    w.TaxAmt2,
                    w.WTaxTyp,
                    w.WTaxCode,
                    w.WTaxAmt1,
                    w.wtaxamt2,
                    w.costcenter,
                    w.order,
                    w.asinmnt,
                    w.proficenter1,
                    w.proficenter2,
                    w.custercode,
                    w.plant,
                    w.busityp,
                    w.ecuster,
                    w.mtrldiv,
                    w.salsdiv,
                    w.ref1,
                    w.ref2,
                    w.ref3,
                    w.CarryItem,
                    w.seq
                })
                .AsNoTracking()
                .ToList();
            // 若有 refSet 則再篩選 (rno, ref)
            var carrydetailQuery = refSet != null
                ? carrydetailQueryRaw.Where(w => refSet.Contains((w.rno, w.@ref ?? string.Empty))).ToList()
                : carrydetailQueryRaw;

            // 如果查询结果为空，直接返回
            if (carrydetailQuery.Count == 0)
            {
                return result;
            }

            // 根据查询结果映射到 DocumentDto
            var queryResult = carrydetailQuery
                .GroupBy(w => w.rno) // 先按 rno 分組 排序
                .OrderBy(g => g.Key)
                .SelectMany(group => group
                    .GroupBy(w => w.docno) // 在每組 rno 的結果中，再按 docno 分組
                    .OrderBy(innerGroup => innerGroup.Key)
                    .SelectMany(docGroup => docGroup.OrderBy(w => w.PostKey)) // 對每組 docno 的資料再按 PostKey 排序
                    .Select(w => new AccountDetailDto
                    {
                        rNo = w.rno,
                        docNo = w.docno,
                        documentDate = w.docdate,                            // 来源于 CashCarrydetail.docdate
                        postingDate = w.postdate,                            // 来源于 CashCarrydetail.postdate
                        companyCode = w.companysap,                         // 来源于 CashCarrydetail.companysap
                        currencyKey = w.basecurr,                           // 来源于 CashCarrydetail.basecurr
                        exchangeRate = w.rate,                              // 来源于 CashCarrydetail.rate
                        reference = w.@ref,                                 // 来源于 CashCarrydetail.@ref
                        documentHeaderText = w.linetext,                    // 来源于 CashCarrydetail.linetext
                        documentType = w.DocTyp,                            // 来源于 CashCarrydetail.doctyp
                        postingKey = w.PostKey,                             // 来源于 CashCarrydetail.postkey
                        accountNumber = w.AcctCode,                         // 来源于 CashCarrydetail.acctcode
                        specialGLIndicator = w.SpecGl,                     // 来源于 CashCarrydetail.specgl
                        amountInDocCurrency = w.Actamt1,                   // 来源于 CashCarrydetail.actamt1
                        amountInLocalCurrency = w.Actamt2,                 // 来源于 CashCarrydetail.actamt2
                        paymentTerm = w.PayTerm,                           // 来源于 CashCarrydetail.payterm
                        paymentMethod = w.PayTyp,                          // 来源于 CashCarrydetail.paytyp
                        baselineDate = w.BasLinDate,                       // 来源于 CashCarrydetail.baslindate
                        taxCode = w.TxtCode,                               // 来源于 CashCarrydetail.txtcode
                        taxBaseAmount = w.TaxAmt1,                         // 来源于 CashCarrydetail.taxamt1
                        lcTaxBaseAmount = w.TaxAmt2,                       // 来源于 CashCarrydetail.taxamt2
                        withholdingTaxType = w.WTaxTyp,                   // 来源于 CashCarrydetail.wtaxtyp
                        withholdingTaxCode = w.WTaxCode,                   // 来源于 CashCarrydetail.wtaxcode
                        withholdingTaxBaseAmount = w.WTaxAmt1,             // 来源于 CashCarrydetail.wtaxamt1
                        withholdingTaxAmount = w.wtaxamt2,                 // 来源于 CashCarrydetail.wtaxamt2
                        costCenter = w.costcenter,                         // 来源于 CashCarrydetail.costcenter
                        order = w.order,                                   // 来源于 CashCarrydetail.order
                        lineText = w.linetext,                             // 来源于 CashCarrydetail.linetext
                        assignmentNumber = w.asinmnt,                      // 来源于 CashCarrydetail.asinmnt
                        profitCenter = w.proficenter1,                     // 来源于 CashCarrydetail.profitcenter
                        partnerProfitCenter = w.proficenter2,       // 来源于 CashCarrydetail.partnerprofitcenter
                        customerCode = w.custercode,                       // 来源于 CashCarrydetail.custercode
                        plant = w.plant,                                   // 来源于 CashCarrydetail.plant
                        businessType = w.busityp,                     // 来源于 CashCarrydetail.businesstype
                        endCustomer = w.ecuster,                       // 来源于 CashCarrydetail.endcustomer
                        materialDivision = w.mtrldiv,             // 来源于 CashCarrydetail.materialdivision
                        salesDivision = w.salsdiv,                   // 来源于 CashCarrydetail.salesdivision
                        reference1 = w.ref1,                               // 来源于 CashCarrydetail.ref1
                        reference2 = w.ref2,                               // 来源于 CashCarrydetail.ref2
                        reference3 = w.ref3,                                // 来源于 CashCarrydetail.ref3
                        carryItem = w.CarryItem,
                        seq = w.seq
                    })).ToList();

            // 排序 ['seq', 'carryItem', 'postkey', 'acctcode'], ['asc', 'asc', 'asc', 'desc']
            queryResult = queryResult.OrderBy(q => q.rNo).
                ThenBy(q => q.seq).
                ThenBy(q => q.carryItem).
                ThenBy(q => q.postingKey).
                ThenByDescending(q => q.accountNumber).ToList();

            // 分页处理
            int totalCount = queryResult.Count;
            result.data = queryResult.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = queryResult.Count;

            return result;
        }

        /// <summary>
        /// 導出入帳明細 Excel
        /// </summary>
        public async Task<byte[]> ExportDetailReport(AccountQueryDto request)
        {
            var detailResult = await DetailReport(new AccountQueryDto
            {
                RnoList = request.RnoList,
                carryHeadStatus = request.carryHeadStatus,
                pageIndex = 1,
                pageSize = int.MaxValue
            });
            var list = detailResult?.data ?? new List<AccountDetailDto>();
            if (list.Count == 0)
            {
                return new byte[0];
            }
            // 與明細表欄位名稱一致（不含 carryItem、seq）
            string headerColumns = "Rno,Document Number,Document Date,Posting Date,Company Code,Currency Key,Exchange Rate,Reference,Document Header Text,Document Type,Posting Key,Account Number,Special GL Indicator,Amount In Document Currency,Amount In Local Currency,Payment Term,Payment Method,Baseline Date,Tax Code,Tax Base Amount,LC Tax Base Amount,Withholding Tax Type,Withholding Tax Code,Withholding tax base amount,Withholding tax amount,Cost Center,Order,Line Text,Assignment Number,Profit Center,Partner Profit Center,Customer Code Bill To Party,Plant,Business Type,End Customer,Material Division,Sales Division,Reference 1,Reference 2,Reference 3,Unify Code,Certificate";
            int[] numbericColumns = new int[] { 6, 13, 14, 19, 20, 23, 24 };
            int[] dateColumns = new int[] { 2, 3, 17 };
            string[] ignoreColumns = new[] { "carryItem", "seq" };
            using (var ms = NPOIHelper.RenderToExcel(list, headerColumns, numbericColumns, dateColumns, ignoreColumns, null))
            {
                ms.Flush();
                return ms.ToArray();
            }
        }

        // 入賬名細報表 Cash_Carry_Head
        public async Task<Result<List<CashCarryDto>>> HeadReportAll([FromBody] Request<QueryPaymentDto> request, string userId)
        {
            // 分頁參數
            int pageIndex = Math.Max(request.pageIndex, 1);
            int pageSize = Math.Max(request.pageSize, 10);
            var normalizedRno = request.data?.rno?.Trim().ToUpper();

            var query = (from detail in (await _CashDetailRepository.WithDetailsAsync())
                         join head in (await _CashHeadRepository.WithDetailsAsync())
                             on detail.rno equals head.rno into headGroup
                         from head in headGroup.DefaultIfEmpty()
                         where
                             (request.data != null && !string.IsNullOrEmpty(request.data.senarioname) ? detail.senarioname.Contains(request.data.senarioname) : true)
                             && (request.data != null && request.data.formcode != null && request.data.formcode.Any() ? request.data.formcode.Contains(detail.formcode) : true)
                             && (request.data != null && request.data.company != null && request.data.company.Any() ? request.data.company.Contains(head.company) : true)
                             && (string.IsNullOrEmpty(normalizedRno) || detail.rno.Contains(normalizedRno))
                             && (request.data != null && (request.data.requirespaperattachment == null || request.data.requirespaperattachment.Contains(head.needPaper)))
                             && (request.data != null && (request.data.isbypass == null || request.data.isbypass.Contains(head.isbypass)))
                             && head.status != null
                             && head.status != ERSConsts.FormStatus.Rejected.ToValue()
                         select new { detail.rno, detail.expname, detail.senarioname, head.status, detail.Reference, detail.seq})
                             .Distinct()
                             .ToList();

            var RnosList = query.Select(q => q.rno).Distinct().ToList();
            if (!RnosList.Any())
            {
                return new Result<List<CashCarryDto>>()
                {
                    data = new List<CashCarryDto>(),
                    total = 0
                };
            }

            // CashCarryHead 查詢
            List<CashCarryhead> headListquery = (await _CashCarryheadRepository.WithDetailsAsync())
                .WhereIf(RnosList.Any(), h => RnosList.Contains(h.Rno))
                .WhereIf(request.data?.company?.Any() == true, w => request.data.company.Contains(w.company))
                .WhereIf(request.data?.bank?.Any() == true, w => request.data.bank.Contains(w.Bank))
                .WhereIf(request.data?.status?.Any() == true, w => request.data.status.Contains(w.PostStatus))
                .WhereIf(!string.IsNullOrEmpty(normalizedRno), w => w.Rno.Contains(normalizedRno))
                .WhereIf(!string.IsNullOrEmpty(request.data?.docno), w => w.DocNo == request.data.docno || w.ReverseDocNo == request.data.docno)
                .WhereIf(!string.IsNullOrEmpty(request.data?.identification), w => w.Acctant == request.data.identification)
                .WhereIf(request.data?.paymentStatus == "Y", w => !string.IsNullOrEmpty(w.SysNo))
                .WhereIf(request.data?.paymentStatus == "N", w => string.IsNullOrEmpty(w.SysNo))
                .WhereIf(request.data.startdate.HasValue, q => q.PostDate.HasValue && q.PostDate.Value.Date >= request.data.startdate.Value.Date)
                .WhereIf(request.data.enddate.HasValue, q => q.PostDate.HasValue && q.PostDate.Value.Date <= request.data.enddate.Value.Date)
                .OrderBy(h => h.Rno)
                .ToList();
            var headList = headListquery.ToList();
            // 只针对 poststatus 为 unposted 的单据只查 approved
            //只有单据结束，的unposted的单据才可以查出，先判断状态，再看fin1是否签核完判断
            var allUnpostedRnos = headList.Where(h => h.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString())
                .Select(h => h.Rno)
                .Distinct()
                .ToList();
            var cashHeadStatusMap = (await _CashHeadRepository.WithDetailsAsync())
                .Where(h => allUnpostedRnos.Contains(h.rno))
                .ToDictionary(h => h.rno, h => h.status);
            // 查询已签核 Finance1 步骤的 rno
            var approvedFinance1Rnos = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(a => allUnpostedRnos.Contains(a.rno)
                    && a.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()
                    && a.status == ERSConsts.FormStatus.Approved.ToValue())
                .Select(a => a.rno)
                .Distinct()
                .ToHashSet();
            headList = headList.Where(h =>
            {
                if (h.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString())
                {
                    if (cashHeadStatusMap.TryGetValue(h.Rno, out var status))
                    {
                        return status != ERSConsts.FormStatus.PendingApproval.ToValue()
                            && status != ERSConsts.FormStatus.Temporary.ToValue()
                            && status != ERSConsts.FormStatus.Canceled.ToValue()
                            && approvedFinance1Rnos.Contains(h.Rno);
                    }
                    return false;
                }
                return true;
            }).ToList();

            // CashCarrydetail 查詢
            List<CashCarrydetail> detailList = (await _CashCarrydetailRepository.WithDetailsAsync())
                .Where(d => headList.Select(w => w.Rno).Distinct().Contains(d.rno))
                .WhereIf(request.data?.formcode?.Any() == true, d => request.data.formcode.Contains(d.formcode))
                .WhereIf(request.data?.payeeEmplid?.Any() == true, d => request.data.payeeEmplid == d.ref1)
                .ToList();

            // 排除 headList 中 rno 在 detailList 沒有的數據
            headList = headList.Where(h => detailList.Select(d => d.rno).Distinct().Contains(h.Rno)).ToList();

            // 會計簽核日期(起/迄)：
            // 先用 ApprovalFlow(Finance1+Approved) 的 approvedate 篩出符合的 rno，
            // 避免先分頁再過濾造成漏資料
            if (request.data?.signtimeStart.HasValue == true || request.data?.signtimeEnd.HasValue == true)
            {
                var signtimeStartDate = request.data?.signtimeStart?.Date;
                var signtimeEndDate = request.data?.signtimeEnd?.Date;

                var approvalQuery = (await _ApprovalFlowRepository.WithDetailsAsync())
                    .Where(a =>
                        a.stepname == ERSConsts.FinanceSignType.Finance1.ToValue() &&
                        a.status == ERSConsts.FormStatus.Approved.ToValue() &&
                        a.approvedate.HasValue);

                if (signtimeStartDate.HasValue)
                {
                    approvalQuery = approvalQuery.Where(a => a.approvedate.Value.Date >= signtimeStartDate.Value.Date);
                }
                if (signtimeEndDate.HasValue)
                {
                    approvalQuery = approvalQuery.Where(a => a.approvedate.Value.Date <= signtimeEndDate.Value.Date);
                }

                var signtimeRnoSet = approvalQuery
                    .Select(a => a.rno)
                    .Distinct()
                    .ToHashSet();

                headList = headList.Where(h => signtimeRnoSet.Contains(h.Rno)).ToList();
            }

            // 分頁數據處理
            int total = headList.Count;
            var pagedData = headList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

            // 沒有自動拋 SAP 的公司別清單
            List<string> notSapCompanyList = (await _AppConfigRepository.WithDetailsAsync())
                .Where(a => a.key == "not_toSap").Select(b => b.value).FirstOrDefault()
                ?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();

            // AutoMap CashCarryDto
            var cashCarryDtos = _objectMapper.Map<List<CashCarryhead>, List<CashCarryDto>>(pagedData);

            // 1. 批量查询 ApprovalFlow
            var allRnos = cashCarryDtos.Select(x => x.Rno).Distinct().ToList();
            var approvalFlowList = (await _ApprovalFlowRepository.WithDetailsAsync())
                .Where(a => allRnos.Contains(a.rno)
                ).ToList();
            // 按 rno+stepname+status 分组
            var approvalFlowMap = approvalFlowList
                .GroupBy(a => (a.rno, a.stepname, a.status))
                .ToDictionary(g => g.Key, g => g.ToList());
            // 按 rno 分组
            var approvalFlowByRnoMap = approvalFlowList
                .GroupBy(a => a.rno)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 2. 批量查询会计人名
            var acctantIds = cashCarryDtos.Where(x => !string.IsNullOrEmpty(x.Acctant)).Select(x => x.Acctant).Distinct().ToList();
            var employeeNameMap = (await _EmployeeInfoRepository.WithDetailsAsync())
                .Where(e => acctantIds.Contains(e.emplid))
                .ToDictionary(e => e.emplid, e => e.name);

            // 3. 批量查询 CashHead
            var cashHeadMap = (await _CashHeadRepository.WithDetailsAsync())
                .Where(h => allRnos.Contains(h.rno))
                .ToDictionary(h => h.rno, h => h);

            // 4. 批量查询 BDForm
            var allFormCodes = cashHeadMap.Values.Where(h => !string.IsNullOrEmpty(h.formcode)).Select(h => h.formcode).Distinct().ToList();
            var bdFormList = (await _BDFormRepository.WithDetailsAsync())
                .Where(f => allFormCodes.Contains(f.FormCode)).ToList();
            var bdFormMap = bdFormList.ToDictionary(f => f.FormCode, f => f);

            // 5. 批量查询 CashCarrydetail
            var carryDetailList = (await _CashCarrydetailRepository.WithDetailsAsync())
                .Where(d => allRnos.Contains(d.rno)).ToList();
            var carryDetailMap = carryDetailList.GroupBy(d => new { d.rno, d.@ref })
                .ToDictionary(g => g.Key, g => g.ToList());

            // 6. 批量 DeanWay
            var deanWayRnoSet = (await _cashFileRepository.WithDetailsAsync())
                .Where(b => allRnos.Contains(b.rno) && b.isDeanWay == true)
                .Select(b => b.rno).ToHashSet();

            // 7. 构建 headMap 和 headCurrMap
            var headMap = pagedData
                .GroupBy(h => new { rno = h.Rno, @ref = h.Reference })
                .ToDictionary(g => g.Key, g => g.FirstOrDefault()?.PostStatus);

            // 构建 headCurrMap: (rno, ref) => baseCurr
            var headCurrMap = pagedData
                .GroupBy(h => new { rno = h.Rno, @ref = h.Reference })
                .ToDictionary(g => g.Key, g => g.FirstOrDefault()?.BaseCurr);

            // 8. 处理每个 dto
            //  carryNoDetailsMap 的 key 类型，确保一致
            foreach (var dto in cashCarryDtos)
            {
                // 1. 報銷情景
                var carryDetail = carryDetailList.FirstOrDefault(d => d.rno == dto.Rno && d.@ref == dto.Reference && d.CarryItem != 0);
                var detail = query.FirstOrDefault(d => d.rno == dto.Rno && d.seq == carryDetail?.CarryItem);
                dto.scenarioTypeName = detail != null ? detail.senarioname : string.Empty;

                // 2. signtime
                var approvalKey = (dto.Rno, ERSConsts.FinanceSignType.Finance1.ToValue(), ERSConsts.FormStatus.Approved.ToValue());
                ApprovalFlow approvalData = approvalFlowMap.ContainsKey(approvalKey)
                    ? approvalFlowMap[approvalKey].OrderByDescending(x => x.approvedate).FirstOrDefault()
                    : null;
                dto.signtime = approvalData?.approvedate != null ? approvalData.approvedate.Value.ToString("yyyy-MM-dd HH:mm") : null;

                // 3. 會計人員 工號 > 名字
                if (dto.Acctant != null)
                {
                    dto.Acctant = dto.Acctant + "/" + (employeeNameMap.ContainsKey(dto.Acctant) ? employeeNameMap[dto.Acctant] : "");
                }

                // 4. 判断是否way2
                dto.isDeanWay = false;
                if (deanWayRnoSet.Contains(dto.Rno))
                {
                    // 只判断isDeanWay+CashHead状态+CashCarryHead状态
                    CashHead cashHeadCheck = cashHeadMap.ContainsKey(dto.Rno) ? cashHeadMap[dto.Rno] : null;
                    var cashCarryHeadCheck = pagedData.FirstOrDefault(h => h.Rno == dto.Rno && h.Reference == dto.Reference);
                    bool cashHeadStatusOk = cashHeadCheck != null &&
                        (cashHeadCheck.status == ERSConsts.FormStatus.Posted.ToValue() || cashHeadCheck.status == ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue());
                    bool cashCarryHeadStatusOk = cashCarryHeadCheck != null &&
                        cashCarryHeadCheck.PostStatus == ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString();
                    if (cashHeadStatusOk && cashCarryHeadStatusOk)
                    {
                        dto.isDeanWay = true;
                    }
                }

                // 5. CashHead/BDForm
                CashHead head = cashHeadMap.ContainsKey(dto.Rno) ? cashHeadMap[dto.Rno] : null;
                if (head != null && !string.IsNullOrEmpty(head.formcode))
                {
                    dto.Apid = bdFormMap.ContainsKey(head.formcode) ? bdFormMap[head.formcode].SignMenuKey : null;
                    string languageField = System.Globalization.CultureInfo.CurrentCulture.Name switch
                    {
                        "zh-TW" => "FormName",   // 繁體中文
                        "zh-CN" => "FormNameCN", // 簡體中文
                        "en-US" => "FormNameEN", // 英文
                        "vi" => "FormNameVN", // 越南語
                        "es_ES" => "FormNameES", // 西班牙語
                        "cs" => "FormNameCS", // 捷克語
                        _ => "FormNameEN",
                    };
                    var form = bdFormMap.ContainsKey(head.formcode) ? bdFormMap[head.formcode] : null;
                    string switchformname = form != null ? languageField switch
                    {
                        "FormName" => form.FormName,
                        "FormNameCN" => form.GetType().GetProperty("FormNameCN") != null ? (string)form.GetType().GetProperty("FormNameCN").GetValue(form) : form.FormName,
                        "FormNameEN" => form.FormNameEN,
                        "FormNameVN" => form.FormNameVN,
                        "FormNameES" => form.FormNameES,
                        "FormNameCS" => form.GetType().GetProperty("FormNameCS") != null ? (string)form.GetType().GetProperty("FormNameCS").GetValue(form) : form.FormNameEN,
                        _ => form.FormNameEN,
                    } : head.formcode;
                    dto.formname = switchformname;
                    dto.cuser = head.cuser;
                    dto.cname = head.cname;
                    dto.formStatus = head.status;
                    // 新增：根据approvalFlowList判断formStatus
                    var approvalFlowListForRno = approvalFlowByRnoMap.ContainsKey(dto.Rno) ? approvalFlowByRnoMap[dto.Rno] : new List<ApprovalFlow>();
                    var pendingApprovalFlow = approvalFlowListForRno.FirstOrDefault(a => a.status == ERSConsts.FormStatus.PendingApproval.ToValue());
                    if (pendingApprovalFlow != null)
                    {
                        dto.stepName = pendingApprovalFlow.stepname;
                    }
                    else
                    {
                        dto.stepName = null;
                    }
                }
                else
                {
                    dto.Apid = null;
                }

                // 6. 金额赋值
                var key = new { rno = dto.Rno, @ref = dto.Reference };
                List<CashCarrydetail> cadetailList = carryDetailMap.ContainsKey(key) ? carryDetailMap[key] : new List<CashCarrydetail>();
                if (cadetailList.Count > 0)
                {
                    CashCarrydetail cadetail = cadetailList.Where(a =>
                        a.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue() ||
                        a.PostKey == "39").FirstOrDefault();
                    if (cadetail != null)
                    {
                        dto.Actamt = cadetail.Actamt1;
                    }
                    else
                    {
                        dto.Actamt = 0;
                    }
                }
                else
                {
                    dto.Actamt = 0;
                }

                // 7. AutoMap CashCarryDetailDto
                // 使用 carryDetailMap 替换 carryNoDetailsMap
                var carryKey = new { rno = dto.Rno, @ref = dto.Reference };
                dto.cashCarryDetailDtos = carryDetailMap.ContainsKey(carryKey)
                    ? _objectMapper.Map<List<CashCarrydetail>, List<CashCarryDetailDto>>(carryDetailMap[carryKey])
                    : new List<CashCarryDetailDto>();

                // 8. 判斷是否自動拋SAP 控制修改狀態依據
                if (notSapCompanyList.Contains(dto.CompanyCode))
                {
                    dto.SapStatus = true;
                }

                // 9. 给 carryNoDetailsMap 的每个明细赋值 post_status 和 headCurr
                foreach (var detaildto in dto.cashCarryDetailDtos)
                {
                    var postStatus = headMap.ContainsKey(key) ? headMap[key] : null;
                    detaildto.post_status = postStatus;
                    // 赋值 headCurr
                    var headCurr = headCurrMap.ContainsKey(key) ? headCurrMap[key] : null;
                    detaildto.headBaseCurr = headCurr;
                }
            }

            return new Result<List<CashCarryDto>>()
            {
                data = cashCarryDtos,
                // 過濾後、分頁前的總筆數
                total = total
            };
        }

        //更新為已回轉，且加签给回转主管,如果整个单据都被回转，需要返回给申请人
        public async Task<Result<string>> UpdateCashCarryStatus([FromBody] Request<CashCarryStatusDto> request, string userId)
        {
            ApprovalFlow currentFlow = new ApprovalFlow(); //欲儲存的流程

            if (request.data == null)
            {
                return new Result<string>()
                {
                    status = 2,
                    message = L["Invalid data"],
                };
            }

            var cashPaymentDetails = await _CashPaymentDetailRepository.QueryListByRno(request.data.Rno);
            if (cashPaymentDetails.Count > 0)
            {
                return new Result<string>()
                {
                    status = 2,
                    message = L["PaymentListExistsCannotReverse"],
                };
            }

            CashHead cashhead = await _CashHeadRepository.GetByNo(request.data.Rno);
            var FinApproverList = await _FinApproverDomainService.GetPostReviewApprover(cashhead.company, "post_payment", cashhead.deptid, ERSConsts.FinanceSignType.ReverseReview.ToValue());

            if (FinApproverList.data == null || FinApproverList.data.Count == 0)
            {
                return new Result<string>()
                {
                    status = 2,
                    message = L["NeedMaintainSigner"],
                };
            }
            using (var uow = _unitOfWorkManager.Begin())
            {

                //在入账待签核页面签核所有不需要更新表单cashhead的状态
                ApprovalFlow reverseFlow = new ApprovalFlow(); //欲儲存的流程
                Guid newId = Guid.NewGuid(); //產生新的ID
                reverseFlow.SetId(newId); //設定ID
                reverseFlow.rno = cashhead.rno; //報銷單號
                reverseFlow.step = GetMaxStep(cashhead.rno).Result + 1; //簽核步驟順序
                reverseFlow.order = GetMaxOrder(cashhead.rno).Result + 1;
                reverseFlow.stepname = ERSConsts.FinanceSignType.FinanceReverse.ToValue(); //簽核步驟名稱
                reverseFlow.status = ERSConsts.FormStatus.Approved.ToValue(); // 设置状态为 Reject
                reverseFlow.aassignedemplid = userId; // 设置为当前处理人的用户ID
                reverseFlow.assignedname = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.name_a; // 设置签核人姓名
                reverseFlow.assigneddeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.deptid; // 设置签核人部门编号
                reverseFlow.approveremplid = userId;
                reverseFlow.approvername = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.name_a;
                reverseFlow.approverdeptid = _EmployeeInfoRepository.QueryByEmplidOrEngName(userId)
                    .Result.FirstOrDefault()?.deptid;
                reverseFlow.approvedate = DateTime.Now;
                reverseFlow.company = cashhead.company; // 签核公司别
                reverseFlow.cdate = DateTime.Now; // 设置创建时间
                reverseFlow.mdate = DateTime.Now;
                reverseFlow.muser = userId;
                reverseFlow.cuser = userId;
                reverseFlow.count = GetMaxCount(cashhead.rno).Result;
                reverseFlow.comment = request.data.ReverseReason; //簽核意見

                try
                {
                    await _ApprovalFlowRepository.InsertAsync(reverseFlow); //儲存流程
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                    throw;
                }
                await uow.CompleteAsync();
            }
            List<CashCarryhead> data = await _CashCarryheadRepository.GetListByRef(request.data.Rno, request.data.Reference);

            foreach (var CashCarryhead in data)
            {
                if (data != null && CashCarryhead.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Posted.ToString())
                {
                    CashCarryhead.PostStatus = ERSConsts.CashCarryDetailStatusEnum.Reversing.ToString();
                }
                await _CashCarryheadRepository.UpdateManyAsync(data);
            }

            //分批次回转一个单号,需要判断这个单据加签的会计主管,如果是待签核,就不要重复加数据,如果签核同意就要加签,
            List<ApprovalFlow> approvalFlows = (await _ApprovalFlowRepository.WithDetailsAsync()).Where(s => s.rno == cashhead.rno && s.stepname == ERSConsts.FinanceSignType.ReverseReview.ToValue() && s.status == ERSConsts.FormStatus.PendingApproval.ToValue()).Distinct().ToList();
            if (approvalFlows.Count == 0)
            {
                //如果回转，增加财务主管签核人，主管同意之后才能变成reverse
                using (var uok = _unitOfWorkManager.Begin())
                {
                    var result = await _ApprovalFlowDomainService.Value.AddPostReviewer(cashhead, false, false, "post_payment", ERSConsts.FinanceSignType.ReverseReview.ToValue());
                    await uok.CompleteAsync();
                }
            }
            return new Result<string>()
            {
                status = 1,
                message = L["CashCarryStatus Save Sucess"],
            };
        }

        // 更新報銷主表
        private async Task UpdateCashHead(IEnumerable<CashHead> cashHeadQuery, string userId)
        {
            foreach (var cashHead in cashHeadQuery)
            {
                cashHead.status = ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
                cashHead.mdate = DateTime.Now;
                cashHead.muser = userId;

                await _CashHeadRepository.UpdateAsync(cashHead);
            }
        }

        // 更新入賬主表
        private async Task UpdateCashCarryHead(IEnumerable<CashCarryhead> cashCarryHeadQuery, string sAutoNo, string userId)
        {
            foreach (var cashCarryHead in cashCarryHeadQuery)
            {
                cashCarryHead.CarryNo = sAutoNo;
                cashCarryHead.mdate = DateTime.Now;
                cashCarryHead.muser = userId;

                await _CashCarryheadRepository.UpdateAsync(cashCarryHead);
            }
        }

        // 更新入賬明細表
        private async Task UpdateCashCarryDetails(IEnumerable<CashCarrydetail> cashCarryDetailQuery, string sAutoNo, string userId)
        {
            int counter = 1;

            foreach (var cashCarryDetail in cashCarryDetailQuery)
            {
                cashCarryDetail.CarryNo = sAutoNo;
                cashCarryDetail.mdate = DateTime.Now;
                cashCarryDetail.muser = userId;
                cashCarryDetail.item = counter++;

                await _CashCarrydetailRepository.UpdateAsync(cashCarryDetail);
            }
        }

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

        public async Task<bool> isDeanWay(string rno)
        {
            List<CashFile> query = (await _cashFileRepository.WithDetailsAsync()).Where(b => b.rno == rno && b.isDeanWay == true).ToList();
            if (query.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}

