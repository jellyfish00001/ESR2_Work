﻿using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using ERS.Application.Contracts.DTO.Application;
using ERS.Application.Contracts.DTO.Emporg;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.BDCar;
using ERS.DTO.Employee;
using ERS.DTO.Invoice;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.International.Converters.TraditionalChineseToSimplifiedConverter;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Volo.Abp.ObjectMapping;
namespace ERS.DomainServices
{
    public class Cash4DomainService : CommonDomainService, ICash4DomainService
    {
        private IBDMealAreaRepository _BDMealAreaRepository;
        private IBDExpRepository _BDExpRepository;
        private ICompanyRepository _CompanyRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IBDCarRepository _BDCarRepository;
        private ICashHeadRepository _CashHeadRepository;
        private IAutoNoRepository _AutoNoRepository;
        private ICashDetailRepository _CashDetailRepository;
        private IInvoiceRepository _InvoiceRepository;
        private ICashFileRepository _CashFileRepository;
        private ICashAmountRepository _CashAmountRepository;
        private ICurrencyDomainService _CurrencyDomainService;
        private IInvoiceDomainService _InvoiceDomainService;
        private IApprovalPaperDomainService _EFormPaperDomainService;
        private IMinioDomainService _MinioDomainService;
        private IApprovalDomainService _ApprovalDomainService;
        private IObjectMapper _ObjectMapper;
        private IConfiguration _Configuration;
        private IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private IConfiguration _configuration;
        private IApprovalPaperRepository _EFormPaperRepository;
        private IMinioDomainService _minioDomainService;
        private IHttpClientFactory _httpClientFactory;
        private IApprovalFlowDomainService _approvalFlowDomainService;
        private IBDInvoiceTypeRepository _bDInvoiceTypeRepository;
        private IBDExpenseSenarioRepository _bDExpenseSenarioRepository;
        private IAppConfigRepository _appConfigRepository;
        private ISubBankinfoRepository _SubBankInfoRepository;
        private IBankinfoRepository _bankinfoRepository;
        private IBDExpenseSenarioDomainService _bDExpenseSenarioDomainService;
        private IEmployeeDomainService _employeeDomainService;
        private IBDInvoiceFolderDomainService _bDInvoiceFolderDomainService;
        private IEmporgService _emporgService;

        public Cash4DomainService(
            IBDMealAreaRepository BDMealAreaRepository,
            IBDExpRepository BDExpRepository,
            ICompanyRepository CompanyRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDCarRepository BDCarRepository,
            ICashHeadRepository CashHeadRepository,
            IAutoNoRepository AutoNoRepository,
            ICashDetailRepository CashDetailRepository,
            IInvoiceRepository InvoiceRepository,
            ICashFileRepository CashFileRepository,
            ICashAmountRepository CashAmountRepository,
            ICurrencyDomainService CurrencyDomainService,
            IInvoiceDomainService InvoiceDomainService,
            IApprovalPaperDomainService EFormPaperDomainService,
            IMinioDomainService MinioDomainService,
            IApprovalDomainService ApprovalDomainService,
            IApprovalPaperRepository EFormPaperRepository,
            IObjectMapper ObjectMapper,
            IConfiguration Configuration,
            IBDInvoiceFolderRepository BDInvoiceFolderRepository,
            IConfiguration configuration,
            IMinioDomainService minioDomainService,
            IHttpClientFactory httpClientFactory,
            IApprovalFlowDomainService approvalFlowDomainService,
            IBDInvoiceTypeRepository bDInvoiceTypeRepository,
            IBDExpenseSenarioRepository bDExpenseSenarioRepository,
            IAppConfigRepository appConfigRepository,
            ISubBankinfoRepository SubBankInfoRepository,
            IBankinfoRepository bankinfoRepository,
            IBDExpenseSenarioDomainService bDExpenseSenarioDomainService,
            IEmployeeDomainService employeeDomainService,
            IBDInvoiceFolderDomainService bDInvoiceFolderDomainService,
            IEmporgService emporgService
            )
        {
            _BDMealAreaRepository = BDMealAreaRepository;
            _BDExpRepository = BDExpRepository;
            _CompanyRepository = CompanyRepository;
            _EmployeeInfoRepository = employeeInfoRepository;
            _BDCarRepository = BDCarRepository;
            _CashHeadRepository = CashHeadRepository;
            _AutoNoRepository = AutoNoRepository;
            _CashDetailRepository = CashDetailRepository;
            _InvoiceRepository = InvoiceRepository;
            _CashFileRepository = CashFileRepository;
            _CashAmountRepository = CashAmountRepository;
            _CurrencyDomainService = CurrencyDomainService;
            _InvoiceDomainService = InvoiceDomainService;
            _EFormPaperDomainService = EFormPaperDomainService;
            _MinioDomainService = MinioDomainService;
            _ApprovalDomainService = ApprovalDomainService;
            _ObjectMapper = ObjectMapper;
            _Configuration = Configuration;
            _BDInvoiceFolderRepository = BDInvoiceFolderRepository;
            _configuration = configuration;
            _EFormPaperRepository = EFormPaperRepository;
            _minioDomainService = minioDomainService;
            _httpClientFactory = httpClientFactory;
            _approvalFlowDomainService = approvalFlowDomainService;
            _bDInvoiceTypeRepository = bDInvoiceTypeRepository;
            _bDExpenseSenarioRepository = bDExpenseSenarioRepository;
            _appConfigRepository = appConfigRepository;
            _SubBankInfoRepository = SubBankInfoRepository;
            _bankinfoRepository = bankinfoRepository;
            _bDExpenseSenarioDomainService = bDExpenseSenarioDomainService;
            _employeeDomainService = employeeDomainService;
            _bDInvoiceFolderDomainService = bDInvoiceFolderDomainService;
            _emporgService = emporgService;
        }
        /// <summary>
        /// 通用批量上传
        /// </summary>
        public async Task<Result<List<ReimbListDto>>> GetReimbursementListFromExcel(IFormFile excelFile, string company)
        {
            Result<List<ReimbListDto>> results = new Result<List<ReimbListDto>>()
            {
                data = new List<ReimbListDto>()
            };

            if (excelFile.FileName.ToLower().EndsWith(".xls") || excelFile.FileName.ToLower().EndsWith(".xlsx"))
            {

                DataTable dt = new DataTable();
                try
                {
                    dt = NPOIHelper.GetDataTableFromExcel(excelFile);
                }
                catch (Exception ex)
                {
                    throw new ERSBusinessException(L["FileParsingError"]);
                }

                // 針對excel資料初步檢測
                var list = dt.Rows.Cast<DataRow>().Select((s, i) =>
                {
                    return new
                    {
                        expensedate = s[0],
                        chargedept = SafeToString(s[1]),
                        currency = SafeToString(s[2]),
                        applyamount = SafeToDecimal(s[3]),
                        summary = SafeToString(s[4]),
                        payeeid = SafeToString(s[5]),
                        invoice = SafeToString(s[6]),
                    };
                }).ToList();

                string currencyFilter = list.FirstOrDefault()?.currency;
                if (currencyFilter == "NTD")
                {
                    currencyFilter = "TWD";
                }

                if (list.Count <= 0)
                {
                    results.status = 2;
                    results.data = null;
                    results.message = L["ExcelNoData"];
                }
                var payeeids = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => list.Select(x => x.payeeid).Contains(w.emplid)).ToList();
                var empquery = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => list.Select(w => w.payeeid).ToList().Contains(w.emplid)).Select(w => new { w.emplid, w.name, w.deptid }).ToList();
                string basecurr = (await _CompanyRepository.WithDetailsAsync()).Where(x => x.company == company).Select(x => x.BaseCurrency).FirstOrDefault();
                var payeeInfo = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => list.Select(x => x.payeeid).Contains(w.emplid)).ToList();
                //對不同銀行別作卡控
                List<string> distinctPayeeIds = list.Select(x => x.payeeid).Distinct().ToList();
                List<string> banks = new List<string>();
                // 取每个收款人的银行信息
                foreach (string payeeId in distinctPayeeIds)
                {
                    string bankInfo = await GetEmployeeBankAsync(payeeId);
                    if (!string.IsNullOrEmpty(bankInfo) &&
                        bankInfo != "無銀行資訊" &&
                        bankInfo != "API 回應失敗" &&
                        bankInfo != "銀行查詢失敗")
                    {
                        banks.Add(bankInfo);
                    }
                }
                // 對不同銀行別作卡控
                if (banks.Distinct().Count() > 1)
                {
                    return ResultHelper.Error(results, L["BatchUpload-NotSameBank"]);
                }

                int lineNumber = 1;
                var deptExistCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in list)
                {
                    ReimbListDto reimbList = new ReimbListDto();

                    // 提取日期部分（在空格前取）
                    string inputDateOnly = item.expensedate.ToString().Split(' ')[0];

                    // 将日期部分传入 TryParseToDateTime
                    DateTime expdate = TryParseToDateTime(inputDateOnly);

                    // 日期格式檢測，若轉換是預設 01/01/01
                    if (expdate == DateTime.MinValue)
                    {
                        return ResultHelper.Error(results, String.Format(L["IncorrectDate"], item.expensedate));
                    }
                    var deptError = await ValidateExcelDeptidAsync(item.chargedept, company, lineNumber, deptExistCache);
                    if (deptError != null)
                    {
                        return ResultHelper.Error(results, deptError);
                    }
                    //受款人校验
                    if (payeeids.FirstOrDefault(w => w.emplid == item.payeeid) == null)
                    {
                        return ResultHelper.Error(results, L["NoEmplidError"] + "：" + item.payeeid);
                    }
                    if (item.currency == basecurr)
                    {
                        reimbList.rate = 1;
                    }
                    else
                    {
                        reimbList.rate = await _CurrencyDomainService.queryRate2(item.currency, basecurr);
                        if (reimbList.rate == 0)
                        {
                            return ResultHelper.Error(results, L["NoCurrencyError"] + "：" + item.currency);
                        }
                    }
                    if (!string.IsNullOrEmpty(item.invoice))
                    {
                        if (item.invoice.Length > 50)
                        {
                            return ResultHelper.Error(results, L["invNoOver50"] + "：" + item.invoice);
                        }
                    }
                    reimbList.cdate = expdate;
                    reimbList.deptid = item.chargedept;
                    reimbList.currency = item.currency;
                    // 四捨五入到小數點後兩位
                    reimbList.amount = Math.Round(item.applyamount, 2);
                    reimbList.summary = item.summary;
                    reimbList.payeeid = item.payeeid;
                    reimbList.payeename = empquery.Where(w => w.emplid == item.payeeid).Select(w => w.name).FirstOrDefault();
                    reimbList.bank = await GetEmployeeBankAsync(item.payeeid);
                    reimbList.payeedept = empquery.Where(w => w.emplid == item.payeeid).Select(w => w.deptid).FirstOrDefault();
                    reimbList.baseamt = Math.Round(reimbList.amount * reimbList.rate, 2);
                    reimbList.invoice = item.invoice;
                    results.data.Add(reimbList);
                    lineNumber++;
                }
            }
            else
            {
                return ResultHelper.Error(results, L["OnlyUploadExcel"]);
            }
            return results;
        }
        /// <summary>
        /// 批量上传读取Excel获取数据(誤餐)
        /// </summary>
        public async Task<Result<List<OvertimeMealDto>>> GetOvertimeMealCostListFromExcel(IFormFile excelFile, string company)
        {
            Result<List<OvertimeMealDto>> results = new Result<List<OvertimeMealDto>>()
            {
                data = new List<OvertimeMealDto>()
            };
            //检查传入文件是否为Excel
            if (excelFile.FileName.ToLower().EndsWith(".xls") || excelFile.FileName.ToLower().EndsWith("xlsx"))
            {
                DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile);
                var list = dt.Rows.Cast<DataRow>().Select((s, i) => new
                {
                    //費用歸屬部門
                    expdeptid = s[0].ToString().Trim(),
                    //公出城市
                    businesscity = s[1].ToString().Trim(),
                    //費用發生日期
                    cdate = s[2],
                    //出发时点
                    departuretime = s[3],
                    //回到时点
                    backtime = s[4],
                    //摘要
                    summary = s[5].ToString().Trim(),
                    //收款人工號
                    payeeid = s[6].ToString().Trim(),
                    //发票号码
                    invoice = s[7].ToString().Trim()
                }).ToList();
                if (list.Count > 0)
                {
                    var bdexpquery = (await _BDExpRepository.WithDetailsAsync()).Where(y => y.company == company).ToList();
                    var accountquery = (await _bankinfoRepository.WithDetailsAsync()).Where(w => list.Select(w => w.payeeid).ToList().Contains(w.emplid)).Select(w => new { w.emplid, w.bankDesc }).ToList();
                    var empquery = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => list.Select(w => w.payeeid).ToList().Contains(w.emplid)).Select(w => new { w.emplid, w.name, w.deptid }).ToList();
                    List<string> expnamelist = bdexpquery.Select(x => x.expname).ToList();
                    List<string> citylist = list.Select(w => w.businesscity).ToList();
                    string basecurr = (await _CompanyRepository.WithDetailsAsync()).Where(x => x.company == company).Select(x => x.BaseCurrency).FirstOrDefault();
                    var citydata = (await _BDMealAreaRepository.WithDetailsAsync()).Where(w => citylist.Contains(w.city)).ToList();
                    var payeeInfo = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => list.Select(x => x.payeeid).Contains(w.emplid)).ToList();
                    // 取得所有收款人的銀行資訊
                    List<string> distinctPayeeIds = list.Select(x => x.payeeid).Distinct().ToList();
                    List<string> banks = new List<string>();
                    // 取每个收款人的银行信息
                    foreach (string payeeId in distinctPayeeIds)
                    {
                        string bankInfo = await GetEmployeeBankAsync(payeeId);
                        if (!string.IsNullOrEmpty(bankInfo) &&
                            bankInfo != "無銀行資訊" &&
                            bankInfo != "API 回應失敗" &&
                            bankInfo != "銀行查詢失敗")
                        {
                            banks.Add(bankInfo);
                        }
                    }
                    // 對不同銀行別作卡控
                    if (banks.Distinct().Count() > 1)
                    {
                        results.message = L["BatchUpload-NotSameBank"];
                        results.data = null;
                        results.status = 2;
                        return results;
                    }
                    int lineNumber = 1;
                    var deptExistCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                    foreach (var item in list)
                    {
                        OvertimeMealDto result = new OvertimeMealDto();
                        var deptError = await ValidateExcelDeptidAsync(item.expdeptid, company, lineNumber, deptExistCache);
                        if (deptError != null)
                        {
                            results.message = deptError;
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        //日期校驗
                        DateTime dtDate;
                        if (!DateTime.TryParse(item.cdate.ToString(), out dtDate))
                        {
                            results.message = String.Format(L["IncorrectDate"], item.cdate);
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        //出发时点校驗
                        DateTime startTime;
                        if (!DateTime.TryParse(item.departuretime.ToString(), out startTime))
                        {
                            results.message = String.Format(L["IncorrectDate"], item.departuretime);
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        //回到时点校驗
                        DateTime endTime;
                        if (!DateTime.TryParse(item.backtime.ToString(), out endTime))
                        {
                            results.message = String.Format(L["IncorrectDate"], item.backtime);
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        //城市校驗
                        List<BDMealArea> bDMealAreas = citydata.Where(x => x.city == item.businesscity).ToList();
                        if (bDMealAreas.Count <= 0)
                        {
                            results.message = L["NoCity"] + "：" + item.businesscity;
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        //受款人校验
                        if (!await _EmployeeInfoRepository.EmpIsExist(item.payeeid))
                        {
                            results.message = L["PayeeNotExist"] + "：" + item.payeeid;
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        result.businesscity = item.businesscity;
                        result.deptid = item.expdeptid;
                        result.cdate = dtDate;
                        result.departuretime = startTime;
                        result.backtime = endTime;
                        result.summary = item.summary;
                        result.payeeid = item.payeeid;
                        result.payeename = empquery.Where(w => w.emplid == item.payeeid).Select(w => w.name).FirstOrDefault();
                        result.bank = accountquery.Where(w => w.emplid == item.payeeid).Select(w => w.bankDesc).FirstOrDefault();
                        result.payeedept = empquery.Where(w => w.emplid == item.payeeid).Select(w => w.deptid).FirstOrDefault();
                        result.invoice = item.invoice;
                        TravelDto travelDto = new TravelDto()
                        {
                            city = item.businesscity,
                            gotime = Convert.ToDateTime(result.cdate.ToString("yyyy/MM/dd") + " " + result.departuretime.ToString("HH:mm")),
                            backtime = Convert.ToDateTime(result.cdate.ToString("yyyy/MM/dd") + " " + result.backtime.ToString("HH:mm")),
                            company = company
                        };
                        TravelDto calresult = _BDMealAreaRepository.TravelCount(bDMealAreas, travelDto);
                        if (calresult == null && calresult.amount == 0)
                        {
                            result.currency = basecurr;
                        }
                        else
                        {
                            result.amount = calresult.amount;
                            result.currency = calresult.currency;
                        }
                        if (calresult.currency == basecurr)
                        {
                            result.rate = 1;
                            result.baseamt = result.amount;
                        }
                        else if (calresult.currency != null)
                        {
                            result.rate = await _CurrencyDomainService.queryRate2(result.currency, basecurr);
                            result.baseamt = result.amount * result.rate;
                        }
                        results.data.Add(result);
                        lineNumber++;
                    }
                }
                else
                {
                    results.data = null;
                    results.status = 2;
                    results.message = L["ExcelNoData"];
                }
            }
            else
            {
                results.data = null;
                results.status = 2;
                results.message = L["OnlyUploadExcel"];
            }
            return results;
        }
        /// <summary>
        /// 油费批量上传
        /// </summary>
        public async Task<Result<List<SelfDriveCostDto>>> GetSelfDriveCostListFromExcel(IFormFile excelFile, string company)
        {
            Result<List<SelfDriveCostDto>> results = new Result<List<SelfDriveCostDto>>()
            {
                data = new List<SelfDriveCostDto>()
            };
            //检查传入文件是否为Excel
            if (excelFile.FileName.ToLower().EndsWith(".xls") || excelFile.FileName.ToLower().EndsWith(".xlsx"))
            {
                DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile);
                var list = dt.Rows.Cast<DataRow>().Select((s, i) => new
                {
                    //費用歸屬部門
                    deptid = s[0].ToString().Trim(),
                    //出发地
                    departureplace = s[1].ToString().Trim(),
                    //費用發生日期
                    cdate = s[2].ToString().Trim(),
                    //车辆类型
                    vehicletype = s[3].ToString().Trim(),
                    //行驶公里数
                    kilometers = s[4].ToString().Trim(),
                    //摘要
                    summary = s[5].ToString().Trim(),
                    //收款人工號
                    payeeid = s[6].ToString().Trim(),
                    //发票号码
                    invoice = s[7].ToString().Trim()
                }).ToList();
                if (list.Count > 0)
                {
                    var bdexpquery = (await _BDExpRepository.WithDetailsAsync()).Where(y => y.company == company).ToList();
                    var accountquery = (await _bankinfoRepository.WithDetailsAsync()).Where(w => list.Select(w => w.payeeid).ToList().Contains(w.emplid)).Select(w => new { w.emplid, w.bankDesc }).ToList();
                    var empquery = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => list.Select(w => w.payeeid).ToList().Contains(w.emplid)).Select(w => new { w.emplid, w.name, w.deptid }).ToList();
                    List<string> expnamepquery = (await _BDExpRepository.WithDetailsAsync()).Where(y => y.company == company).Select(x => x.expname).ToList();
                    List<string> cartypequery = (await _BDCarRepository.WithDetailsAsync()).Select(x => x.name).Distinct().ToList();
                    var carvaluequery = (await _BDCarRepository.WithDetailsAsync()).ToList();
                    var payeeids = (await _EmployeeInfoRepository.WithDetailsAsync()).Where(w => list.Select(x => x.payeeid).Contains(w.emplid)).ToList();
                    // 取得所有收款人的銀行資訊
                    List<string> distinctPayeeIds = list.Select(x => x.payeeid).Distinct().ToList();
                    List<string> banks = new List<string>();
                    // 取每个收款人的银行信息
                    foreach (string payeeId in distinctPayeeIds)
                    {
                        string bankInfo = await GetEmployeeBankAsync(payeeId);
                        if (!string.IsNullOrEmpty(bankInfo) &&
                            bankInfo != "無銀行資訊" &&
                            bankInfo != "API 回應失敗" &&
                            bankInfo != "銀行查詢失敗")
                        {
                            banks.Add(bankInfo);
                        }
                    }
                    // 對不同銀行別作卡控
                    if (banks.Distinct().Count() > 1)
                    {
                        results.message = L["BatchUpload-NotSameBank"];
                        results.data = null;
                        results.status = 2;
                        return results;
                    }
                    int lineNumber = 1;
                    var deptExistCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                    foreach (var item in list)
                    {
                        SelfDriveCostDto selfDriveCostDto = new SelfDriveCostDto();
                        var deptError = await ValidateExcelDeptidAsync(item.deptid, company, lineNumber, deptExistCache);
                        if (deptError != null)
                        {
                            results.message = deptError;
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        DateTime dtDate;
                        if (!DateTime.TryParse(item.cdate, out dtDate))
                        {
                            results.message = String.Format(L["IncorrectDate"], item.cdate);
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        if (!cartypequery.Contains(item.vehicletype))
                        {
                            results.message = L["NoVehicleType"];
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        decimal k;
                        if (Decimal.TryParse(item.kilometers, out k))
                        {
                            if (k <= 0)
                            {
                                results.message = L["IncorrectKilometers"];
                                results.data = null;
                                results.status = 2;
                                return results;
                            }
                            selfDriveCostDto.kilometers = k;
                        }
                        else
                        {
                            results.message = L["IncorrectKilometers"];
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        if (payeeids.Where(w => w.emplid == item.payeeid).FirstOrDefault() == null)
                        {
                            results.message = String.Format(L["PayeeNotExist"], item.payeeid);
                            results.data = null;
                            results.status = 2;
                            return results;
                        }
                        selfDriveCostDto.deptid = item.deptid;
                        selfDriveCostDto.summary = item.summary;
                        selfDriveCostDto.departureplace = item.departureplace;
                        selfDriveCostDto.cdate = dtDate;
                        selfDriveCostDto.vehicletype = item.vehicletype;
                        selfDriveCostDto.vehiclevalue = carvaluequery.Where(x => x.name == item.vehicletype).Select(x => x.type).FirstOrDefault();
                        selfDriveCostDto.total = carvaluequery.Where(x => x.name == item.vehicletype).Distinct().Select(x => x.amount).FirstOrDefault() * selfDriveCostDto.kilometers;
                        selfDriveCostDto.rate = 1;
                        selfDriveCostDto.payeeid = item.payeeid;
                        selfDriveCostDto.payeename = empquery.Where(w => w.emplid == item.payeeid).Select(w => w.name).FirstOrDefault();
                        selfDriveCostDto.bank = accountquery.Where(w => w.emplid == item.payeeid).Select(w => w.bankDesc).FirstOrDefault();
                        selfDriveCostDto.payeedept = empquery.Where(w => w.emplid == item.payeeid).Select(w => w.deptid).FirstOrDefault();
                        selfDriveCostDto.invoice = item.invoice;
                        results.data.Add(selfDriveCostDto);
                        lineNumber++;
                    }
                }
            }
            else
            {
                results.data = null;
                results.status = 2;
                results.message = L["OnlyUploadExcel"];
            }
            return results;
        }
        /// <summary>
        /// 存檔(送出產生流程)
        /// </summary>
        public async Task<Result<CashResult>> Submit(IFormCollection formCollection, string user, string token, string status = "P")
        {
            Result<CashResult> result = new Result<CashResult>();
            CashResult cash = new CashResult();
            // 預設狀態為失敗
            result.status = 2;
            // 處理Json
            CashHead list = TransformAndSetData(formCollection, user);
            string Applicationstatus = list.status;
            //判断单据中是否只有一个银行
            if (list.CashDetailList.Where(s => !String.IsNullOrEmpty(s.bank)).Select(w => ChineseConverter.Convert(w.bank, ChineseConversionDirection.TraditionalToSimplified)).Distinct().Count() > 1)
            {
                result.message = L["BatchUpload-NotSameBank"];
                return result;
            }
            if (!string.IsNullOrEmpty(list.rno))
            {
                //判断单据是否在签核中
                CashHead cashHead = await _CashHeadRepository.GetCashHeadByNo(list.rno);
                if (cashHead != null)
                {
                    if (!new string[] { ERSConsts.FormStatus.Temporary.ToValue(), ERSConsts.FormStatus.Rejected.ToValue(), ERSConsts.FormStatus.Returned.ToValue(), ERSConsts.FormStatus.Canceled.ToValue() }.Contains(cashHead.status))
                    {
                        result.message = string.Format(L["008"], L[cashHead.status]);
                        return result;
                    }
                }
                //是否为同一人提交
                if (await _CashHeadRepository.IsSelfCreate(list.rno, user))
                {
                    result.message = L["009"];
                    return result;
                }
            }
            // 存狀態 暫存/簽核中
            if (status.Equals("P"))
            {
                list.status = ERSConsts.FormStatus.PendingApproval.ToValue();
            }
            else
            {
                list.SetKeepStatus("RQ501");
                list.status = ERSConsts.FormStatus.Temporary.ToValue();
            }
            // 检查选择发票是否有异常
            List<Guid?> Iids = list.InvoiceList.Where(i => i.invoiceid != null).Select(i => i.invoiceid).Distinct().ToList();
            var invoiceContextById = list.InvoiceList
                .Select(invoice => new { invoice, RowNo = invoice.seq })
                .Where(x => x.invoice.invoiceid.HasValue)
                .GroupBy(x => x.invoice.invoiceid.Value)
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var first = g.First();
                        return (first.RowNo, first.invoice.invno ?? string.Empty);
                    });
            // 如果是送出且不是app才检查
            if (status.Equals("P") && list.clientType != "app" && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                var (isAbnormal, abnormalDetails) = await _bDInvoiceFolderDomainService.CheckAllInvoiceIsAbnormal(Iids, user, list.rno != null ? list.rno : "", invoiceContextById);
                if (isAbnormal)
                {
                    var messages = abnormalDetails;
                    result.message = string.Join(";<br>", messages);
                    return result;
                }
            }
            //check
            string noNeedCheckBankCompanyInfo = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == ERSConsts.AppconfigKeyEnum.no_needBankInfo.ToString()).FirstOrDefault().value;
            if (!noNeedCheckBankCompanyInfo.Contains(list.company))
            {
                BankInfoDto data = await _employeeDomainService.GetBankByEmpIdAndCompany(list.payeeId, list.company);
                list.SetPayeeBank(data);
            }
            // 如果是已存在的暫存單會先刪除資料
            if (!list.CheckIsExistRno())
            {
                string rno = await _AutoNoRepository.CreateCash4No();
                list.SetRno(rno);
            }
            else
            {
                await DeleteData(list);
                list.SetRno(list.rno);
            }
            //處理從「發票池」來的發票檔案
            await SaveInvoiceFolder(list, Iids);

            // 如果是送出且不是app才检查
            if (status.Equals("P") && list.clientType != "app" && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                var (isAbnormal, abnormalDetails) = await _bDInvoiceFolderDomainService.CheckAllInvoiceIsAbnormal(Iids, user, list.rno != null ? list.rno : "", invoiceContextById);
                if (isAbnormal)
                {
                    var messages = abnormalDetails;
                    result.message = string.Join(";<br>", messages);
                    return result;
                }
            }

            // 設置發票類型
            foreach (Invoice inv in list.InvoiceList)
            {
                var bdInvoic = await _BDInvoiceFolderRepository.GetInvInfoById(inv.invoiceid);
                if (bdInvoic != null)
                {
                    //防止前端选中发票时栏位mapping缺失
                    inv.invTypeCode = bdInvoic.invtypecode;
                    inv.source = bdInvoic.source;
                    inv.sellerTaxId = bdInvoic.sellertaxid;
                }

                BDInvoiceType invType = (await _bDInvoiceTypeRepository.WithDetailsAsync()).Where(x => x.InvType == inv.invtype).FirstOrDefault();
                if (invType != null)
                {
                    inv.invTypeCode = invType.InvTypeCode;
                }
            }
            // 發票存入發票夾
            await _BDInvoiceFolderRepository.InsertRno(Iids, list.rno, status);
            List<string> codes = list.CashDetailList.Select(w => w.expcode).Distinct().ToList();
            List<string> acctcodes = list.CashDetailList.Select(w => w.acctcode).Distinct().ToList();
            List<Guid?> senarioIds = list.CashDetailList.Select(w => w.senarioid).Distinct().ToList();
            //簽核流程類型
            string type = await _bDExpenseSenarioDomainService.GetSignDType(list.company, senarioIds);
            list.Setdtype(type);
            // 存附件
            await SaveFile(formCollection, list, Iids);
            cash.Stat = false;

            // 目前不確定是否要紙本發票先不使用TODO
            list.needPaper = "N";
            if (status.Equals("P") && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                cash.Stat = true;
            }

            //如果报销情景需要纸本签核，且发票不是电子发票，需要发送邮件给申请人交纸本
            string area = await _CompanyRepository.GetArea(list.company);
            if ("MY".Equals(area))
            {
                list.needPaper = "Y";
            }
            if (new string[] { "VN", "CN", "TW" }.Contains(area))
            {
                foreach (CashDetail detailItem in list.CashDetailList)
                {
                    var senariIds = detailItem.senarioid;
                    List<string> bDInvoiceTypes = await _bDInvoiceTypeRepository.GetInvoiceTypesBytype();

                    BDExpenseSenario bdExpenseSenario = await _bDExpenseSenarioRepository.GetBDExpById(senariIds);
                    if (bdExpenseSenario != null && bdExpenseSenario.requirespaperattachment)
                    {
                        foreach (Invoice inv in list.InvoiceList.Where(i => i.seq == detailItem.seq))
                        {
                            if (inv.abnormal != "Y")
                            {
                                if (!bDInvoiceTypes.Contains(inv.invTypeCode))
                                {
                                    list.needPaper = "Y";
                                    break;
                                }
                            }
                        }
                        if (list.needPaper == "Y") break;
                    }
                }
            }
            // 冲账
            if (status.Equals("P") && Applicationstatus != ERSConsts.FormStatus.Returned.ToValue())
            {
                Result<string> temp = await _CashAmountRepository.Reversal(list);
                if (temp.status == 2)
                {
                    result.status = 2;
                    result.message = String.Format(L["reversalError"], temp.data);
                    return result;
                }
            }
            // 存入單據明細等主資料
            if (status.Equals("P") && !CashDetailExpenseFieldValidator.TryValidate(list.CashDetailList, result, L))
            {
                return result;
            }

            bool saveFlag = await InsertData(list);
            //[存檔成功生成流程
            if (saveFlag)
            {
                if (status.Equals("P"))
                {
                    if (Applicationstatus == ERSConsts.FormStatus.Returned.ToValue())
                    {
                        Result<string> signFlowResult = await _approvalFlowDomainService.ApplicantSupplementApprove(list.rno, user, list);
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }
                    }
                    else
                    {
                        //新签核flow
                        Result<List<ApprovalFlowDto>> signFlowResult = await _approvalFlowDomainService.ApplyApprovalFlow(list, list.CashDetailList.ToList(), list.CashAmount);
                        if (signFlowResult.status != 1)
                        {
                            result.message = signFlowResult.message;
                            result.status = 2;
                            throw new ERSBusinessException(result.message);
                        }

                        //更新發票池狀態
                        if (list.InvoiceList.Count > 0 && _configuration.GetSection("isDev").Value != "true")
                        {
                            List<UpdatePayStatDto> invs = _ObjectMapper.Map<List<Invoice>, List<UpdatePayStatDto>>(list.InvoiceList.ToList());
                            ERSApplyDto eRSApplyDto = new()
                            {
                                Invoices = _ObjectMapper.Map<List<UpdatePayStatDto>, List<ERSInvDto>>(invs),
                                ERSRno = list.rno,
                                ERSUser = list.cuser,
                                ERSComCode = list.company
                            };
                            await _InvoiceDomainService.UpdateInvStatToRequested(eRSApplyDto, token);
                        }
                    }
                }
            }
            cash.rno = list.rno;
            result.data = cash;
            result.status = 1;
            return result;
        }
        /// <summary>
        /// 收款人資訊
        /// </summary>
        public async Task<Result<List<PayeeDto>>> GetPayeeInfo(string keyword, string currency)
        {
            Result<List<PayeeDto>> result = new Result<List<PayeeDto>>();

            // 員工列表
            List<EmployeeInfo> peopleList = await _EmployeeInfoRepository.QueryByEmplidOrEngName(keyword);

            // 模糊查詢員工
            if (peopleList == null || !peopleList.Any())
            {
                result.status = 1;
                result.message = L["PeopleList-Empty"];
                result.data = new List<PayeeDto>();
                return result;
            }
            //转换currency
            string convertedCurrency = ConvertCurrencyToBaseCurrency(currency);

            // 取銀行
            var accountquery = (await _bankinfoRepository.WithDetailsAsync()).Where(w => peopleList.Select(s => s.emplid).Contains(w.emplid)).WhereIf(!string.IsNullOrEmpty(convertedCurrency), x => x.currency.Equals(convertedCurrency)).FirstOrDefault();

            List<PayeeDto> payeeListDetail = peopleList.Select(w => new PayeeDto
            {
                payeeid = w.emplid,
                payeedept = w.deptid,
                payeename = w.name,
                payeename_EN = w.name_a,
                bank = accountquery != null ? accountquery.bankDesc : ""
            })
            .AsParallel()
            .OrderBy(s => s.payeeid.IndexOf(keyword))
            .ThenBy(s => s.payeeid)
            .Take(10)
            .ToList();


            result.data = payeeListDetail;
            return result;
        }

        /// <summary>
        /// 取得員工銀行資訊
        /// </summary>
        /// <param name="emplid">員工編號</param>
        /// <returns>回傳銀行資訊字串</returns>
        private async Task<string> GetEmployeeBankAsync(string emplid)
        {
            try
            {
                // 取參數
                string apiUrl = _configuration.GetSection("EmployeeBank:url").Value;
                string header = _configuration.GetSection("EmployeeBank:header").Value;
                string headerkey = _configuration.GetSection("EmployeeBank:headerkey").Value;

                var apiClient = _httpClientFactory.CreateClient();

                // 建立請求
                var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
                request.Headers.Add(header, headerkey);

                // 放員工編號
                var requestBody = new List<string> { emplid };
                var jsonBody = System.Text.Json.JsonSerializer.Serialize(requestBody);
                request.Content = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");

                var response = await apiClient.SendAsync(request);

                // 回傳成功
                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    var jObject = JObject.Parse(responseString);
                    var fetchedBankDesc = jObject["body"]?.FirstOrDefault()?["MULTI_BANK"]?.FirstOrDefault()?["BANK_DESC"]?.ToString();

                    return string.IsNullOrEmpty(fetchedBankDesc) ? "無銀行資訊" : fetchedBankDesc;
                }

                return "API 回應失敗";
            }
            catch (Exception ex)
            {
                return "銀行查詢失敗";
            }
        }
        /// <summary>
        /// 解析表單回傳內容
        /// </summary>
        public CashHead TransformAndSetData(IFormCollection formCollection, string user)
        {
            string clientType = formCollection["clientType"];
            string head = formCollection["head"];
            string detail = formCollection["detail"];
            string file = formCollection["file"];
            string inv = formCollection["inv"];
            string amount = formCollection["amount"];
            CashHeadDto hData = JsonConvert.DeserializeObject<CashHeadDto>(head);
            IList<CashDetailDto> dData = JsonConvert.DeserializeObject<IList<CashDetailDto>>(detail);
            IList<CashFileDto> fData = JsonConvert.DeserializeObject<IList<CashFileDto>>(file);
            IList<InvoiceDto> iData = JsonConvert.DeserializeObject<IList<InvoiceDto>>(inv);
            CashAmountDto aData = JsonConvert.DeserializeObject<CashAmountDto>(amount);
            CashHead list = _ObjectMapper.Map<CashHeadDto, CashHead>(hData);
            IList<CashDetail> detailData = _ObjectMapper.Map<IList<CashDetailDto>, IList<CashDetail>>(dData);
            IList<CashFile> fileData = _ObjectMapper.Map<IList<CashFileDto>, IList<CashFile>>(fData);
            IList<Invoice> invData = _ObjectMapper.Map<IList<InvoiceDto>, IList<Invoice>>(iData);
            CashAmount amountData = _ObjectMapper.Map<CashAmountDto, CashAmount>(aData);
            list.SetCash4(list, user);
            list.AddCash4Detail(detailData);
            list.AddFile(fileData);
            list.AddInvoice(invData);
            list.AddCashAmount(amountData);
            list.clientType = clientType;
            return list;
        }
        /// <summary>
        /// 刪除單據資料
        /// </summary>
        async Task DeleteData(CashHead list)
        {
            await _CashHeadRepository.DeleteAsync(await _CashHeadRepository.GetByNo(list.rno));
            await _CashDetailRepository.DeleteManyAsync(await _CashDetailRepository.GetByNo(list.rno));
            await _InvoiceRepository.DeleteManyAsync(await _InvoiceRepository.GetByNo(list.rno));
            await _CashFileRepository.DeleteManyAsync(await _CashFileRepository.GetByNo(list.rno));
            await _CashAmountRepository.DeleteAsync(await _CashAmountRepository.GetByNo(list.rno));
            List<ApprovalPaper> eFormPapers = (await _EFormPaperRepository.GetByNo(list.rno)).ToList();
            if (eFormPapers.Count > 0)
            {
                await _EFormPaperRepository.DeleteManyAsync(eFormPapers);
            }
        }
        /// <summary>
        /// 寫入單據資料
        /// </summary>
        async Task<bool> InsertData(CashHead list)
        {
            try
            {
                await _CashHeadRepository.InsertAsync(list);
                await _CashDetailRepository.InsertManyAsync(list.CashDetailList);
                await _InvoiceRepository.InsertManyAsync(list.InvoiceList);
                await _CashFileRepository.InsertManyAsync(list.CashFileList);
                await _CashAmountRepository.InsertAsync(list.CashAmount);
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        /// <summary>
        /// 處理「發票池」選入的發票，複製電子檔案並建立關聯記錄
        /// </summary>
        /// <param name="list">當前這筆報銷單的完整物件 (CashHead)</param>
        /// <param name="ids">被選中的發票池發票的 ID 列表</param>
        async Task SaveInvoiceFolder(CashHead list, List<Guid?> ids)
        {
            // 申請人資訊，取得其在 MinIO 中對應的儲存區域
            string area = await _minioDomainService.GetMinioArea(list.cuser);
            //撈發票資料
            List<BDInvoiceFolder> invoices = await _BDInvoiceFolderRepository.GetInvInfoListById(ids);
            List<CashFile> fileList = new();
            foreach (var invoice in invoices)
            {
                var temp = list.InvoiceList.Where(i => i.invoiceid == invoice.Id).First();
                string path = "";
                //檢查這張發票在發票池中是否有對應的檔案路徑
                if (!string.IsNullOrEmpty(invoice.filepath))
                    path = await _MinioDomainService.CopyInvoiceAsync(list.rno, invoice.filepath, invoice.invno, area, list.company);
                CashFile cashFile = new CashFile()
                {
                    rno = list.rno,
                    seq = temp.seq,
                    item = temp.item,
                    category = invoice.invtypename,
                    filetype = !string.IsNullOrEmpty(invoice.filepath) ? invoice.category : "",
                    path = path,
                    filename = !string.IsNullOrEmpty(invoice.filepath) ? invoice.invtypename + invoice.amount.ToString() + Path.GetExtension(invoice.filepath) : "",
                    formcode = list.formcode,
                    tofn = !string.IsNullOrEmpty(invoice.filepath) ? Path.GetFileName(invoice.filepath) : "",
                    ishead = "Y",
                    status = "I",
                    company = list.company,
                    cdate = DateTime.Now,
                    cuser = list.cuser
                };
                list.AddCashFile(cashFile);
            }
        }
        /// <summary>
        /// 存入單據附件檔案
        /// </summary>
        async Task SaveFile(IFormCollection formCollection, CashHead list, List<Guid?> ids)
        {
            string area = await _minioDomainService.GetMinioArea(list.cuser);
            Dictionary<string, int> fileCount = new Dictionary<string, int>();
            List<string> fileNames = formCollection.Files.Select(w => w.FileName).ToList();
            foreach (var file in formCollection.Files)
            {
                string path = "";
                string type = "";
                if (!string.IsNullOrEmpty(_Configuration.GetSection("UnitTest")?.Value))
                    type = "image/jpeg";
                else
                    type = file.ContentType;
                string fileName = file.FileName;
                using (var steam = file.OpenReadStream())
                {
                    if (fileCount.ContainsKey(fileName))
                    {
                        int count = fileCount[fileName];
                        fileCount[fileName] = count + 1;
                        fileName = $"{Path.GetFileNameWithoutExtension(file.FileName)} ({count}){Path.GetExtension(file.FileName)}";
                    }
                    else
                    {
                        fileCount.Add(fileName, 1);
                    }
                    path = await _MinioDomainService.PutObjectAsync(list.rno, fileName, steam, type, area, list.company);
                }
                list.SetOriginalFileNameAndSavePath(file.Name, path, fileName, type);
            }
        }
        /// <summary>
        /// 檢核 Excel 費用歸屬部門（與 CASH_5 一致，含 cost center 模糊查詢）
        /// </summary>
        /// <returns>錯誤訊息；通過時回傳 null</returns>
        private async Task<string> ValidateExcelDeptidAsync(string deptid, string company, int lineNumber, Dictionary<string, bool> deptExistCache)
        {
            deptid = deptid?.Trim();
            if (string.IsNullOrWhiteSpace(deptid))
            {
                return String.Format(L["cash5-excel-deptid"], lineNumber);
            }

            if (!deptExistCache.TryGetValue(deptid, out _))
            {
                if (!string.IsNullOrEmpty(deptid) && deptid.Length < 6)
                {
                    return String.Format(L["cash5-excel-deptid"], lineNumber);
                }

                var empOrgs = await _emporgService.QueryVagues(deptid, company);
                if (empOrgs != null && empOrgs.Any())
                {
                    deptExistCache[deptid] = true;
                }
                else
                {
                    return String.Format(L["cash5-excel-deptid"], lineNumber);
                }
            }

            return null;
        }

        /// <summary>
        /// 安全地將 Excel 儲存格值轉換為字串
        /// </summary>
        private string SafeToString(object value)
        {
            if (value == null || value == DBNull.Value)
                return string.Empty;
            return value.ToString().Trim();
        }

        /// <summary>
        /// 安全地將 Excel 儲存格值轉換為 Decimal
        /// </summary>
        private decimal SafeToDecimal(object value)
        {
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString()))
                return 0m;

            if (decimal.TryParse(value.ToString(), out decimal result))
                return result;

            return 0m;
        }

        /// <summary>
        /// Excel 檔案日期轉換
        /// </summary>
        private DateTime TryParseToDateTime(string value)
        {
            DateTime result;

            // 支持的日期格式列表
            string[] formats = {
                "yyyy/MM/dd",
                "yyyy-MM-dd",
                "yyyyMMdd"
            };

            // 尝试解析这些格式中的任意一种
            if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return result;
            }

            // 解析其他文化默认格式
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return result;
            }

            // 如果无法解析，则返回默认值
            return DateTime.MinValue;
        }

        private string ConvertCurrencyToBaseCurrency(string currency)
        {
            if (string.IsNullOrEmpty(currency))
            {
                return currency;
            }

            // 幣別轉換對應表
            var currencyMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "NTD", "TWD" },  // 台幣：NTD -> TWD
                { "RMB", "CNY" }   // 人民幣：RMB -> CNY
            };

            // 如果存在轉換對應，返回轉換後的值；否則返回原值
            return currencyMap.ContainsKey(currency) ? currencyMap[currency] : currency;
        }
    }
}

