﻿using ERS.Application.Contracts.DTO.Application;
using ERS.Application.Contracts.DTO.Invoice;
using ERS.Domain.IDomainServices;
using ERS.DomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.Application.BcfpInvoice;
using ERS.DTO.Auth;
using ERS.DTO.BDInvoiceRail;
using ERS.DTO.Invoice;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.QRCodeScan;
using ExpenseApplication.Model.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.HSSF.UserModel; // 用於處理 xls 格式
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.ObjectMapping;
using static ERS.ERSConsts;

namespace ERS.Domain.DomainServices
{
    public class InvoiceDomainService : CommonDomainService, IInvoiceDomainService
    {
        private IRepository<Invoice, Guid> _invoiceRepository;
        private IQRCodeScanHelper _QRCodeScanHelper;
        private IBDInvoiceFolderRepository _BDInvoiceFolderRepository;
        private IBDInvoiceFolderLegacyRepository _BDInvoiceFolderLegacyRepository;
        private ICompanyRepository _CompanyRepository;
        private ICashDetailRepository _CashDetailRepository;
        private IObjectMapper _ObjectMapper;
        private IHttpClientFactory _HttpClient;
        private IConfiguration _configuration;
        private PDFHelper _PDFHelper;
        private ILogger<InvoiceDomainService> _logger;
        private IBDInvoiceTypeRepository _bDInvoiceTypeRepository;
        private IMinioDomainService _MinioDomainService;
        private IDIService _iDIService;
        private IBDCompanyCategoryDomainService _IBDCompanyCategoryDomainService;
        private IBDInvoiceTypeRepository _IBDInvoiceTypeRepository;
        private IOcrResultRepository _IOcrResultRepository;
        private IBDCompanyCategoryRepository _IBDCompanyCategoryRepository;
        private IAuthService _AuthService;
        private IEmployeeInfoRepository _employeeInfoRepository;
        private IBDTicketRailRepository _BDTicketRailRepository;
        private ICorporateRegistrationRepository _CorporateRegistrationRepository;
        private IInvoiceTypeMappingRepository _InvoiceTypeMappingRepository;
        private IBDInvoiceRailDomainService _IBDInvoiceRailDomainService;
        private ITransportationCorpRepository _transportationCorpRepository;

        public InvoiceDomainService(
            IRepository<Invoice, Guid> invoiceRepository,
            IObjectMapper ObjectMapper,
            IHttpClientFactory HttpClient,
            IConfiguration configuration,
            IQRCodeScanHelper QRCodeScanHelper,
            IBDInvoiceFolderRepository BDInvoiceFolderRepository,
            IBDInvoiceFolderLegacyRepository BDInvoiceFolderLegacyRepository,
            ICashDetailRepository CashDetailRepository,
            ICompanyRepository CompanyRepository,
            IMinioDomainService MinioDomainService,
            IBDInvoiceTypeRepository bDInvoiceTypeRepository,
            ILogger<InvoiceDomainService> logger,
            PDFHelper pDFHelper,
            IDIService iDIService,
            IBDCompanyCategoryDomainService iBDCompanyCategoryDomainService,
            IBDInvoiceTypeRepository iBDInvoiceTypeRepository,
            IOcrResultRepository iOcrResultRepository,
            IBDCompanyCategoryRepository iBDCompanyCategoryRepository,
            IAuthService iAuthService,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDTicketRailRepository iBDTicketRailRepository,
            ICorporateRegistrationRepository iCorporateRegistrationRepository,
            IInvoiceTypeMappingRepository iInvoiceTypeMappingRepository,
            IBDInvoiceRailDomainService iBDInvoiceRailDomainService,
            ITransportationCorpRepository transportationCorpRepository
            )
        {
            _invoiceRepository = invoiceRepository;
            _ObjectMapper = ObjectMapper;
            _HttpClient = HttpClient;
            _configuration = configuration;
            _QRCodeScanHelper = QRCodeScanHelper;
            _BDInvoiceFolderRepository = BDInvoiceFolderRepository;
            _BDInvoiceFolderLegacyRepository = BDInvoiceFolderLegacyRepository;
            _CompanyRepository = CompanyRepository;
            _CashDetailRepository = CashDetailRepository;
            _MinioDomainService = MinioDomainService;
            _PDFHelper = pDFHelper;
            _logger = logger;
            _bDInvoiceTypeRepository = bDInvoiceTypeRepository;
            _iDIService = iDIService;
            _IBDCompanyCategoryDomainService = iBDCompanyCategoryDomainService;
            _IBDInvoiceTypeRepository = iBDInvoiceTypeRepository;
            _IOcrResultRepository = iOcrResultRepository;
            _IBDCompanyCategoryRepository = iBDCompanyCategoryRepository;
            _AuthService = iAuthService;
            _employeeInfoRepository = employeeInfoRepository;
            _BDTicketRailRepository = iBDTicketRailRepository;
            _CorporateRegistrationRepository = iCorporateRegistrationRepository;
            _InvoiceTypeMappingRepository = iInvoiceTypeMappingRepository;
            _IBDInvoiceRailDomainService = iBDInvoiceRailDomainService;
            _transportationCorpRepository = transportationCorpRepository;
        }

        //生成单子后修改发票池状态
                private async Task<Result<string>> UpdatePaInvoiceStat(List<UpdatePayStatDto> invList, string status, string token)
        {
            Result<string> result = new Result<string>();
            string url = this._configuration.GetSection("AutoPA:UpdatePayStat").Value;
            url = url + "?Paymentstat=" + status;
            HttpClient httpClient = _HttpClient.CreateClient();
            token = await _AuthService.GetIDMToken();
            httpClient.DefaultRequestHeaders.Add("Authorization", token);
            string datas = JsonConvert.SerializeObject(invList);
            PaResult<string> response = await httpClient.PostHelperAsync<PaResult<string>>(url, datas);
            if (response == null)
            {
                _logger.LogError("AutoPA:变更发票状态({Status})失败。status:fail。入参: {Datas}", status, datas);
            }
            else if (response.data == "success")
            {
                _logger.LogInformation("AutoPA:变更发票状态({Status})。status: {ResponseData}。入参: {Datas}", status, response.data, datas);
            }
            return result;
        }
        private async Task<Result<string>> UpdatePaInvoiceStat(ERSApplyDto ersApplyDto, string token)
        {
            Result<string> result = new Result<string>();
            string url = this._configuration.GetSection("AutoPA:UpdatePaInvoiceStat").Value;
            HttpClient httpClient = _HttpClient.CreateClient();
            token = await _AuthService.GetIDMToken();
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
        /// <summary>
        /// 更新發票狀態為已請款 new
        /// </summary>
        public async Task<Result<string>> UpdateInvStatToRequested(ERSApplyDto eRSApplyDto, string token)
        {
            Result<string> result = new Result<string>();
            if (eRSApplyDto.Invoices.Any(w => !string.IsNullOrEmpty(w.Invno)))
            {
                eRSApplyDto.Paymentstat = "P02";
                result = await UpdatePaInvoiceStat(eRSApplyDto, token);
            }
            return result;
        }
        /// <summary>
        /// 更新發票狀態為待請款
        /// </summary>
        public async Task<Result<string>> UpdateInvoiceToUnrequested(string rno, string token)
        {
            List<UpdatePayStatDto> invs = await (await _invoiceRepository.WithDetailsAsync()).Where(x => x.rno == rno).Select(i => new UpdatePayStatDto() { invno = i.invno, invcode = i.invcode }).AsNoTracking().ToListAsync();
            return await UpdateInvStatToUnrequested(invs, token);
        }
        /// <summary>
        /// 更新發票狀態為待請款
        /// </summary>
        public async Task<Result<string>> UpdateInvoiceToUnrequested(List<UpdatePayStatDto> invList, string token)
        {
            return await UpdatePaInvoiceStat(invList, "P01", token);
        }
        /// <summary>
        /// 更新發票狀態為待請款 new
        /// </summary>
        public async Task<Result<string>> UpdateInvStatToUnrequested(List<UpdatePayStatDto> invList, string token)
        {
            ERSApplyDto eRSApplyDto = new()
            {
                Paymentstat = "P01",
                Invoices = _ObjectMapper.Map<List<UpdatePayStatDto>, List<ERSInvDto>>(invList)
            };
            return await UpdatePaInvoiceStat(eRSApplyDto, token);
        }
        public async Task<Invoice> queryInvoice(string invcode, string invno)
        {
            return (await _invoiceRepository.WithDetailsAsync()).Where(b => b.invcode == invcode && b.invno == invno).AsNoTracking().FirstOrDefault();
        }

        /// <summary>
        /// 存在发票池&&pdf格式&&没异常 —— 不需加签财务
        /// 存在发票池&&电子发票&&pdf格式 —— 不需送纸本单及提示
        /// </summary>
        public async Task<Result<bool>> checkInvoicePaid(CashHead head, string token)
        {
            Result<bool> result = new Result<bool>();
            CashResult invoiceStat = new CashResult();

            // 預設所有狀態 (False)
            var checkInvoicStatus = new CheckInvoiceDto();
            string msg = "";
            bool paperStatus = false;

            // 單據發票資訊
            if (head.InvoiceList == null && !head.InvoiceList.Any())
            {
                return ResultHelper.Error(result, "noData");
            }

            IList<Invoice> list = head.InvoiceList;

            IList<PaInvoice> invoices = null;
            if (invoices != null && invoices.Any())
            {
                invoices = await querPAInvoices(list, token);
            }


            foreach (Invoice item in list)
            {
                // 若沒有票夹发票id，無須檢測
                if (item.invoiceid == null)
                {
                    continue;
                }


                // 判斷是否為 PDF
                string path = head.CashFileList.Where(i => i.seq == item.seq && i.item == item.item && i.status != "F").FirstOrDefault()?.path;
                if (!string.IsNullOrEmpty(path))
                {
                    checkInvoicStatus.isFilePDF = true;
                }
                // 無須紙本簽核
                if (!string.IsNullOrEmpty(item.invno))
                {
                    checkInvoicStatus.isPaper = true;
                }

                // 判斷是否為異常發票
                if (!string.IsNullOrEmpty(item.abnormalreason))
                {
                    checkInvoicStatus.isErrorInvoic = true;
                }

                // 查詢票夾
                bool existAutopa = await _BDInvoiceFolderRepository.CheckInvoiceExistAutopa(item.invno, item.invcode);

                // 判斷發票是否存在於發票池
                if (invoices != null)
                {
                    PaInvoice PaInvoice = invoices.Where(i => i.Invcode == item.invcode & i.Invno == item.invno).FirstOrDefault();
                    if (PaInvoice != null)
                    {
                        string expdesc = PaInvoice.Expcode;
                        string Invtype = PaInvoice.Invtype;
                        if (PaInvoice.Paymentstat == "P02" || PaInvoice.Paymentstat == "P03")
                        {
                            msg += (L["001"] + PaInvoice.Invno + L["002"] + PaInvoice.paymentStatDesc + L["007"]) + ",";
                            checkInvoicStatus.isPaInvoicing = true;
                        }
                        if (!String.IsNullOrEmpty(PaInvoice.Expcode))
                        {
                            // 紅字沖銷發票 || 發票已作廢
                            if (expdesc == L["004"] || expdesc == L["005"])
                            {
                                msg += (L["001"] + PaInvoice.Invno + L["002"] + expdesc + L["007"]) + ",";
                                checkInvoicStatus.isPaInvoicing = true;
                            }
                        }
                    }
                }

                // 只要有發票檢測需要紙本直接return
                paperStatus = await this.PaperMessage(checkInvoicStatus);
                if (paperStatus)
                {
                    return ResultHelper.Success(paperStatus);
                }
            }

            // 如果有 error message 直接回傳狀態
            if (!string.IsNullOrEmpty(msg))
            {
                return ResultHelper.Error(result, msg);
            }

            // 直接回傳檢測結果
            return ResultHelper.Success(paperStatus);
        }

        private async Task<bool> PaperMessage(CheckInvoiceDto checkData)
        {
            //所有 PDF 都不須送紙本資料至財務
            if (checkData.isFilePDF)
            {
                return false;
            }
            else
            {
                // 非PDF的情況，根據財務相關條件進行判斷
                if (!checkData.isErrorInvoic && checkData.isFinancialSigin && checkData.isPaper /*|| checkData.isHaveCash3*/)
                {
                    // 如果有預支金、財務簽核、或指定是紙本單據，則需提交至財務
                    return true;
                }
                else
                {
                    // 其他非PDF情況，無需送紙本資料至財務
                    return false;
                }
            }
        }

        /// <summary>
        /// 请求autopa api查询发票池信息
        /// </summary>
        public async Task<Result<PaInvoice>> querPAInvoice(string invcode, string invno, string token = "")
        {
            Result<PaInvoice> PaInvoice = new Result<PaInvoice>();
            string url = this._configuration.GetSection("AutoPA:Invoice").Value;
            url = url + "?invcode=" + invcode + "&invno=" + invno;
            HttpClient httpClient = _HttpClient.CreateClient();
            token = await _AuthService.GetIDMToken();
            httpClient.DefaultRequestHeaders.Add("Authorization", token);
            HttpResponseMessage response = await httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                String jsonStr = response.Content.ReadAsStringAsync().Result;
                PaInvoice msgdata = JsonConvert.DeserializeObject<PaInvoice>(jsonStr);
                PaInvoice.message = "success";
                PaInvoice.status = 1;
                if (msgdata != null)
                {
                    PaInvoice.data = msgdata;
                }
            }
            return PaInvoice;
        }
        //请求autopa api查询发票信息
        public async Task<IList<PaInvoice>> querPAInvoices(IList<Invoice> list, string Token = "")
        {
            string url = this._configuration.GetSection("AutoPA:Invoice").Value;
            List<ERSInvDto> eRSInvs = new List<ERSInvDto>();
            foreach (var item in list)
            {
                ERSInvDto eRSInvDto = new ERSInvDto();
                eRSInvDto.Invcode = string.IsNullOrEmpty(item.invcode) ? "" : item.invcode;
                eRSInvDto.Invno = item.invno;
                eRSInvs.Add(eRSInvDto);
            }
            string datas = JsonConvert.SerializeObject(eRSInvs);
            HttpClient httpClient = _HttpClient.CreateClient();
            Token = await _AuthService.GetIDMToken();
            IList<PaInvoice> response = await httpClient.PostHelperAsync<IList<PaInvoice>>(url, datas, token: Token);
            return response;
        }
        public string GetIDMToken(HttpClient HttpClient)
        {

            return _AuthService.GetIDMToken().Result;
        }

        /// <summary>
        /// 全电票请求autopa获取信息，废弃
        /// </summary>


        /// <summary>
        /// 讀取QRCode識別發票信息，然後根據發票號碼去發票池進行資料匹配
        /// </summary>
        public async Task<Result<List<InvoiceDto>>> ReadInvoiceInfoByFile(IFormCollection formCollection, string invoiceArea, string user, string token)
        {
            Result<List<InvoiceDto>> resultList = new Result<List<InvoiceDto>>();
            List<InvoiceDto> list = new List<InvoiceDto>();

            try
            {
                var files = formCollection.Files;
                foreach (var file in files)
                {
                    InvoiceDto invoiceDto = new InvoiceDto();//创建发票对象
                    invoiceDto.paymentstat = true;
                    invoiceDto.flag = file.Name;
                    invoiceDto.filename = file.FileName;

                    Common.Result<IList<string>> result;

                    //QRCode掃描
                    result = await _QRCodeScanHelper.LocalScan(file);

                    _logger.LogInformation("scan qrcode result: {Result}", JsonConvert.SerializeObject(result));
                    //识别成功
                    if (result != null && result.data != null && result.data.Count > 0)
                    {
                        string str1 = result.data[0].Substring(0, 4);
                        if (str1 == "http" && !result.data[0].Contains("bcfp.shenzhen") && result.data[0].Contains("guangdong.chinatax.gov"))
                        {   //通用机打发票
                            HttpClient httpClient = _HttpClient.CreateClient();
                            HttpResponseMessage response = await httpClient.GetAsync(result.data[0]);
                            if (response.IsSuccessStatusCode)
                            {
                                String jsonStr = response.Content.ReadAsStringAsync().Result;
                                Regex reg = new Regex(@"<span .*?>(.*?)</span>");
                                var tt = reg.Matches(jsonStr);
                                int i = 0;
                                foreach (Match str in tt)
                                {
                                    if (i % 2 != 0 && i != 0)
                                    {
                                        i = i + 1;
                                        continue;
                                    }
                                    i = i + 1;
                                    string pp = str.Groups[1].Value;
                                    string value = tt[i].Groups[1].Value;
                                    if (pp == "发票代码：")
                                    {
                                        invoiceDto.invcode = value;
                                    }
                                    if (pp == "发票号码：")
                                    {
                                        invoiceDto.invno = value;
                                    }
                                    if (pp == "付款方名称：")
                                    {
                                        invoiceDto.paymentName = value;
                                    }
                                    if (pp == "付款方证件号：")
                                    {
                                        invoiceDto.paymentNo = value;
                                    }
                                    if (pp == "收款方名称：")
                                    {
                                        invoiceDto.collectionName = value;
                                    }
                                    if (pp == "收款方证件号：")
                                    {
                                        invoiceDto.collectionNo = value;
                                    }
                                    if (pp == "合计金额：")
                                    {
                                        invoiceDto.oamount = Convert.ToDecimal(value);
                                    }
                                    if (pp == "开票日期：")
                                    {
                                        invoiceDto.invdate = Convert.ToDateTime(value);
                                    }
                                    if (pp == "发票状态：")
                                    {
                                        invoiceDto.paytype = value;
                                    }
                                }
                            }
                        }
                        else if (result.data[0].StartsWith("https") && result.data[0].Contains("bcfp.shenzhen"))
                        {
                            InvoiceDto bcfpInfo = await GetBcfpInvInfo(result.data[0]);
                            invoiceDto.invcode = bcfpInfo.invcode;
                            invoiceDto.invno = bcfpInfo.invno;
                        }
                        else
                        {
                            int num = Regex.Matches(result.data[0], ",").Count;
                            if (num < 3)
                            {
                                invoiceDto.isfill = true;//识别失败
                                invoiceDto.msg = L["ReadInvoice-QRCodeError"];
                                list.Add(invoiceDto);
                                continue;
                            }
                            //增值税发票
                            string[] arr = result.data[0].Split(",");
                            invoiceDto.invcode = arr[2].Trim();
                            invoiceDto.invno = arr[3].Trim();
                        }

                        if (!string.IsNullOrEmpty(invoiceDto.invno))
                        {
                            //发票池检查
                            var queryResult = await QueryInvoiceByNo(invoiceDto.invno, invoiceDto.invcode, invoiceArea, token);
                            if (queryResult.data != null && queryResult.data.Count > 0)
                            {
                                if (queryResult.data[0].existpool == true)
                                {
                                    invoiceDto = queryResult.data[0];
                                }
                                //二维码可识别，但发票池无数据
                                else
                                {
                                    invoiceDto.isfill = true;
                                    invoiceDto.existpool = false;
                                    invoiceDto.msg = L["ReadInvoice-PaNoData"];
                                }

                            }
                        }
                        else
                        {
                            invoiceDto.isfill = true;//识别失败
                            invoiceDto.existpool = false;
                            invoiceDto.msg = L["ReadInvoice-RecognizeError"];
                        }
                    }
                    else
                    {
                        invoiceDto.isfill = true;//识别失败
                        invoiceDto.existpool = false;
                        invoiceDto.msg = L["ReadInvoice-RecognizeError"];
                    }
                    list.Add(invoiceDto);
                }

                resultList.data = list;
            }
            catch (Exception ex)
            {
                _logger.LogError("ReadInvoiceInfoByFile error: {Error}", ex.Message);
                resultList.status = 2;
                resultList.message = ex.Message;
            }

            return resultList;
        }

        /// <summary>
        /// 上傳發票
        /// </summary>
        public async Task<Result<List<Result<string>>>> UploadInvoices(IFormCollection formCollection, string userId)
        {
            string area = await _MinioDomainService.GetMinioArea(userId);
            Result<List<Result<string>>> result = new();
            string invoices = formCollection["invoices"];

            // 因 APP 每次儲存都會儲存票夾，所以在此新增一個驗證，防止相同票夾資料重複上傳
            List<InvoiceDto> invData = await ProcessInvoicesAsync(invoices);
            List<Result<string>> results = new List<Result<string>>();
            if (invData == null || !invData.Any())
            {
                return ResultHelper.Error(new Result<List<Result<string>>>(), string.Format(L["InvoiceIsAbnormal"]));
            }
            var invPairs = invData
                .Where(w => !string.IsNullOrEmpty(w.invno))
                .Select(s => new { s.invno, s.invcode })
                .Distinct()
                .ToList();
            var invnoList = invPairs.Select(x => x.invno).Distinct().ToList();
            var dbList = (await _BDInvoiceFolderRepository.WithDetailsAsync())
                .Where(w => invnoList.Contains(w.invno)).AsNoTracking()
                .ToList();
            var legacyDBList = (await _BDInvoiceFolderLegacyRepository.WithDetailsAsync())
                .Where(w => invnoList.Contains(w.invno)).AsNoTracking()
                .ToList();    

            var existList = (from folder in dbList
                             join pair in invPairs on folder.invno equals pair.invno
                             where
                                (string.IsNullOrEmpty(pair.invcode) && string.IsNullOrEmpty(folder.invcode)) ||
                                (!string.IsNullOrEmpty(pair.invcode) && pair.invcode == folder.invcode)
                             select new { folder.invno, folder.invcode, folder.emplid })
                            .ToList();
            List<BDInvoiceFolder> bDInvoiceFolders = new List<BDInvoiceFolder>();
            List<string> fileFlagList = formCollection.Files.Select(w => w.Name).ToList();
            foreach (var item in invData)
            {
                if (String.IsNullOrEmpty(item.invtypename) || String.IsNullOrEmpty(item.curr))
                {
                    results.Add(new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-IncompleteInfo"], status = 2 });
                    continue;
                }
                if (existList.Where(s => s.invcode == (String.IsNullOrEmpty(item.invcode) ? "" : item.invcode) && s.invno == item.invno).Count() > 0)
                {
                    var existInvoice = existList.Where(s => s.invcode == (String.IsNullOrEmpty(item.invcode) ? "" : item.invcode) && s.invno == item.invno).FirstOrDefault();
                    if(existInvoice.emplid.Equals(userId))
                      results.Add(new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistFolder"] + existInvoice.emplid + "," + L["SelectFromMyInvoice"], status = 2 });
                    else
                      results.Add(new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistFolder"] + existInvoice.emplid, status = 2 });
                    continue;
                }
                if (item.paytype == ERSConsts.InvoicePayTypeEnum.Requested.ToString())
                {
                    results.Add(new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-Requested"], status = 2 });
                    continue;
                }
                if (item.expcode != null)
                {
                    if (item.expcode.Contains("EXP004"))
                    {
                        results.Add(new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-InvoiceInvalid"], status = 2 });
                        continue;
                    }
                    if (item.expcode.Contains("EXP005") || item.expcode.Contains("EXP021"))
                    {
                        results.Add(new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-RedInvoice"], status = 2 });
                        continue;
                    }
                }
                BDInvoiceFolder bDInvoiceFolder = _ObjectMapper.Map<InvoiceDto, BDInvoiceFolder>(item);
                bDInvoiceFolder.buyername = bDInvoiceFolder.buyername;
                bDInvoiceFolder.invdate = bDInvoiceFolder.invdate.HasValue ? item.invdate : null;
                bDInvoiceFolder.paytype = ERSConsts.InvoicePayTypeEnum.Unrequested.ToValue();
                bDInvoiceFolder.emplid = userId;
                bDInvoiceFolder.company = ERSConsts.Company_All;
                bDInvoiceFolder.cuser = userId;
                bDInvoiceFolder.cdate = System.DateTime.Now;
                if (String.IsNullOrEmpty(bDInvoiceFolder.invcode))
                {
                    bDInvoiceFolder.invcode = "";
                }
                foreach (var item1 in formCollection.Files)
                {
                    if (item1.Name == item.flag || item1.FileName == item.flag)
                    {
                        string invno = invData.Where(w => w.flag == item1.Name).FirstOrDefault()?.invno;
                        if (String.IsNullOrEmpty(invno))
                        {
                            invno = "other";
                        }
                        string path = "";
                        string type = "";
                        if (!string.IsNullOrEmpty(_configuration.GetSection("UnitTest")?.Value))
                            type = "image/jpeg";
                        else
                            type = item1.ContentType;
                        using (var steam = item1.OpenReadStream())
                        {
                            if (!String.IsNullOrEmpty(invno))
                            {
                                if (item1.ContentType == "image/jpeg")
                                {
                                    path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "jpg" ? item1.FileName : (item1.FileName + ".jpg"), steam, type, area);
                                }
                                else if (item1.ContentType == "image/png")
                                {
                                    path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "png" ? item1.FileName : (item1.FileName + ".png"), steam, type, area);
                                }
                                else if (item1.ContentType == "application/pdf")
                                {
                                    path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "pdf" ? item1.FileName : (item1.FileName + invno + ".pdf"), steam, type, area);
                                }
                                else if (item1.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                                {
                                    path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "xlsx" ? item1.FileName : (item1.FileName + invno + ".xlsx"), steam, type, area);
                                }
                                else if (item1.ContentType == "application/vnd.ms-excel")
                                {
                                    path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "xls" ? item1.FileName : (item1.FileName + invno + ".xls"), steam, type, area);
                                }
                            }
                        }
                        bDInvoiceFolder.filepath = path;
                        bDInvoiceFolder.category = type;
                    }
                }
                if (!String.IsNullOrEmpty(item.invno))
                {
                    if (bDInvoiceFolders.Select(w => w.invno).Contains(item.invno))
                    {
                        results.Add(new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistUploadList"], status = 2 });
                        continue;
                    }
                }
                bDInvoiceFolders.Add(bDInvoiceFolder);
                results.Add(new Result<string> { data = item.flag, message = L["UploadInvoice-UploadSuccess"] });
            }
            await _BDInvoiceFolderRepository.InsertManyAsync(bDInvoiceFolders, true);
            result.data = results;
            result.total = results.Count;
            return result;
        }
        //url检查
        public async Task<Result<bool>> UrlCheck(ReadInvFileDto request)
        {
            Result<bool> result = new Result<bool>();
            result.data = true;
            request.url = request.url.Trim().Replace(" ", "");
            string regex = @"^(http|https)\://([a-zA-Z0-9\.\-]+(\:[a-zA-Z0-9\.&%\$\-]+)*@)*((25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9])\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[0-9])|localhost|([a-zA-Z0-9\-]+\.)*[a-zA-Z0-9\-]+\.(com|edu|gov|int|mil|net|org|biz|arpa|info|name|pro|aero|coop|museum|[a-zA-Z]{1,10}))(\:[0-9]+)*(/($|[a-zA-Z0-9\.\,\?\'\\\+&%\$#\=~_\-]+))*$";
            if (String.IsNullOrEmpty(request.url) || !Regex.IsMatch(request.url, regex))
            {
                result.message = L["url格式不合法，请检查！"];
                result.status = 2;
                result.data = false;
                return result;
            }
            HttpClient httpClient = _HttpClient.CreateClient();
            HttpResponseMessage responseMessage = await httpClient.GetAsync(request.url);
            if (!responseMessage.IsSuccessStatusCode)
            {
                result.message = L["该url返回数据异常，请检查！"];
                result.status = 2;
                result.data = false;
                return result;
            }
            return result;
        }
        //读取url获取文件
        public async Task<Result<byte[]>> GetInvFileFromUrl(ReadInvFileDto request)
        {
            Result<byte[]> result = new Result<byte[]>();
            byte[] fileBytes = null;
            request.url = request.url.Trim().Replace(" ", "");
            HttpClient httpClient = _HttpClient.CreateClient();
            HttpResponseMessage responseMessage = await httpClient.GetAsync(request.url);
            if (responseMessage.IsSuccessStatusCode)
            {
                fileBytes = await responseMessage.Content.ReadAsByteArrayAsync();
            }
            result.data = fileBytes;
            return result;
        }
        public async Task<HttpResponseMessage> GetInvFileFromUrlResponse(Request<ReadInvFileDto> request)
        {
            HttpClient httpClient = _HttpClient.CreateClient();
            return await httpClient.GetAsync(request.data.url);
        }
        //发票分享
        public async Task<Result<string>> ShareInvoice(ShareInvoiceDto request)
        {
            Result<string> result = new Result<string>();
            BDInvoiceFolder bDInvoiceFolder = await _BDInvoiceFolderRepository.GetInvInfoById(request.Id);
            EmployeeInfo employeeInfo = await _employeeInfoRepository.QueryByEmplid(request.emplid);
            EmployeeInfo employeeInfo1 = await _employeeInfoRepository.QueryByEmplid(bDInvoiceFolder.emplid);
            if (employeeInfo == null)
            {
                result.status = 2;
                result.message = L["Invoice-ShareFail"] + "：" + L["ShareInvoice-EmplidNotExist"];
                return result;
            }
            if (employeeInfo.termination_dt != null)
            {
                result.status = 2;
                result.message = L["Invoice-ShareFail"] + "：" + L["ShareInvoice-EmplidDimission"];
                return result;
            }
            if (employeeInfo.company != employeeInfo1.company)
            {
                if (await (await _CompanyRepository.WithDetailsAsync()).Where(i => i.CompanyCategory == employeeInfo.company || i.CompanyCategory == employeeInfo1.company).Select(i => i.CompanySap).Distinct().CountAsync() > 1)
                {
                    result.status = 2;
                    result.message = L["Invoice-ShareFail"] + "：" + L["ShareInvoice-SiteError"];
                    return result;
                }
            }
            if (bDInvoiceFolder == null)
            {
                result.status = 2;
                result.message = L["Invoice-ShareFail"] + "：" + L["BDInvoiceFolder-NotFound"];
                return result;
            }
            if (bDInvoiceFolder.paytype == ERSConsts.InvoicePayTypeEnum.Recorded.ToValue())
            {
                result.status = 2;
                result.message = L["Invoice-ShareFail"] + "：" + L["ShareInvoice-Requested"];
                return result;
            }
            bDInvoiceFolder.emplid = request.emplid;
            await _BDInvoiceFolderRepository.UpdateAsync(bDInvoiceFolder);
            result.message = L["Invoice-ShareSuccess"];
            return result;
        }
        //下载发票清单Excel（根據報銷單號獲取）
        public async Task<Result<byte[]>> GenerateInvListExcel(string rno)
        {
            Result<byte[]> result = new Result<byte[]>();
            byte[] buffer = null;
            var detailList = (await _CashDetailRepository.WithDetailsAsync()).Where(w => w.rno == rno).ToList();
            var invList = (await _invoiceRepository.WithDetailsAsync()).Where(w => w.rno == rno).ToList();
            var detailGroupList = detailList.GroupBy(w => w.seq).ToList();
            var invGroupList = invList.GroupBy(w => w.seq).ToList();
            var joinList = (from d in detailGroupList
                            join i in invGroupList
                            on d.Key equals i.Key
                            select new
                            {
                                expcode = d.Select(w => w.expcode).FirstOrDefault(),
                                senarioname = d.Select(w => w.senarioname).FirstOrDefault(),
                                invoices = i.GroupBy(w => w.item).ToList()
                            }).ToList();
            List<InvListDto> invListDtos = new List<InvListDto>();
            if (detailList.FirstOrDefault().formcode != "CASH_4")
            {
                foreach (var item in joinList)
                {
                    foreach (var item1 in item.invoices)
                    {
                        InvListDto invListDto = new InvListDto();
                        invListDto.expcode = item.expcode;
                        invListDto.senarioname = item.senarioname;
                        invListDto.invcode = item1.Select(w => w.invcode).FirstOrDefault();
                        invListDto.invno = item1.Select(w => w.invno).FirstOrDefault();
                        invListDto.invdate = (!item1.Select(w => w.invdate).FirstOrDefault().HasValue) ? "" : Convert.ToDateTime(item1.Select(w => w.invdate).FirstOrDefault()).ToString("yyyy/MM/dd");
                        invListDto.amount = item1.Select(w => w.amount).FirstOrDefault();
                        invListDto.oamount = item1.Select(w => w.oamount).FirstOrDefault();
                        invListDto.taxamount = item1.Select(w => w.taxamount).FirstOrDefault();
                        invListDto.invtype = item1.Select(w => w.invtype).FirstOrDefault();
                        invListDto.curr = item1.Select(w => w.curr).FirstOrDefault();
                        invListDtos.Add(invListDto);
                    }
                }
            }
            else
            {
                foreach (var item in invList)
                {
                    InvListDto invListDto = new InvListDto();
                    invListDto.expcode = detailList.First()?.expcode;
                    invListDto.senarioname = detailList.First()?.senarioname;
                    invListDto.invcode = item.invcode;
                    invListDto.invno = item.invno;
                    invListDto.invdate = !item.invdate.HasValue ? "" : Convert.ToDateTime(item.invdate).ToString("yyyy/MM/dd");
                    invListDto.amount = item.amount;
                    invListDto.oamount = item.oamount;
                    invListDto.taxamount = item.taxamount;
                    invListDto.invtype = item.invtype;
                    invListDto.curr = item.curr;
                    invListDtos.Add(invListDto);
                }
            }
            string headerName = L["DownloadInvList-HeaderName"];
            //創建Excel工作簿
            XSSFWorkbook workbook = new XSSFWorkbook();
            XSSFSheet excelSheet = (XSSFSheet)workbook.CreateSheet("InvoiceList");
            //第一行 標題行
            IRow headrow = excelSheet.CreateRow(0);
            ICell headcell = headrow.CreateCell(0);
            headcell.SetCellValue(L["DownloadInvList-HeaderName"]);
            CellRangeAddress headerAddress = new CellRangeAddress(0, 0, 0, 8);
            excelSheet.AddMergedRegion(headerAddress);
            headcell.CellStyle = GetheadStyle_1(workbook);//设置headerrow1样式
            //第二行 報銷單號行
            IRow rnoRow = excelSheet.CreateRow(1);
            ICell rnoCell = rnoRow.CreateCell(0);
            rnoCell.SetCellValue(L["DownloadInvList-Rno"] + rno);
            CellRangeAddress rnoAddress = new CellRangeAddress(1, 1, 0, 8);
            excelSheet.AddMergedRegion(rnoAddress);
            rnoCell.CellStyle = GetheadStyle_1(workbook);
            //第三行 空行
            IRow emptyRow = excelSheet.CreateRow(2);
            ICell emptyCell = emptyRow.CreateCell(0);
            CellRangeAddress emptyAddress = new CellRangeAddress(2, 2, 0, 8);
            excelSheet.AddMergedRegion(emptyAddress);
            //第四行 標題行
            IRow titleRow = excelSheet.CreateRow(3);
            string[] titles =
            {
                L["DownloadInvList-Scene"],
                L["DownloadInvList-Seq"],
                L["DownloadInvList-InvCode"],
                L["DownloadInvList-InvNo"],
                L["DownloadInvList-InvDate"],
                L["DownloadInvList-Amount"],
                L["DownloadInvList-TaxAmount"],
                L["DownloadInvList-TaxIncludedAmount"],
                L["DownloadInvList-InvType"]
            };
            for (int i = 0; i < titles.Count(); i++)
            {
                ICell titleCell = titleRow.CreateCell(i);
                titleCell.SetCellValue(titles[i]);
                titleCell.CellStyle = SetColumnStyle(workbook);
            }
            //具體內容填充
            for (int i = 0; i < invListDtos.Count; i++)
            {
                IRow row = excelSheet.CreateRow(4 + i);
                ICell cell = row.CreateCell(0);
                cell.SetCellValue(invListDtos[i].senarioname);
                cell.CellStyle = SetColumnStyle(workbook);
                ICell seqCell = row.CreateCell(1);
                seqCell.SetCellValue(i + 1);
                seqCell.CellStyle = SetColumnStyle(workbook);
                ICell invCodeCell = row.CreateCell(2, CellType.String);
                invCodeCell.SetCellValue(invListDtos[i].invcode);
                invCodeCell.CellStyle = SetColumnStyle(workbook);
                ICell invNoCell = row.CreateCell(3, CellType.String);
                invNoCell.SetCellValue(invListDtos[i].invno);
                invNoCell.CellStyle = SetColumnStyle(workbook);
                ICell invDateCell = row.CreateCell(4);
                invDateCell.SetCellValue(invListDtos[i].invdate);
                invDateCell.CellStyle = SetColumnStyle(workbook);
                ICell amountCell = row.CreateCell(5, CellType.Numeric);
                amountCell.CellStyle = SetNumberColumnStyle(workbook);
                amountCell.SetCellValue(invListDtos[i].amount.HasValue ? Convert.ToDouble(invListDtos[i].amount) : 0);
                ICell taxAmountCell = row.CreateCell(6, CellType.Numeric);
                taxAmountCell.CellStyle = SetNumberColumnStyle(workbook);
                taxAmountCell.SetCellValue(invListDtos[i].taxamount.HasValue ? Convert.ToDouble(invListDtos[i].taxamount) : 0);
                ICell oAmountCell = row.CreateCell(7, CellType.Numeric);
                oAmountCell.CellStyle = SetNumberColumnStyle(workbook);
                oAmountCell.SetCellValue(invListDtos[i].oamount.HasValue ? Convert.ToDouble(invListDtos[i].oamount) : 0);
                ICell invTypeCell = row.CreateCell(8);
                invTypeCell.SetCellValue(invListDtos[i].invtype);
                invTypeCell.CellStyle = SetColumnStyle(workbook);
            }
            //发票总数
            int invCount = invListDtos.Count;
            //发票总金额
            decimal? invAmount = invListDtos.Sum(w => w.oamount);
            IRow invCountRow = excelSheet.CreateRow(excelSheet.LastRowNum + 2);
            ICell invCountTitle = invCountRow.CreateCell(7);
            invCountTitle.SetCellValue(L["DownloadInvList-InvCount"]);
            ICell invCountCell = invCountRow.CreateCell(8);
            invCountCell.SetCellValue(invCount);
            invCountCell.CellStyle = SetColumnStyle(workbook);
            IRow invAmountRow = excelSheet.CreateRow(excelSheet.LastRowNum + 1);
            ICell invAmountTitle = invAmountRow.CreateCell(7);
            invAmountTitle.SetCellValue(L["DownloadInvList-InvTotalAmt"]);
            ICell invAmountCell = invAmountRow.CreateCell(8, CellType.Numeric);
            invAmountCell.CellStyle = SetNumberColumnStyle(workbook);
            invAmountCell.SetCellValue(invAmount.HasValue ? Double.Parse(invAmount.ToString()) : 0);
            excelSheet.SetColumnWidth(0, 10 * 512);
            excelSheet.SetColumnWidth(2, 15 * 512);
            excelSheet.SetColumnWidth(3, 15 * 512);
            excelSheet.SetColumnWidth(4, 15 * 256);
            excelSheet.SetColumnWidth(5, 15 * 256);
            excelSheet.SetColumnWidth(6, 15 * 256);
            excelSheet.SetColumnWidth(7, 15 * 256);
            excelSheet.SetColumnWidth(8, 15 * 256);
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
        /// 根据发票号码/代码查询发票池
        /// </summary>
        public async Task<Result<List<InvoiceDto>>> QueryInvoiceByNo(string invno, string invcode, string invoiceArea, string token)
        {
            Result<List<InvoiceDto>> result = new Result<List<InvoiceDto>>()
            {
                data = new List<InvoiceDto>()
            };
            Result<PaInvoice> invoice = null;
            InvoiceDto invoiceDto = new InvoiceDto();

            if (invoiceArea.Equals(ERSConsts.RegionEnum.CN.ToString()))
            {
                invoice = await QueryPAInvInfo(invcode, invno, token);
            }

            if (invoice != null && invoice.data != null)
            {
                invoiceDto.existpool = true;
                invoiceDto.invno = invoice.data.Invno;
                invoiceDto.invcode = invoice.data.Invcode;
                invoiceDto.amount = Convert.ToDecimal(invoice.data.Amount);
                invoiceDto.taxamount = Convert.ToDecimal(invoice.data.Taxamount);
                invoiceDto.oamount = Convert.ToDecimal(invoice.data.Tlprice);//价税合计
                invoiceDto.expdesc = invoice.data.expcodeDesc;
                invoiceDto.expcode = invoice.data.Expcode;
                invoiceDto.batchno = invoice.data.Batchno;
                invoiceDto.salestaxno = invoice.data.Salestaxno;
                invoiceDto.salesname = invoice.data.Salesname;
                invoiceDto.buyertaxno = invoice.data.Buyertaxno;
                invoiceDto.buyername = invoice.data.Buyername;
                invoiceDto.verifycode = invoice.data.Verifycode;
                invoiceDto.salesaddress = invoice.data.Salesaddress;
                invoiceDto.salesbank = invoice.data.Salesbank;
                invoiceDto.buyeraddress = invoice.data.Buyeraddress;
                invoiceDto.buyerbank = invoice.data.Buyerbank;
                invoiceDto.remark = invoice.data.Remark;
                invoiceDto.drawer = invoice.data.Drawer;
                invoiceDto.payee = invoice.data.Payee;
                invoiceDto.reviewer = invoice.data.Reviewer;
                invoiceDto.machinecode = invoice.data.Machinecode;
                invoiceDto.machineno = invoice.data.Machineno;
                invoiceDto.verifystat = invoice.data.Verifystat;
                invoiceDto.paymentStatDesc = invoice.data.paymentStatDesc;
                invoiceDto.taxrate = invoice.data.taxrete;
                invoiceDto.invdate = Convert.ToDateTime(invoice.data.Invdate);
                invoiceDto.source = ERSConsts.InvoiceSourceEnum.InvoicePool.ToValue();
                invoiceDto.paytype = invoice.data.Paymentstat == "P01" ? ERSConsts.InvoicePayTypeEnum.Unrequested.ToValue() : ERSConsts.InvoicePayTypeEnum.Requested.ToString();
                invoiceDto.verifystat = invoice.data.Verifystat;
                invoiceDto.verifyStateDesc = invoice.data.VerifyStateDesc;
                invoiceDto.invdesc = invoice.data.Invdesc;
                invoiceDto.curr = ERSConsts.CurrencyEnum.RMB.ToString();
                invoiceDto.expinfo = invoice.data.expcodeDesc;
                invoiceDto.paymentstat = true;
                invoiceDto.mileage = 0;
                invoiceDto.region = ERSConsts.RegionEnum.CN.ToString();
                if (invoice.data.Verifystat == "V01")
                {
                    invoiceDto.paytype = ERSConsts.InvoicePayTypeEnum.Lock.ToValue();
                    if (String.IsNullOrEmpty(invoice.data.Expcode))
                    {
                        invoiceDto.expcode = ERSConsts.InvoicePayTypeEnum.Lock.ToValue();
                    }
                }
                if (!String.IsNullOrEmpty(invoiceDto.expdesc))
                {
                    if (invoiceDto.expdesc == L["004"] || invoiceDto.expdesc == L["005"])
                    {
                        invoiceDto.paymentstat = false;
                    }
                }
                if (invoiceDto.expcode != ERSConsts.InvoicePayTypeEnum.Lock.ToValue())
                {
                    invoiceDto.expcode = invoiceDto.expcode;
                }
                //如果autopa传过来的paymentstat为p03，则无法请款
                if (invoice.data.Paymentstat == "P03")
                {
                    invoiceDto.paymentstat = false;
                }
                //票池Lock都无法请款
                if (invoiceDto.paytype == ERSConsts.InvoicePayTypeEnum.Lock.ToValue())
                {
                    invoiceDto.paymentstat = false;
                    invoiceDto.expinfo = invoice.data.expcodeDesc;
                }
                if (invoiceDto.paytype == ERSConsts.InvoicePayTypeEnum.Requested.ToString())
                {
                    invoiceDto.paymentstat = false;
                    invoiceDto.expinfo = L["UploadInvoice-Requested"];
                }
                //已被上傳過的發票
                var existList = (await _BDInvoiceFolderRepository.WithDetailsAsync()).Where(w => w.invno == invoice.data.Invno && !string.IsNullOrEmpty(invoice.data.Invno)).Select(g => new { g.invno, g.invcode, g.emplid }).AsNoTracking().ToList();
                if (existList.Count > 0)
                {
                    invoiceDto.paymentstat = false;
                    invoiceDto.expinfo = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistFolder"] + existList.FirstOrDefault().emplid;
                }

                //AutoPA定义的发票类型和ERS不同，不能直接使用，要透过mapping表转换
                if (!string.IsNullOrEmpty(invoice.data.Invtype))
                {
                    // 获取AutoPA发票类型与ERS发票类型的映射关系
                    BDInvoiceType bdInvoiceType = await GetMappedInvoiceTypesAsync(InvoiceTypeMappingEnum.AutoPA.ToValue(), invoice.data.Invtype);
                    if (bdInvoiceType != null)
                    {
                        invoiceDto.invtypename = bdInvoiceType.InvType;
                        invoiceDto.invtypecode = bdInvoiceType.InvTypeCode;
                        // 前端会用到发票类型判断该显示发票哪些栏位
                        invoiceDto.invoicecategory = bdInvoiceType.Category;
                    }
                }

                result.data.Add(invoiceDto);
            }
            else
            {
                //输入的参数在发票池找不到数据，需要填补
                invoiceDto.existpool = false;
                result.message = L["ReadInvoice-PaNoData"];
                result.data.Add(invoiceDto);
            }
            return result;
        }

        /// <summary>
        /// 呼叫autoPA API进行发票池查询
        /// </summary>
        private async Task<Result<PaInvoice>> QueryPAInvInfo(string invcode, string invno, string token = "")
        {
            Result<PaInvoice> PaInvoice = new Result<PaInvoice>();
            string url = this._configuration.GetSection("AutoPA:Invoice").Value;
            if (!String.IsNullOrEmpty(invno) && invno.Length == 20)
              url = url + "?invno=" + invno;
            else if (!String.IsNullOrEmpty(invcode) && !String.IsNullOrEmpty(invno))
              url = url + "?invcode=" + invcode + "&invno=" + invno;
            else
              url = url + "?invno=" + "";
            /*if (!String.IsNullOrEmpty(invcode))
            {
                url = url + "?invcode=" + invcode + "&invno=" + invno;
            }
            else
            {
                url = url + "?invno=" + invno;
            }*/
            
            HttpClient httpClient = _HttpClient.CreateClient();
            token = await _AuthService.GetIDMToken();

            httpClient.DefaultRequestHeaders.Add("Authorization", token);
            HttpResponseMessage response = await httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                String jsonStr = response.Content.ReadAsStringAsync().Result;
                PaInvoice msgdata = JsonConvert.DeserializeObject<PaInvoice>(jsonStr);
                PaInvoice.message = "success";
                PaInvoice.status = 1;
                if (msgdata != null)
                {
                    PaInvoice.data = msgdata;
                }
            }
            return PaInvoice;
        }
        /// <summary>
        /// 处理深圳市特殊发票（区块链电子发票）
        /// </summary>
        /// <param name="url">扫描二维码识别到的url</param>
        public async Task<InvoiceDto> GetBcfpInvInfo(string url)
        {
            InvoiceDto result = new();
            string getInfoUrl = "https://bcfp.shenzhen.chinatax.gov.cn/dzswj/bers_ep_web/query_bill_detail";
            string hash = "", bill_num = "", total_amount = "";
            Regex hashRegex = new Regex(@"hash=([^&]*)");
            Regex billRegex = new Regex(@"bill_num=([^&]*)");
            Regex amountRegex = new Regex(@"total_amount=([^&]*)");
            Match hashMatch = hashRegex.Match(url);
            Match billMatch = billRegex.Match(url);
            Match amountMatch = amountRegex.Match(url);
            if (hashMatch.Success)
                hash = hashMatch.Groups[1].Value;
            if (billMatch.Success)
                bill_num = billMatch.Groups[1].Value;
            if (amountMatch.Success)
                total_amount = amountMatch.Groups[1].Value;
            BcfpInvDto bcfpInvDto = new()
            {
                tx_hash = hash,
                total_amount = total_amount,
                bill_num = bill_num
            };
            HttpClient httpClient = _HttpClient.CreateClient();
            string postData = System.Text.Json.JsonSerializer.Serialize(bcfpInvDto);
            StringContent content = new StringContent(postData, Encoding.UTF8, "application/json");
            // 发起POST请求，并获取响应数据
            HttpResponseMessage response = await httpClient.PostAsync(getInfoUrl, content);
            response.EnsureSuccessStatusCode();
            string responseStr = await response.Content.ReadAsStringAsync();
            if (!String.IsNullOrEmpty(responseStr))
            {
                BcfpInvResultDto bcfpInvResultDto = JsonConvert.DeserializeObject<BcfpInvResultDto>(responseStr);
                result.invcode = bcfpInvResultDto.bill_record.bill_code;
                result.invno = bcfpInvResultDto.bill_record.bill_num;
            }
            return result;
        }
        //设置header样式
        protected ICellStyle GetheadStyle_1(XSSFWorkbook xssfWorkbook)
        {
            ICellStyle style = xssfWorkbook.CreateCellStyle();
            style.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            style.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            return style;
        }
        //設置單元格居中樣式？
        protected ICellStyle SetColumnStyle(XSSFWorkbook xssfWorkbook)
        {
            ICellStyle style = xssfWorkbook.CreateCellStyle();
            style.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            style.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            return style;
        }
        protected ICellStyle SetNumberColumnStyle(XSSFWorkbook xssfWorkbook)
        {
            ICellStyle style = xssfWorkbook.CreateCellStyle();
            IDataFormat dataFormat = xssfWorkbook.CreateDataFormat();
            style.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
            style.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
            style.DataFormat = dataFormat.GetFormat("#,##0.00");
            return style;
        }

        /// <summary>
        /// 添加發票
        /// </summary>
        public async Task<Result<string>> AddInvoices(IFormCollection formCollection, string userId, string timeZone, string token)
        {
            //添加發票時根據地區上傳發票到對應的Minio server
            string area = await _MinioDomainService.GetMinioArea(userId);

            Result<List<Result<string>>> result = new();
            string invoices = formCollection["invoices"];
            List<InvoiceDto> invData = System.Text.Json.JsonSerializer.Deserialize<List<InvoiceDto>>(invoices);

            List<BDInvoiceFolder> bDInvoiceFolders = new List<BDInvoiceFolder>();
            List<BDInvoiceFolderLegacy> bDInvoiceFolderLegacies = new List<BDInvoiceFolderLegacy>();//舊系統的發票
            List<string> fileFlagList = formCollection.Files.Select(w => w.Name).ToList();

            var companyCategorys = (await _IBDCompanyCategoryRepository.WithDetailsAsync()).
                     OrderBy(e => e.CompanyDesc)
                    .ToList();

            Guid newId = Guid.Empty; //產生新的ID
            foreach (var item in invData)
            {
                // 校验发票信息
                var validateResult = await ValidateInvoice(item, token, userId);
                if (validateResult.status == 2)
                {
                    // 校验失败，直接返回错误信息
                    return validateResult;
                }

                BDInvoiceFolder bDInvoiceFolder = _ObjectMapper.Map<InvoiceDto, BDInvoiceFolder>(item);
                // 前端nz-date-picker传进来的是UTC+0时间，所以要转换为本地时间储存
                if (item.region == "TW" && !string.IsNullOrEmpty(item.invno)){
                    bDInvoiceFolder.invno = item.invno.ToUpper();
                }
                bDInvoiceFolder.invdate = ConvertToLocalTime(item.invdate, timeZone);
                bDInvoiceFolder.amount = item.oamount;
                bDInvoiceFolder.untaxamount = item.amount == null ? 0 : item.amount;
                bDInvoiceFolder.taxamount = item.taxamount == null ? 0 : item.taxamount;
                bDInvoiceFolder.taxrate = item.taxrate == null ? 0 : item.taxrate;
                bDInvoiceFolder.paytype = ERSConsts.InvoicePayTypeEnum.Unrequested.ToValue();
                bDInvoiceFolder.emplid = userId;
                bDInvoiceFolder.sellertaxid = item.salestaxno;
                bDInvoiceFolder.buyertaxid = item.buyertaxno;
                bDInvoiceFolder.invoicetitle = item.invoicetitle;
                bDInvoiceFolder.company = ERSConsts.Company_All;
                bDInvoiceFolder.source = item.source;
                bDInvoiceFolder.ocrid = item.ocrid;
                bDInvoiceFolder.identificationno = item.identificationno;
                bDInvoiceFolder.invoicetitle = item.invoicetitle;
                bDInvoiceFolder.region = item.region;
                bDInvoiceFolder.existpool = item.source.Equals(ERSConsts.InvoiceSourceEnum.InvoicePool.ToValue()) ? true : false;

                if (item.taxbase != null)
                {
                    bDInvoiceFolder.taxbase = (decimal)item.taxbase;
                }
                if (item.importtaxamount != null)
                {
                    bDInvoiceFolder.importtaxamount = (decimal)item.importtaxamount;
                }
                if (item.servicefee != null)
                {
                    bDInvoiceFolder.servicefee = (decimal)item.servicefee;
                }
                if (item.shippingfee != null)
                {
                    bDInvoiceFolder.shippingfee = (decimal)item.shippingfee;
                }
                if (item.transactionfee != null)
                {
                    bDInvoiceFolder.transactionfee = (decimal)item.transactionfee;
                }
                if (item.quantity != null)
                {
                    bDInvoiceFolder.quantity = (decimal)item.quantity;
                }
                bDInvoiceFolder.productinfo = item.productinfo;
                bDInvoiceFolder.startstation = item.startstation;
                bDInvoiceFolder.endstation = item.endstation;
                bDInvoiceFolder.endstation = item.endstation;
                bDInvoiceFolder.remarks = item.remarks;
                bDInvoiceFolder.abnormalreason = item.abnormalreason;
                bDInvoiceFolder.responsibleparty = item.responsibleparty;
                bDInvoiceFolder.taxtype = item.taxtype;

                bDInvoiceFolder.invtypecode = item.invtypecode;
                BDInvoiceType bdInvoiceType = (await _IBDInvoiceTypeRepository.WithDetailsAsync()).FirstOrDefault(w => w.InvTypeCode == item.invtypecode);
                if (bdInvoiceType != null)
                {
                    bDInvoiceFolder.invtypename = bdInvoiceType.InvType;
                }

                var matchCompany = companyCategorys.FirstOrDefault(o => o.IdentificationNo == item.buyertaxno);
                if (matchCompany != null)
                {
                    bDInvoiceFolder.buyername = matchCompany.CompanyDesc;
                }

                if (!string.IsNullOrEmpty(item.salestaxno))
                {
                    var seller = (await _CorporateRegistrationRepository.WithDetailsAsync()).
                                    Where(s => s.unifiedNo == item.salestaxno)
                                    .FirstOrDefault();
                    if (seller != null)
                    {
                        bDInvoiceFolder.sellername = seller.name;
                    }
                }

                foreach (var item1 in formCollection.Files)
                {
                    string invno = item.invno;
                    if (String.IsNullOrEmpty(invno))
                    {
                        invno = "other";
                    }
                    string path = "";
                    string type = "";
                    if (!string.IsNullOrEmpty(_configuration.GetSection("UnitTest")?.Value))
                        type = "image/jpeg";
                    else
                        type = item1.ContentType;
                    using (var steam = item1.OpenReadStream())
                    {
                        if (!String.IsNullOrEmpty(invno))
                        {
                            string fileName = item1.FileName; //Guid.NewGuid()+ "_" + 
                            if (item1.ContentType == "image/jpeg")
                            {
                                path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "jpg" ? fileName : (fileName + invno + ".jpg"), steam, type, area);
                            }
                            else if (item1.ContentType == "image/png")
                            {
                                path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "png" ? fileName : (fileName + invno + ".png"), steam, type, area);
                            }
                            else if (item1.ContentType == "application/pdf")
                            {
                                path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "pdf" ? fileName : (fileName + invno + ".pdf"), steam, type, area);
                            }
                            else if (item1.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                            {
                                path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "xlsx" ? fileName : (fileName + invno + ".xlsx"), steam, type, area);
                            }
                            else if (item1.ContentType == "application/vnd.ms-excel")
                            {
                                path = await _MinioDomainService.PutInvoiceAsync(invno, System.IO.Path.GetExtension(item1.FileName).Replace(".", "").ToLower() == "xls" ? fileName : (fileName + invno + ".xls"), steam, type, area);
                            }
                        }
                    }
                    bDInvoiceFolder.filepath = path;
                    bDInvoiceFolder.category = type;
                }
                if (!String.IsNullOrEmpty(item.invno))
                {
                    if (bDInvoiceFolders.Select(w => w.invno).Contains(item.invno))
                    {
                        return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistUploadList"], status = 2 };
                    }
                }

                newId = Guid.NewGuid(); //產生新的ID
                bDInvoiceFolder.SetId(newId);
                bDInvoiceFolders.Add(bDInvoiceFolder);
            }

            await _BDInvoiceFolderRepository.InsertManyAsync(bDInvoiceFolders);
            return new Result<string> { data = newId.ToString(), message = L["UploadInvoice-UploadSuccess"] };
        }

        private static string GetCellValue(ICell cell)
        {
            if (cell == null) return string.Empty;

            var workbook = cell.Sheet.Workbook;
            var formatter = new DataFormatter();
            var evaluator = workbook.GetCreationHelper().CreateFormulaEvaluator();

            try
            {
                var evaluatedCell = evaluator.EvaluateInCell(cell);
                return formatter.FormatCellValue(evaluatedCell);
            }
            catch
            {
                // fallback 到原始值
                return cell.CellType switch
                {
                    CellType.String => cell.StringCellValue,
                    CellType.Numeric => DateUtil.IsCellDateFormatted(cell) ? $"{cell.DateCellValue:yyyy-MM-dd}" : cell.NumericCellValue.ToString(),
                    CellType.Boolean => cell.BooleanCellValue.ToString(),
                    CellType.Formula => cell.CellFormula,
                    _ => string.Empty,
                };
            }
        }

        public class EmbeddedFontResolver : IFontResolver
        {
            //PdfSharpCore使用 GlobalFontSettings.FontResolver 來註冊自訂字體
            //由於server不能安裝字型，因此將DejaVuSans轉成baset64之後embed進來使用
            private readonly byte[] _fontBytes;
            private const string FontFamilyName = "DejaVuSans";
            private const string FontKey = FontFamilyName + "#";
            public EmbeddedFontResolver(byte[] fontBytes)
            {
                _fontBytes = fontBytes ?? throw new ArgumentNullException(nameof(fontBytes));
            }

            // 預設字體名稱（如果找不到字體會 fallback 到這個）
            public string DefaultFontName => FontFamilyName;

            // 當建立 XFont 時會呼叫此方法。輸入 familyName, isBold, isItalic
            public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
            {
                // 若請求的 family 為 DejaVuSans，就回傳我們的 key
                if (familyName.Equals(FontFamilyName, StringComparison.OrdinalIgnoreCase))
                {
                    return new FontResolverInfo(FontKey);
                }

                // 其他情況也 fallback 回 DejaVu（或回傳 null 讓 PdfSharpCore 處理預設字體）
                return new FontResolverInfo(FontKey);
            }

            // 根據 key 回傳字體的 raw bytes
            public byte[] GetFont(string faceName)
            {
                if (faceName == FontKey)
                    return _fontBytes;

                return null;
            }
        }

        private static bool _fontResolverRegistered = false;
        public async Task<IFormCollection> ConvertExcelToPdf(IFormCollection originalFormCollection)
        {
            // 第一次執行時註冊
            if (!_fontResolverRegistered)
            {
                try
                {
                    ERS.Pdf.PdfFontResolver.EnsureRegistered();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Font Error: ", ex);
                }

                _fontResolverRegistered = true;
            }
            // 复制表单数据
            var formData = new Dictionary<string, StringValues>(originalFormCollection);

            var files = originalFormCollection.Files;
            if (files == null || files.Count == 0)
            {
                throw new InvalidOperationException("No files were uploaded.");
            }

            var originalFile = files[0];

            // 检查文件是否为 .xls 或 .xlsx 格式
            var isExcel = originalFile.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase) ||
                          originalFile.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase);

            if (!isExcel)
            {
                throw new InvalidOperationException("Uploaded file must be in .xls or .xlsx format.");
            }

            var newFiles = new List<IFormFile> { originalFile };

            try
            {
                using var excelStream = new MemoryStream();
                await originalFile.CopyToAsync(excelStream);
                excelStream.Position = 0;

                // 加载 Excel 文件 (使用 NPOI)
                IWorkbook workbook = null;

                if (originalFile.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new HSSFWorkbook(excelStream); // .xls 文件
                }
                else
                {
                    workbook = new XSSFWorkbook(excelStream); // .xlsx 文件
                }

                if (workbook == null)
                {
                    throw new InvalidOperationException("Unable to parse the uploaded Excel file.");
                }

                // 获取第一张工作表
                var sheet = workbook.GetSheetAt(0);
                if (sheet == null) throw new InvalidOperationException("Uploaded Excel file contains no sheets.");

                // 准备生成 PDF
                using var pdfStream = new MemoryStream();
                var pdf = new PdfSharpCore.Pdf.PdfDocument();
                var page = pdf.AddPage();
                var gfx = PdfSharpCore.Drawing.XGraphics.FromPdfPage(page);

                // 使用 PdfSharpCore 提供的內建字體
                var font = new XFont("DejaVuSans", 10, XFontStyle.Regular);

                // 遍历所有数据并写入 PDF
                int yPosition = 40; // Y 開始位置
                const int rowHeight = 20; // 每行高度
                int maxColumns = 0;

                for (int rowIndex = 0; rowIndex <= sheet.LastRowNum; rowIndex++)
                {
                    var row = sheet.GetRow(rowIndex);
                    if (row != null)
                    {
                        int cellPosition = 40; // X 開始位置
                        foreach (var cell in row.Cells)
                        {
                            var cellValue = GetCellValue(cell); // 提取每一格的資料
                            gfx.DrawString(cellValue, font, PdfSharpCore.Drawing.XBrushes.Black,
                                new PdfSharpCore.Drawing.XPoint(cellPosition, yPosition));
                            cellPosition += 100; // 每列寬度為 100
                        }
                        yPosition += rowHeight; // 換到下一行
                        if (yPosition > page.Height - 40) // 如果超過頁面高度，添加新頁
                        {
                            page = pdf.AddPage();
                            gfx = PdfSharpCore.Drawing.XGraphics.FromPdfPage(page);
                            yPosition = 40; // 重置到新頁的開始位置
                        }

                        maxColumns = Math.Max(maxColumns, row.LastCellNum);
                    }
                }

                // 保存 PDF 文件到内存流
                pdf.Save(pdfStream);

                // 创建新的 PDF 文件
                var pdfBytes = pdfStream.ToArray();
                var newPdfFile = new FormFile(
                    new MemoryStream(pdfBytes),
                    0,
                    pdfBytes.Length,
                    originalFile.Name,
                    System.IO.Path.GetFileNameWithoutExtension(originalFile.FileName) + "_converted.pdf"
                )
                {
                    Headers = originalFile.Headers,
                    ContentType = "application/pdf"
                };

                newFiles[0] = newPdfFile;

                /*local測試用，暫留一個月2025/11/06
                Directory.CreateDirectory(@"D:\test");
                var testPath = System.IO.Path.Combine(@"D:\test", newPdfFile.FileName);
                await File.WriteAllBytesAsync(testPath, pdfBytes);*/
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to process the uploaded Excel file. Please ensure the file is valid and not corrupted.", ex);
            }

            var newFileCollection = new FormFileCollection();
            newFileCollection.AddRange(newFiles);  // 添加处理后的文件
            return new FormCollection(formData, newFileCollection);
        }

        /// <summary>
        /// 發票辨識獲取發票信息
        /// </summary>
        public async Task<Result<List<InvoiceDto>>> RecognizeInvoice([FromForm] IFormCollection formCollection, string userId, string token)
        {
            /* AutoPA:從大陸稅務局下載的發票信息
            * 總部：從SAP串接發票信息-TBD
            * 發票池里的發票屬於稅局發票，稅局發票帶出來的欄位是固定的；OCR辨析的發票屬於非稅局發票，非稅局發票需要根據不同發票類型帶出不同欄位
            * 發票識別：從發票池讀取，如果讀不到，則調用OCR API進行解析，所以最終還是要靠OCR API來解析發票；一次只能識別一張發票
            */

            Result<List<InvoiceDto>> result = new Result<List<InvoiceDto>>();
            var files = formCollection.Files;
            if (files == null || formCollection.Files.Count.Equals(0) || string.IsNullOrEmpty(formCollection["invoiceArea"]))
            {
                //上传的文件为空时报错
                result.message = "The parameter cannot be null.";
                result.status = 2;
                return result;
            }
            //海外site自駕油費excel轉為PDF
            if (formCollection.Files[0].ContentType.Equals("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") || formCollection.Files[0].ContentType.Equals("application/vnd.ms-excel"))//xlsx / xls
            {
                formCollection = await ConvertExcelToPdf(formCollection);
            }

            string invoiceArea = "";
            string currency = "";
            var file = formCollection.Files[0];

            //根据开票地获取币别
            invoiceArea = formCollection["invoiceArea"].ToString();
            currency = (await _IBDCompanyCategoryDomainService.GetCompanyCategoryCurrency(invoiceArea))?.data;

            //添加发票可以选不同区域；但发票minio储存就要跟开票人区域绑定，大陆发票只能在大陆地区落地，不可存到境外(法规要求)
            DIInfo dIInfo = new DIInfo();
            dIInfo.InvoiceRegion = invoiceArea;
            dIInfo.Currency = currency;

            //大陆區域發票才會存在AutoPA發票池
            if (dIInfo.InvoiceRegion.ToUpper().Equals(ERSConsts.RegionEnum.CN.ToString()))
            {
                //判断发票是否存在发票池
                result = await ReadInvoiceInfoByFile(formCollection, invoiceArea, userId, token);
                if (result.status == 1)
                {
                    if (result.data?.Count > 0)
                    {
                        InvoiceDto invoiceDto = result.data[0];
                        if (invoiceDto.existpool == true)
                        {
                            invoiceDto.filename = file.FileName; //覆盖发票池实体的文件名，因为票池是没有文件名的，批量新增发票会用到
                            if (invoiceDto.paymentstat != null && invoiceDto.paymentstat == false)
                            {
                                // 不可请款，返回错误信息
                                return new Result<List<InvoiceDto>> { data = new List<InvoiceDto> { invoiceDto }, message = invoiceDto.expinfo, status = 2 };
                            }

                            result.message = "success";
                            result.status = 1;
                            result.data = new List<InvoiceDto> { invoiceDto };
                        }
                        else
                        {
                            //如果发票不存在发票池，则调用OCR解析发票
                            var res = await _iDIService.AnalysisFile(file, userId, dIInfo);                            
                            if(res.Contains("PDF file content is not supported")){
                              throw new ERSBusinessException(L["PDF file content is not supported"]);
                            }
                            //轉換成Json格式
                            InvoiceDto ocrInvoice = await MapToInvoiceDto(file.FileName, res, dIInfo, userId);

                            //為了達到OCR辨識和新增發票檢查顯示錯誤信息一致，OCR辨識完還需要去發票夾檢查是否已被上傳過
                            var existList = (await _BDInvoiceFolderRepository.WithDetailsAsync()).Where(w => w.invno == ocrInvoice.invno && !string.IsNullOrEmpty(ocrInvoice.invno)).Select(g => new { g.invno, g.invcode, g.emplid }).AsNoTracking().ToList();
                            if (existList.Count > 0)
                            {
                                invoiceDto.paymentstat = false;
                                invoiceDto.expinfo = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistFolder"] + existList.FirstOrDefault().emplid;
                                return new Result<List<InvoiceDto>> { data = new List<InvoiceDto> { invoiceDto }, message = invoiceDto.expinfo, status = 2 };
                            }

                            //發票池檢查，是否可以請款
                            //發票池是人工維護，可能存在時間差，以下發票是要求要在發票池的，所以需要再去發票池查詢，如果查詢到返回給前端，不可修改；沒查到給前端提示
                            if (ocrInvoice.isCheckInvoicePool)
                            {
                                //前面可能因為無法讀取到qr code辨識到發票號碼，導致無法查詢發票池，所以OCR辨識完還需要去查詢發票池
                                var queryResult = await QueryInvoiceByNo(ocrInvoice.invno, ocrInvoice.invcode, ocrInvoice.region, token);
                                if (queryResult.data != null && queryResult.data.Count > 0)
                                {
                                    //OCR辨識到的發票存在于票池，發票來源是invoice pool，不需要寫入OCR結果
                                    var poolInvoiceDto = queryResult.data[0];
                                    poolInvoiceDto.filename = invoiceDto.filename; //OCR辨識的文件名覆盖发票池实体的文件名，因为票池是没有文件名的，批量新增发票会用到
                                    poolInvoiceDto.filepath = invoiceDto.filepath;

                                    if (poolInvoiceDto.paymentstat != null && poolInvoiceDto.paymentstat == false)
                                    {
                                        // 不可请款，返回错误信息
                                        return new Result<List<InvoiceDto>> { data = new List<InvoiceDto> { poolInvoiceDto }, message = poolInvoiceDto.expinfo, status = 2 };
                                    }
                                    if (poolInvoiceDto.existpool != null && poolInvoiceDto.existpool == false)
                                    {
                                        // 发票池不存在
                                        return new Result<List<InvoiceDto>> { data = new List<InvoiceDto> { ocrInvoice }, message = queryResult.message, status = 2 };
                                    }
                                    result.message = "success";
                                    result.status = 1;
                                    result.data = new List<InvoiceDto> { poolInvoiceDto };

                                }
                            }
                            else
                            {
                                //OCR辨識到的發票不存在于票池，發票來源是OCR，需要寫入OCR結果
                                ocrInvoice.ocrid = await SaveOcrResult(ocrInvoice);
                                result.message = "success";
                                result.status = 1;
                                result.data = new List<InvoiceDto> { ocrInvoice };

                            }
                        }
                    }
                }
                else
                {
                    //呼叫发票池API异常，则调用OCR解析
                    var res = await _iDIService.AnalysisFile(file, userId, dIInfo);                    
                    if(res.Contains("PDF file content is not supported")){
                      throw new ERSBusinessException(L["PDF file content is not supported"]);
                    }
                    //轉換成Json格式,加入是否存在發票夾Flag
                    InvoiceDto invoiceDto = await MapToInvoiceDto(file.FileName, res, dIInfo, userId);
                    invoiceDto.ocrid = await SaveOcrResult(invoiceDto);

                    result.message = "success";
                    result.status = 1;
                    result.data = new List<InvoiceDto> { invoiceDto };
                }
            }
            else
            {
                //來源非发票池，则调用OCR解析发票
                var res = await _iDIService.AnalysisFile(file, userId, dIInfo);
                if(res.Contains("PDF file content is not supported")){
                  throw new ERSBusinessException(L["PdfPasswordProtectedOrUnsupported"]);
                }                 

                //轉換成Json格式,加入是否存在發票夾Flag
                InvoiceDto invoiceDto = await MapToInvoiceDto(file.FileName, res, dIInfo, userId);
                invoiceDto.ocrid = await SaveOcrResult(invoiceDto);

                result.message = "success";
                result.status = 1;
                result.data = new List<InvoiceDto> { invoiceDto };
            }

            return result;
        }

        /// <summary>
        /// 根據不同發票類型OCR辨識返回相應信息，轉換成InvoiceDto實體
        /// </summary>
        public async Task<InvoiceDto> MapToInvoiceDto(string fileName, string res, DIInfo dIInfo, string userId)
        {
            //将 res 转换为 JSON 对象
            var jsonObject = JObject.Parse(res);

            //创建 InvoiceDto 实例
            InvoiceDto invoiceDto = new InvoiceDto();
            invoiceDto.curr = dIInfo.Currency;
            invoiceDto.paytype = ERSConsts.InvoicePayTypeEnum.Unrequested.ToString();
            invoiceDto.paymentstat = true; //true為可請款
            invoiceDto.region = dIInfo.InvoiceRegion;
            invoiceDto.source = ERSConsts.InvoiceSourceEnum.OCR.ToValue();

            //为了方便运算，以下栏位默认值为0，而不是null
            invoiceDto.taxrate = 0;
            invoiceDto.taxbase = 0;
            invoiceDto.importtaxamount = 0;
            invoiceDto.servicefee = 0;
            invoiceDto.shippingfee = 0;
            invoiceDto.transactionfee = 0;
            invoiceDto.quantity = 0;
            invoiceDto.filename = fileName;

            /* 辨析结果json格式：
                "code": 200,
                "status": "OK",
                "message": "success",
                "body": [
                {
                    "com_model_id": "cn_i_com_250326",
                    "model_id": "cn_i_taxi_250326",
                    "file_id": "20250512145200821_6BSCGTUO",
                    "analysis_result": 
                    [
                        {
                            "key": "invoice_title",
                            "value": "广东通用 打发票",
                            "confidence": 0.6269999742507935
                        },
                        {
                            "key": "invoice_code",
                            "value": "144002101520",
                            "confidence": 0.8560000061988831
                        }
                    ]
                 },
            */

            if (jsonObject["body"] != null)
            {
                //获取body节点
                if (jsonObject["body"] is JArray bodyArray && bodyArray.Count > 0)
                {
                    JObject firstBodyElement = bodyArray[0] as JObject;
                    if (firstBodyElement != null)
                    {
                        //检查节点是否存在并获取值
                        if (firstBodyElement.TryGetValue("model_id", out JToken modelIdToken))
                        {
                            //OCR模型module name命名以发票类型代码比如INV0001为前缀，辨析后会返回发票代码信息，然后根据发票代码串出发票模型
                            string modelId = modelIdToken.ToString();
                            invoiceDto.modelid = modelId;
                            string invTypeCode = modelId.Split('_')[0];
                            if (!string.IsNullOrEmpty(invTypeCode))
                            {
                                invoiceDto.invtypecode = invTypeCode; //这句很重要，不能拿掉，如果发票类型被整并，后面会根据实际的发票类型代码去做转换
                                BDInvoiceType bdInvoiceType = (await _IBDInvoiceTypeRepository.WithDetailsAsync()).FirstOrDefault(w => w.InvTypeCode == invTypeCode);
                                if (bdInvoiceType != null)
                                {
                                    invoiceDto.invtypename = bdInvoiceType.InvType;
                                    invoiceDto.invtypecode = bdInvoiceType.InvTypeCode;
                                    invoiceDto.salestaxno = bdInvoiceType.SellerTaxId;
                                    invoiceDto.invoicecategory = bdInvoiceType.Category;
                                }
                            }
                        }

                        if (firstBodyElement.TryGetValue("confidence", out var confidence))
                        {
                            if (string.IsNullOrWhiteSpace(confidence.ToString()))
                                invoiceDto.confidence = "N/A";
                            else
                                invoiceDto.confidence = confidence.ToString().Substring(0, Math.Min(5, confidence.ToString().Length));
                        }

                        if (firstBodyElement.TryGetValue("minio_file_path", out var minioFilePath))
                        {
                            if (!string.IsNullOrWhiteSpace(minioFilePath.ToString()))
                            {
                                invoiceDto.filepath = minioFilePath.ToString();
                            }
                        }

                        if (firstBodyElement["analysis_result"] is JArray resultArray && resultArray.Count > 0)
                        {
                            foreach (JObject resultElement in resultArray)
                            {
                                if (resultElement.TryGetValue("key", out JToken keyToken) && resultElement.TryGetValue("value", out JToken valueToken))
                                {
                                    string key = keyToken.ToString();
                                    string value = valueToken.ToString();

                                    switch (key.ToLower())
                                    {
                                        case "currency":
                                            if ((value?.ToUpper().Contains("RM") ?? true) || (value?.ToUpper().Equals("RINGGITMALAYSIA") ?? true))
                                            {
                                                invoiceDto.curr = "MYR";
                                            }
                                            break;
                                        case "invoice_code":
                                            invoiceDto.invcode = value;
                                            break;
                                        case "sub_invoice_id":
                                            invoiceDto.subinvno = value?.ToUpperInvariant() ?? value;
                                            break;
                                        case "invoice_no":
                                        case "invoice_id":
                                            invoiceDto.invno = value?.ToUpperInvariant() ?? value;
                                            break;
                                        case "invoice_date":
                                            invoiceDto.invdate = ParseDate(value, dIInfo.InvoiceRegion.ToUpper());
                                            break;
                                        case "sub_amount":
                                            if (dIInfo.InvoiceRegion.ToUpper().Equals(ERSConsts.InvoiceArea.VN.ToString()) && invoiceDto.invtypecode != "INV353")
                                                invoiceDto.amount = ConvertToNumber(Regex.Replace(value, ",0+$", "").Replace(".", ""));                                                
                                            else
                                                invoiceDto.amount = ConvertToNumber(value);
                                            break;
                                        case "tax_amount":
                                            if (dIInfo.InvoiceRegion.ToUpper().Equals(ERSConsts.InvoiceArea.VN.ToString()) && invoiceDto.invtypecode != "INV353")
                                                invoiceDto.taxamount = value.ToString().Length >18 ? 0 : ConvertToNumber(Regex.Replace(value, ",0+$", "").Replace(".", ""));
                                                
                                            else if (dIInfo.InvoiceRegion.ToUpper().Equals(ERSConsts.InvoiceArea.TW.ToString()) && invoiceDto.invtypecode != "INV031")
                                                invoiceDto.taxamount = 0;//台灣稅率固定5%
                                            else
                                                invoiceDto.taxamount = ConvertToNumber(value);
                                            break;
                                        case "amount":
                                            if (dIInfo.InvoiceRegion.ToUpper().Equals(ERSConsts.InvoiceArea.TW.ToString()) && (invoiceDto.invtypename?.Contains("三聯式") ?? false) && (invoiceDto.invtypename?.Contains("手開") ?? false))
                                                value = ConvertToNumber(value).ToString().Replace(".", ""); //台灣區三聯手開發票金額,帶有逗點的要去掉
                                            if (dIInfo.InvoiceRegion.ToUpper().Equals(ERSConsts.InvoiceArea.VN.ToString()) && invoiceDto.invtypecode != "INV353")
                                                invoiceDto.taxamount = value.ToString().Length >18 ? 0 : ConvertToNumber(Regex.Replace(value, ",0+$", "").Replace(".", ""));
                                            else
                                                invoiceDto.oamount = ConvertToNumber(value);
                                            break;
                                        case "detail1":
                                        case "detail2":
                                        case "detail3":
                                        case "detail4":
                                        case "detail5":
                                        case "detail6":
                                        case "detail7":
                                        case "detail8":
                                            //免用統一發票的八個金額欄位，多筆的話需相加
                                            invoiceDto.oamount += ConvertToNumber(value);
                                            break;
                                        case "seller_name":
                                            invoiceDto.salesname = value;
                                            break;
                                        case "seller_tax_id":
                                            if (dIInfo.InvoiceRegion.ToUpper().Equals(ERSConsts.InvoiceArea.TW.ToString()) && value.Length >= 8)
                                                value = value.Substring(value.Length - 8);
                                            if (!value?.ToUpper().Contains("WME960517LL6") ?? false)
                                                invoiceDto.salestaxno = value;
                                            if (string.Equals(invoiceDto.invtypecode, "INV020") ||
                                                string.Equals(invoiceDto.invtypecode, "INV016"))//免用統一發票、三聯式統一發票（手開）​賣方稅號只保留數字
                                                invoiceDto.salestaxno = Regex.Replace(value, @"[^\d]", "");
                                            break;
                                        case "buyer_name":
                                            invoiceDto.buyername = value;
                                            break;
                                        case "buyer_tax_id":
                                            invoiceDto.buyertaxno = value;//await CheckBuyerTaxId(invoiceDto.region, value);
                                            break;
                                        case "start_station":
                                            invoiceDto.startstation = value;
                                            break;
                                        case "end_station":
                                            invoiceDto.endstation = value;
                                            break;
                                        case "ticket_number":
                                            invoiceDto.identificationno = value;
                                            break;
                                        case "invoice_title":
                                            invoiceDto.invoicetitle = value;
                                            break;
                                        case "taxrate":
                                            invoiceDto.taxrate = ParseTaxRate(value);
                                            break;
                                        case "taxbase":
                                            invoiceDto.taxbase = ParseDecimal(value);
                                            break;
                                        case "import_tax_amount":
                                            invoiceDto.importtaxamount = ParseDecimal(value);
                                            break;
                                        case "service_fee":
                                            invoiceDto.servicefee = ParseDecimal(value);
                                            break;
                                        case "shipping_fee":
                                            invoiceDto.shippingfee = ParseDecimal(value);
                                            break;
                                        case "transaction_fee":
                                            invoiceDto.transactionfee = ParseDecimal(value);
                                            break;
                                        case "business_tax":
                                            invoiceDto.businesstax = ParseDecimal(value);
                                            break;
                                        case "quantity":
                                            invoiceDto.quantity = ParseDecimal(value);
                                            break;
                                        case "product_info":
                                            invoiceDto.productinfo = value;
                                            break;
                                        case "import_date":
                                            //进口日期
                                            invoiceDto.importdate = ParseDate(value, dIInfo.InvoiceRegion.ToUpper());
                                            break;
                                        case "mileage":
                                            //總里程
                                            invoiceDto.mileage = ParseDecimal(value);
                                            break;
                                        default:
                                            // Handle other keys if necessary  
                                            break;
                                    }
                                }
                            }
                        }

                        await ResolveInvoiceType(invoiceDto);

                        CalculateInvoiceAmounts(invoiceDto);

                        //这个判断要在ConfigureInvoiceFields之前，因为ConfigureInvoiceFields里会清空个人发票的买方信息，会无法判断发票池检查条件
                        invoiceDto.isCheckInvoicePool = await IsNeedInvoicePoolCheck(invoiceDto);

                        await ConfigureInvoiceFields(invoiceDto, dIInfo, userId);

                    }
                }
            }

            return invoiceDto;
        }

        /// <summary>
        /// 發票類型C類根據車票字軌自動獲取發票號碼流水號
        /// </summary>
        public async Task<Result<string>> GetInvoiceNumber(string userId, string year, string month)
        {
            var result = new Result<string>();
            var companyCategoryListResult = await _IBDCompanyCategoryDomainService.GetCategoryListByUserId(userId);

            if (companyCategoryListResult.data == null || companyCategoryListResult.data.Count == 0)
            {
                result.status = 2;
                result.message = L["CompanyInfoNotFound"];
                return result;
            }

            string ticketRailCompany = companyCategoryListResult.data[0].CompanyCategory;
            BDTicketRail ticketRail = await _BDTicketRailRepository.GetBDTicketRailsByCompanyAndVoucheryearAndVouchermonth(ticketRailCompany, year, month);
            if (ticketRail == null)
            {
                result.status = 2;
                result.message = string.Format(L["BDTicketRail-NotExist-InvoicNo"], ticketRailCompany, year, month);
                return result;
            }

            if (string.IsNullOrEmpty(ticketRail.currentnumber))
            {
                result.status = 2;
                result.message = string.Format(L["BDTicketRail-NotExist-InvoicNo"], ticketRailCompany, year, month);
                return result;
            }

            // 根據票務資料生成發票號碼前綴
            string invnoPrefix = $"{ticketRail.ticketrail}{ticketRail.voucheryear}{ticketRail.vouchermonth}";

            // 查找已有的發票號碼，並按降序排列
            var invQuery = await _BDInvoiceFolderRepository.WithDetailsAsync();
            var existInvList = await invQuery
                .Where(w => w.invno.StartsWith(invnoPrefix))
                .OrderByDescending(w => w.invno)
                .ToListAsync();

            string invno;
            int newDigit = 0;
            int curNum = int.TryParse(ticketRail.currentnumber, out int tempCurNum) ? tempCurNum + 1 : 0; //先將currentnumber+1再來比較

            if (existInvList.Count > 0 && existInvList[0]?.invno.Length >= invnoPrefix.Length + 4)
            {
                // 新的發票號碼
                string lastFourDigits = existInvList[0].invno.Substring(invnoPrefix.Length, 4);
                newDigit = int.TryParse(lastFourDigits, out int parsedNumber) ? parsedNumber + 1 : 1;
            }

            if (newDigit > 9999 || curNum > 9999)
            {
                result.status = 2;
                result.message = string.Format(L["BDTicketRail-Exceeded-CurrentNumber"], ticketRailCompany, year, month);
                return result;
            }

            if (newDigit > curNum)
            { //計算的流水號和當前流水號都已+1再來比較
                invno = $"{invnoPrefix}{newDigit:D4}";
                ticketRail.currentnumber = newDigit.ToString("D4");
            }
            else
            {
                invno = $"{invnoPrefix}{curNum:D4}";
                ticketRail.currentnumber = curNum.ToString("D4");
            }

            await _BDTicketRailRepository.UpdateAsync(ticketRail);

            result.status = 1;
            result.data = invno;
            return result;
        }

        /// <summary>
        /// 获取OCR辨析结果记录
        /// </summary>
        public async Task<Result<InvoiceDto>> getOcrResult(string ocrId)
        {
            Result<InvoiceDto> result = new Result<InvoiceDto>();

            // Input validation
            if (string.IsNullOrEmpty(ocrId))
            {
                result.message = "The parameter cannot be null.";
                result.status = 2;
                return result;
            }

            var ocrResults = (await _IOcrResultRepository.WithDetailsAsync())
                            .Where(o => o.Id.ToString() == (ocrId)).AsNoTracking().ToList();

            if (ocrResults.Count > 0)
            {
                string invCategory = null;
                OCRResults oCRResult = ocrResults[0];

                BDInvoiceType bdInvoiceType = (await _IBDInvoiceTypeRepository.WithDetailsAsync()).FirstOrDefault(w => w.InvTypeCode == oCRResult.InvoiceTypeCode);
                if (bdInvoiceType != null)
                {
                    invCategory = bdInvoiceType.Category;
                }

                InvoiceDto invoiceDto = new InvoiceDto
                {
                    Id = oCRResult.Id,
                    identificationno = oCRResult.IdentificationNo,
                    invno = oCRResult.InvoiceNo,
                    invcode = oCRResult.InvoiceCode,
                    invoicetitle = oCRResult.InvoiceTitle,
                    invdate = oCRResult.InvoiceDate,
                    invtypename = oCRResult.InvoiceTypeName,
                    invtypecode = oCRResult.InvoiceTypeCode,
                    amount = oCRResult.UnTaxAmount ?? 0,
                    taxamount = oCRResult.TaxAmount ?? 0,
                    oamount = oCRResult.Amount ?? 0,
                    curr = oCRResult.Currency,
                    invoicecategory = invCategory,

                    taxrate = oCRResult.TaxRate,
                    taxbase = oCRResult.TaxBase,
                    importtaxamount = oCRResult.ImportTaxAmount,
                    buyertaxno = oCRResult.BuyerTaxId,
                    buyername = oCRResult.BuyerName,
                    salestaxno = oCRResult.SellerTaxId,
                    salesname = oCRResult.SellerName,
                    servicefee = oCRResult.ServiceFee,
                    shippingfee = oCRResult.ShippingFee,
                    transactionfee = oCRResult.TransactionFee,
                    quantity = oCRResult.Quantity,
                    productinfo = oCRResult.ProductInfo,
                    startstation = oCRResult.StartStation,
                    endstation = oCRResult.EndStation,
                    region = oCRResult.Region,
                };
                result.data = invoiceDto;
            }
            else
            {
                result.data = null;
                result.message = L["docNotFound"];
                result.status = 2;
            }

            return result;

        }

        public async Task<Result<string>> getOcrId(string invoiceid)
        {
            var result = new Result<string>();
            var ocrIds = (await _BDInvoiceFolderRepository.WithDetailsAsync())
                            .Where(o => o.Id.ToString() == (invoiceid)).AsNoTracking().ToList();
            if (ocrIds.Count > 0)
            {
                result.data = ocrIds[0].ocrid;
                result.status = 1;
            }
            else
            {
                result.data = null;
                result.message = String.Format(L["InvoiceNotFound"], invoiceid);
                result.status = 2;
            }
            return result;
        }

        public async Task<Result<string>> UpdateInvoice(InvoiceDto invoiceDto)
        {
            var result = new Result<string>();
            Invoice invoice = (await _invoiceRepository.WithDetailsAsync()).Where(i => i.Id == invoiceDto.Id).FirstOrDefault();
            if (invoice != null)
            {
                invoice.invno = invoiceDto.invno;
                invoice.oamount = invoiceDto.oamount;
                invoice.taxamount = invoiceDto.taxamount;
                invoice.sellerTaxId = invoiceDto.sellerTaxId;
                await _invoiceRepository.UpdateAsync(invoice);
                result.status = 1;
            }
            else
            {
                result.status = 2;
            }

            return result;
        }

        /// <summary>
        /// 根据mapping表转换发票类型
        /// </summary>
        public async Task<BDInvoiceType> GetMappedInvoiceTypesAsync(string externalSystemId, string externalInvoiceTypeCode)
        {
            var result = (from map in (await _InvoiceTypeMappingRepository.WithDetailsAsync()).Where(x => x.ExternalSystemId == externalSystemId && x.ExternalInvoiceTypeCode == externalInvoiceTypeCode).ToList()
                          join type in (await _IBDInvoiceTypeRepository.WithDetailsAsync())
                                        on map.InvoiceTypeCode equals type.InvTypeCode
                          select type).ToList().FirstOrDefault();

            return result;
        }

        /// <summary>
        /// 針對不同地區，對發票欄位進行客製化處理
        /// </summary>
        private async Task ConfigureInvoiceFields(InvoiceDto invoiceDto, DIInfo dIInfo, string userId)
        {
            /**若發票類型為台灣車票(C類發票)，發票號碼的編碼規則：
                * 1.高鐵票：Z+后9碼(純英文和數字)作為高鐵票唯一值
                * 2.其他車票，比如捷運，台鐵，客運，根據公司別+憑證年份2碼(西元年後2碼)+憑證月份2碼，在車票字軌組織以下信息：
                * 車票字軌代碼2碼+憑證年份2碼(西元年後2碼)+憑證月份2碼+當前序號4碼基礎上遞增
                */

            /**若為台灣發票(非收據)，稅率固定是5%，系統計算出發票稅額、不含稅金額：
             *不含税金额=發票金额/(1 + 5 /100)
             *稅額=發票金额-不含税金额
             */

            if (dIInfo.InvoiceRegion.Equals(ERSConsts.InvoiceArea.TW.ToString()))
            {
                //TW，以title進行分類優化
                if (!string.IsNullOrEmpty(invoiceDto.invoicetitle))
                {
                    string title = invoiceDto.invoicetitle.Trim().ToUpper();
                    var matchTypeCode = ERSConsts.TWInvTypeMap
                                        .FirstOrDefault(x => title.Trim().Contains(x.Key))
                                        .Value;
                    if (!string.IsNullOrEmpty(matchTypeCode))
                    {
                        invoiceDto.invtypecode = matchTypeCode;
                        string invtypename = (await _IBDInvoiceTypeRepository.WithDetailsAsync()).Where(w => w.InvTypeCode == matchTypeCode).Select(s => s.InvType).FirstOrDefault();
                        invoiceDto.invtypename = invtypename;
                        //如果是捷運的話，根據Title設定捷運的賣方稅號
                        if (matchTypeCode == "INV022"){
                            string t = (title ?? "").Replace("臺", "台");
                            string[] cities = ["台北", "新北", "桃園", "台中", "高雄"];
                            string city = "台北";
                             foreach (var c in cities){
                               if (t.Contains(c)){
                                 city = c;
                                 break;
                               }  
                             }
                            
                            var query = (await _transportationCorpRepository.WithDetailsAsync()).
                               Where(x => x.invType == "捷運" && x.name != null && x.name.Replace("臺", "台").Contains(city)).
                               FirstOrDefault();
                            if (query != null) invoiceDto.salestaxno = query.unifiedNo;
                        }

                        if(matchTypeCode == "INV031"){ //折讓單沒有總金敖，須由sub_amount+tax_amount
                            invoiceDto.oamount = invoiceDto.oamount <= 0 ? invoiceDto.amount + invoiceDto.taxamount :invoiceDto.oamount;
                            invoiceDto.amount = 0;
                             invoiceDto.taxamount = 0;
                        }
                    }
                    else
                    {
                        invoiceDto.invtypecode = "INV034";
                        invoiceDto.invtypename = "其他收據";
                        invoiceDto.modelid = "";
                        invoiceDto.invno = "";
                    }
                }
                else
                {
                    invoiceDto.invtypecode = "INV034";
                    invoiceDto.invtypename = "其他收據";
                    invoiceDto.modelid = "";
                    invoiceDto.invno = "";
                }

                if (invoiceDto.invtypecode == "INV013")
                { //計程車起訖第站只保留路名
                    invoiceDto.startstation = ExtractRoadName(invoiceDto.startstation);
                    invoiceDto.endstation = ExtractRoadName(invoiceDto.endstation);
                }

                if (invoiceDto.taxamount == 0 && invoiceDto.oamount.HasValue && !invoiceDto.invtypename.Contains("收據"))
                {
                    invoiceDto.amount = invoiceDto.oamount - invoiceDto.taxamount;
                    invoiceDto.taxrate = (decimal?)0.05;
                }

                if (invoiceDto.invtypename.Contains(ERSConsts.Invoice_Type_Name_TW_Ticket_HighSpeedRail))
                {
                    //台灣車票信用卡后面的資訊是識別碼，存票據上唯一值流水號，DI API辨識結果存到invoicecode欄位，DB要儲存到identificationno，然後invcode清空
                    //發票號碼：Z+后9碼，只取英文或數字
                    string last9 = invoiceDto.invcode != null ? new string(invoiceDto.invcode.Where(char.IsLetterOrDigit).Reverse().Take(9).Reverse().ToArray()) : "";
                    invoiceDto.invno = !string.IsNullOrEmpty(last9) ?  "Z" + last9 : ""; //發票號碼：Z+后9碼
                    invoiceDto.invcode = null;
                    invoiceDto.identificationno = invoiceDto.invno;
                    invoiceDto.salestaxno = ERSConsts.Sales_Tax_No_TW_HighSpeedRail; //TW高鐵的賣方稅號統一是這個
                }

                var ticketOthersTypes = ERSConsts.Invoice_Type_Name_TW_Ticket_Others.Split(',');
                bool containsAny = ticketOthersTypes.Any(type => invoiceDto.invtypename.Contains(type));
                if (invoiceDto.invtypename.Contains(ERSConsts.Invoice_Type_Name_TW_Ticket_Railways) || containsAny || invoiceDto.modelid.Contains("smartcard"))//smartcard是高鐵一卡通/悠遊卡
                {
                        var now = DateTime.Now;
                        string yy = now.ToString("yy");//與前端一樣抓上傳當下年月
                        string MM = now.ToString("MM");
                        var invnoResult = await GetInvoiceNumber(userId, yy, MM);
                        if (invnoResult.status == 1 && !string.IsNullOrEmpty(invnoResult.data))
                        {
                            invoiceDto.invno = invnoResult.data;
                        }
                        else
                        {
                            throw new ERSBusinessException(invnoResult.message);
                        }
                        invoiceDto.invcode = null;
                        invoiceDto.identificationno = invoiceDto.invno;

                        if (invoiceDto.invtypename.Contains(ERSConsts.Invoice_Type_Name_TW_Ticket_Railways))
                        {
                            invoiceDto.salestaxno = ERSConsts.Sales_Tax_No_TW_Railways; //台鐵的賣方稅號統一
                        }
                }

                // 發票類型為其他二類，賣方稅號預設 00000000
                var ticketOthersTypesTwo = ERSConsts.Invoice_Type_Name_TW_Ticket_Others_Two.Split(',');
                bool containsAnyTwo = ticketOthersTypesTwo.Any(type => invoiceDto.invtypename.Contains(type));
                if (containsAnyTwo)
                {
                    invoiceDto.salestaxno = ERSConsts.Sales_Tax_No_TW_Receipt;
                }

                // 拿掉invno非数字和英文字符
                if (!string.IsNullOrEmpty(invoiceDto.invno))
                {
                    invoiceDto.invno = new string(invoiceDto.invno.Where(char.IsLetterOrDigit).ToArray());
                }

                // OCR辨識發票類型可能不正確，比如三聯式統一發票辨識成二聯式統一發票，這時就要根據發票字軌里的發票類型，幫用戶選中正確的發票類型，避免用戶重新手選發票類型
                if (invoiceDto.invno != null && invoiceDto.invno.Length > 2 && char.IsLetter(invoiceDto.invno[0]) && char.IsLetter(invoiceDto.invno[1]))
                {
                    // 根據字軌和發票日期年月獲取發票字軌里的發票類型
                    if (invoiceDto.invdate.HasValue)
                    {
                        string invNoPrefix = invoiceDto.invno.Substring(0, 2);
                        string year = invoiceDto.invdate.Value.ToString("yyyy");
                        string month = invoiceDto.invdate.Value.ToString("MM");

                        var query = new QueryBDInvoiceRailDto
                        {
                            invoicerail = invNoPrefix,
                            year = decimal.Parse(year),
                            month = decimal.Parse(month)
                        };
                        var request = new Request<QueryBDInvoiceRailDto> { data = query };
                        var railResult = await _IBDInvoiceRailDomainService.GetPageBDInvoiceRails(request);
                        if (railResult != null && railResult.data != null && railResult.data.Count > 0)
                        {
                            string invTypeName = railResult.data[0].invoicetype;
                            //當兩者發票類型不一致時，才需要重新獲取發票字軌裡的發票類型code
                            if (!invTypeName.Equals(invoiceDto.invtypename))
                            {
                                BDInvoiceType bdInvoiceType = (await _IBDInvoiceTypeRepository.WithDetailsAsync()).FirstOrDefault(w => w.InvType == invTypeName);
                                if (bdInvoiceType != null && invoiceDto.invtypecode != "INV031")
                                {
                                    invoiceDto.invtypename = bdInvoiceType.InvType;
                                    invoiceDto.invtypecode = bdInvoiceType.InvTypeCode;
                                    invoiceDto.salestaxno = bdInvoiceType.SellerTaxId;
                                    invoiceDto.invoicecategory = bdInvoiceType.Category;
                                }
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(invoiceDto.salestaxno))
                {//去掉賣方稅號的#字號
                    string salestaxno = invoiceDto.salestaxno.Trim();
                    salestaxno = salestaxno.Replace("#", "");
                    invoiceDto.salestaxno = salestaxno;
                }

                //如果解析得到卖方税号，根据卖方税号获取卖方名称
                if (!string.IsNullOrEmpty(invoiceDto.salestaxno))
                {
                    var seller = (await _CorporateRegistrationRepository.WithDetailsAsync())
                                  .Where(s => s.unifiedNo == invoiceDto.salestaxno)
                                  .FirstOrDefault();
                    if (seller != null)
                    {
                        invoiceDto.salesname = seller.name;
                    }
                }
            }

            if (dIInfo.InvoiceRegion.Equals(ERSConsts.InvoiceArea.VN.ToString()))
            {
                //VN OCR已經把發票代碼+流水號，流水號固定七碼，組在發票號碼里了
                //這裡還需要再做調整：發票號碼由發票代碼(invno)-流水號(subinvno)
                if (!string.IsNullOrEmpty(invoiceDto.subinvno)){
                    if (invoiceDto.invtypecode == "INV351")
                      invoiceDto.subinvno = Regex.Match(invoiceDto.subinvno, @"\d+").Value;
                    invoiceDto.invno = invoiceDto.invno + "-" + invoiceDto.subinvno;
                }

                if (!string.IsNullOrEmpty(invoiceDto.salestaxno)){
                    invoiceDto.salestaxno = invoiceDto.salestaxno.Replace(" ", "").Trim();
                }
            }

            // 課稅別 發票類型B 預設為 taxable
            if (string.IsNullOrEmpty(invoiceDto.taxtype) && invoiceDto.invoicecategory == ERSConsts.InvoiceCategory.B.ToString())
            {
                invoiceDto.taxtype = ERSConsts.Invoice_TaxType_TW_B;
            }

            //如果解析到的买方税号，不属于纬创公司(个人发票)，则把buyerTaxNo和buyername清空
            if (!string.IsNullOrEmpty(invoiceDto.buyertaxno))
            {
                var buyer = (await _IBDCompanyCategoryRepository.WithDetailsAsync())
                              .Where(s => s.IdentificationNo == invoiceDto.buyertaxno)
                              .FirstOrDefault();
                if (buyer == null)
                {
                    invoiceDto.buyertaxno = null;
                    invoiceDto.buyername = null;

                }
            }
        }

        /// <summary>
        /// 萃取台灣路名
        /// </summary>
        public static string ExtractRoadName(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return "";

            // 建立正則表達式，匹配路名
            string pattern = @"(?:台灣|臺灣)?(?:\d{3})?(?:\D*?[縣市區鄉鎮村里鄰])+(?<RoadName>[\u4e00-\u9fa5]+(路|大道))";
            Match match = Regex.Match(address, pattern);

            if (match.Success)
            {
                // 找到路名
                return match.Groups["RoadName"].Value;
            }

            //若沒有路|大道，找只有街名
            pattern = @"(?:台灣|臺灣)?(?:\d{3})?(?:\D*?[縣市區鄉鎮村里鄰])+(?<RoadName>[\u4e00-\u9fa5]+(街))";
            match = Regex.Match(address, pattern);
            if (match.Success)
            {
                // 找到路名
                return match.Groups["RoadName"].Value;
            }

            //若沒有路|大道|街，找只有村名
            pattern = @"(?:台灣|臺灣)?(?:\d{3})?(?:\D*?[縣市區鄉鎮里鄰])+(?<RoadName>[\u4e00-\u9fa5]+(村))";
            match = Regex.Match(address, pattern);
            if (match.Success)
            {
                // 找到路名
                return match.Groups["RoadName"].Value;
            }

            return "**無法提取路名**";
        }

        /// <summary>
        /// 保存OCR辨識記錄
        /// </summary>
        private async Task<string> SaveOcrResult(InvoiceDto invoiceDto)
        {
            OCRResults ocrResult = new OCRResults
            {
                InvoiceNo = invoiceDto.invno,
                InvoiceCode = invoiceDto.invcode,
                InvoiceDate = invoiceDto.invdate,
                InvoiceTypeName = invoiceDto.invtypename,
                InvoiceTypeCode = invoiceDto.invtypecode,
                UnTaxAmount = invoiceDto.amount,
                TaxAmount = invoiceDto.taxamount,
                Amount = invoiceDto.oamount,
                Currency = invoiceDto.curr,
                BuyerTaxId = invoiceDto.buyertaxno,
                BuyerName = invoiceDto.buyername,
                SellerTaxId = invoiceDto.salestaxno,
                SellerName = invoiceDto.salesname,
                TaxRate = invoiceDto.taxrate,
                TaxBase = invoiceDto.taxbase,
                ImportTaxAmount = invoiceDto.importtaxamount,
                ServiceFee = invoiceDto.servicefee,
                ShippingFee = invoiceDto.shippingfee,
                TransactionFee = invoiceDto.transactionfee,
                Quantity = invoiceDto.quantity,
                ProductInfo = invoiceDto.productinfo,
                StartStation = invoiceDto.startstation,
                EndStation = invoiceDto.endstation,
                Remarks = invoiceDto.remarks ?? invoiceDto.remark,
                IdentificationNo = invoiceDto.identificationno,
                InvoiceTitle = invoiceDto.invoicetitle,
                Region = invoiceDto.region,
                Confidence = invoiceDto.confidence,
                FileName = invoiceDto.filepath
            };
            var inserted = await _IOcrResultRepository.InsertAsync(ocrResult);
            return inserted.Id.ToString();
        }

        /// <summary>
        /// 将发票金额的币别字符拿掉，只保留数字和小数点
        /// </summary>
        public static decimal? ConvertToNumber(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                string cleanValue = new string(value.Where(c => char.IsDigit(c) || c == '.').ToArray());
                if (decimal.TryParse(cleanValue, out var oamountDecimal))
                {
                    return oamountDecimal;
                }
            }

            return 0;
        }

        private static DateTime? ParseDate(string value, string region)
        {
            // 判断 value 是否为有效的时间格式再进行解析
            if (string.IsNullOrEmpty(value))
                return null;

            // 处理台湾民国年格式，如 113/10/10 或 113-10-10 或 113.10.10
            value = value.TrimStart('0');
            var rocDateMatch = Regex.Match(value, @"^(?<year>\d{3})[./-](?<month>\d{1,2})[./-](?<day>\d{1,2})$");
            if (rocDateMatch.Success)
            {
                int year = int.Parse(rocDateMatch.Groups["year"].Value) + 1911;
                int month = int.Parse(rocDateMatch.Groups["month"].Value);
                int day = int.Parse(rocDateMatch.Groups["day"].Value);
                try
                {
                    return new DateTime(year, month, day);
                }
                catch
                {
                    return null;
                }
            }
            //處理26-12-25年只有兩位的情況
            var rocDateMatch2 = Regex.Match(value, @"^(?<year>\d{2})[./-](?<month>\d{1,2})[./-](?<day>\d{1,2})$");
            if (rocDateMatch2.Success && region.Equals(ERSConsts.InvoiceArea.TW.ToString())){
                int year = int.Parse("20" + rocDateMatch2.Groups["year"].Value);
                int month = int.Parse(rocDateMatch2.Groups["month"].Value);
                int day = int.Parse(rocDateMatch2.Groups["day"].Value);
                try
                {
                    return new DateTime(year, month, day);
                }
                catch
                {
                    return null;
                }
            }

            // 默认处理公元时间
            if (DateTime.TryParse(value, out var parsedDate))
            {
                return parsedDate;
            }
            return null;
        }

        private static decimal? ParseDecimal(string value)
        {
            if (!string.IsNullOrEmpty(value) && decimal.TryParse(value, out var result))
            {
                return result;
            }
            return 0;
        }

        private static decimal? ParseTaxRate(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;

            string original = value.Trim();
            Match match = Regex.Match(original, @"[\d.]+");
            if (!match.Success) return 0;

            string cleanValue = match.Value;
            decimal rate = decimal.Parse(cleanValue);

            if (rate < 1.0m)
            {
                return rate;
            }
            else
            {
                return rate / 100;
            }
        }

        /// <summary>
        /// 自动计算金额相关栏位 (過濾 TW MX 地區)
        /// (MX) 墨西哥地區發票部自動計算
        /// (TW) 台灣固定稅率 5% 設定在 ConfigureInvoiceFields
        /// </summary>
        private void CalculateInvoiceAmounts(InvoiceDto invoiceDto)
        {
            if (invoiceDto.invtypecode == "INV031"){ //折讓單不調整金額，因為折讓單金額由sub_amount+tax_amount
              return;
            }
            if (invoiceDto.oamount.HasValue && !invoiceDto.region.Equals(ERSConsts.InvoiceArea.MX.ToString()))
            {
                invoiceDto.oamount = CalculateAmount(invoiceDto.oamount.Value, invoiceDto.region);

                // 优先使用taxrate计算
                if (invoiceDto.taxrate.HasValue && invoiceDto.taxrate.Value > 0)
                {
                    invoiceDto.taxamount = CalculateAmount(invoiceDto.oamount.Value * invoiceDto.taxrate.Value / (1 + invoiceDto.taxrate.Value), invoiceDto.region);
                    invoiceDto.amount = CalculateAmount(invoiceDto.oamount.Value - invoiceDto.taxamount.Value, invoiceDto.region);
                }
                // 如果已知taxamount和oamount，计算taxrate和amount
                else if (invoiceDto.taxamount.HasValue && invoiceDto.oamount.Value > 0)
                {
                    //避免OCR辨识异常出现金额和税额相同，相减分母为0导致异常
                    if (invoiceDto.oamount.Value - invoiceDto.taxamount.Value > 0)
                    {
                        invoiceDto.taxrate = CalculateAmount(invoiceDto.taxamount.Value / (invoiceDto.oamount.Value - invoiceDto.taxamount.Value), invoiceDto.region, 4) * 100;
                    }
                    invoiceDto.amount = CalculateAmount(invoiceDto.oamount.Value - invoiceDto.taxamount.Value, invoiceDto.region);
                }
                // 如果已知taxrate和amount，计算taxamount
                else if (invoiceDto.amount.HasValue && invoiceDto.taxrate.HasValue && invoiceDto.taxrate.Value > 0)
                {
                    invoiceDto.taxamount = CalculateAmount(invoiceDto.amount.Value * invoiceDto.taxrate.Value, invoiceDto.region);
                }
                // 如果已知taxamount和amount，计算taxrate
                else if (invoiceDto.amount.HasValue && invoiceDto.taxamount.HasValue)
                {
                    invoiceDto.taxrate = invoiceDto.amount.Value > 0 ? CalculateAmount(invoiceDto.taxamount.Value / invoiceDto.amount.Value, invoiceDto.region, 4) * 100 : 0;
                }

                //如果税额是0，不含税金额默认等于发票金额
                if (invoiceDto.taxamount == null || invoiceDto.taxamount == 0)
                {
                    invoiceDto.amount = invoiceDto.oamount;
                    invoiceDto.taxamount = invoiceDto.oamount - invoiceDto.amount;
                }


            }
        }

        /// <summary>
        /// 根据地区自动计算金额，台湾地区保留整数，其他地区保留两位小数
        /// </summary>
        private decimal? CalculateAmount(decimal? amount, string region, int digits = 2)
        {
            if (!amount.HasValue) return null;

            return Math.Round(amount.Value, digits, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 判断是否需要进行发票池检查
        /// </summary>
        private async Task<bool> IsNeedInvoicePoolCheck(InvoiceDto ocrInvoice)
        {
            //税号是纬创公司的发票才会存在发票池
            //發票池檢查範圍：增值税相關，数电票(铁路电子客票)，道路通行費電子普通發票，電子發票(增值稅專用發票)，電子發票(普通發票)
            //发票池检查例外：员工工伤或者台干外租宿舍租金发票，是属于增值税发票，因为发票抬头是个人，不存在发票池，所以不需要检查发票池
            if (ocrInvoice.region.Equals(ERSConsts.RegionEnum.CN.ToString()))
            {
                BDInvoiceType bdInvoiceType = (await _IBDInvoiceTypeRepository.WithDetailsAsync()).FirstOrDefault(w => w.InvTypeCode == ocrInvoice.invtypecode);
                if (bdInvoiceType != null)
                {
                    if (bdInvoiceType.NeedExistPool)
                    {
                        if (!string.IsNullOrEmpty(ocrInvoice.buyername))
                        {
                            //发票抬头有公司字眼的，要检查发票池
                            if (ocrInvoice.buyername.Contains("公司"))
                            {
                                return true;
                            }

                            //发票抬头是公司名称的，要检查发票池
                            var companyCategorys = (await _IBDCompanyCategoryRepository.WithDetailsAsync()).
                                Where(i => i.CompanyCategory.Contains(ocrInvoice.buyername)).
                                OrderBy(e => e.CompanyDesc)
                               .ToList();
                            if (companyCategorys.Any())
                            {
                                return true;
                            }

                            //发票抬头长度超过8码的，默认是公司名称，要检查发票池
                            if (ocrInvoice.buyername.Length > 8)
                            {
                                return true;
                            }
                        }
                    }

                    //抬头是个人的发票，要把发票类型更新为【增值稅普通發票(其他)】，以便和单据申请报销类别做关联
                    //考虑到少数名族名字，也不会超过8码(如果是公司名称都会超过8码)，所以就按8码以内判断
                    if (!string.IsNullOrEmpty(ocrInvoice.buyername) && ocrInvoice.buyername.Length <= 8)
                    {
                        BDInvoiceType bdInvoiceTypeOthers = (await _IBDInvoiceTypeRepository.WithDetailsAsync()).FirstOrDefault(w => w.InvType == ERSConsts.Invoice_Type_Name_CN_VAT_Others);
                        if (bdInvoiceTypeOthers != null)
                        {
                            ocrInvoice.invtypename = bdInvoiceTypeOthers.InvType;
                            ocrInvoice.invtypecode = bdInvoiceTypeOthers.InvTypeCode;
                            ocrInvoice.salestaxno = bdInvoiceTypeOthers.SellerTaxId;
                            ocrInvoice.invoicecategory = bdInvoiceTypeOthers.Category;
                        }

                        return false;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 發票新增/編輯前置檢查
        /// </summary>
        public async Task<Result<string>> ValidateInvoice(InvoiceDto item, string token, string userId)
        {
            Result<List<Result<string>>> result = new();
            var query = await _BDInvoiceFolderRepository.WithDetailsAsync();
            var legacyInvoices = await _BDInvoiceFolderLegacyRepository.WithDetailsAsync();
            if(string.IsNullOrEmpty(item?.invno)){
              query = query.Where(w => string.IsNullOrEmpty(w.invno));
              legacyInvoices = legacyInvoices.Where(w => string.IsNullOrEmpty(w.invno));
            }
            else{
              query = query.Where(w => item.invno == w.invno);
              legacyInvoices = legacyInvoices.Where(w => item.invno == w.invno);
            }

            //如果是编辑，除了本身这笔
            if (item.Id != Guid.Empty)
            {
                query = query.Where(w => w.Id != item.Id);
            }

            //判断是否有重复记录
            var existList = query
                .Select(g => new
                {
                    g.invno,
                    g.invcode,
                    g.emplid,
                    g.identificationno,
                    g.invtypecode,
                    g.invdate,
                    g.amount,
                    g.currency,
                    g.sellertaxid,
                    g.buyertaxid,
                    g.startstation,
                    g.endstation
                })
                .AsNoTracking()
                .ToList();

            //發票池檢查，是否可以請款
            item.isCheckInvoicePool = await IsNeedInvoicePoolCheck(item);
            if (item.isCheckInvoicePool)
            {
                var queryResult = await QueryInvoiceByNo(item.invno, item.invcode, item.region, token);
                if (queryResult.data != null && queryResult.data.Count > 0)
                {
                    var invoiceDto = queryResult.data[0];

                    if (invoiceDto.paymentstat != null && invoiceDto.paymentstat == false)
                    {
                        // 不可请款，返回错误信息
                        return new Result<string> { data = item.flag, message = invoiceDto.expinfo, status = 2 };
                    }

                    if (invoiceDto.existpool != null && invoiceDto.existpool == false)
                    {
                        // 发票池不存在
                        return new Result<string> { data = item.flag, message = queryResult.message, status = 2 };
                    }
                }
            }

            if (String.IsNullOrEmpty(item.invtypecode) || String.IsNullOrEmpty(item.curr))
            {
                return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-IncompleteInfo"], status = 2 };
            }
            //發票類型+發票日期+發票金額+幣別不能已存在
            /*if (existList.Where(s => s.invtypecode == item.invtypecode && s.invdate.Value.ToString("yyyy-MM-dd") == item.invdate.Value.ToString("yyyy-MM-dd") && s.amount == item.oamount && s.currency == item.curr).Count() > 0)
            {
                var existInvoice = existList.Where(s => s.identificationno == item.identificationno
                && s.invtypecode == item.invtypecode && s.invdate.Value.ToString("yyyy-MM-dd") == item.invdate.Value.ToString("yyyy-MM-dd") && s.amount == item.oamount && s.currency == item.curr).FirstOrDefault();

                if(existInvoice.emplid.Equals(userId))
                  return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistFolder"] + existInvoice.emplid + "," + L["SelectFromMyInvoice"], status = 2 };
                else
                  return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistFolder"] + existInvoice.emplid, status = 2 };
            }*/

            //發票號碼+發票代碼不能已存在
            if (!string.IsNullOrEmpty(item.invno))
            {
                bool isVN = string.Equals(item.region, ERSConsts.InvoiceArea.VN.ToString());
                if (existList.Where(s => s.invcode == item.invcode && s.invno == item.invno && (!isVN || string.Equals(s.sellertaxid, item.salestaxno))).Count() > 0 && item.invtypecode != "INV031") //折讓單(INV031)可以重複發票號碼
                {
                    var existInvoice = existList.Where(s => s.invcode == item.invcode && s.invno == item.invno && (!isVN || string.Equals(s.sellertaxid, item.salestaxno))).FirstOrDefault();
                    if(existInvoice.emplid.Equals(userId))
                      return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistFolder"] + existInvoice.emplid + "," + L["SelectFromMyInvoice"], status = 2 };
                    else
                      return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-ExistFolder"] + existInvoice.emplid, status = 2 };
                }
                if (legacyInvoices.Where(s => s.invno == item.invno).Count() > 0)
                {
                    var existInvoice = legacyInvoices.Where(s =>s.invno == item.invno).FirstOrDefault();                    
                    return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + String.Format(L["UploadInvoice-ExistLegacyFolder"], existInvoice.emplid, existInvoice.rno), status = 2 };
                }
            }
            //若發票類型為"免用統一發票收據"，用統一編號查詢查詢政府營業人資料，若不存在則提示"該統一編號營業人不得開立免用統一發票收據"
            if (item.invtypecode.Equals(ERSConsts.InvoiceTypeEnum.INV020.ToString()))
            {
                List<CorporateRegistration> list = (await _CorporateRegistrationRepository.WithDetailsAsync())
                                                  .Where(x => x.unifiedNo.Contains(item.salestaxno))
                                                  .Where(x => x.usesInvoice.Contains(ERSConsts.Value_N))
                                                  .ToList();

                if (list.Count == 0)
                {
                    return new Result<string> { data = item.flag, message = L["ReceiptExemptedFromUniformInvoice-UseFail"], status = 2 };
                }
            }

            if (item.paytype == ERSConsts.InvoicePayTypeEnum.Requested.ToString())
            {
                return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-Requested"], status = 2 };
            }
            if (item.expcode != null)
            {
                if (item.expcode.Contains("EXP004"))
                {
                    return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-InvoiceInvalid"], status = 2 };
                }
                if (item.expcode.Contains("EXP005") || item.expcode.Contains("EXP021"))
                {
                    return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadFail"] + L["UploadInvoice-RedInvoice"], status = 2 };
                }
            }

            return new Result<string> { data = item.flag, message = L["UploadInvoice-UploadSuccess"] };

        }

        /// <summary>
        /// 根据指定的时区字符串将UTC时间转换为本地时间
        /// </summary>
        /// <param name="utcDateTime">UTC时间</param>
        /// <param name="timeZone">时区，比如8</param>
        /// <returns>本地时间</returns>
        public static DateTime? ConvertToLocalTime(DateTime? utcDateTime, string timeZone)
        {
            if (!utcDateTime.HasValue || string.IsNullOrEmpty(timeZone))
                return utcDateTime;

            try
            {
                return utcDateTime.Value.AddHours(Convert.ToInt32(timeZone));
            }
            catch
            {
                // 如果时区无效或转换失败，返回原始时间
                return utcDateTime;
            }
        }

        public async Task<Result<string>> BatchRecognizeInvoice(string filePath, string invoiceArea, string userId, string token)
        {
            string errorMessage = string.Empty;
            string processedFiles = string.Empty;
            Result<string> result = new Result<string>();
            if (string.IsNullOrWhiteSpace(filePath) || !Directory.Exists(filePath) || string.IsNullOrWhiteSpace(invoiceArea))
            {
                result.status = 2;
                result.message = "目录路径或region无效，请检查配置。";
                return result;
            }

            var files = Directory.GetFiles(filePath, "*", SearchOption.AllDirectories)
                .OrderBy(f => Path.GetFileName(f))
                .ToArray();

            _logger.LogInformation($"Processing files count: {files.Length}");

            _logger.LogInformation($"Processing file names: {string.Join(",", files)}");

            foreach (var file in files)
            {
                try
                {
                    if (!processedFiles.Contains(file))
                    {
                        _logger.LogInformation($"Processing file: {file}");

                        var fileStream = new FileStream(file, FileMode.Open, FileAccess.Read);
                        var memoryStream = new MemoryStream();
                        await fileStream.CopyToAsync(memoryStream);
                        memoryStream.Position = 0;

                        var formFile = new FormFile(memoryStream, 0, memoryStream.Length, "file", Path.GetFileName(file))
                        {
                            Headers = new HeaderDictionary(),
                            ContentType = "application/octet-stream"
                        };

                        var filesCollection = new FormFileCollection { formFile };
                        var formData = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                        {
                            { "invoiceArea", invoiceArea }
                        };

                        var formCollection = new FormCollection(formData, filesCollection);

                        var ocrResult = await RecognizeInvoice(formCollection, userId, token);

                        if (ocrResult.status == 2)
                        {
                            errorMessage += $"[Failed to process file: {file}] {ocrResult.message}\n";
                        }

                        processedFiles += $"{file},";
                    }
                }
                catch (Exception ex)
                {
                    errorMessage += $"[Failed to process file: {file}] {ex.Message}\n";
                }
            }

            if (!string.IsNullOrEmpty(errorMessage))
            {
                result.status = 2;
                result.message = errorMessage;
                _logger.LogInformation($"Processed file error: {errorMessage}");
            }
            else
            {
                result.status = 1;
                result.message = "批量识别完成";
            }

            _logger.LogInformation($"Processed file names: {processedFiles}");
            _logger.LogInformation("Processed files successfully");

            return result;
        }

        /// <summary>
        /// 因為 APP 沒有票夾的概念所以會在儲存票夾時多一段邏輯來進行驗證
        /// WEB : 正常邏輯驗證採用預設GUID 進行驗證那正常回傳
        /// APP : 因每次 送出暫存 都會用儲存票夾儲存的方法，所以多加上一個 ID 檢測若已有資料再票夾中就回傳空
        /// </summary>
        /// <returns>
        ///     List<InvoiceDto>
        /// </returns>
        public async Task<List<InvoiceDto>> ProcessInvoicesAsync(string invoices)
        {
            // 初始化處理後的 GUID 清單
            List<Guid?> processedIds = new List<Guid?>();

            // 1. 從 JSON 抓取所有 id，並嘗試轉換為 GUID
            JsonArray jsonArray = JsonNode.Parse(invoices).AsArray(); // JSON 轉陣列結構

            foreach (var item in jsonArray)
            {
                if (item["id"] != null) // 檢查是否有 id 欄位
                {
                    var idString = item["id"].ToString();

                    if (Guid.TryParse(idString, out var guid))
                    {
                        processedIds.Add(guid); // 成功轉換為 GUID
                    }
                    else
                    {
                        processedIds.Add(Guid.Empty); // 無法轉換，使用 Guid.Empty 表示
                    }
                }
            }

            // 2. 調用資料庫方法，依據 GUID 清單取得相關資料
            var invoicesData = await _BDInvoiceFolderRepository.GetInvInfoListById(processedIds);

            // 3. 如果票夾沒有相關資料，則反序列化原始 JSON 為 DTO List，並將處理後的 GUID 寫回 DTO
            if (!invoicesData.Any())
            {
                // 反序列化原始 JSON 為對應 DTO List
                List<InvoiceDto> invData = System.Text.Json.JsonSerializer.Deserialize<List<InvoiceDto>>(invoices);

                for (int i = 0; i < invData.Count; i++)
                {
                    invData[i].Id = (Guid)processedIds[i]; // 將處理後的 GUID 寫回 DTO
                }

                return invData; // 返回更新後的 DTO List
            }

            // 如果資料庫找到相關資料直接返回空資料
            return new List<InvoiceDto>();
        }

        public async Task<Result<List<InvoiceDto>>> BatchProcessOCR([FromForm] IFormCollection formCollection, string userId, string token)
        {
            Result<List<InvoiceDto>> result = new Result<List<InvoiceDto>>();

            if (formCollection.Files.Count.Equals(0) || string.IsNullOrEmpty(formCollection["invoiceArea"]))
            {
                //上传的文件为空时报错
                result.message = "The parameter cannot be null.";
                result.status = 2;
                return result;
            }

            //根据开票地获取币别
            string invoiceArea = formCollection["invoiceArea"].ToString();

            var files = formCollection.Files.OrderBy(f => f.FileName).ToList();
            foreach (var file in files)
            {

                var filesCollection = new FormFileCollection { file };
                var formData = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                    {
                        { "invoiceArea", invoiceArea }
                    };
                var tempFormCollection = new FormCollection(formData, filesCollection);

                var ocrResult = await RecognizeInvoice(tempFormCollection, userId, token);

                if (ocrResult != null && ocrResult.data != null && ocrResult.data.Count > 0)
                {
                    if (result.data == null)
                    {
                        result.data = new List<InvoiceDto>();
                    }

                    //如果OCR辨识有返回错误信息，就把错误放到对应的InvoiceDto.message，方便前端过滤
                    if (ocrResult.status == 2 && !string.IsNullOrEmpty(ocrResult.message))
                    {
                        ocrResult.data[0].exception = ocrResult.message;

                        //错误信息，拼接到message，方便前端展示
                        result.message += $"[File Name:{file.FileName};Invoice No.:{ocrResult.data[0].invno}]: {ocrResult.message} \n";
                    }

                    result.data.AddRange(ocrResult.data);

                }

            }

            result.total = result.data.Count;
            return result;
        }

        public async Task<Result<List<InvoiceDto>>> BatchAddInvoice([FromForm] IFormCollection formCollection, string userId, string timeZone, string token)
        {
            //前端批量新增全部发票实体都传到后台，后台会过滤掉OCR辨识错误的发票实体
            //为了提高效能，OCR辨识错误的发票实体不需要带上附件一起传到后台
            Result<List<InvoiceDto>> result = new Result<List<InvoiceDto>>();
            if (string.IsNullOrEmpty(formCollection["invoices"]) || string.IsNullOrEmpty(formCollection["invoiceArea"]))
            {
                //上传的文件为空时报错
                result.message = "The parameter cannot be null.";
                result.status = 2;
                return result;
            }
            //根据开票地获取币别
            string invoiceArea = formCollection["invoiceArea"].ToString();
            string invoices = formCollection["invoices"];
            List<InvoiceDto> invData = System.Text.Json.JsonSerializer.Deserialize<List<InvoiceDto>>(invoices);
            
            //去除批量重複號碼發票[S]
            var nonEmptyItems = invData.Where(i => !string.IsNullOrWhiteSpace(i?.invno)).ToList();
            var groups = nonEmptyItems //將invno group by
              .GroupBy(i => i.invno.Trim(), StringComparer.OrdinalIgnoreCase)
              .ToList();            
            var removedItems = groups.Where(g => g.Count() > 1)// 每組重複的只保留第一筆，其餘移除
                                 .SelectMany(g => g.Skip(1))
                                 .ToList();
            var removedInvnos = removedItems
              .Select(i => i.invno.Trim())
              .Distinct(StringComparer.OrdinalIgnoreCase)
              .ToList();
            var removedSet = new HashSet<InvoiceDto>(removedItems);
            invData = invData.Where(i => !removedSet.Contains(i)).ToList();  

            foreach (var invItem in removedSet){//提示重複的發票
              result.message += $"[File Name:{invItem.filename};Invoice No.:{invItem.invno}]: {L["InvnoDuplicate"]} \n";
            }
            //去除批量重複號碼發票[E]

            foreach (var invItem in invData)
            {
                //只新增辨识成功的发票
                if (string.IsNullOrEmpty(invItem.exception))
                {
                    var matchedFile = formCollection.Files.FirstOrDefault(f => f.FileName == invItem.filename);
                    if (matchedFile != null)
                    {
                        invItem.region = invoiceArea;
                        var filesCollection = new FormFileCollection { matchedFile };
                        // 将 invItem 单独序列化为 JSON 字符串并作为 invoices 参数
                        var formData = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>
                    {
                        { "invoices", System.Text.Json.JsonSerializer.Serialize(new List<InvoiceDto> { invItem }) }
                    };
                        var tempFormCollection = new FormCollection(formData, filesCollection);

                        var addResult = await AddInvoices(tempFormCollection, userId, timeZone, token);

                        if (addResult != null)
                        {
                            if (result.data == null)
                            {
                                result.data = new List<InvoiceDto>();
                            }

                            //如果添加发票有返回错误信息，就把错误放到对应的InvoiceDto.message，方便前端过滤
                            if (addResult.status == 2 && !string.IsNullOrEmpty(addResult.message))
                            {
                                invItem.exception = addResult.message;

                                //错误信息，拼接到message，在前端展示
                                result.message += $"[File Name:{invItem.filename};Invoice No.:{invItem.invno}]: {addResult.message} \n";
                            }
                            result.data.Add(invItem);

                        }
                    }
                }
                else
                {
                    //OCR辨识有错，也拼接到message，在前端展示
                    result.message += $"[File Name:{invItem.filename};Invoice No.:{invItem.invno}]: {invItem.exception} \n";
                }

            }

            result.total = invData.Count;
            return result;
        }

        /// <summary>
        /// 设定发票类型，有些发票统一合并到其他类型
        /// </summary>
        public async Task<Result<string>> ResolveInvoiceType(InvoiceDto invoiceDto)
        {
            string originalInvTypeCode = invoiceDto.invtypecode;
            if (invoiceDto.region.Equals(ERSConsts.InvoiceArea.TW.ToString()))
            {
                if (originalInvTypeCode == "INV024" || originalInvTypeCode == "INV023" || originalInvTypeCode == "INV026")
                {   //海關稅單、停車費、快遞費，強制設定為其他收據
                    invoiceDto.invtypecode = "INV034";
                }
            }
            if (invoiceDto.region.Equals(ERSConsts.InvoiceArea.CN.ToString()))
            {
                if (!string.IsNullOrEmpty(invoiceDto.invoicetitle) && invoiceDto.invoicetitle.Contains("通行费"))
                {   //CN高速公路通行费发票，强制设置数电发票(通行费发票)
                    invoiceDto.invtypecode = "INV051";
                }
            }

            if (!originalInvTypeCode.Equals(invoiceDto.invtypecode))
            {
                BDInvoiceType bdInvoiceType = (await _IBDInvoiceTypeRepository.WithDetailsAsync()).FirstOrDefault(w => w.InvTypeCode == invoiceDto.invtypecode);
                if (bdInvoiceType != null)
                {
                    invoiceDto.invtypename = bdInvoiceType.InvType;
                    invoiceDto.invoicecategory = bdInvoiceType.Category;
                    invoiceDto.salestaxno = bdInvoiceType.SellerTaxId;
                }
            }
            return new Result<string>
            {
                status = 1,
                data = null
            };
        }

    }
}

