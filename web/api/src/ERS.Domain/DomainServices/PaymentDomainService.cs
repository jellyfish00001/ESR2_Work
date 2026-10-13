using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Payment;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.Entities.Company;
using ERS.Entities.Payment;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using ERS.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.International.Converters.TraditionalChineseToSimplifiedConverter;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using SharpCifs.Util.Sharpen;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class PaymentDomainService : CommonDomainService, IPaymentDomainService
    {
        private IAutoNoRepository _AutoNoRepository;
        private IMinioRepository _MinioRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IEmpchsRepository _EmpchsRepository;
        private ICashPaymentDetailRepository _CashPaymentDetailRepository;
        private ICashHeadRepository _CashHeadRepository;
        private ICashDetailRepository _CashDetailRepository;
        private IObjectMapper _ObjectMapper;
        private IMinioDomainService _MinioDomainService;
        private ICashFileRepository _CashFileRepository;
        private IFinreviewRepository _FinreviewRepository;
        private IMailtemplateRepository _MailtemplateRepository;
        private IAppConfigRepository _AppConfigRepository;
        private ICompanyRepository _CompanyRepository;
        private IInvoiceRepository _InvoiceRepository;
        private IInvoiceDomainService _InvoiceDomainService;
        private IConfiguration _Configuretion;
        private Common.EmailHelper _EmailHelper;
        private IMinioDomainService _minioDomainService;
        private ICashPaymentHeadRepository _cashPaymentHeadRepository;
        private ICashPaymentDetailRepository _cashPaymentDetailRepository;
        private ICashCarrydetailRepository _CashCarrydetailRepository;
        private IBDFormRepository _BDFormRepository;
        private IApprovalFlowRepository _approvalFlowRepository;
        private ICashAmountRepository _cashAmountRepository;
        private ICompanyRepository _companyRepository;
        private IBankinfoRepository _bankinfoRepository;
        private IEmpOrgRepository _empOrgRepository;
        private ICashCarryheadRepository _cashCarryheadRepository;
        private IMailDomainService _mailDomainService;
        private IBDContactWindowRepository _BDContactWindowRepository;
        private IMailLogRepository _MailLogRepository;
        private IProxyRepository _proxyRepository;
        public PaymentDomainService(
            IAutoNoRepository AutoNoRepository,
            IMinioRepository MinioRepository,
            IEmployeeInfoRepository EmployeeInfoRepository,
            ICashPaymentDetailRepository CashPaymentDetailRepository,
            ICashHeadRepository CashHeadRepository,
            ICashDetailRepository CashDetailRepository,
            IObjectMapper ObjectMapper,
            IMinioDomainService MinioDomainService,
            ICashFileRepository CashFileRepository,
            IFinreviewRepository FinreviewRepository,
            IMailtemplateRepository MailtemplateRepository,
            IAppConfigRepository AppConfigRepository,
            ICompanyRepository CompanyRepository,
            IInvoiceRepository InvoiceRepository,
            IEmpchsRepository EmpchsRepository,
            IInvoiceDomainService InvoiceDomainService,
            Common.EmailHelper EmailHelper,
            IConfiguration Configuretion,
            IMinioDomainService minioDomainService,
            ICashPaymentHeadRepository cashPaymentHeadRepository,
            ICashCarrydetailRepository cashCarrydetailRepository,
            IBDFormRepository bDFormRepository,
            IApprovalFlowRepository approvalFlowRepository,
            ICashAmountRepository cashAmountRepository,
            ICompanyRepository companyRepository,
            IBankinfoRepository bankinfoRepository,
            IEmpOrgRepository empOrgRepository,
            ICashCarryheadRepository cashCarryheadRepository,
            IMailDomainService mailDomainService,
            ICashPaymentDetailRepository cashPaymentDetailRepository,
            IBDContactWindowRepository BDContactWindowRepository,
            IMailLogRepository MailLogRepository,
            IProxyRepository proxyRepository)
        {
            _AutoNoRepository = AutoNoRepository;
            _MinioRepository = MinioRepository;
            _EmployeeInfoRepository = EmployeeInfoRepository;
            _CashPaymentDetailRepository = CashPaymentDetailRepository;
            _CashHeadRepository = CashHeadRepository;
            _CashDetailRepository = CashDetailRepository;
            _ObjectMapper = ObjectMapper;
            _MinioDomainService = MinioDomainService;
            _CashFileRepository = CashFileRepository;
            _FinreviewRepository = FinreviewRepository;
            _MailtemplateRepository = MailtemplateRepository;
            _AppConfigRepository = AppConfigRepository;
            _CompanyRepository = CompanyRepository;
            _InvoiceRepository = InvoiceRepository;
            _EmpchsRepository = EmpchsRepository;
            _InvoiceDomainService = InvoiceDomainService;
            _Configuretion = Configuretion;
            _EmailHelper = EmailHelper;
            _minioDomainService = minioDomainService;
            _cashPaymentHeadRepository = cashPaymentHeadRepository;
            _CashCarrydetailRepository = cashCarrydetailRepository;
            _BDFormRepository = bDFormRepository;
            _approvalFlowRepository = approvalFlowRepository;
            _cashAmountRepository = cashAmountRepository;
            _companyRepository = companyRepository;
            _bankinfoRepository = bankinfoRepository;
            _empOrgRepository = empOrgRepository;
            _cashCarryheadRepository = cashCarryheadRepository;
            _mailDomainService = mailDomainService;
            _cashPaymentDetailRepository = cashPaymentDetailRepository;
            _BDContactWindowRepository = BDContactWindowRepository;
            _MailLogRepository = MailLogRepository;
            _proxyRepository = proxyRepository;
        }
        /// <summary>
        /// 生成付款清单
        /// </summary>
        /// <param name="excelFile">上传的Excel文件</param>
        /// <param name="generateListDto">用户选择的参数</param>
        ///

        public async Task<Result<string>> GeneratePaylist(IFormCollection formCollection, string userId, string token)
        {
            string area = await _minioDomainService.GetMinioArea(userId);
            string company = formCollection["company"].ToString().Trim();
            string paymentdate = formCollection["paymentdate"].ToString().Trim();
            string identification = formCollection["identification"].ToString().Trim();
            var excelFile = formCollection.Files.FirstOrDefault();
            Result<string> result = new Result<string>();
            result.status = 2;
            bool bankinfoCheck = true;
            List<CashPaymentDetail> cashPaymentDetails = new List<CashPaymentDetail>();
            if (string.IsNullOrEmpty(company))
            {
                result.message = L["CompanyEmpty"];
                return result;
            }
            if (string.IsNullOrEmpty(identification))
            {
                result.message = L["IdentificationEmpty"];
                return result;
            }
            string fileName = excelFile.FileName;
            //獲取不需要銀行別信息的公司
            AppConfig appConfig = await _AppConfigRepository.GetValue("no_needBankInfo");
            if (appConfig != null)
            {
                if (appConfig.value.Contains(company))
                {
                    bankinfoCheck = false;
                }
            }
            //判断是否为excel文件
            if (fileName.ToLower().EndsWith(".xls") || fileName.ToLower().EndsWith(".xlsx"))
            {
                //读取Excel文件转为DataTable
                DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile, 2);
                var list = dt.Rows.Cast<DataRow>().Select((s, i) => new
                {
                    emplid = (s[0].ToString().Trim() == string.Empty && s[6].ToString().Trim().Contains('-') && s[6].ToString().Trim().Split('-').Length > 2) ? s[6].ToString().Trim().Split('-')[2] : s[0].ToString().Trim(),//Employee ID
                    amount = s[1].ToString().Trim(),//Amount
                    summons = s[2].ToString().Trim(),//Summons
                    postingdate = s[3].ToString().Trim(),//Posting date
                    rno = s[4].ToString().Trim(),//Request No
                    reference = s[5].ToString().Trim(),//Reference
                    content = s[6].ToString().Trim(),//content
                    paymentdate = s[7].ToString().Trim(),// PaymentDate
                    paymentmethod = s[8].ToString().Trim(),// PaymentMethod
                    acctant = s[9].ToString().Trim(),// 入帳會計
                    paymentcurr = s[10].ToString().Trim()//付款幣別
                }).ToList();
                if (list.Count() == 0)
                {
                    result.message = L["ExcelEmpty"];
                    return result;
                }
                // 產生 list 後，加入以下校驗
                var paymentCurrList = list.Select(x => x.paymentcurr).ToList();
                bool allEmpty = paymentCurrList.All(string.IsNullOrEmpty);
                bool allSame = !allEmpty && paymentCurrList.All(x => x == paymentCurrList[0]);
                if (!(allEmpty || allSame))
                {
                    result.message = L["PaymentCurrency"];
                    return result;
                }
                //判断所有单据状态为入账已簽核  只看存在ERS的單據狀態,不存在的不管（CN）
                //TW  要判斷所有單據必須在ERS
                BDCompanyCategory companyCategory = await _companyRepository.GetCompanyByCode(company);
                var headquery = (await _CashHeadRepository.WithDetailsAsync()).Where(w => list.Select(w => w.rno).Contains(w.rno)).AsNoTracking().ToList();

                // 判断所有单据是否都在ERS
                var ersRnos = headquery.Select(h => h.rno).ToHashSet();
                var notInErs = list.Where(x => !ersRnos.Contains(x.rno)).ToList();

                // 收集所有重复的rno
                List<string> duplicateRnos = new List<string>();
                foreach (var data in headquery)
                {
                    var cashPaymentData = (
                                 from x in (await _CashPaymentDetailRepository.WithDetailsAsync())
                                 join y in (await _cashPaymentHeadRepository.WithDetailsAsync())
                                     on x.SysNo equals y.SysNo
                                 where x.Rno == data.rno
                                    && y.Status != ERSConsts.FormStatus.Rejected.ToValue()
                                 select x
                             ).FirstOrDefault();
                    if (cashPaymentData != null)
                    {
                        var rnoLabel = L["RnoLabel"] != null ? L["RnoLabel"].ToString() : "Rno";
                        var sysnoLabel = L["SysnoLabel"] != null ? L["SysnoLabel"].ToString() : "Sysno";
                        duplicateRnos.Add($"{rnoLabel}:{data.rno},({sysnoLabel}:{cashPaymentData.SysNo})");
                    }
                }
                if (duplicateRnos.Count > 0)
                {
                    result.message += L["RnoMsg"] + "\n";
                    result.message += string.Join("\n", duplicateRnos) + "\n";
                    return result;
                }
                //獲取不自動拋Sap的公司，這些公司的單據狀態只要簽核同意即可付款，先不開放
                List<CashHead> notApprovedList = new List<CashHead>();
                bool isNotToSap = false;
                AppConfig NotToSapConfig = await _AppConfigRepository.GetValue("not_toSap");
                if (NotToSapConfig != null)
                {
                    if ((bool)(NotToSapConfig?.value?.ToString().Split(",").ToList().Contains(company)))
                    {
                        isNotToSap = true;
                        notApprovedList = headquery
                        .Where(h => h.status != ERSConsts.FormStatus.Approved.ToValue() && h.status != ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue()).ToList();
                        if (notApprovedList.Count() > 0)
                        {

                            notApprovedList.ForEach(n =>
                            {
                                Console.WriteLine(n.rno, n.status);
                                result.message += string.Format(L["RnoStatusError"], n.rno, n.status) + "\n";
                            });
                            return result;
                        }
                    }
                }
                if (!isNotToSap)
                {
                    var notPostedList = headquery
                    .Where(h => h.status != ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue())
                    .Select(h => new { h.rno, h.status })
                    .ToList();
                    if (notPostedList.Count() > 0)
                    {

                        notPostedList.ForEach(n =>
                        {
                            Console.WriteLine(n.rno, n.status);
                            result.message += string.Format(L["RnoStatusError"], n.rno, n.status) + "\n";
                        });
                        return result;
                    }
                }
                // 入賬狀態必須為 Posted 或 NoNeeDPost
                string postedStatus = ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
                string noNeedPostStatus = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString();
                var invalidCarryHeadRnos = new List<string>();
                foreach (string rno in list.Select(x => x.rno).Where(r => !string.IsNullOrWhiteSpace(r)).Distinct())
                {
                    List<CashCarryhead> carryHeads = await _cashCarryheadRepository.GetListByRno(rno);
                    bool allValid = carryHeads.Count > 0
                        && carryHeads.All(h => h.PostStatus == postedStatus || h.PostStatus == noNeedPostStatus);
                    if (!allValid)
                    {
                        invalidCarryHeadRnos.Add(rno);
                    }
                }
                if (invalidCarryHeadRnos.Count > 0)
                {
                    result.message = L["VerifyCarryHeadPostStatus"];
                    result.message += "\n" + string.Join("\n", invalidCarryHeadRnos);
                    return result;
                }

                string currency = "RMB";
                switch (companyCategory.BaseCurrency)
                {
                    case "RMB":
                        currency = "CNY";
                        break;
                    case "NTD":
                        currency = "TWD";
                        break;
                    default:
                        currency = companyCategory.BaseCurrency;
                        break;
                }
                // 只取每个emplid最新生效日期的银行信息
                var allBankInfos = (await _bankinfoRepository.WithDetailsAsync())
                    .Where(w => list.Select(x => x.emplid).Contains(w.emplid) && w.currency == currency)
                    .ToList();
                var accountquery = allBankInfos
                    .GroupBy(w => w.emplid)
                    .Select(g => g.OrderByDescending(x => x.bankEffdt).First())
                    .ToList();

                var employeequery = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => list.Select(w => w.emplid).Contains(w.emplid)).AsNoTracking().ToList();
                var pamentdatelist = list.Select(w => w.paymentdate).ToList();
                //读取Excel当中数据
                for (int i = 0; i < list.Count; i++)
                {
                    CashPaymentDetail cashPaylist = new CashPaymentDetail();
                    //PaymentDay默认为选中的值
                    string strPaymentDay = "";
                    if (pamentdatelist.Count > 0 && !string.IsNullOrEmpty(paymentdate.ToString()))
                    {
                        if (!IsDate(paymentdate))
                        {
                            result.message += L["IncorrectDate"] + "\n";
                        }
                        strPaymentDay = Convert.ToDateTime(paymentdate).ToString("yyyy/MM/dd");
                    }
                    else
                    {
                        strPaymentDay = list[i].paymentdate;
                    }
                    //对paymentdate做时间合法性校验
                    if (!IsDate(strPaymentDay))
                    {
                        result.message += L["IncorrectDate"] + "\n";
                    }
                    cashPaylist.PaymentDate = Convert.ToDateTime(strPaymentDay);
                    cashPaylist.PaymentMethod = list[i].paymentmethod.ToString();
                    cashPaylist.PaymentId = list[i].acctant.ToString();
                    cashPaylist.PaymentCurr = list[i].paymentcurr.ToString();
                    int a = i + 1;
                    if (string.IsNullOrEmpty(list[i].amount.ToString()))//|| !IsNumber(list[i].amount.ToString())
                    {
                        result.message += string.Format(L["ExcelAmountEmpty"], i + 1) + "\n";
                    }
                    cashPaylist.Amt = Convert.ToDecimal(list[i].amount);
                    if (string.IsNullOrEmpty(list[i].summons))
                    {
                        result.message += string.Format(L["ExcelSummonsEmpty"], i + 1) + "\n";
                    }
                    cashPaylist.DocNo = list[i].summons;
                    //对postingdate做时间合法性校验
                    if (!IsDate(list[i].postingdate) && list[i].postingdate == string.Empty)
                    {
                        result.message += L["IncorrectDate"] + "\n";
                    }
                    cashPaylist.PostDate = Convert.ToDateTime(list[i].postingdate);
                    var strFormcode = headquery.Where(w => w.rno == (list[i].rno.IndexOf("-") < 0 ? list[i].rno : list[i].rno.Substring(0, list[i].rno.IndexOf("-")))).Select(w => w.formcode).FirstOrDefault();
                    if (list[i].content == string.Empty)
                    {
                        result.message += string.Format(L["ContentEmpty"], i + 1) + "\n";
                    }
                    string[] content = list[i].content.ToString().Trim().Split('-');
                    string payemplid = list[i].emplid;
                    var empdata = (from x in accountquery
                                   from y in employeequery
                                   where
                                   x.emplid == y.emplid &&
                                   x.emplid == payemplid
                                   select new
                                   {
                                       emplid = x.emplid,
                                       account = "",
                                       bank = x.bankDesc,
                                       deptid = y.deptid,
                                       cname = y.name,
                                       scname = ""
                                   }).ToList();

                    // 檢查銀行別公司site
                    if (bankinfoCheck)
                    {
                        if (empdata.Count > 0)
                        {
                            cashPaylist.DeptId = empdata.Where(w => w.emplid == list[i].emplid).Select(w => w.deptid).FirstOrDefault();
                            cashPaylist.ScName = empdata.Where(w => w.emplid == list[i].emplid).Select(w => w.cname).FirstOrDefault();
                            cashPaylist.Bank = empdata.Select(w => w.bank).FirstOrDefault();
                            //银行卡号
                            cashPaylist.PayeeAccount = empdata.Select(w => w.account).FirstOrDefault();

                            // 分别校验银行账号和户名
                            if (string.IsNullOrEmpty(cashPaylist.Bank))
                            {
                                result.message += string.Format(L["PayeeAccountEmpty"], i + 1) + "\n";
                            }
                            if (string.IsNullOrEmpty(cashPaylist.ScName))
                            {
                                result.message += string.Format(L["ScNameEmpty"], i + 1) + "\n";
                            }
                        }
                        else
                        {
                            // 申請人沒有銀行別
                            var emp = employeequery.FirstOrDefault(e => e.emplid == list[i].emplid);
                            var bank = accountquery.FirstOrDefault(b => b.emplid == list[i].emplid);
                            if (emp != null && bank == null)
                            {
                                cashPaylist.DeptId = emp.deptid;
                                cashPaylist.ScName = emp.name ?? emp.name_a;
                                cashPaylist.Bank = ERSConsts.NO_Bank;
                                cashPaylist.PayeeAccount = string.Empty;
                            }
                            else if (emp == null)
                            {
                                result.message += string.Format(L["EmplidNotExistIExcel"], i + 2 + "-" + list[i].emplid) + "\n";
                            }
                            else
                            {
                                result.message += string.Format(L["ScNameOrBankAccountNotExist"], i + 1) + "\n";
                            }
                        }
                    }
                    else
                    {
                        cashPaylist.DeptId = employeequery.Where(w => w.emplid == list[i].emplid).Select(w => w.deptid).FirstOrDefault();
                        cashPaylist.ScName = employeequery.Where(w => w.emplid == list[i].emplid).Select(w => w.name).FirstOrDefault();
                        cashPaylist.Bank = ERSConsts.NO_Bank;
                        cashPaylist.PayeeAccount = string.Empty;
                    }
                    string rno = list[i].rno.Trim();
                    string docno = list[i].summons.Trim();

                    // 收集所有重复的rno（明细层）
                    if (!String.IsNullOrEmpty(rno))
                    {
                        var query = (await _CashPaymentDetailRepository.WithDetailsAsync()).Where(w => w.Rno == rno).ToList();
                        List<string> detailDuplicateRnos = new List<string>();
                        if (query.Count > 0)
                        {
                            foreach (var item in query)
                            {
                                var status = (await _cashPaymentHeadRepository.WithDetailsAsync())
                                    .Where(w => w.SysNo == item.SysNo && w.Status != ERSConsts.FormStatus.Rejected.ToValue())
                                    .ToList();
                                if (status.Count > 0)
                                {
                                    if (await _CashPaymentDetailRepository.IsExistSysNo(rno))
                                    {
                                        var rnoLabel = L["RnoLabel"] != null ? L["RnoLabel"].ToString() : "Rno";
                                        var sysnoLabel = L["SysnoLabel"] != null ? L["SysnoLabel"].ToString() : "Sysno";
                                        detailDuplicateRnos.Add($"{rnoLabel}:{rno}({sysnoLabel}:{item.SysNo})");
                                    }
                                }
                            }
                        }
                        if (detailDuplicateRnos.Count > 0)
                        {
                            result.message += L["RnoMsg"] + "\n";
                            result.message += string.Join("\n", duplicateRnos) + "\n";
                            return result;
                        }
                    }
                    if (strFormcode != null && strFormcode != string.Empty)
                    {
                        cashPaylist.FormCode = strFormcode;
                    }
                    cashPaylist.SysNo = "";
                    cashPaylist.SysItem = a;
                    cashPaylist.Seq = a.ToString();
                    cashPaylist.PayeeId = payemplid;
                    cashPaylist.Amt = Convert.ToDecimal(list[i].amount);
                    cashPaylist.Usage = L["Usage"];
                    cashPaylist.DocNo = list[i].summons;
                    cashPaylist.PostDate = Convert.ToDateTime(Convert.ToDateTime(list[i].postingdate).ToString("yyyy/MM/dd"));
                    cashPaylist.Rno = list[i].rno;
                    cashPaylist.Contnt = list[i].content;
                    cashPaylist.BaseCurr = (await _CashHeadRepository.GetBCurrency(list[i].rno));
                    cashPaylist.cuser = userId;
                    cashPaylist.cdate = System.DateTime.Now;
                    cashPaylist.company = company;
                    cashPaylist.Identification = identification;
                    cashPaylist.Stat = "N";
                    cashPaymentDetails.Add(cashPaylist);
                }
                if (!string.IsNullOrEmpty(result.message))
                {
                    return result;
                }
                //用單號分組 判斷 金額是否和申請金額一致
                string errorRno = string.Empty;
                var groupedRno = cashPaymentDetails.GroupBy(x => new { x.Rno }).Select(g => g.ToList()).ToList();
                for (int i = 0; i < groupedRno.Count; i++)
                {
                    var group = groupedRno[i];
                    //不在ERS的不校驗
                    if (notInErs.Contains(group[0].Rno) || string.IsNullOrEmpty(group[0].Rno))
                    {
                        continue;
                    }
                    //获取申请单的申请金额
                    CashAmount cashAmount = await _cashAmountRepository.GetByNo(group[0].Rno);
                    decimal applyAmt = cashAmount != null ? cashAmount.actamt : 0;
                    decimal forAmt = cashAmount != null ? cashAmount.forexamount : 0;//外币金额
                    decimal paymnetAmt = group.Sum(x => x.Amt);
                    if (applyAmt != paymnetAmt)
                    {
                        if (forAmt != paymnetAmt)
                        {
                            errorRno += group[0].Rno + " ";
                        }
                    }

                }
                //有金額不一致的錯誤單號
                if (!string.IsNullOrEmpty(errorRno))
                {
                    result.message = string.Format(L["PaymentRnoAmountErrorMsg"], errorRno);
                    return result;
                }
                //分组
                var grouped = cashPaymentDetails
                 .GroupBy(x => new { x.Bank, x.PaymentDate })
                 .Select(g => g.ToList())
                 .ToList();
                List<CashPaymentHead> cashPaymentHeads = new List<CashPaymentHead>();
                string fileNo = String.Empty;
                string Rno = String.Empty;
                for (int i = 0; i < grouped.Count; i++)
                {
                    //sysNo
                    string sRno = await _AutoNoRepository.CreatePaymentNo();
                    if (i == 0)
                    {
                        fileNo = sRno;
                    }
                    Rno += sRno + " ";
                    var group = grouped[i];
                    CashPaymentHead cashPaymentHead = new CashPaymentHead();
                    // 用第一个明细赋值
                    var first = group[0];
                    cashPaymentHead.company = company;
                    cashPaymentHead.SysNo = sRno;
                    cashPaymentHead.SysItem = i + 1;
                    cashPaymentHead.Bank = first.Bank;
                    cashPaymentHead.PaymentDate = first.PaymentDate;
                    cashPaymentHead.Amt = group.Sum(x => x.Amt); // 金额合计
                    cashPaymentHead.Identification = first.Identification;
                    cashPaymentHead.PaymentStatus = "";
                    cashPaymentHead.PaymentDocNo = "";
                    cashPaymentHead.Status = ERSConsts.FormStatus.Temporary.ToValue();
                    cashPaymentHeads.Add(cashPaymentHead);
                    for (int j = 0; j < group.Count; j++)
                    {
                        group[j].SysNo = sRno;
                        group[j].SysItem = i + 1;
                        group[j].Seq = (j + 1).ToString();
                    }
                }
                //保存上传的文件
                CashFile cashFile = new CashFile();
                cashFile.rno = fileNo;
                cashFile.seq = 1;
                cashFile.item = 1;
                cashFile.filetype = excelFile.ContentType;
                string objectName = "";
                string path = "";
                using (var steam = excelFile.OpenReadStream())
                {
                    string safeFileName = Path.GetFileName(fileName);
                    objectName = DateTime.Now.ToString("yyyyMM") + "/payment/" + company + "/" + fileNo + "/" + safeFileName;
                    await _MinioRepository.PutObjectAsync(objectName, steam, excelFile.ContentType, area);
                }
                path = objectName;
                cashFile.path = objectName;
                cashFile.filename = fileName;
                string TOFN = fileName.Substring(fileName.LastIndexOf("\\") + 1);
                cashFile.tofn = TOFN;
                cashFile.ishead = "Y";
                cashFile.company = company;
                cashFile.formcode = "CASH_P";
                cashFile.cuser = userId;
                cashFile.cdate = System.DateTime.Now;
                await _CashFileRepository.InsertAsync(cashFile);
                //保存数据
                await _cashPaymentHeadRepository.InsertManyAsync(cashPaymentHeads);
                await _CashPaymentDetailRepository.InsertManyAsync(cashPaymentDetails);

                result.data = Rno;
                result.status = 1;
            }
            return result;
        }
        /// <summary>
        /// 暂存付款清单查询
        /// <param name="request">data：当前登录人</param>
        public async Task<Result<List<CashPaymentHeadDto>>> QueryPageTemporaryList(Request<string> request, string userId)
        {
            Result<List<CashPaymentHeadDto>> result = new Result<List<CashPaymentHeadDto>>();
            result.status = 2;
            List<CashPaymentHead> cashPaymentHeads = (await _cashPaymentHeadRepository.WithDetailsAsync())
                .Where(w => w.Status == ERSConsts.FormStatus.Temporary.ToValue() && w.cuser == userId).ToList();
            int pageIndex;
            int pageSize;
            if (request.pageIndex <= 0 || request.pageSize <= 0 || request.pageIndex.ToString().IsNullOrEmpty() || request.pageSize.ToString().IsNullOrEmpty())
            {
                pageIndex = 1;
                pageSize = 10;
            }
            else
            {
                pageIndex = request.pageIndex;
                pageSize = request.pageSize;
            }
            result.total = cashPaymentHeads.Count;
            cashPaymentHeads = cashPaymentHeads.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            List<CashPaymentHeadDto> cashPaymentHeadDtos = _ObjectMapper.Map<List<CashPaymentHead>, List<CashPaymentHeadDto>>(cashPaymentHeads);
            result.status = 1;
            result.data = cashPaymentHeadDtos;
            return result;
        }
        /// <summary>
        /// 送簽付款清单（按单号）
        /// </summary>
        public async Task<Result<string>> SubmitPaylist(List<string> sysno, string userId)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            List<CashPaymentHead> cashPaymentHeads = (await _cashPaymentHeadRepository.QueryPayListBySysNo(sysno));
            List<string> companys = cashPaymentHeads.Select(w => w.company).Distinct().ToList();
            //暫存狀態才可以送出
            var notTemporaryList = cashPaymentHeads
                .Where(h => h.Status != ERSConsts.FormStatus.Temporary.ToValue())
                .Select(h => new { h.SysNo, h.Status })
                .ToList();
            if (notTemporaryList.Count() > 0)
            {
                notTemporaryList.ForEach(n =>
                {
                    Console.WriteLine(n.SysNo, n.Status);
                    result.message += string.Format(L["RnoStatusError"], n.SysNo, n.Status) + "\n";
                });
                return result;
            }
            List<CashPaymentDetail> cashPaymentDetails = (await _CashPaymentDetailRepository.QueryPayListBySysNo(sysno));
            if (cashPaymentHeads.Count <= 0 || cashPaymentDetails.Count <= 0)
            {
                result.message = L["SaveFailMsg"] + ": " + "";
                return result;
            }

            // 入賬狀態必須為Posted或NoNeeDPost
            string postedStatus = ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
            string noNeedPostStatus = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString();
            var invalidCarryHeadRnos = new List<string>();
            foreach (string rno in cashPaymentDetails.Select(d => d.Rno).Where(r => !string.IsNullOrWhiteSpace(r)).Distinct())
            {
                List<CashCarryhead> carryHeads = await _cashCarryheadRepository.GetListByRno(rno);
                bool allValid = carryHeads.Count > 0
                    && carryHeads.All(h => h.PostStatus == postedStatus || h.PostStatus == noNeedPostStatus);
                if (!allValid)
                {
                    invalidCarryHeadRnos.Add(rno);
                }
            }
            if (invalidCarryHeadRnos.Count > 0)
            {
                result.message = L["VerifyCarryHeadPostStatus"];
                result.message += "\n" + string.Join("\n", invalidCarryHeadRnos);
                return result;
            }

            //检验申请单据状态
            List<CashHead> cashHeads = (await _CashHeadRepository.WithDetailsAsync())
                    .Where(w => cashPaymentDetails.Select(h => h.Rno).Contains(w.rno)).ToList();
            //獲取不自動拋Sap的公司，這些公司的單據狀態只要簽核同意即可付款，先不開放
            List<CashHead> notApprovedList = new List<CashHead>();
            bool isNotToSap = false;
            AppConfig NotToSapConfig = await _AppConfigRepository.GetValue("not_toSap");
            List<string> notToSapCompanies = new List<string>();
            List<string> autoToSapCompanies = new List<string>();
            if (NotToSapConfig != null)
            {
                notToSapCompanies = NotToSapConfig?.value?.ToString().Split(",").ToList();
            }
            foreach (var company in companys)
            {
                if (notToSapCompanies.Contains(company))
                {
                    if (!isNotToSap)//提示一次
                    {
                        isNotToSap = true;
                        notApprovedList = cashHeads
                        .Where(h => h.status != ERSConsts.FormStatus.Approved.ToValue() && h.status != ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue() && notToSapCompanies.Contains(h.company)).ToList();
                        if (notApprovedList.Count() > 0)
                        {

                            notApprovedList.ForEach(n =>
                            {
                                Console.WriteLine(n.rno, n.status);
                                result.message += string.Format(L["RnoStatusError"], n.rno, n.status) + "\n";
                            });
                            return result;
                        }
                    }
                }
                else
                {
                    autoToSapCompanies.Add(company);
                }
            }
            if (!isNotToSap && autoToSapCompanies.Count > 0)
            {

                //已确认入账的单据才可以送出
                var notPostedList = cashHeads
                    .Where(h => h.status != ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue() & autoToSapCompanies.Contains(h.company))
                    .Select(h => new { h.rno, h.status })
                    .ToList();
                if (notPostedList.Count() > 0)
                {
                    notPostedList.ForEach(n =>
                    {
                        result.message += string.Format(L["RnoStatusError"], n.rno, n.status) + "\n";
                    });
                    return result;
                }
            }

            List<string> cnRno = new List<string>();
            List<string> sysNos = new List<string>();
            //获取PaymentRun 签核主管，根据(上传人)PaymentRun会计
            foreach (CashPaymentHead cashPaymentHead in cashPaymentHeads)
            {
                //CN直接修改為已付款
                BDCompanyCategory companyCategory = await _companyRepository.GetCompanyByCode(cashPaymentHead.company);
                if (companyCategory.Area.Equals("CN") || companyCategory.Area.Equals("MY"))
                {
                    cashPaymentHead.Status = ERSConsts.FormStatus.Approved.ToValue();
                    cashPaymentHead.muser = userId;
                    cashPaymentHead.mdate = System.DateTime.Now;
                    cnRno.AddRange(cashPaymentDetails.Where(w => w.SysNo == cashPaymentHead.SysNo).Select(g => g.Rno).ToList());
                    sysNos.Add(cashPaymentHead.SysNo);

                    //更新入账明细的sysno
                    HashSet<string> processedRnos = new HashSet<string>();
                    List<CashPaymentDetail> cashPaymentDetails1 = cashPaymentDetails.Where(w => w.SysNo == cashPaymentHead.SysNo).ToList();
                    foreach (var detail1 in cashPaymentDetails1)
                    {
                        // List<CashCarryhead> cashCarryhead = await _cashCarryheadRepository.GetByDocno(detail1.DocNo, detail1.Rno);
                        List<CashCarryhead> cashCarryhead = await _cashCarryheadRepository.GetListByRno(detail1.Rno);
                        foreach (var carry in cashCarryhead)
                        {
                            carry.SysNo = detail1.SysNo;
                        }
                        await _cashCarryheadRepository.UpdateManyAsync(cashCarryhead);
                        //更新表单付款日期
                        if (!processedRnos.Contains(detail1.Rno))
                        {
                            processedRnos.Add(detail1.Rno);
                            CashHead cashHead = await _CashHeadRepository.GetByNo(detail1.Rno);
                            if (cashHead != null)
                            {
                                cashHead.payment = detail1.PaymentDate;
                                await _CashHeadRepository.UpdateAsync(cashHead);
                            }

                        }
                    }
                    continue;
                }
                //查詢入賬主管簽核層級
                string AssignedEmplid = string.Empty;
                List<FinancialApprover> financialApprovers = (await _FinreviewRepository.WithDetailsAsync())
                    .Where(w => w.company == cashPaymentHead.company
                                && w.category == ERSConsts.FinancialApproverType.PostPayment.ToValue()
                                && w.plant.Trim().ToUpper() == "ALL"
                                && w.step_name == ERSConsts.FinanceSignType.PaymentReview.ToValue()).ToList();
                if (financialApprovers.Any())
                {
                    FinancialApprover financialApprover = financialApprovers[0];
                    if (string.IsNullOrEmpty(financialApprover.approver_emplid))
                    {
                        EmployeeInfo employee = await _EmployeeInfoRepository.QueryByEmplid(cashPaymentHead.cuser);
                        EmpOrg empOrg = await _empOrgRepository.GetDeptid(employee.deptid);
                        AssignedEmplid = empOrg.manager_id;
                        if (financialApprover.signlevel == "7")
                        {
                            while (empOrg.tree_level >= 7)
                            {
                                if (empOrg != null)
                                {
                                    AssignedEmplid = empOrg.manager_id;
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
                                    AssignedEmplid = empOrg.manager_id;
                                }
                                empOrg = await _empOrgRepository.GetDeptid(empOrg.uporg_code_a);
                            }
                        }
                    }
                    else
                    {
                        AssignedEmplid = financialApprover.approver_emplid;
                    }
                }
                else
                {
                    result.message = string.Format(L["PaymentReviewNotFound"], cashPaymentHead.company);
                    return result;
                }
                EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(AssignedEmplid);
                cashPaymentHead.Status = ERSConsts.FormStatus.PendingApproval.ToValue();
                //放入签核主管
                cashPaymentHead.AssignedEmplid = employeeInfo.emplid;
                cashPaymentHead.AssignedName = employeeInfo.name_a;
                cashPaymentHead.muser = userId;
                cashPaymentHead.mdate = System.DateTime.Now;

                CashHead head = cashHeads.FirstOrDefault();
                MailParam mailParam = new MailParam
                {
                    company = head.company,
                    formcode = head.formcode,
                    rno = head.rno,
                    signUser = employeeInfo.emplid,
                    cuser = userId,
                };
                try
                {
                    await _mailDomainService.PayMentPendingApprovalEmail(mailParam);
                }
                catch (Exception ex)
                {
                    await sendMailExceptionLog(head.rno, ex, head.company, head.formcode, employeeInfo.emplid, "SubmitPaylist-付款提交通知主管签核", "SubmitPaylist");
                }
            }
            foreach (var cashHead in cashHeads)
            {
                cashHead.status = cnRno.Contains(cashHead.rno) ? ERSConsts.FormStatus.PaymentApproved.ToValue() : ERSConsts.FormStatus.PendingPaymentApproval.ToValue();
                cashHead.muser = userId;
                cashHead.mdate = System.DateTime.Now;
            }
            await _cashPaymentHeadRepository.UpdateManyAsync(cashPaymentHeads);
            await _CashHeadRepository.UpdateManyAsync(cashHeads);
            //發送已付款郵件
            if (sysNos.Any())
            {
                List<CashPaymentDetail> paymetDetailList = cashPaymentDetails.Where(w => sysNos.Contains(w.SysNo)).ToList();
                // 同一批次同一收款人只发送一封邮件，避免明细多笔导致重复通知
                var uniquePaymetDetailList = paymetDetailList
                    .GroupBy(w => new { w.PayeeId, w.SysNo })
                    .Select(g => g.First())
                    .ToList();
                foreach (var item in uniquePaymetDetailList)
                {
                    try
                    {
                        await _mailDomainService.SendMailToUserForPayment(item.PayeeId, item.SysNo, item.Rno);
                    }
                    catch (Exception ex)
                    {
                        await sendMailExceptionLog(item.Rno, ex, item.SysNo, "", item.PayeeId, "SubmitPaylist-發送已付款郵件", "SubmitPaylist");
                    }
                }
            }
            result.status = 1;
            result.message = L["SaveSuccessMsg"];
            return result;
        }

        /// <summary>
        /// 删除付款清单（按单号）
        /// </summary>
        public async Task<Result<string>> DeletePaylist(List<string> sysno, string token)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            var cashPaymentHeads = (await _cashPaymentHeadRepository.QueryPayListBySysNo(sysno));
            //暫存狀態才可以刪除
            var notPostedList = cashPaymentHeads
                .Where(h => h.Status != ERSConsts.FormStatus.Temporary.ToValue())
                .Select(h => new { h.SysNo, h.Status })
                .ToList();
            if (notPostedList.Count() > 0)
            {
                notPostedList.ForEach(n =>
                {
                    result.message += string.Format(L["RnoStatusError"], n.SysNo, n.Status) + "\n";
                });
                return result;
            }
            var cashPaymentDetails = (await _CashPaymentDetailRepository.QueryPayListBySysNo(sysno));
            if (cashPaymentHeads.Count <= 0 || cashPaymentDetails.Count <= 0)
            {
                result.message = L["DeleteFail"] + ": " + "";
                return result;
            }
            await _cashPaymentHeadRepository.DeleteManyAsync(cashPaymentHeads);
            await _CashPaymentDetailRepository.DeleteManyAsync(cashPaymentDetails);
            result.status = 1;
            result.message = L["DeleteSuccess"];
            return result;
        }
        /// <summary>
        /// 待签核查询
        /// </summary>
        public async Task<Result<List<CashPaymentHeadDto>>> QueryPageCurrentApproverPaymentList(Request<string> request, string userId)
        {
            Result<List<CashPaymentHeadDto>> result = new Result<List<CashPaymentHeadDto>>();
            result.status = 2;
            // 优化：一次性查出所有相关数据，内存分组处理
            List<string> proxyUserIds = await _proxyRepository.GetProxy(userId);
            var allUserIds = new HashSet<string>(proxyUserIds) { userId };
            // 过滤出当前用户相关的待审批流程
            var flowsList = (await _cashPaymentHeadRepository.WithDetailsAsync()).Where(flow => flow.Status == ERSConsts.FormStatus.PendingApproval.ToValue()).ToList();
            var cashPaymentHeads = (from flow in flowsList
                                    let assignedIds = (flow.AssignedEmplid ?? "")
                                        .Split(';', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(x => x.Trim())
                                        .ToList()
                                    where assignedIds.Any(id => allUserIds.Contains(id))
                                    select flow).ToList();

            int pageIndex;
            int pageSize;
            if (request.pageIndex <= 0 || request.pageSize <= 0 || request.pageIndex.ToString().IsNullOrEmpty() || request.pageSize.ToString().IsNullOrEmpty())
            {
                pageIndex = 1;
                pageSize = 10;
            }
            else
            {
                pageIndex = request.pageIndex;
                pageSize = request.pageSize;
            }
            result.total = cashPaymentHeads.Count;
            cashPaymentHeads = cashPaymentHeads.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            List<CashPaymentHeadDto> cashPaymentHeadDtos = _ObjectMapper.Map<List<CashPaymentHead>, List<CashPaymentHeadDto>>(cashPaymentHeads);
            result.status = 2;
            result.data = cashPaymentHeadDtos;
            return result;
        }
        /// <summary>
        /// 同意
        /// </summary>
        public async Task<Result<string>> Approve(SignParamsDto signParamsDto)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            var cashPaymentHeads = (await _cashPaymentHeadRepository.QueryPayListBySysNo(signParamsDto.sysno));
            //代理簽核也要可以，查詢當前登錄人代理了哪些人 aassignedemplid有多個值分號隔開的
            List<string> proxyUserIds = await _proxyRepository.GetProxy(signParamsDto.userId);
            var allUserIds = new HashSet<string>(proxyUserIds) { signParamsDto.userId };
            //所有单据是否都是当前主管签核
            var notPendingApprovalList = cashPaymentHeads
                .Where(h => signParamsDto.sysno.Contains(h.SysNo) && h.Status == ERSConsts.FormStatus.PendingApproval.ToValue() && !allUserIds.Contains(h.AssignedEmplid))
                .Select(h => new { h.SysNo, h.Status, h.AssignedEmplid, h.AssignedName })
                .ToList();
            if (notPendingApprovalList.Count > 0)
            {
                notPendingApprovalList.ForEach(n =>
                {
                    result.message = string.Format(L["NotTheCurrentApprover"], n.SysNo, n.Status, n.AssignedEmplid + "/" + n.AssignedName) + "\n";
                });
                return result;
            }

            List<CashPaymentDetail> cashPaymentDetails = (await _CashPaymentDetailRepository.WithDetailsAsync())
                .Where(w => cashPaymentHeads.Select(h => h.SysNo).Contains(w.SysNo)).ToList();
            if (cashPaymentDetails.Count <= 0)
            {
                result.message = L["SaveFailMsg"] + ": " + "";
                return result;
            }

            // 入賬狀態必須為Posted或NoNeedPost
            string postedStatus = ERSConsts.CashCarryDetailStatusEnum.Posted.ToString();
            string noNeedPostStatus = ERSConsts.CashCarryDetailStatusEnum.NoNeedPost.ToString();
            var invalidCarryHeadRnos = new List<string>();
            foreach (string rno in cashPaymentDetails.Select(d => d.Rno).Where(r => !string.IsNullOrWhiteSpace(r)).Distinct())
            {
                List<CashCarryhead> carryHeads = await _cashCarryheadRepository.GetListByRno(rno);
                bool allValid = carryHeads.Count > 0
                    && carryHeads.All(h => h.PostStatus == postedStatus || h.PostStatus == noNeedPostStatus);
                if (!allValid)
                {
                    invalidCarryHeadRnos.Add(rno);
                }
            }
            if (invalidCarryHeadRnos.Count > 0)
            {
                result.message = L["VerifyCarryHeadPostStatus"];
                result.message += "\n" + string.Join("\n", invalidCarryHeadRnos);
                return result;
            }

            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(signParamsDto.userId);
            // 批量修改状态
            foreach (var item in cashPaymentHeads)
            {
                item.Status = ERSConsts.FormStatus.Approved.ToValue();
                item.ApproverEmplid = signParamsDto.userId;
                item.ApproverName = employeeInfo.name_a;
                item.ApproverDate = DateTime.Now;
                item.ApproverRemark = signParamsDto.approveRemark;
                item.muser = signParamsDto.userId;
                item.mdate = DateTime.Now;
            }
            //修改申请单状态
            List<CashHead> cashHeads = (await _CashHeadRepository.WithDetailsAsync())
            .Where(w => cashPaymentDetails.Select(h => h.Rno).Contains(w.rno)).ToList();
            foreach (var item in cashHeads)
            {
                var firstDetail = cashPaymentDetails.FirstOrDefault(h => h.Rno == item.rno);
                DateTime? paymentDate = firstDetail?.PaymentDate;
                item.status = ERSConsts.FormStatus.PaymentApproved.ToValue();
                item.payment = firstDetail?.PaymentDate;
                item.muser = signParamsDto.userId;
                item.mdate = DateTime.Now;
            }

            await _cashPaymentHeadRepository.UpdateManyAsync(cashPaymentHeads);
            await _CashHeadRepository.UpdateManyAsync(cashHeads);
            var sentPayees = new HashSet<string>();
            foreach (var item in cashPaymentDetails)
            {
                // 更新入账明细的sysno
                // List<CashCarryhead> cashCarryhead = await _cashCarryheadRepository.GetByDocno(item.DocNo, item.Rno);
                List<CashCarryhead> cashCarryhead = await _cashCarryheadRepository.GetListByRno(item.Rno);
                foreach (var carry in cashCarryhead)
                {
                    carry.SysNo = item.SysNo;
                }
                await _cashCarryheadRepository.UpdateManyAsync(cashCarryhead);

                // 每个Payee只发一次邮件
                if (!sentPayees.Contains(item.PayeeId))
                {
                    try
                    {
                        await _mailDomainService.SendMailToUserForPayment(item.PayeeId, item.SysNo, item.Rno);
                    }
                    catch (Exception ex)
                    {
                        // 可选：记录日志 ex.Message
                    }
                    sentPayees.Add(item.PayeeId);
                }
            }
            result.status = 1;
            result.message = L["signSucess"];
            return result;
        }

        public async Task<Result<string>> Reject(SignParamsDto signParamsDto)
        {
            Result<string> result = new Result<string>();
            result.status = 2;
            var cashPaymentHeads = (await _cashPaymentHeadRepository.QueryPayListBySysNo(signParamsDto.sysno));
            //所有单据是否都是当前主管签核
            var notPendingApprovalList = cashPaymentHeads
                .Where(h => signParamsDto.sysno.Contains(h.SysNo) && h.Status == ERSConsts.FormStatus.PendingApproval.ToValue() && h.AssignedEmplid != signParamsDto.userId)
                .Select(h => new { h.SysNo, h.Status, h.AssignedEmplid, h.AssignedName })
                .ToList();
            if (notPendingApprovalList.Count > 0)
            {
                notPendingApprovalList.ForEach(n =>
                {
                    Console.WriteLine(n.SysNo, n.Status);
                    result.message = string.Format(L["NotTheCurrentApprover"], n.SysNo, n.Status, n.AssignedEmplid + "/" + n.AssignedName) + "\n";
                });
                return result;
            }
            EmployeeInfo employeeInfo = await _EmployeeInfoRepository.QueryByEmplid(signParamsDto.userId);
            // 批量修改状态
            foreach (var item in cashPaymentHeads)
            {
                item.Status = ERSConsts.FormStatus.Rejected.ToValue();
                item.ApproverEmplid = signParamsDto.userId;
                item.ApproverName = employeeInfo.name_a;
                item.ApproverDate = DateTime.Now;
                item.ApproverRemark = signParamsDto.approveRemark;
                item.muser = signParamsDto.userId;
                item.mdate = DateTime.Now;
            }
            await _cashPaymentHeadRepository.UpdateManyAsync(cashPaymentHeads);

            List<CashPaymentDetail> cashPaymentDetails = (await _CashPaymentDetailRepository.WithDetailsAsync())
                .Where(w => cashPaymentHeads.Select(h => h.SysNo).Contains(w.SysNo)).ToList();
            // 只跟踪一个 CashHead 实例，避免 EF Core 多实例跟踪同一主键
            var rnoList = cashPaymentDetails.Select(h => h.Rno).Distinct().ToList();
            CashHead firstCashHead = null;
            foreach (var rno in rnoList)
            {
                var cashHead = await _CashHeadRepository.GetByNo(rno);
                if (cashHead != null)
                {
                    cashHead.status = ERSConsts.FormStatus.ConfirmedPostedApproved.ToValue();
                    cashHead.muser = signParamsDto.userId;
                    cashHead.mdate = DateTime.Now;
                    await _CashHeadRepository.UpdateAsync(cashHead);
                    if (firstCashHead == null)
                        firstCashHead = cashHead;
                }
            }
            //郵件修正為發給付款清單上傳人，郵件內容為付款清單
            foreach (var item in cashPaymentHeads)
            {
                MailParam mailParam = new MailParam
                {
                    company = item.company,
                    formcode = "CASH_P",
                    rno = item.SysNo,
                    signUser = signParamsDto.userId,
                    cuser = item?.cuser,
                    remark = signParamsDto.approveRemark,
                    mailType = 1
                };
                await _mailDomainService.RejectPaymentEmail(mailParam);
            }


            result.status = 1;
            result.message = L["signSucess"];
            return result;
        }

        /// <summary>
        /// 已付款清单分页（条件）查询
        /// </summary>
        public async Task<Result<List<PaymentListDto>>> QueryPagePayList(Request<PayParamsDto> request)
        {
            Result<List<PaymentListDto>> result = new Result<List<PaymentListDto>>();
            var tQuery = (await _CashPaymentDetailRepository.WithDetailsAsync()).Where(w => w.Stat == "Y").ToList();
            var companyCodes = (await _CompanyRepository.WithDetailsAsync()).ToList();
            List<CashPaymentDetail> cashPaylistQuery = tQuery
                              .WhereIf(!string.IsNullOrEmpty(request.data.sysno), w => w.SysNo == request.data.sysno)
                              .WhereIf(!string.IsNullOrEmpty(request.data.paymentdate.ToString()), w => Convert.ToDateTime(w.PaymentDate).ToLocalTime().ToString("yyyy/MM/dd") == Convert.ToDateTime(request.data.paymentdate).ToLocalTime().ToString("yyyy/MM/dd"))
                              .WhereIf(!string.IsNullOrEmpty(request.data.identification), w => w.Identification == request.data.identification)
                              .WhereIf(!request.data.companyList.IsNullOrEmpty(), w => request.data.companyList.Contains(w.company))
                              .WhereIf(!string.IsNullOrEmpty(request.data.bank), w => w.Bank == request.data.bank)
                              .WhereIf(!string.IsNullOrEmpty(request.data.cuser), w => w.cuser == request.data.cuser)
                              .ToList();
            var resultQuery = (from t in (cashPaylistQuery)
                               group t by new { t.SysNo, t.cuser, t.Bank, t.company, t.Identification }
                               into g
                               select new PaymentListDto
                               {
                                   sysno = g.Key.SysNo,
                                   cuser = g.Key.cuser,
                                   amt = g.Sum(w => w.Amt),
                                   payment = g.Min(w => w.PaymentDate),
                                   bank = g.Key.Bank,
                                   company = g.Key.company,
                                   identification = g.Key.Identification
                               }).ToList();
            foreach (var item in resultQuery)
            {
                string companysap = companyCodes.Where(w => w.company == item.company).Distinct().FirstOrDefault().CompanySap;
                item.no = companysap.Substring(1, companysap.Length - 1) + Convert.ToDateTime(item.payment).ToString("yyMMdd") + ((item.bank == "中國建設銀行" || item.bank == "中国建设银行") ? "CCB" : ((item.bank == "中國工商銀行" || item.bank == "中国工商银行" ? "ICBC" : "")));
            }
            if (request.data != null)
            {
                string sysno = request.data.sysno;
                DateTime? paymentdate = request.data.paymentdate;
                string identification = request.data.identification;
                string bank = request.data.bank;
                string cuser = request.data.cuser;
            }
            int pageIndex;
            int pageSize;
            if (request.pageIndex <= 0 || request.pageSize <= 0 || request.pageIndex.ToString().IsNullOrEmpty() || request.pageSize.ToString().IsNullOrEmpty())
            {
                pageIndex = 1;
                pageSize = 10;
            }
            else
            {
                pageIndex = request.pageIndex;
                pageSize = request.pageSize;
            }
            result.data = resultQuery.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = resultQuery.Count;
            return result;
        }
        /// <summary>
        /// 未付款清单查询
        /// Comfirm list选项卡页面
        /// <param name="request">data：当前登录人</param>
        public async Task<Result<List<PaymentListDto>>> QueryPageUnpaidList(Request<string> request, string userId)
        {
            Result<List<PaymentListDto>> result = new Result<List<PaymentListDto>>();
            var cashPayListQuery = (await _CashPaymentDetailRepository.WithDetailsAsync()).Where(w => w.Stat == "N").ToList();
            var companyCodes = (await _CompanyRepository.WithDetailsAsync()).ToList();
            var query = (from t in cashPayListQuery
                         group t by new { t.SysNo, t.cuser, t.Bank, t.company, t.Identification }
                              into g
                         select new PaymentListDto
                         {
                             sysno = g.Key.SysNo,
                             cuser = g.Key.cuser,
                             amt = g.Sum(w => w.Amt),
                             payment = g.Min(w => w.PaymentDate),
                             bank = g.Key.Bank,
                             company = g.Key.company,
                             identification = g.Key.Identification
                         }).ToList();
            foreach (var item in query)
            {
                string companysap = companyCodes.Where(w => w.company == item.company).Distinct().FirstOrDefault().CompanySap;
                item.no = companysap.Substring(1, companysap.Length - 1) + Convert.ToDateTime(item.payment).ToString("yyMMdd") + ((item.bank == "中國建設銀行" || item.bank == "中国建设银行") ? "CCB" : ((item.bank == "中國工商銀行" || item.bank == "中国工商银行" ? "ICBC" : "")));
            }
            var existQuery = (from t in (await _CashPaymentDetailRepository.WithDetailsAsync())
                              join f in (await _approvalFlowRepository.WithDetailsAsync())
                              on t.SysNo equals f.rno.IndexOf("-") < 0 ? f.rno : f.rno.Substring(0, f.rno.IndexOf("-"))
                              select new
                              {
                                  sysno = t.SysNo
                              }).ToList();
            var resultquery = query.Where(w => !(existQuery.Select(x => x.sysno).Contains(w.sysno)) && w.cuser == userId).ToList();
            int pageIndex;
            int pageSize;
            if (request.pageIndex <= 0 || request.pageSize <= 0 || request.pageIndex.ToString().IsNullOrEmpty() || request.pageSize.ToString().IsNullOrEmpty())
            {
                pageIndex = 1;
                pageSize = 10;
            }
            else
            {
                pageIndex = request.pageIndex;
                pageSize = request.pageSize;
            }
            result.data = resultquery.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = resultquery.Count;
            return result;
        }

        /// <summary>
        /// 付款清单明细报表查询
        /// Comfirm list选项卡页面
        /// <param name="request">data：当前登录人</param>
        public async Task<Result<List<PaymentReportDto>>> QueryPageHeadList([FromBody] Request<QueryPaymentDto> request, string userId)
        {
            Result<List<PaymentReportDto>> result = new Result<List<PaymentReportDto>>()
            {
                data = new List<PaymentReportDto>()
            };

            // 校验分页参数
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            var normalizedRno = request.data?.rno?.Trim().ToUpper();

            var query = from head in (await _cashPaymentHeadRepository.WithDetailsAsync())
                        join detail in (await _CashPaymentDetailRepository.WithDetailsAsync())
                            on head.SysNo equals detail.SysNo into detailGroup
                        from detail in detailGroup.DefaultIfEmpty()
                        join chdetail in (await _CashDetailRepository.WithDetailsAsync())
                            on detail.Rno equals chdetail.rno into chDetailGroup
                        from chdetail in chDetailGroup.DefaultIfEmpty()
                        join invoice in (await _InvoiceRepository.WithDetailsAsync())
                            on chdetail.rno equals invoice.rno into invoiceGroup
                        from invoice in invoiceGroup.DefaultIfEmpty()
                        where (
                            (!request.data.postingdate.HasValue || (detail.PostDate != null && detail.PostDate.Value.Date >= request.data.postingdate.GetValueOrDefault().Date))
                            && (string.IsNullOrEmpty(request.data.identification) || (!string.IsNullOrEmpty(head.Identification) && detail.cuser.ToUpper() == request.data.identification.ToUpper()))
                            && (request.data.formcode == null || request.data.formcode.Count == 0 || request.data.formcode.Contains(detail.FormCode))
                            && (request.data.company == null || request.data.company.Count == 0 || request.data.company.Contains(detail.company))
                            && (request.data.expcode == null || request.data.expcode.Count == 0 || request.data.expcode.Contains(chdetail.expcode))
                            && (request.data.voucherType == null || request.data.voucherType.Count == 0 || request.data.voucherType.Contains(invoice.invTypeCode))
                            && (request.data.status == null || request.data.status.Count == 0 || request.data.status.Contains(head.Status))
                            && (string.IsNullOrEmpty(normalizedRno) || (!string.IsNullOrEmpty(detail.Rno) && detail.Rno.Contains(normalizedRno)))
                            && (string.IsNullOrEmpty(request.data.sysNo) || (!string.IsNullOrEmpty(head.SysNo) && head.SysNo.Contains(request.data.sysNo)))
                            )
                        select head.SysNo;
            // 去重 sysno
            var distinctSysNos = query.Distinct().ToList();

            // 根据去重后的 sysno 查询 _cashPaymentHeadRepository
            var finalQuery = (await _cashPaymentHeadRepository.WithDetailsAsync())
                .Where(head => distinctSysNos.Contains(head.SysNo))
                .OrderByDescending(head => head.SysNo)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            result.total = distinctSysNos.Count;

            if (result.total == 0)
            {
                return result;
            }

            // 分页查询

            result.data = finalQuery.Select(head => new PaymentReportDto
            {
                sysno = head.SysNo,
                bank = head.Bank,
                company = head.company,
                amt = head.Amt,
                payment = head.PaymentDate,
                identification = head.Identification,
                paymentStatus = head.PaymentStatus,
                docno = head.PaymentDocNo,
                assignedEmplid = head.AssignedEmplid,
                assignedName = head.AssignedName,
                approverEmplid = head.ApproverEmplid,
                approverName = head.ApproverName,
                approverDate = head.ApproverDate,
                approverRemark = head.ApproverRemark,
                appliedDate = head.cdate,
                cuser = head.cuser,
                status = head.Status
            }).ToList();

            return result;
        }
        //付款清单签核页面报表查询detail
        public async Task<Result<List<PaymentReportDto>>> QueryPageDetailList2(string headSysno)
        {
            Result<List<PaymentReportDto>> result = new Result<List<PaymentReportDto>>()
            {
                data = new List<PaymentReportDto>()
            };
            var query = from detail in (await _CashPaymentDetailRepository.WithDetailsAsync())
                        where (!detail.isdeleted && detail.SysNo == headSysno)
                        join head in (await _cashPaymentHeadRepository.WithDetailsAsync())
                            on detail.SysNo equals head.SysNo into headGroup
                        from head in headGroup.DefaultIfEmpty()
                            //where !detail.isdeleted
                        join carryDetail in (await _CashCarrydetailRepository.WithDetailsAsync())
                            on detail.DocNo equals carryDetail.docno into carryDetailGroup
                        from carryDetail in carryDetailGroup.DefaultIfEmpty()
                        join chdetail in (await _CashDetailRepository.WithDetailsAsync())
                            on detail.DocNo equals chdetail.DocNo into chDetailGroup
                        from chdetail in chDetailGroup.DefaultIfEmpty()
                            //where !chdetail.isdeleted
                        join invoice in (await _InvoiceRepository.WithDetailsAsync())
                            on chdetail.rno equals invoice.rno into invoiceGroup
                        from invoice in invoiceGroup.DefaultIfEmpty()
                        join bdform in (await _BDFormRepository.WithDetailsAsync())
                            on detail.FormCode equals bdform.FormCode into formGroup
                        from bdform in formGroup.DefaultIfEmpty()
                        select new
                        {
                            head.SysNo,
                            detail.DocNo,
                            head.Bank,
                            head.PaymentDate, //付款日期
                            detail.PayeeId,
                            head.Amt,
                            head.company,
                            head.Status,
                            chdetail.rno,
                            detail.PostDate,//入账日期
                            detail.FormCode,
                            bdform.FormName,
                            bdform.SignMenuKey,
                            scenarioTypeName = chdetail.senarioname,
                            invoice.invtype,
                            carryDetail.PayTyp,
                            carryDetail.Actamt1,
                            carryDetail.basecurr,
                            carryDetail.ref2,//入账会计
                            carryDetail.ref1,//收款人工号
                            //收款人姓名串接员工表
                            chdetail.cuser,
                            chdetail.cdate,
                            detail.Stat,
                            //employee.cname,

                        };
            // 打印 SQL 查询
            Console.WriteLine(query.ToQueryString());

            result.total = await query.CountAsync();

            if (result.total == 0)
            {
                return result;
            }
            var queryResult = await query.ToListAsync();

            var employeeIds = queryResult.Select(x => x.ref1).Distinct().ToList();
            var employeeInfo = await _EmployeeInfoRepository.WithDetailsAsync();
            var employeeNameMap = employeeInfo
                .Where(e => employeeIds.Contains(e.emplid))
                .ToDictionary(e => e.emplid, e => e.name);

            var applicantIds = queryResult.Select(x => x.cuser).Distinct().ToList();
            var applicantNameMap = employeeInfo
                .Where(e => applicantIds.Contains(e.emplid))
                .ToDictionary(e => e.emplid, e => e.name);

            result.data = query.Select(x =>
                new PaymentReportDto
                {
                    sysno = x.SysNo ?? string.Empty, // 确保字段不为 null
                    docno = x.DocNo ?? string.Empty,
                    bank = x.Bank ?? string.Empty,
                    payment = x.PaymentDate,
                    pemplid = x.PayeeId ?? string.Empty,
                    amt = x.Amt,
                    company = x.company ?? string.Empty,
                    rno = x.rno ?? string.Empty,
                    formType = x.FormName ?? string.Empty,
                    voucherType = x.invtype ?? string.Empty,
                    scenarioTypeName = x.scenarioTypeName ?? string.Empty,
                    postdate = x.PostDate,
                    paymethod = x.PayTyp ?? string.Empty,
                    actualAmount = x.Actamt1,
                    paycurrency = x.basecurr ?? string.Empty,
                    entryAct = x.ref2 ?? string.Empty,
                    payeeId = x.ref1 ?? string.Empty,
                    payeename = employeeNameMap.ContainsKey(x.ref1) ? employeeNameMap[x.ref1] : string.Empty, // 收款人姓名
                    applicant = x.cuser ?? string.Empty,
                    appliedDate = x.cdate,
                    apid = x.SignMenuKey,
                    applicantName = applicantNameMap.ContainsKey(x.cuser) ? applicantNameMap[x.cuser] : string.Empty, // 收款人姓名
                }).ToList();

            return result;

        }
        public async Task<Result<List<PaymentReportDto>>> QueryPageDetailList1(string headSysno)
        {
            Result<List<PaymentReportDto>> result = new Result<List<PaymentReportDto>>()
            {
                data = new List<PaymentReportDto>()
            };
            var query = from detail in (await _CashPaymentDetailRepository.WithDetailsAsync())
                        where (!detail.isdeleted && detail.SysNo == headSysno)
                        join head in (await _cashPaymentHeadRepository.WithDetailsAsync())
                            on detail.SysNo equals head.SysNo into headGroup
                        from head in headGroup.DefaultIfEmpty()
                            //where !detail.isdeleted
                        join carryDetail in (await _CashCarrydetailRepository.WithDetailsAsync())
                            on detail.DocNo equals carryDetail.docno into carryDetailGroup
                        from carryDetail in carryDetailGroup.DefaultIfEmpty()
                        join chdetail in (await _CashDetailRepository.WithDetailsAsync())
                            on detail.DocNo equals chdetail.DocNo into chDetailGroup
                        from chdetail in chDetailGroup.DefaultIfEmpty()
                            //where !chdetail.isdeleted
                        join invoice in (await _InvoiceRepository.WithDetailsAsync())
                            on chdetail.rno equals invoice.rno into invoiceGroup
                        from invoice in invoiceGroup.DefaultIfEmpty()
                        join bdform in (await _BDFormRepository.WithDetailsAsync())
                            on detail.FormCode equals bdform.FormCode into formGroup
                        from bdform in formGroup.DefaultIfEmpty()
                        select new
                        {
                            head.SysNo,
                            detail.DocNo,
                            head.Bank,
                            head.PaymentDate, //付款日期
                            detail.PayeeId,
                            head.Amt,
                            head.company,
                            head.Status,
                            chdetail.rno,
                            detail.PostDate,//入账日期
                            detail.FormCode,
                            bdform.FormName,
                            bdform.SignMenuKey,
                            chdetail.senarioname,
                            invoice.invtype,
                            carryDetail.PayTyp,
                            carryDetail.Actamt1,
                            carryDetail.basecurr,
                            carryDetail.ref2,//入账会计
                            carryDetail.ref1,//收款人工号
                            //收款人姓名串接员工表
                            chdetail.cuser,
                            chdetail.cdate,
                            detail.Stat,
                            //employee.cname,

                        };
            // 打印 SQL 查询
            Console.WriteLine(query.ToQueryString());

            result.total = await query.CountAsync();

            if (result.total == 0)
            {
                return result;
            }
            var queryResult = await query.ToListAsync();

            var employeeIds = queryResult.Select(x => x.ref1).Distinct().ToList();
            var employeeInfo = await _EmployeeInfoRepository.WithDetailsAsync();
            var employeeNameMap = employeeInfo
                .Where(e => employeeIds.Contains(e.emplid))
                .ToDictionary(e => e.emplid, e => e.name);

            var applicantIds = queryResult.Select(x => x.cuser).Distinct().ToList();
            var applicantNameMap = employeeInfo
                .Where(e => applicantIds.Contains(e.emplid))
                .ToDictionary(e => e.emplid, e => e.name);

            // 分组，根据 sysno 汇总数据
            var detailResult = queryResult
       .Select(detail => new PaymentReportDto
       {
           sysno = detail.SysNo ?? string.Empty,
           docno = detail.DocNo ?? string.Empty,
           bank = detail.Bank ?? string.Empty,
           payment = detail.PaymentDate,
           pemplid = detail.PayeeId ?? string.Empty,
           amt = detail != null ? detail.Amt : 0,
           company = detail.company ?? string.Empty,
           rno = detail.rno ?? string.Empty,
           formType = detail.FormName ?? string.Empty,
           voucherType = detail.invtype ?? string.Empty,
           scenarioTypeName = detail.senarioname ?? string.Empty,
           postdate = detail.PostDate,
           paymethod = detail.PayTyp ?? string.Empty,
           actualAmount = detail != null ? detail.Actamt1 : 0,
           paycurrency = detail.basecurr ?? string.Empty,
           entryAct = detail.ref2 ?? string.Empty,
           payeeId = detail.ref1 ?? string.Empty,
           payeename = employeeNameMap.ContainsKey(detail.ref1 ?? string.Empty)
               ? employeeNameMap[detail.ref1]
               : string.Empty,
           applicant = detail.cuser ?? string.Empty,
           appliedDate = detail.cdate,
           apid = detail.SignMenuKey ?? string.Empty,
           applicantName = applicantNameMap.ContainsKey(detail.cuser ?? string.Empty)
               ? applicantNameMap[detail.cuser]
               : string.Empty,
       })
       .ToList();

            // 将每一笔 detail 数据作为一个单独的记录返回
            result.data = detailResult;

            return result;
        }

        public async Task<Result<List<PaymentReportDto>>> QueryPageDetailList(string headSysno)
        {
            Result<List<PaymentReportDto>> result = new Result<List<PaymentReportDto>>()
            {
                data = new List<PaymentReportDto>()
            };

            var detailQuery = (await _CashPaymentDetailRepository.WithDetailsAsync())
                .Where(w => w.SysNo == headSysno)
                .Select(w => new
                {
                    sysno = w.SysNo,
                    rno = w.Rno,
                    docno = w.DocNo,
                    payeeid = w.PayeeId,
                    postdate = w.PostDate,
                    formcode = w.FormCode,
                    paymentMethod = w.PaymentMethod,
                    paymentCurr = w.PaymentCurr,
                    amt = w.Amt
                })
                .AsNoTracking()
                .ToList()
                .ToList();

            if (detailQuery.Count == 0)
            {
                return result;
            }

            // 获取 CashHead 数据
            var headQuery = (await _cashPaymentHeadRepository.WithDetailsAsync())
                .Where(w => detailQuery.Select(g => g.sysno).Contains(w.SysNo) && !w.isdeleted)
                .Select(w => new
                {
                    sysno = w.SysNo,
                    bank = w.Bank,
                    payment = w.PaymentDate,
                    amt = w.Amt,
                    company = w.company,
                    status = w.Status,
                })
                .AsNoTracking()
                .ToList()
                .ToList();

            result.total = detailQuery.Count;

            // 获取 CashcarryDetail 数据
            var carryDetailList = (await _CashCarrydetailRepository.WithDetailsAsync())
                .Where(w => detailQuery.Select(x => x.rno).Contains(w.rno))
                .Distinct()
                .AsNoTracking()
                .ToList();
            var carryDetailQuery = carryDetailList
                .Where(w => w.PostKey == ERSConsts.SAPPostingKeyEnum.Credit.ToValue())
                .Select(w => new
                {
                    rno = w.rno,
                    carryitem = w.CarryItem,
                    docno = w.docno,
                    formcode = w.formcode,
                    paymethod = w.PayTyp,
                    actualAmount = w.Actamt1,
                    paycurrency = w.basecurr,
                    ref1 = w.ref1,
                    ref2 = w.ref2,
                    reference = w.@ref
                })
                .ToList();

            var cashDetailList = (await _CashDetailRepository.WithDetailsAsync())
                .Where(w => detailQuery.Select(x => x.rno).Contains(w.rno))
                .Select(w => new
                {
                    rno = w.rno,
                    seq = w.seq,
                    docno = w.DocNo,
                    formcode = w.formcode,
                    expcode = w.expcode,
                    reference = w.Reference,
                    scenarioTypeName = w.senarioname,
                    senarioname = w.senarioname,
                    applicant = w.cuser,
                    appliedDate = w.cdate
                })
                .AsNoTracking()
                .ToList();

            // 获取 BDForm 数据
            var bdFormQuery = (await _BDFormRepository.WithDetailsAsync())
                .Where(w => detailQuery.Select(x => x.formcode).Contains(w.FormCode))
                .Select(w => new
                {
                    w.FormCode,
                    w.FormName,
                    w.SignMenuKey
                })
                .Distinct()
                .AsNoTracking()
                .ToList();

            var invoice = (await _InvoiceRepository.WithDetailsAsync())
            .Where(w => carryDetailQuery.Select(x => x.rno).Contains(w.rno))
            .Select(w => new
            {
                voucherType = w.invtype,
                rno = w.rno
            }).AsNoTracking().ToList();

            // 处理凭证类别和费用类型
            var invtypeQuery = invoice.Select(w => new
            {
                invtype = w.voucherType,
                rno = w.rno,
            })
            .GroupBy(s => s.rno)
            .Select(g => new
            {
                rno = g.Key,
                voucherType = string.Join(",", g.Select(i => i.invtype).Distinct())
            })
            .ToList();

            var formCodeQuery = (from b in carryDetailQuery
                                 join bdform in bdFormQuery
                                   on b.formcode equals bdform.FormCode into BDGroup
                                 from bdform in BDGroup.DefaultIfEmpty()
                                 select new
                                 {
                                     rno = b.rno,
                                     docno = b.docno,
                                     formcode = b != null ? b.formcode : null,
                                     formname = bdform != null ? bdform.FormName ?? string.Empty : string.Empty,
                                     signmenukey = bdform != null ? bdform.SignMenuKey ?? string.Empty : string.Empty,
                                 }).ToList();

            var DQuery = (from d in detailQuery
                          join he in headQuery
                          on d.sysno equals he.sysno into hegroup
                          from he in hegroup.DefaultIfEmpty()
                          select new
                          {
                              sysno = d.sysno,
                              docno = d.docno,
                              rno = d.rno,
                              bank = he.bank,
                              payment = he.payment,
                              amt = d.amt,
                              company = he.company,
                              status = he.status,
                              payeeid = d.payeeid,
                              postdate = d.postdate,
                              formcode = d.formcode,
                              paymentMethod = d.paymentMethod,
                              paymentCurr = d.paymentCurr

                          }).ToList();

            //不在ERS請款的，直接返回
            if (carryDetailQuery.Count == 0)
            {
                // 合并数据
                //bqery查询费用类型
                var resultD = (from detail in DQuery
                               select new PaymentReportDto
                               {
                                   sysno = detail.sysno ?? string.Empty,
                                   docno = detail.docno ?? string.Empty,
                                   bank = detail.bank ?? string.Empty,
                                   payment = detail.payment,
                                   pemplid = detail.payeeid ?? string.Empty,
                                   amt = detail?.amt ?? 0,
                                   company = detail.company ?? string.Empty,
                                   rno = detail.rno ?? string.Empty,
                                   formType = string.Empty,
                                   voucherType = string.Empty,
                                   scenarioTypeName = string.Empty,
                                   postdate = detail.postdate,
                                   paymethod = detail.paymentMethod,
                                   actualAmount = detail?.amt ?? 0,
                                   paycurrency = detail.paymentCurr,
                                   entryAct = string.Empty,
                                   payeeId = string.Empty,
                                   payeename = string.Empty,
                                   applicant = string.Empty,
                                   appliedDate = null,
                                   applicantName = string.Empty,
                               }).ToList();
                result.data = resultD;
                result.total = resultD.Count();
                return result;
            }

            //Dquery为paymenthead和detail串
            var CQuery = (from c in carryDetailQuery
                          join b in DQuery
                            on new { c.rno, c.docno } equals new { b.rno, b.docno }

                          select new
                          {
                              sysno = b.sysno,
                              docno = b.docno,
                              rno = b.rno,
                              paymethod = c.paymethod,
                              actualAmount = c.actualAmount,
                              paycurrency = c.paycurrency,
                              ref2 = c.ref2,
                              ref1 = c.ref1,
                              reference = c.reference,
                              payeeid = b.payeeid,
                              postdate = b.postdate,
                              formcode = b.formcode,
                              bank = b.bank,
                              payment = b.payment,
                              amt = b.amt,
                              company = b.company,

                          }).ToList();
            //对工号进行补齐
            var employeeIds = CQuery.Select(x => x.ref1).Distinct().ToList();
            var employeeInfo = await _EmployeeInfoRepository.WithDetailsAsync();
            var employeeNameMap = employeeInfo
                .Where(e => employeeIds.Contains(e.emplid))
                .ToDictionary(e => e.emplid, e => e.name);

            // 以 detailQuery 为主，逐条补充相关信息
            var resultList = detailQuery.Select(detail =>
            {
                // 关联 headQuery
                var head = headQuery.FirstOrDefault(h => h.sysno == detail.sysno);
                // 关联 carryDetailQuery，优先rno+docno，查不到用rno
                var carryDetail = carryDetailQuery.FirstOrDefault(c => c.rno == detail.rno && c.docno == detail.docno)
                    ?? carryDetailQuery.FirstOrDefault(c => c.rno == detail.rno);
                // 关联 formCodeQuery，优先rno+docno，查不到用rno
                var formData = formCodeQuery.FirstOrDefault(f => f.rno == detail.rno && f.docno == detail.docno)
                    ?? formCodeQuery.FirstOrDefault(f => f.rno == detail.rno);
                // 关联 employeeNameMap
                string payeename = carryDetail != null && employeeNameMap.ContainsKey(carryDetail.ref1 ?? string.Empty)
                    ? employeeNameMap[carryDetail.ref1]
                    : string.Empty;
                // 查找所有匹配的 carryDetail2
                var matchedCarryDetails = carryDetailList
                    .Where(x => x.rno == detail.rno && x.docno == detail.docno && x.CarryItem != 0)
                    .ToList();
                if (!matchedCarryDetails.Any())
                    matchedCarryDetails = carryDetailList.Where(x => x.rno == detail.rno).ToList();
                // 查找所有对应的 cashDetailInfo
                var scenarioTypeNames = matchedCarryDetails
                    .Select(cd => cashDetailList.FirstOrDefault(x => x.rno == cd.rno && x.reference == cd.@ref)
                        ?? cashDetailList.FirstOrDefault(x => x.rno == detail.rno))
                    .Where(x => x != null)
                    .Select(x => x.scenarioTypeName ?? x.senarioname)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
                    .ToList();
                string scenarioTypeName = string.Join(",", scenarioTypeNames);
                // 申请人信息（取第一个匹配的 cashDetailInfo）
                var cashDetailInfo = matchedCarryDetails
                    .Select(cd => cashDetailList.FirstOrDefault(x => x.rno == cd.rno && x.reference == cd.@ref)
                        ?? cashDetailList.FirstOrDefault(x => x.rno == detail.rno))
                    .FirstOrDefault(x => x != null);
                string applicant = cashDetailInfo?.applicant ?? string.Empty;
                DateTime? appliedDate = cashDetailInfo?.appliedDate;
                string applicantName = string.Empty;
                if (!string.IsNullOrEmpty(applicant))
                {
                    applicantName = employeeInfo.FirstOrDefault(e => e.emplid == applicant)?.name ?? string.Empty;
                }
                return new PaymentReportDto
                {
                    sysno = detail.sysno ?? string.Empty,
                    docno = detail.docno ?? string.Empty,
                    bank = head?.bank ?? string.Empty,
                    payment = head?.payment,
                    pemplid = detail.payeeid ?? string.Empty,
                    amt = detail.amt,
                    company = head?.company ?? string.Empty,
                    rno = detail.rno ?? string.Empty,
                    formType = formData?.formname ?? string.Empty,
                    voucherType = string.Empty, // 如需补充可加
                    scenarioTypeName = scenarioTypeName,
                    postdate = detail.postdate,
                    // 支付方式：優先 cash_payment_detail.paymentmethod，其次 cash_carry_detail.PayTyp
                    paymethod = !string.IsNullOrEmpty(detail.paymentMethod)
                        ? detail.paymentMethod
                        : (carryDetail?.paymethod ?? string.Empty),
                    actualAmount = detail.amt == 0 ? carryDetail?.actualAmount ?? 0 : detail.amt,
                    paycurrency = carryDetail?.paycurrency ?? detail.paymentCurr ?? string.Empty,
                    entryAct = carryDetail?.ref2 ?? string.Empty,
                    payeeId = carryDetail?.ref1 ?? string.Empty,
                    payeename = payeename,
                    applicant = applicant,
                    appliedDate = appliedDate,
                    applicantName = applicantName,
                    apid = formData?.signmenukey ?? string.Empty,
                };
            }).ToList();
            result.data = resultList;
            result.total = resultList.Count;
            return result;
        }

        /// <summary>
        /// 按sysno、银行别查询付款清单
        /// </summary>
        public async Task<List<PaymentDetailDto>> QueryPaylistDetails(string sysno, string bank)
        {
            var query = (await _CashPaymentDetailRepository.WithDetailsAsync()).Where(w => w.SysNo == sysno && w.Bank == bank).ToList();
            var mapdata = _ObjectMapper.Map<List<CashPaymentDetail>, List<PaymentDetailDto>>(query);
            return mapdata;
        }

        public async Task<Result<byte[]>> GenerateRemittanceExcel(RemittanceDto parameters)
        {
            Result<byte[]> result = new Result<byte[]>();
            IList<RemittanceExcelDto> query = (from t in (await _CashPaymentDetailRepository.WithDetailsAsync())
                                               join e in (await _EmployeeInfoRepository.WithDetailsAsync())
                                               on t.PayeeId equals e.emplid
                                               where (t.SysNo == parameters.sysno && t.Bank == parameters.bank && t.company == parameters.company)
                                               select new RemittanceExcelDto
                                               {
                                                   seq = t.Seq,
                                                   bank = t.Bank,
                                                   scname = t.ScName,
                                                   amt = t.Amt,
                                                   usage = t.Usage,
                                                   emplid = e.emplid,
                                                   payment = t.PaymentDate,
                                                   deptid = e.deptid,
                                               })
                                               .OrderBy(w => w.seq)
                                               .ToList();
            byte[] buffer = null;
            if (query.Count > 0)
            {
                // 僅針對 TW：移除序號欄位，並彙總相同工號金額（相同 emplid 的 amt 相加）
                var companyInfo = await _companyRepository.GetCompanyByCode(parameters.company);
                bool isTwArea = string.Equals(companyInfo?.Area, "TW", StringComparison.OrdinalIgnoreCase);

                List<(string emplid, decimal amt)> twAggRows = null;
                if (isTwArea)
                {
                    var sums = new Dictionary<string, decimal>();
                    var order = new List<string>();
                    foreach (var r in query)
                    {
                        var key = (r.emplid ?? string.Empty).Trim();
                        if (!sums.ContainsKey(key))
                        {
                            sums[key] = 0m;
                            order.Add(key);
                        }
                        sums[key] += r.amt;
                    }
                    twAggRows = order.Select(k => (emplid: k, amt: sums[k])).ToList();
                }

                if (parameters.bank == "中國工商銀行" || parameters.bank == "中国工商银行")
                {
                    XSSFWorkbook dataworkbook = new XSSFWorkbook();
                    ISheet datasheet = dataworkbook.CreateSheet("Sheet");
                    IRow rowHeader = datasheet.CreateRow(0);
                    if (!isTwArea)
                    {
                        rowHeader.CreateCell(0).SetCellValue(L["Seq"]);
                    }

                    if (isTwArea)
                    {
                        rowHeader.CreateCell(0).SetCellValue(L["emplid"]);
                        rowHeader.CreateCell(1).SetCellValue(L["Amt"]);
                    }
                    else
                    {
                        rowHeader.CreateCell(1).SetCellValue(L["emplid"]);
                        rowHeader.CreateCell(2).SetCellValue(L["Amt"]);
                    }
                    int rowCount = isTwArea ? twAggRows.Count : query.Count;
                    for (int i = 0; i < rowCount; i++)
                    {
                        IRow dataRow = datasheet.CreateRow(i + 1);
                        if (isTwArea)
                        {
                            dataRow.CreateCell(0).SetCellValue(twAggRows[i].emplid);
                            dataRow.CreateCell(1).SetCellValue(Convert.ToDouble(twAggRows[i].amt));
                        }
                        else
                        {
                            dataRow.CreateCell(0).SetCellValue(String.Format("{0:D3}", Convert.ToInt32(i + 1)));

                            dataRow.CreateCell(1).SetCellValue(query[i].emplid);
                            dataRow.CreateCell(2).SetCellValue(Convert.ToDouble(query[i].amt));
                        }
                    }
                    using (MemoryStream ms = new MemoryStream())
                    {
                        dataworkbook.Write(ms);
                        ms.Flush();
                        buffer = ms.ToArray();
                    }
                }
                else
                {
                    XSSFWorkbook dataworkbook = new XSSFWorkbook();
                    ISheet datasheet = dataworkbook.CreateSheet("Sheet");
                    int rowCount = isTwArea ? twAggRows.Count : query.Count;
                    for (int i = 0; i < rowCount; i++)
                    {
                        IRow dataRow = datasheet.CreateRow(i);
                        if (isTwArea)
                        {
                            dataRow.CreateCell(0).SetCellValue(twAggRows[i].emplid);
                            dataRow.CreateCell(1).SetCellValue(Convert.ToDouble(twAggRows[i].amt));
                        }
                        else
                        {
                            dataRow.CreateCell(0).SetCellValue(String.Format("{0:D3}", Convert.ToInt32(i + 1)));
                            dataRow.CreateCell(1).SetCellValue(query[i].emplid);
                            dataRow.CreateCell(2).SetCellValue(Convert.ToDouble(query[i].amt));
                        }
                    }
                    using (MemoryStream ms = new MemoryStream())
                    {
                        dataworkbook.Write(ms);
                        ms.Flush();
                        buffer = ms.ToArray();
                    }
                }
                result.data = buffer;
            }
            else
            {
                result.status = 2;
                result.message = L["NoDoc"];
            }
            return result;
        }
        /// <summary>
        /// 生成零用金付款清单Excel
        /// </summary>
        /// <param name="sysno">单号</param>
        /// <param name="bank">银行别</param>
        public async Task<Result<byte[]>> GeneratePettyListExcel(UpdatePaymentDto request)
        {
            Result<byte[]> result = new Result<byte[]>();
            byte[] buffer = null;
            //查询所需数据
            var query = (from t in (await _CashPaymentDetailRepository.WithDetailsAsync())
                         join e in (await _EmployeeInfoRepository.WithDetailsAsync())
                         on t.cuser equals e.emplid
                         where (t.SysNo == request.sysno && t.Bank == request.bank)
                         select new RemittanceExcelDto
                         {
                             seq = t.Seq,
                             deptid = t.DeptId,
                             payeeid = t.PayeeId,
                             scname = t.ScName,
                             bank = t.Bank,
                             amt = t.Amt,
                             usage = t.Usage,
                             docno = t.DocNo,
                             postdate = t.PostDate,
                             contnt = t.Contnt,
                             identification = t.Identification,
                             payment = t.PostDate,
                             company = t.company,
                             ename = e.name,
                         }).OrderBy(w => w.docno).ToList();
            if (query.Count <= 0)
            {
                result.message = L["NoDoc"];
                result.status = 2;
                result.data = buffer;
                return result;
            }
            string fileName = request.bank + L["erspaymentList"];
            string headerName = query.FirstOrDefault().company + "-" + Convert.ToDateTime(query.FirstOrDefault().payment).ToString("yyyyMMdd") + "-" + query.FirstOrDefault().identification + (request.bank == "中國工商銀行" ? "I" : "C");
            Decimal totalamt = 0;
            string ename = query.FirstOrDefault().ename.ToString().Trim();
            //创建Excel
            XSSFWorkbook workbook = new XSSFWorkbook();
            XSSFSheet excelSheet = (XSSFSheet)workbook.CreateSheet("sheet");
            //第一行内容数据填充
            IRow headrow1 = excelSheet.CreateRow(0);
            headrow1.Height = 400;
            ICell headcell_1 = headrow1.CreateCell(0);
            headcell_1.SetCellValue(request.bank + L["erspaymentList"]);
            headcell_1.CellStyle = GetheadStyle_1(workbook);//设置headerrow1样式
            //第二行内容数据填充
            IRow headrow2 = excelSheet.CreateRow(1);
            headrow2.Height = 400;
            ICell headcell_2 = headrow2.CreateCell(0);
            headcell_2.SetCellValue(headerName);
            headcell_2.CellStyle = GetheadStyle_2(workbook);
            CellRangeAddress cellRangeAddress = new CellRangeAddress(0, 0, 0, 9);
            excelSheet.AddMergedRegion(cellRangeAddress);
            CellRangeAddress cellRangeAddress1 = new CellRangeAddress(1, 1, 0, 9);
            excelSheet.AddMergedRegion(cellRangeAddress1);
            //第三行内容数据填充(标题)
            IRow headrow3 = excelSheet.CreateRow(2);
            headrow3.Height = 400;
            ICell headcell0 = headrow3.CreateCell(0);
            headcell0.SetCellValue(L["Seq"]);
            headcell0.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell1 = headrow3.CreateCell(1);
            headcell1.SetCellValue(L["Deptid"]);
            headcell1.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell2 = headrow3.CreateCell(2);
            headcell2.SetCellValue(L["Emplid"]);
            headcell2.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell3 = headrow3.CreateCell(3);
            headcell3.SetCellValue(L["AccountName"]);
            headcell3.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell4 = headrow3.CreateCell(4);
            headcell4.SetCellValue(L["Bankid"]);
            headcell4.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell5 = headrow3.CreateCell(5);
            headcell5.SetCellValue(L["Amount"]);
            headcell5.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell6 = headrow3.CreateCell(6);
            headcell6.SetCellValue(L["Purpose"]);
            headcell6.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell7 = headrow3.CreateCell(7);
            headcell7.SetCellValue(L["Summons"]);
            headcell7.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell8 = headrow3.CreateCell(8);
            headcell8.SetCellValue(L["PostingDate"]);
            headcell8.CellStyle = GetCellStyle(workbook, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, BorderStyle.Thin, 42, "@");
            ICell headcell9 = headrow3.CreateCell(9);
            headcell9.SetCellValue(L["Content"]);
            headcell9.CellStyle = GetheadStyle_3(workbook);
            XSSFCellStyle strstyle = (XSSFCellStyle)workbook.CreateCellStyle();
            strstyle.BorderBottom = BorderStyle.Thin;
            strstyle.BorderLeft = BorderStyle.Thin;
            strstyle.BorderRight = BorderStyle.Thin;
            strstyle.BorderTop = BorderStyle.Thin;
            for (int i = 0; i < query.Count; i++)
            {
                excelSheet.SetColumnWidth(0, 5 * 256);
                excelSheet.SetColumnWidth(2, 12 * 256);
                excelSheet.SetColumnWidth(3, 15 * 256);
                excelSheet.SetColumnWidth(4, 5 * 256);
                excelSheet.SetColumnWidth(5, 10 * 256);
                excelSheet.SetColumnWidth(6, 5 * 256);
                excelSheet.SetColumnWidth(7, 12 * 256);
                excelSheet.SetColumnWidth(8, 10 * 256);
                excelSheet.SetColumnWidth(9, 40 * 256);
                IRow row = excelSheet.CreateRow(i + 3);
                row.Height = 400;
                ICell cell = row.CreateCell(0);
                cell.SetCellValue((i + 1).ToString("000").Trim());
                ICell cell1 = row.CreateCell(1);
                cell1.SetCellValue(query[i].deptid.ToString().Trim());
                ICell cell2 = row.CreateCell(2);
                cell2.SetCellValue(query[i].payeeid.ToString().Trim());
                ICell cell3 = row.CreateCell(3);
                cell3.SetCellValue(query[i].scname.ToString().Trim());
                ICell cell4 = row.CreateCell(4);
                if (query[i].bank.ToString().Trim() == "中國工商銀行")
                {
                    cell4.SetCellValue("工行");
                }
                else if (query[i].bank.ToString().Trim() == "中國建設銀行")
                {
                    cell4.SetCellValue("建行");
                }
                else
                {
                    cell4.SetCellValue(query[i].bank.ToString());
                }
                ICell cell5 = row.CreateCell(5);
                cell5.SetCellValue(Convert.ToDecimal(query[i].amt.ToString().Trim()).ToString("N2"));
                totalamt += Convert.ToDecimal(query[i].amt.ToString().Trim());
                ICell cell6 = row.CreateCell(6);
                cell6.SetCellValue(ChineseConverter.Convert(query[i].usage.ToString().Trim(), ChineseConversionDirection.TraditionalToSimplified));
                ICell cell7 = row.CreateCell(7);
                cell7.SetCellValue(query[i].docno.ToString().Trim());
                ICell cell8 = row.CreateCell(8);
                cell8.SetCellValue(Convert.ToDateTime(query[i].postdate).ToString("yyyyMMdd"));
                ICell cell9 = row.CreateCell(9);
                cell9.SetCellValue(query[i].contnt.ToString().Trim());
                cell.CellStyle = GetCellStyle(strstyle, "@");
                cell1.CellStyle = GetCellStyle(strstyle, "@");
                cell2.CellStyle = GetCellStyle(strstyle, "@");
                cell3.CellStyle = GetCellStyle(strstyle, "@");
                cell4.CellStyle = GetCellStyle(strstyle, "@");
                cell5.CellStyle = GetCellStyle(strstyle, "@");
                cell6.CellStyle = GetCellStyle(strstyle, "@");
                cell7.CellStyle = GetCellStyle(strstyle, "@");
                cell8.CellStyle = GetCellStyle(strstyle, "@");
                cell9.CellStyle = GetCellStyle(strstyle, "@");
            }
            IRow emptyrow = excelSheet.CreateRow(query.Count + 3);
            emptyrow.Height = 400;
            ICell emptycell = emptyrow.CreateCell(5);
            ICellStyle emptystyle = workbook.CreateCellStyle();
            emptystyle.BorderBottom = BorderStyle.Thin;
            emptycell.CellStyle = emptystyle;
            IRow totalrow = excelSheet.CreateRow(query.Count + 4);
            totalrow.Height = 400;
            ICell totalcell = totalrow.CreateCell(5);
            totalcell.SetCellValue(totalamt.ToString("N2"));
            ICellStyle totalstyle = workbook.CreateCellStyle();
            totalstyle.BorderBottom = BorderStyle.Double;
            IDataFormat df = workbook.CreateDataFormat();
            totalstyle.DataFormat = df.GetFormat("#,##0.00");
            totalstyle.Alignment = HorizontalAlignment.Right;
            totalstyle.VerticalAlignment = VerticalAlignment.Center;
            totalcell.CellStyle = totalstyle;
            IRow emptyrow1 = excelSheet.CreateRow(query.Count + 5);
            emptyrow1.Height = 400;
            for (int i = 0; i < 10; i++)
            {
                ICell emptycell1 = emptyrow1.CreateCell(i);
                ICellStyle emptystyle1 = workbook.CreateCellStyle();
                emptystyle1.BorderBottom = BorderStyle.Thin;
                emptycell.CellStyle = emptystyle1;
            }
            IRow approverow = excelSheet.CreateRow(query.Count + 6);
            approverow.Height = 400;
            for (int i = 0; i < 10; i++)
            {
                ICell approvecell = approverow.CreateCell(i);
                if (i == 0)
                {
                    approvecell.SetCellValue("Approve：");
                }
                else if (i == 4)
                {
                    approvecell.SetCellValue("Review：");
                }
                else if (i == 8)
                {
                    approvecell.SetCellValue("Prepared：");
                }
                else if (i == 9)
                {
                    approvecell.SetCellValue(ename);
                }
                ICellStyle approvestyle = workbook.CreateCellStyle();
                approvestyle.BorderBottom = BorderStyle.Thin;
                approvestyle.VerticalAlignment = VerticalAlignment.Center;
                if (i == 8)
                {
                    approvestyle.Alignment = HorizontalAlignment.Right;
                }
                approvecell.CellStyle = approvestyle;
            }
            CellRangeAddress cellRangeAddress2 = new CellRangeAddress(query.Count + 6, query.Count + 6, 0, 1);
            excelSheet.AddMergedRegion(cellRangeAddress2);
            IRow emptyrow2 = excelSheet.CreateRow(query.Count + 7);
            emptyrow2.Height = 400;
            for (int i = 0; i < 10; i++)
            {
                ICell emptycell2 = emptyrow2.CreateCell(i);
                ICellStyle emptystyle2 = workbook.CreateCellStyle();
                emptystyle2.BorderBottom = BorderStyle.Thin;
                emptycell2.CellStyle = emptystyle2;
            }
            IRow empower = excelSheet.CreateRow(query.Count + 8);
            empower.Height = 400;
            for (int i = 0; i < 10; i++)
            {
                ICell approvecell = empower.CreateCell(i);
                if (i == 0)
                {
                    approvecell.SetCellValue(L["Certigier1"]);
                }
                else if (i == 3)
                {
                    approvecell.SetCellValue(L["Certigier2"]);
                }
                else if (i == 7)
                {
                    approvecell.SetCellValue(L["Review"]);
                }
                else if (i == 9)
                {
                    approvecell.SetCellValue(L["ResponsiblePerson"]);
                }
                ICellStyle approvestyle = workbook.CreateCellStyle();
                approvestyle.BorderBottom = BorderStyle.Double;
                approvestyle.VerticalAlignment = VerticalAlignment.Center;
                approvecell.CellStyle = approvestyle;
            }
            CellRangeAddress cellRangeAddress3 = new CellRangeAddress(query.Count + 8, query.Count + 8, 0, 1);
            excelSheet.AddMergedRegion(cellRangeAddress3);
            //
            using (MemoryStream ms = new MemoryStream())
            {
                workbook.Write(ms);
                ms.Flush();
                buffer = ms.ToArray();
            }
            result.data = buffer;
            return result;
        }
        /// <summary>
        /// 变更付款状态（点击OK）
        /// </summary>
        public async Task<Result<string>> UpdatePaymentStatus(List<UpdatePaymentDto> parameters)
        {
            Result<string> result = new Result<string>();
            List<string> sysnos = parameters.Select(x => x.sysno).ToList();
            List<CashPaymentDetail> payList = new();
            if (sysnos.Count > 0)
                payList = await (await _CashPaymentDetailRepository.WithDetailsAsync()).Where(i => sysnos.Contains(i.SysNo)).ToListAsync();
            List<string> rnos = payList.Select(x => x.Rno).ToList();
            List<string> headrnos = payList.Select(x => x.Rno).ToList();
            for (int i = 0; i < headrnos.Count; i++)
            {
                if (headrnos[i].IndexOf('-') > 0)
                {
                    headrnos[i] = headrnos[i].Substring(0, headrnos[i].IndexOf('-'));
                }
                else
                {
                    continue;
                }
            }
            rnos = rnos.Distinct().ToList();
            headrnos = headrnos.Distinct().ToList();
            List<CashHead> cashHeads = await (await _CashHeadRepository.WithDetailsAsync()).Where(i => headrnos.Contains(i.rno)).ToListAsync();
            var tempPayList = payList.Where(s => !String.IsNullOrEmpty(s.Rno) && s.Rno.Length >= 12 && s.Rno.StartsWith("B")).ToList();//筛出批量报销的付款清单记录
            foreach (var item in payList)
                item.Stat = "Y";
            foreach (var item in cashHeads)
            {
                item.stat = "Y";
                if (item.rno.StartsWith("B"))
                {
                    item.payment = tempPayList.Where(i => i.Rno.Substring(0, 12) == item.rno).First().PaymentDate;
                }
                else
                {
                    item.payment = payList.Where(i => !String.IsNullOrEmpty(i.Rno) && i.Rno.ToString().Substring(0, i.Rno.Length >= 12 ? 12 : i.Rno.Length) == item.rno).First().PaymentDate;
                }
            }
            await _CashHeadRepository.UpdateManyAsync(cashHeads);
            await _CashPaymentDetailRepository.UpdateManyAsync(payList);
            var groupPaylist = payList.GroupBy(w => new
            {
                w.PayeeId,
                w.SysNo
            }).Select(s => s.FirstOrDefault()).ToList();
            foreach (var item in groupPaylist)
            {
                try
                {
                    await _mailDomainService.SendMailToUserForPayment(item.PayeeId, item.SysNo, item.Rno);
                }
                catch (Exception ex)
                {
                    // 可选：记录日志 ex.Message
                }
            }
            result.message = L["PaymentSuccess"];
            return result;
        }
        public bool IsDate(string strDate)
        {
            try
            {
                DateTime.Parse(strDate);
                return true;
            }
            catch
            {
                return false;
            }
        }
        //判断是否字符串为数字
        public static bool IsNumber(string str)
        {
            bool isMatch = Regex.IsMatch(str, @"^\d+$"); // 判断字符串是否为数字的正则表达式
            return isMatch;
        }
        //设置header样式
        protected ICellStyle GetheadStyle_1(XSSFWorkbook xssfWorkbook)
        {
            ICellStyle style = xssfWorkbook.CreateCellStyle();
            style.Alignment = HorizontalAlignment.Center;
            style.VerticalAlignment = VerticalAlignment.Center;
            IFont font = xssfWorkbook.CreateFont();
            font.FontHeightInPoints = 12;
            style.SetFont(font);
            return style;
        }
        protected ICellStyle GetheadStyle_2(XSSFWorkbook xssfWorkbook)
        {
            ICellStyle style = xssfWorkbook.CreateCellStyle();
            style.Alignment = HorizontalAlignment.Center;
            style.VerticalAlignment = VerticalAlignment.Center;
            IFont font = xssfWorkbook.CreateFont();
            font.FontHeightInPoints = 11;
            style.SetFont(font);
            return style;
        }
        //标题单元格样式设置
        private ICellStyle GetCellStyle(XSSFWorkbook xssfWorkbook
        , NPOI.SS.UserModel.BorderStyle borderLeft, NPOI.SS.UserModel.BorderStyle borderBottom, NPOI.SS.UserModel.BorderStyle borderRight, NPOI.SS.UserModel.BorderStyle borderTop
        , short fillforgeroundColor
        , string dataFormat)
        {
            ICellStyle styleInfo = xssfWorkbook.CreateCellStyle();
            styleInfo.BorderLeft = borderLeft;
            styleInfo.BorderBottom = borderBottom;
            styleInfo.BorderRight = borderRight;
            styleInfo.BorderTop = borderTop;
            if (dataFormat != "@")
            {
                styleInfo.Alignment = HorizontalAlignment.Right;
                styleInfo.VerticalAlignment = VerticalAlignment.Center;
            }
            else
            {
                styleInfo.Alignment = HorizontalAlignment.Left;
                styleInfo.VerticalAlignment = VerticalAlignment.Center;
            }
            XSSFDataFormat df = (XSSFDataFormat)xssfWorkbook.CreateDataFormat();
            styleInfo.DataFormat = df.GetFormat(dataFormat);
            return styleInfo;
        }
        private ICellStyle GetCellStyle(ICellStyle styleInfo, string dataFormat)
        {
            if (dataFormat != "@")
            {
                styleInfo.Alignment = HorizontalAlignment.Right;
                styleInfo.VerticalAlignment = VerticalAlignment.Center;
            }
            else
            {
                styleInfo.Alignment = HorizontalAlignment.Left;
                styleInfo.VerticalAlignment = VerticalAlignment.Center;
            }
            return styleInfo;
        }
        //零用金付款清单内容单元格样式设置
        protected ICellStyle GetheadStyle_3(XSSFWorkbook xssfworkbook)
        {
            ICellStyle style = xssfworkbook.CreateCellStyle();
            style.Alignment = HorizontalAlignment.Center;
            style.VerticalAlignment = VerticalAlignment.Center;
            style.BorderLeft = BorderStyle.Thin;
            style.BorderBottom = BorderStyle.Thin;
            style.BorderRight = BorderStyle.Thin;
            style.BorderTop = BorderStyle.Thin;
            IFont font = xssfworkbook.CreateFont();
            font.FontHeightInPoints = 10;
            style.SetFont(font);
            return style;
        }


        //判断
        public async Task<bool> canReverse(string rno)
        {
            bool canReverse = false;
            //1.单据状态如果是return的单据不让reverse
            var relatedCashHeadStatuses = await (await _CashHeadRepository.WithDetailsAsync())
                         .Where(h => rno == h.rno)
                         .Select(h => h.status)
                         .ToListAsync();
            if (relatedCashHeadStatuses.Any(s => s == ERSConsts.FormStatus.Returned.ToValue()))
            {
                return false;
            }
            else
            {
                //2.上传付款清单，且状态不是reject的不可以reverse
                List<CashPaymentDetail> existingsDetails = await _cashPaymentDetailRepository.QueryListByRno(rno);
                List<string> sysNo = existingsDetails
                    .Where(d => !string.IsNullOrEmpty(d.SysNo))
                    .Select(d => d.SysNo)
                    .Distinct()
                    .ToList();
                List<CashPaymentHead> exitheadList = await _cashPaymentHeadRepository.QueryPayListBySysNo(sysNo);
                if (exitheadList.Count == 0)
                {
                    canReverse = true;
                }
                else
                {
                    return exitheadList.All(x => x.Status == ERSConsts.FormStatus.Rejected.ToValue());
                }
            }

            return canReverse;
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
        private async Task sendMailExceptionLog(string rno, Exception ex, string company, string formcode, string aassignedemplid, string apiService, string apiRemark)
        {
            // 记录日志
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
            var mailTo = await _AppConfigRepository.GetReplaceMailBySite("IT")
                          ?? await _BDContactWindowRepository.QueryEmailByCompany(company);

            if (mailTo != null && mailTo.Any())
            {
                var primaryRecipient = mailTo.First();
                var ccRecipients = string.Join(";", mailTo.Skip(1));

                // 发送错误邮件
                _EmailHelper.SendEmail($"SendToSap Failed for {rno}", primaryRecipient, ccRecipients, ex.ToString());
            }
        }

    }
}

