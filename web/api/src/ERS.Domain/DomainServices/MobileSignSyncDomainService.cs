using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using ERS.Domain.IDomainServices;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.MobileSign;
using ERS.DTO.UberFare;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Minio;
using ERS.Model;
using ERS.Model.MobileSign;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Minio.Exceptions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Localization;
using Volo.Abp.Uow;

namespace ERS.DomainServices
{
    public class MobileSignSyncDomainService : CommonDomainService, IMobileSignSyncDomainService
    {
        private IMailDomainService _MailDomainService;
        private IApplicationDomainService _applicationDomainService;
        private IBDFormRepository _bdformRepository;
        private IConfiguration _configuration;
        private IHttpClientFactory _HttpClient;
        private ISendMobileLogRepository _sendMobileLogRepository;
        private ISendMobileFileLogRepository _sendMobileFileLogRepository;
        private IAppConfigRepository _appConfigRepository;
        private IMinioRepository _minioRepository;
        private IApprovalFlowRepository _approvalFlowRepository;
        private IApprovalFlowDomainService _approvalFlowDomainService;
        private IEmployeeInfoRepository _employeeInfoRepository;
        private IBDCompanyCategoryRepository _bDCompanyCategoryRepository;
        private IUberTransactionalDomainService _uberTransactionalDomainService;
        private IBDContactWindowRepository _bDContactWindowRepository;
        private IBDBuslineRepository _bDBuslineRepository;
        private ILogger<MobileSignSyncDomainService> _logger;
        private Common.EmailHelper _EmailHelper;
        private IMinioDomainService _MinioDomainService;
        private IUnitOfWorkManager _unitOfWorkManager;
        private IMcpFormStatusRepository _mcpFormStatusRepository;
        public MobileSignSyncDomainService(
            IMailDomainService mailDomainService,
            IAppConfigRepository appConfigRepository,
            ISendMobileLogRepository sendMobileLogRepository,
            ISendMobileFileLogRepository sendMobileFileLogRepository,
            IHttpClientFactory HttpClient,
            IConfiguration configuration,
            IBDFormRepository bdformRepository,
            IApplicationDomainService applicationDomainService,
            IApprovalFlowRepository approvalFlowRepository,
            IApprovalFlowDomainService approvalFlowDomainService,
            IMinioRepository minioRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IBDCompanyCategoryRepository bDCompanyCategoryRepository,
            IUberTransactionalDomainService uberTransactionalDomainService,
            IBDContactWindowRepository bDContactWindowRepository,
            IBDBuslineRepository bDBuslineRepository,
            ILogger<MobileSignSyncDomainService> logger,
            Common.EmailHelper emailHelper,
            IMinioDomainService minioDomainService,
            IUnitOfWorkManager unitOfWorkManager,
            IMcpFormStatusRepository mcpFormStatusRepository
            )
        {
            _MailDomainService = mailDomainService;
            _sendMobileLogRepository = sendMobileLogRepository;
            _sendMobileFileLogRepository = sendMobileFileLogRepository;
            _HttpClient = HttpClient;
            _applicationDomainService = applicationDomainService;
            _bdformRepository = bdformRepository;
            _configuration = configuration;
            _appConfigRepository = appConfigRepository;
            _minioRepository = minioRepository;
            _approvalFlowRepository = approvalFlowRepository;
            _approvalFlowDomainService = approvalFlowDomainService;
            _employeeInfoRepository = employeeInfoRepository;
            _bDCompanyCategoryRepository = bDCompanyCategoryRepository;
            _uberTransactionalDomainService = uberTransactionalDomainService;
            _bDContactWindowRepository = bDContactWindowRepository;
            _bDBuslineRepository = bDBuslineRepository;
            _logger = logger;
            _EmailHelper = emailHelper;
            _MinioDomainService = minioDomainService;
            _unitOfWorkManager = unitOfWorkManager;
            _mcpFormStatusRepository = mcpFormStatusRepository;
        }
        /// <summary>
        /// 預設Wiwi
        /// </summary>
        //string ErrorMailTo = "ERS_Helpdesk.WHQ.Wistron@wistron.com";
        string ErrorMailTo = "wiwi_wei@wistron.com";
        string ErrorMailcc = "";
        /// <summary>
        /// 語系切換(對應語系黨名稱)
        /// </summary>
        public static class LangHelper
        {
            public static IDisposable UseCulture(string Lg)
            {
                string lang;
                switch (Lg)
                {
                    case "CN":
                        lang = "zh-CN";
                        break;
                    case "EN":
                        lang = "en";
                        break;
                    case "TW":
                        lang = "zh-TW";
                        break;
                    case "VN":
                        lang = "vi-VN";
                        break;
                    case "MX":
                        lang = "es-MX";
                        break;
                    default:
                        lang = "en";
                        break;
                }

                // 例如 lang = "zh-TW"、"en"
                var culture = new CultureInfo(lang);
                return CultureHelper.Use(culture);
            }
        }
        /// <summary>
        /// MCP抽單後拋送
        /// </summary>
        [UnitOfWork(isTransactional: false)]
        public async Task MobileSignDataSync()
        {
            string token = await GetTokenAsync();
            // 取目前狀態
            List<ApprovalFlow> approvalFlows = await (await _approvalFlowRepository.WithDetailsAsync())
                .AsNoTracking()
                .ToListAsync();
            // 不是待簽核 的資料
            List<ApprovalFlow> withoutPendingFlows = approvalFlows
                .Where(f => f.status != ERSConsts.FormStatus.PendingApproval.ToValue())
                .ToList();
            // 是待簽核 的資料
            List<ApprovalFlow> pendingFlows = approvalFlows
                .Where(f => f.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                .ToList();

            // 取 Log 記錄狀態為未抽送的單据
            IList<SendMobileLog> sendMobileLogs = await _sendMobileLogRepository.GetDataByRecallStatus("N");

            // 將 MCP 的拋單记录与目前流程比對
            IList<SendMobileLog> matchedLogs = sendMobileLogs.Where(log =>
                withoutPendingFlows.Any(flow =>
                    log.flow_id == flow.Id
                )
            ).ToList();

            if (matchedLogs.Count > 0)
            {
                // 先取所有需要抽單的 rno
                List<string> affectedRnos = matchedLogs.Select(x => x.rno).Distinct().ToList();
                // 再取出這些 rno 底下所有未抽回的 MCP 抛送记录进行抽单
                IList<SendMobileLog> recallLogs = sendMobileLogs
                    .Where(x => affectedRnos.Contains(x.rno) && !string.IsNullOrWhiteSpace(x.messageid))
                    .ToList();
                // 讓同一步骤多个签核人都能抽单，等下次再拋單，避免流程状态未更新
                if (recallLogs.Count > 0)
                {
                    await RecalllFormAll(recallLogs, token);
                }
            }

            // 排除同一單號、同一簽核人已有未抽回記錄的待簽流程
            HashSet<string> pendingSendKeys = sendMobileLogs
                .Where(log => log.recallstatus == "N" && !string.IsNullOrWhiteSpace(log.emplid))
                .Select(log => BuildRnoUserKey(log.rno, log.emplid.Trim()))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            List<ApprovalFlow> matchedPendingFlows = pendingFlows
                .Where(flow => SplitEmplIds(flow.aassignedemplid)
                    .Any(emplid => !pendingSendKeys.Contains(BuildRnoUserKey(flow.rno, emplid))))
                .ToList();

            // 特別移除入帳簽核,會計初審1.2流程
            matchedPendingFlows = matchedPendingFlows
                .Where(flow =>
                    (
                    flow.stepname != ERSConsts.FinanceSignType.Finance1.ToValue() &&
                    flow.stepname != ERSConsts.FinanceSignType.Finance2.ToValue() &&
                    flow.stepname != ERSConsts.FinanceSignType.PostReview.ToValue() &&
                    flow.stepname != ERSConsts.FinanceSignType.ReverseReview.ToValue() &&
                    flow.stepname != ERSConsts.FinanceSignType.ApplicantSupplement.ToValue() &&
                    flow.stepname != ERSConsts.FinanceSignType.Finance1Confirm.ToValue() &&
                    flow.stepname != ERSConsts.FinanceSignType.Way2ReturnFinance1.ToValue()
                    )
                )
                .ToList();
            // 避免同個 rno 拋送因同個流程有多筆簽核人員造成重複拋送
            List<string> rnoList = matchedPendingFlows.Select(f => f.rno).Distinct().ToList();
            // 目前流程為"待审批"但 MCP 沒有拋單進行拋單
            if (matchedPendingFlows.Count > 0)
            {
                // 抛送手机签核
                foreach (var rno in rnoList)
                {
                    if (true)
                    {
                        Result<string> result = await SendMobileSignXMLData(rno, token);
                        if (result.status == -1)
                        {
                            _logger.LogError($"MCP:抛送手机端失败。单号: {rno}, 错误信息: {result.message}");
                        }
                    }
                }
            }
            else
            {
                _logger.LogInformation("MCP:没有需要抛送手机端的单据。");
            }

        }

        /// <summary>
        /// Minio 連線測試：查詢 PendingApproval 單據，依 cdate 排序取最新資料，逐筆嘗試 Minio 連線。平常僅在發生錯誤時寫入 Information/Error，避免大量 Log 覆蓋其他 Job。
        /// </summary>
        [UnitOfWork(isTransactional: false)]
        public async Task<MinioConnectionTestResultDto> MinioConnectionTestJob()
        {
            const int maxRnoCount = 50; // 最多測試筆數，避免執行過久
            DateTime jobStart = DateTime.Now;
            var resultDto = new MinioConnectionTestResultDto();
            _logger.LogError("MinioConnectionTestJob: Start");

            try
            {
                // 查詢 status 為 PendingApproval 的單據，依 cdate 排序取最新
                List<ApprovalFlow> pendingFlows = await (await _approvalFlowRepository.WithDetailsAsync())
                    .AsNoTracking()
                    .Where(f => f.status == ERSConsts.FormStatus.PendingApproval.ToValue())
                    .OrderByDescending(f => f.cdate)
                    .Take(maxRnoCount * 2) // 先取多一點再 distinct rno
                    .ToListAsync();

                List<string> rnoList = pendingFlows
                    .Select(f => f.rno)
                    .Distinct()
                    .Take(maxRnoCount)
                    .ToList();

                resultDto.TotalRnoCount = rnoList.Count;

                if (rnoList.Count == 0)
                {
                    return resultDto;
                }

                foreach (string rno in rnoList)
                {
                    DateTime callStart = DateTime.Now;
                    string area = null;
                    string pathUsed = null;

                    try
                    {
                        Result<ApplicationDto> result = await _applicationDomainService.QueryApplications(rno);
                        if (result?.data == null)
                        {
                            resultDto.SkippedCount++;
                            continue;
                        }

                        CashHeadDto head = result.data.head;
                        if (string.IsNullOrEmpty(head?.cuser))
                        {
                            resultDto.SkippedCount++;
                            continue;
                        }

                        area = await _MinioDomainService.GetMinioArea(head.cuser);
                        pathUsed = GetFirstFilePathFromApplication(result.data);

                        if (string.IsNullOrEmpty(pathUsed))
                        {
                            resultDto.SkippedCount++;
                            continue;
                        }

                        resultDto.TestedWithPathCount++;
                        // 先嘗試正規化 path（Invoices// → Invoices/）；若 Not found 且原始 path 含 //，再以原始 path 重試一次（MinIO 可能以雙斜線儲存）
                        string pathToRequest = NormalizeMinioPath(pathUsed);
                        MemoryStream ms = null;
                        try
                        {
                            ms = await _minioRepository.GetObjectAsync(pathToRequest, area);
                        }
                        catch (ObjectNotFoundException) when (pathUsed != null && pathUsed.IndexOf("//", StringComparison.Ordinal) >= 0)
                        {
                            ms = await _minioRepository.GetObjectAsync(pathUsed, area);
                        }
                        using (ms)
                        {
                            _ = ms.Length;
                            resultDto.SuccessCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        DateTime callEnd = DateTime.Now;
                        double elapsed = (callEnd - callStart).TotalSeconds;
                        resultDto.FailCount++;
                        resultDto.Errors.Add(new MinioConnectionTestErrorItemDto
                        {
                            Rno = rno,
                            Path = pathUsed ?? "(無)",
                            Area = area ?? "(無)",
                            ExceptionType = ex.GetType().Name,
                            Message = ex.Message,
                            StackTrace = ex.StackTrace,
                            StartTime = callStart,
                            EndTime = callEnd,
                            ElapsedSeconds = elapsed
                        });
                        // 發生錯誤時寫入完整 Log，便於 debug
                        _logger.LogError(ex,
                            "[MinioConnectionTest] 失敗 rno={Rno} path={Path} area={Area} 連線開始時間={Start:yyyy-MM-dd HH:mm:ss.fff} 連線結束時間={End:yyyy-MM-dd HH:mm:ss.fff} 耗時={Elapsed:F2}秒 錯誤類型={ExType} 訊息={Message}",
                            rno, pathUsed ?? "(無)", area ?? "(無)", callStart, callEnd, elapsed, ex.GetType().Name, ex.Message);
                    }
                }

                resultDto.TotalElapsedSeconds = (DateTime.Now - jobStart).TotalSeconds;

                // 僅在有失敗或外層需記錄時寫 Information，避免每天測試產生大量 Log
                if (resultDto.FailCount > 0)
                {
                    _logger.LogInformation(
                        "[MinioConnectionTest] 完成 待測={Total} 實際測試={Tested} 成功={Success} 失敗={Fail} 略過={Skipped} 耗時={Elapsed:F2}秒",
                        resultDto.TotalRnoCount, resultDto.TestedWithPathCount, resultDto.SuccessCount, resultDto.FailCount, resultDto.SkippedCount, resultDto.TotalElapsedSeconds);
                }
            }
            catch (Exception ex)
            {
                resultDto.TotalElapsedSeconds = (DateTime.Now - jobStart).TotalSeconds;
                _logger.LogError(ex,
                    "[MinioConnectionTest] Job 外層異常 開始時間={Start:yyyy-MM-dd HH:mm:ss.fff} 結束時間={End:yyyy-MM-dd HH:mm:ss.fff} 錯誤類型={ExType} 訊息={Message} StackTrace={StackTrace}",
                    jobStart, DateTime.Now, ex.GetType().Name, ex.Message, ex.StackTrace);
            }

            return resultDto;
        }

        /// <summary>
        /// 正規化 Minio object 路徑：將連續多個 '/' 合併為單一 '/'（例如 Invoices//file → Invoices/file），僅供 MinioConnectionTestJob 使用。
        /// </summary>
        private static string NormalizeMinioPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;
            return Regex.Replace(path.Trim(), "/+", "/");
        }

        /// <summary>
        /// 從 ApplicationDto 取得第一個可用於 Minio 的 file path（與 SendMobileSignXMLData 相同來源）。
        /// </summary>
        private static string GetFirstFilePathFromApplication(ApplicationDto applicationDto)
        {
            if (applicationDto?.file != null)
            {
                var first = applicationDto.file.FirstOrDefault(f => !string.IsNullOrEmpty(f?.path));
                if (first != null) return first.path;
            }
            if (applicationDto?.detail != null)
            {
                foreach (var detail in applicationDto.detail)
                {
                    if (detail?.fileList != null)
                    {
                        var first = detail.fileList.FirstOrDefault(f => !string.IsNullOrEmpty(f?.path));
                        if (first != null) return first.path;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// 抽單
        /// </summary>
        public async Task<Result<string>> RecalllForm(string rno)
        {
            IList<SendMobileLog> matchedLogs = await _sendMobileLogRepository.GetDataByRecallStatusAndRno("N", rno);
            return await RecalllFormAll(matchedLogs ?? new List<SendMobileLog>());
        }

        public async Task<Result<string>> RecalllFormAll()
        {
            IList<SendMobileLog> matchedLogs = await _sendMobileLogRepository.GetDataByRecallStatus("N");
            return await RecalllFormAll(matchedLogs ?? new List<SendMobileLog>());
        }

        [UnitOfWork(isTransactional: false)]
        public async Task<Result<string>> RecalllFormAll(IList<SendMobileLog> matchedLogs)
        {
            string token = matchedLogs.Any(log => !string.IsNullOrEmpty(log.messageid))
                ? await GetTokenAsync()
                : null;
            return await RecalllFormAll(matchedLogs, token);
        }

        private async Task<Result<string>> RecalllFormAll(IList<SendMobileLog> matchedLogs, string token)
        {
            //抽回所有此单据没抽回的单据
            DTO.Result<string> result = new();
            // 若有流程不是在待簽核而 MCP 有抛送单据記錄，则进行抽单
            if (matchedLogs.Count > 0)
            {
                foreach (var sendMobileLog in matchedLogs)
                {
                    if (!string.IsNullOrEmpty(sendMobileLog.messageid))
                    {
                        try
                        {
                            MobileCancelFormRequset mobileCancelFormRequset = new MobileCancelFormRequset
                            {
                                serviceID = _configuration.GetSection("MCP:ServiceID").Value,
                                messageID = sendMobileLog.messageid
                            };
                            string datas = JsonConvert.SerializeObject(mobileCancelFormRequset);
                            _logger.LogError($"MCP:抽单参数 {datas.ToString()}");
                            HttpClient httpClient = _HttpClient.CreateClient();
                            var subscriptionKey = _configuration["MCP:Ocp-Apim-Subscription-Key"];
                            if (string.IsNullOrWhiteSpace(subscriptionKey))
                            {
                                throw new InvalidOperationException("MCP APIM subscription key is not configured.");
                            }
                            httpClient.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(token);
                            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", subscriptionKey);
                            MobileCancelFormRespose response = await httpClient.PostHelperAsync<MobileCancelFormRespose>(_configuration.GetSection("MCP:SendMobileUrl").Value + "CancelApprovalForm", datas);
                            _logger.LogError($"MCP:抽单返回 单号: {sendMobileLog.rno},Log訊息: {sendMobileLog.messageid} 回應: {response}");
                            if (response.rtnCode == 1)//抽单成功
                            {
                                sendMobileLog.recallcode = response.rtnCode.ToString();
                                sendMobileLog.recallmessage = response.rtnMsg;
                                sendMobileLog.recallstatus = "Y";
                                result.message = "抽单成功";
                            }
                            else
                            {
                                result.status = -1;
                                result.message = "抽单失败";
                            }
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(e, result.ToString());
                            _EmailHelper.SendEmail($"ERS2.0 MCP: {sendMobileLog.rno} 抽单失败", ErrorMailTo, ErrorMailcc, $"error:{e}");
                        }
                    }
                }
                ;
                await _sendMobileLogRepository.UpdateManyAsync(matchedLogs);
            }
            return result;
        }
        /// <summary>
        /// 抛送手机签核
        /// </summary>
        [UnitOfWork(isTransactional: false)]
        public async Task<Result<string>> SendMobileSignXMLData(string rno)
        {
            return await SendMobileSignXMLData(rno, null);
        }

        private async Task<Result<string>> SendMobileSignXMLData(string rno, string token)
        {
            // 檢查 MCP 抛送手机端开关是否开启
            Result<string> res = new();
            AppConfig sendMobileSignSwitch = await _appConfigRepository.GetValue("sendMobileSignSwitch");
            if (sendMobileSignSwitch.value != "open")
            {
                res.status = -1;
                res.message = "MCP:抛送手机端开关关闭！";
                _logger.LogError($"MCP:抛送手机端开关关闭。 单号: {rno}");
                return res;
            }
            try
            {
                //获取表单信息
                Result<ApplicationDto> result = await _applicationDomainService.QueryApplications(rno);
                if (result.data == null)
                {
                    res.status = -1;
                    res.message = "MCP:获取表单信息失败！";
                    _logger.LogError($"MCP:获取表单信息失败。 单号: {rno}");
                    return res;
                }
                ApplicationDto applicationDto = result.data;
                CashHeadDto head = applicationDto.head;
                // 取收信人
                IList<string> mailTo = await _appConfigRepository.GetReplaceMailBySite(head.company);
                // appsetting沒有改取bd_contact_window對應公司人員
                if (mailTo == null || mailTo.Count == 0)
                {
                    mailTo = await _bDContactWindowRepository.QueryEmailByCompany(head.company);
                }
                ErrorMailcc = string.Join(";", mailTo);
                // 查表類型
                List<BDForm> allBdForms = (await _bdformRepository.WithDetailsAsync()).ToList();
                // 取排除"附款清單"的表單類型
                var formCodeList = allBdForms
                            .Where(f => f.FormCode != "CASH_P")
                            .Select(f => f.FormCode)
                            .ToList();

                // 是否是正確類型表單
                if (!formCodeList.Contains(head.formcode))
                {
                    return res;
                }
                // 檔案資訊
                List<CashFileDto> fileList = applicationDto.file;
                List<InvoiceDto> invList = applicationDto.invList;
                List<CashDetailDto> detailList = applicationDto.detail;
                //文件列表
                List<SendMobileFileLog> sendMobileFileLogs = new List<SendMobileFileLog>();
                sendMobileFileLogs = await (await _sendMobileFileLogRepository.WithDetailsAsync())
                                    .Where(s => s.rno == rno)
                                    .AsNoTracking()
                                    .ToListAsync();
                List<MobileSignFile> mobileSignFiles = new List<MobileSignFile>();
                string area = await _MinioDomainService.GetMinioArea(head.cuser, head.company);
                List<SignFile> signFileList = await GetSignFileListAsync(fileList, invList, detailList, area);
                if (sendMobileFileLogs.Count > 0)//有抛送附件的记录
                {
                    sendMobileFileLogs.ForEach(sendMobileFileLog =>
                    {
                        MobileSignFile mobileSignFile = new MobileSignFile()
                        {
                            fileName = sendMobileFileLog.filename,
                            fileSize = sendMobileFileLog.filesize,
                        };
                        mobileSignFiles.Add(mobileSignFile);
                    });
                }
                else
                {
                    if (signFileList.Count > 0)
                    {
                        signFileList.ForEach(file =>
                        {
                            MobileSignFile mobileSignFile = new MobileSignFile()
                            {
                                fileName = file.fileName,
                                fileSize = file.fileSize,
                            };
                            mobileSignFiles.Add(mobileSignFile);
                        });
                    }
                }
                //查询已经抛到mcp的附件，拿掉已抛的，避免重复抛
                MobileAttInfoRequest mobileAttInfoRequest = new MobileAttInfoRequest
                {
                    serviceID = _configuration.GetSection("MCP:ServiceID").Value,
                    authCode = _configuration.GetSection("MCP:AuthCode").Value,
                    formID = rno
                };
                using HttpClient httpClient = _HttpClient.CreateClient();
                var subscriptionKey = _configuration["MCP:Ocp-Apim-Subscription-Key"];
                if (string.IsNullOrWhiteSpace(subscriptionKey))
                {
                    throw new InvalidOperationException("MCP APIM subscription key is not configured.");
                }
                httpClient.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(token ?? await GetTokenAsync());
                httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", subscriptionKey);
                string datas = JsonConvert.SerializeObject(mobileAttInfoRequest);
                MobileAttInfoRespose responseAttInfo = await httpClient.PostHelperAsync<MobileAttInfoRespose>(_configuration.GetSection("MCP:SendMobileUrl").Value + "AttInfo", datas);
                if (responseAttInfo == null)
                {
                    throw new HttpRequestException("MCP AttInfo returned an unsuccessful HTTP response.");
                }
                //获取附件
                if (responseAttInfo.rtnCode == 1)
                {
                    List<MobileFile> files = responseAttInfo.data;
                    // 移除signFileList中fileName与files相等的数据
                    signFileList.RemoveAll(signFile => files.Any(file => file.fileName == signFile.fileName));
                }
                // 目前待簽核流程（決定拋送對象）
                Result<List<ApprovalFlowDto>> signProcess = await _approvalFlowDomainService.GetCurrentApprovalFlow(rno, false);
                // 完整簽核流程
                Result<List<ApprovalFlowDto>> signFlowListForXml = await _approvalFlowDomainService.GetCurrentApprovalFlowList(rno, false);
                Result<List<ApprovalFlowDto>> signListForMcpXml = signFlowListForXml;
                if (signListForMcpXml?.status != 1 || signListForMcpXml.data == null || !signListForMcpXml.data.Any())
                {
                    signListForMcpXml = signProcess;
                }
                // 若無待簽核流程，避免 NullReferenceException
                if (signProcess?.data == null || !signProcess.data.Any())
                {
                    res.status = -1;
                    res.message = signProcess?.message ?? "MCP:目前無待簽核流程，無法拋送。";
                    _logger.LogWarning($"MCP:單號 {rno} 無待簽核流程，略過拋送。message={signProcess?.message}");
                    return res;
                }
                // 拋單所需xml
                string xml;
                HashSet<string> sentApproverEmplIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                IList<SendMobileLog> existingSendLogs = await _sendMobileLogRepository.GetDataByRecallStatusAndRno("N", rno);
                foreach (SendMobileLog log in existingSendLogs)
                {
                    if (!string.IsNullOrWhiteSpace(log.emplid))
                    {
                        sentApproverEmplIds.Add(log.emplid.Trim());
                    }
                }
                // 可能同時多個流程在簽核
                foreach (var sign in signProcess.data)
                {
                    // 取簽核人員 (可能會有多人)
                    var assignedNames = (sign.assignedname ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries);
                    var assignedDeptIds = (sign.assigneddeptid ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries);
                    var assignedEmplIds = (sign.aassignedemplid ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries);
                    // 以最小長度為主，避免欄位數不一致造成錯位
                    int count = new[] { assignedNames.Length, assignedDeptIds.Length, assignedEmplIds.Length }.Min();
                    // 一個簽核人員送一張單
                    for (int R = 0; R < count; R++)
                    {
                        string approverEmplId = assignedEmplIds[R].Trim();
                        if (!string.IsNullOrWhiteSpace(approverEmplId) && !sentApproverEmplIds.Add(approverEmplId))
                        {
                            continue;
                        }
                        sign.assignedname = assignedNames[R];
                        sign.approverdeptid = assignedDeptIds[R];
                        sign.aassignedemplid = approverEmplId;
                        // 查簽收人所在公司
                        EmployeeInfo ApproverInfo = await _employeeInfoRepository.QueryByEmplid(sign.aassignedemplid);
                        string LgFlag = "";
                        if (ApproverInfo != null)
                        {
                            // 查詢所屬 語系 LgFlag
                            LgFlag = await (await _bDCompanyCategoryRepository.WithDetailsAsync())
                                .Where(c => c.CompanyCategory == ApproverInfo.sal_location)
                                .Select(c => c.Area)
                                .FirstOrDefaultAsync();
                        }

                        // 表單名稱
                        string name = GetFormName(allBdForms, head.formcode, LgFlag);
                        // 生成xml
                        using (LangHelper.UseCulture(LgFlag))
                        {
                            xml = await GenerateXMLData(applicationDto, signListForMcpXml, sign, name, mobileSignFiles, head.apid, L);
                        }
                        // 呼叫抛单 mcp api
                        MobileSendReturn mobileSendReturn = await httpClient.PostHelperAsyncForMcp<MobileSendReturn>(_configuration.GetSection("MCP:SendMobileUrl").Value + "InsertApprovalForm", xml);
                        if (mobileSendReturn == null)
                        {
                            throw new HttpRequestException("MCP InsertApprovalForm returned an unsuccessful HTTP response.");
                        }
                        //抛送手机端成功(保存抛送记录)
                        if (mobileSendReturn.rtnCode == 1)
                        {
                            res.message = "MCP:抛送请求成功！";
                            SendMobileLog sendMobileLog = new SendMobileLog
                            {
                                rno = rno,
                                formcode = head.formcode,
                                seq = sign.step,
                                step = sign.stepname,
                                flow_id = sign.Id,
                                emplid = sign.aassignedemplid,
                                name = sign.assignedname,
                                deptid = sign.approverdeptid,
                                signstatus = ERSConsts.FormStatus.PendingApproval.ToValue(),
                                messageid = mobileSendReturn.data,
                                sendreturncode = mobileSendReturn.rtnCode.ToString(),
                                sendreturnmessage = mobileSendReturn.rtnMsg,
                                sendstatus = "Y",
                                recallstatus = "N",
                                company = head.company,
                                cdate = DateTime.Now,
                                cuser = "System",
                                isdeleted = false
                            };
                            // 拋送成功馬上保存避免錯誤導致未紀錄
                            await _sendMobileLogRepository.InsertAsync(sendMobileLog, true);

                            // 拋送檔案
                            if (signFileList.Count > 0 && sendMobileFileLogs.Count <= 0)
                            {
                                for (int i = 0; i < signFileList.Count; i++)
                                {
                                    try
                                    {
                                        if (long.TryParse(signFileList[i]?.fileSize?.ToString().Replace("KB", "").Trim(), out long filesize))
                                        {
                                            if (filesize > 10240)//大于10M不抛
                                            {
                                                SendMobileFileLog sendMobileFileLog = new SendMobileFileLog
                                                {
                                                    rno = rno,
                                                    messageid = mobileSendReturn.data,
                                                    fileId = "",
                                                    filename = signFileList[i].fileName,
                                                    filesize = signFileList[i].fileSize,
                                                    company = head.company,
                                                    cdate = DateTime.Now,
                                                    cuser = "System",
                                                    isdeleted = false
                                                };
                                                await _sendMobileFileLogRepository.InsertAsync(sendMobileFileLog, true);
                                            }
                                            else
                                            {
                                                MobileSignFileRespose response2 = await httpClient.PostHelperNoTokenAsync<MobileSignFileRespose>(_configuration.GetSection("MCP:SendMobileUrl").Value + "AddApprovalFile", mobileSendReturn.data, signFileList[i].filestring, signFileList[i].fileName);
                                                if (response2.rtnCode == 1)//抛送成功
                                                {
                                                    SendMobileFileLog sendMobileFileLog = new SendMobileFileLog
                                                    {
                                                        rno = rno,
                                                        messageid = response2.data.messageId,
                                                        fileId = response2.data.fileId,
                                                        filename = response2.data.fileName,
                                                        filesize = signFileList[i].fileSize,
                                                        company = head.company,
                                                        cdate = DateTime.Now,
                                                        cuser = "System",
                                                        isdeleted = false
                                                    };
                                                    await _sendMobileFileLogRepository.InsertAsync(sendMobileFileLog, true);
                                                }
                                                else
                                                {
                                                    res.status = -1;
                                                    res.message = $"ERS2.0 MCP:抛送附件请求失败: rno: {rno}; rtnCode: {response2.rtnCode}; rtnMsg: {response2.rtnMsg} 錯誤訊息: ";
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        ErrorMailcc = "";
                                        _logger.LogError(e, res.ToString());
                                        _EmailHelper.SendEmail($"ERS2.0 MCP: {sendMobileLog.rno} 抛送附件请求失败：", ErrorMailTo, ErrorMailcc, res.ToString() + e.ToString());
                                    }
                                }
                            }
                        }
                        else
                        {
                            res.status = -1;
                            ErrorMailcc = "";
                            res.message = $"ERS2.0 MCP:抛送请求失败： rno: {rno}; rtnCode: {mobileSendReturn.rtnCode}; rtnMsg: {mobileSendReturn.rtnMsg} 錯誤訊息: ";
                            _EmailHelper.SendEmail($"ERS2.0 MCP: {rno} 抛送请求失败：", ErrorMailTo, ErrorMailcc, mobileSendReturn.rtnMsg);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                res.status = -1;
                res.message = res.message + e.ToString();
                _logger.LogError(e, $"MCP:拋送請求失敗。單號: {rno}");
                ErrorMailcc = "";
                _EmailHelper.SendEmail($"ERS2.0 MCP: {rno} 抛送请求失败", ErrorMailTo, ErrorMailcc, res.message);
            }
            return res;
        }

        /// <summary>
        /// MCP 對賬
        /// </summary>
        [UnitOfWork(isTransactional: false)]
        public async Task MobileReconciliation()
        {
            // 檢查 MCP 對賬需要查詢最新狀態的messageid

            string minMessageId = await _mcpFormStatusRepository.GetMinMessageId();
            if (string.IsNullOrEmpty(minMessageId))
            {
                minMessageId = "0";
            }
            MobileReconciliationRequset mobileReconciliationRequset = new MobileReconciliationRequset
            {
                serviceId = _configuration.GetSection("MCP:ServiceID").Value,
                authCode = _configuration.GetSection("MCP:AuthCode").Value,
                startMessageId = minMessageId,
                endMessageId = null
            };
            string datas = JsonConvert.SerializeObject(mobileReconciliationRequset);
            _logger.LogError($"MCP:對賬参数 {datas.ToString()}");
            string token = await GetTokenAsync();
            HttpClient httpClient = _HttpClient.CreateClient();
            var subscriptionKey = _configuration["MCP:Ocp-Apim-Subscription-Key"];
            if (string.IsNullOrWhiteSpace(subscriptionKey))
            {
                throw new InvalidOperationException("MCP APIM subscription key is not configured.");
            }
            httpClient.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(token);
            httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", subscriptionKey);
            MobileReconciliationRespose response = await httpClient.PostHelperAsync<MobileReconciliationRespose>(_configuration.GetSection("MCP:SendMobileUrl").Value + "FormStatus", datas);
            _logger.LogError($"MCP:對賬 回應: {response}");
            if (response.rtnCode == 1)//對賬返回成功
            {
                List<MobileReconciliationRow> rows = response.data?.BuildRows() ?? new List<MobileReconciliationRow>();
                _logger.LogInformation(
                    "MCP:對賬成功 queryDate={QueryDate} total={Total} rows={Rows}",
                    response.data?.queryDate,
                    response.data?.total,
                    rows.Count);
                if (rows.Count > 0)
                {
                    List<McpFormStatus> insertMcpFormStatuses = new List<McpFormStatus>();
                    List<McpFormStatus> updateMcpFormStatuses = new List<McpFormStatus>();
                    //已有記錄的
                    List<McpFormStatus> mcpFormStatuses = await _mcpFormStatusRepository.GetMcpFormStatusesByMessageIdsAsync(rows.Select(r => r.messageid).ToList());
                    foreach (var row in rows)
                    {

                        McpFormStatus mcpFormStatus = mcpFormStatuses.Where(w => w.messageid.Equals(row.messageid)).FirstOrDefault();
                        if (mcpFormStatus != null)
                        {
                            if (mcpFormStatus.status != row.status || mcpFormStatus.result != row.result)
                            {
                                mcpFormStatus.userid = row.userid;
                                mcpFormStatus.status = row.status;
                                mcpFormStatus.result = row.result;
                                mcpFormStatus.mdate = DateTime.Now;
                                updateMcpFormStatuses.Add(mcpFormStatus);
                            }
                        }
                        else
                        {
                            insertMcpFormStatuses.Add(new McpFormStatus
                            {
                                messageid = row.messageid,
                                formid = row.formid,
                                userid = row.userid,
                                status = row.status,
                                result = row.result,
                                cdate = DateTime.Now,
                                cuser = "System",
                                isdeleted = false
                            });
                        }
                    }
                    if (updateMcpFormStatuses.Count > 0)
                    {
                        await _mcpFormStatusRepository.UpdateManyAsync(updateMcpFormStatuses);
                    }
                    if (insertMcpFormStatuses.Count > 0)
                    {
                        await _mcpFormStatusRepository.InsertManyAsync(insertMcpFormStatuses);
                    }
                    _logger.LogInformation("MCP:對賬 存儲成功 Update: {UpdateCount} Insert: {InsertCount}",
                           updateMcpFormStatuses.Count,
                           insertMcpFormStatuses.Count);
                }
                // 2) 對賬規則（新增）
                await ReconcilePic1Async(rows, token);
            }
        }

        /// <summary>
        /// 取得對賬資料後  抽單/補拋
        /// </summary>
        private async Task ReconcilePic1Async(List<MobileReconciliationRow> rows, string token)
        {
            // 取得 ERS 待簽核
            //不需要拋單的步驟
            List<string> notSendStepname = new List<string> {
                    ERSConsts.FinanceSignType.Finance1.ToValue(),
                    ERSConsts.FinanceSignType.Finance2.ToValue(),
                    ERSConsts.FinanceSignType.PostReview.ToValue(),
                    ERSConsts.FinanceSignType.ReverseReview.ToValue(),
                    ERSConsts.FinanceSignType.ApplicantSupplement.ToValue(),
                    ERSConsts.FinanceSignType.Finance1Confirm.ToValue(),
                    ERSConsts.FinanceSignType.Way2ReturnFinance1.ToValue()
                };
            List<ApprovalFlow> pendingFlows = await (await _approvalFlowRepository.WithDetailsAsync()).Where(flow => flow.status == ERSConsts.FormStatus.PendingApproval.ToValue()
                  && notSendStepname.Contains(flow.stepname) == false)
                  .AsNoTracking()
                  .ToListAsync();

            if (pendingFlows.Count == 0 && (rows == null || rows.Count == 0))
            {
                return;
            }

            // Pending Key: rno|emplid
            HashSet<string> PendingKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var flow in pendingFlows)
            {
                foreach (string emplid in SplitEmplIds(flow.aassignedemplid))
                {
                    PendingKeys.Add(BuildRnoUserKey(flow.rno, emplid));
                }
            }

            // MCP AP+S rows
            List<MobileReconciliationRow> mcpApSRows = (rows ?? new List<MobileReconciliationRow>())
                .Where(r => r.status == "AP" && r.result == "S")
                .ToList();

            // 規則B：
            // MCP 有 AP+S，但 ERS 沒有該單據該 PIC 的待簽核 => 抽單

            await RecallMcpWhenNotPendingInErsAsync(mcpApSRows, PendingKeys, token);

            // 規則A：
            // ERS 有 PIC1 待簽核，但 MCP 沒有 AP+S（或只有 AP+F）=> 補拋
            await ResendWhenMissingApSAsync(pendingFlows, rows ?? new List<MobileReconciliationRow>(), token);
        }

        private async Task RecallMcpWhenNotPendingInErsAsync(List<MobileReconciliationRow> mcpApSRows, HashSet<string> PendingKeys, string token)
        {
            if (mcpApSRows == null || mcpApSRows.Count == 0)
            {
                return;
            }

            List<string> apSMessageIds = mcpApSRows
                .Select(r => r.messageid)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            if (apSMessageIds.Count == 0)
            {
                return;
            }

            Dictionary<string, MobileReconciliationRow> mcpRowByMessageId = mcpApSRows
                .Where(r => !string.IsNullOrWhiteSpace(r.messageid))
                .GroupBy(r => r.messageid)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
            //未抽單記錄
            List<SendMobileLog> sendLogs = await (await _sendMobileLogRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(l => apSMessageIds.Contains(l.messageid) && l.recallstatus == "N")
                .ToListAsync();

            List<SendMobileLog> logsToRecall = new List<SendMobileLog>();
            foreach (var log in sendLogs)
            {
                if (string.IsNullOrWhiteSpace(log.messageid))
                {
                    continue;
                }

                if (!mcpRowByMessageId.TryGetValue(log.messageid, out MobileReconciliationRow row))
                {
                    continue;
                }

                string key = BuildRnoUserKey(row.formid, row.userid);
                if (!PendingKeys.Contains(key))
                {
                    logsToRecall.Add(log);
                }
            }
            // 沒存記錄的也抽單（以防有些單子拋送成功但因異常未存到記錄裡）
            HashSet<string> sendLogMessageIds = sendLogs
                .Select(w => w.messageid)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            List<string> noLogMessageIdsToRecall = new List<string>();
            foreach (string messageId in apSMessageIds)
            {
                if (sendLogMessageIds.Contains(messageId))
                {
                    continue;
                }

                if (!mcpRowByMessageId.TryGetValue(messageId, out MobileReconciliationRow row))
                {
                    continue;
                }

                string key = BuildRnoUserKey(row.formid, row.userid);
                if (!PendingKeys.Contains(key))
                {
                    noLogMessageIdsToRecall.Add(messageId);
                }
            }

            List<string> noLogMessageIds = new List<string>();

            if (logsToRecall.Count > 0)
            {
                _logger.LogWarning(
                    "MCP:對賬 偵測到 MCP=AP+S 但 ERS 無待簽核，發起抽單 count={Count}",
                    logsToRecall.Count);

                await RecalllFormAll(logsToRecall, token);
            }
            if (noLogMessageIdsToRecall.Count > 0)
            {
                _logger.LogWarning(
                    "MCP:對賬 偵測到 MCP=AP+S 但 ERS 無待簽核，發起抽單(無Log) count={Count}",
                    noLogMessageIdsToRecall.Count);

                await RecalllFormByMessageIds(noLogMessageIdsToRecall, token);
            }
        }
        private async Task ResendWhenMissingApSAsync(List<ApprovalFlow> PendingFlows, List<MobileReconciliationRow> rows, string token)
        {
            if (PendingFlows == null || PendingFlows.Count == 0)
            {
                return;
            }

            HashSet<string> resendRnos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var flow in PendingFlows)
            {
                foreach (string emplid in SplitEmplIds(flow.aassignedemplid))
                {
                    List<MobileReconciliationRow> mcpRows = rows
                        .Where(r =>
                            r.formid == flow.rno &&
                            string.Equals(r.userid, emplid, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    bool hasApS = mcpRows.Any(r => r.status == "AP" && r.result == "S");
                    bool onlyApF = mcpRows.Count > 0 && mcpRows.All(r => r.status == "AP" && r.result == "F");

                    // MCP 沒有 AP+S（或只有 AP+F）=> 補拋
                    if (!hasApS && (mcpRows.Count == 0 || onlyApF))
                    {
                        resendRnos.Add(flow.rno);
                    }
                }
            }

            foreach (string rno in resendRnos)
            {
                Result<string> resendResult = await SendMobileSignXMLData(rno, token);
                if (resendResult.status == -1)
                {
                    _logger.LogError("MCP:對賬 補拋失敗 rno={Rno} message={Message}", rno, resendResult.message);
                }
                else
                {
                    _logger.LogInformation("MCP:對賬 補拋成功/已送出 rno={Rno}", rno);
                }
            }
        }

        private static string BuildRnoUserKey(string rno, string emplid)
        {
            return $"{rno}|{emplid}";
        }
        private static IEnumerable<string> SplitEmplIds(string emplIds)
        {
            if (string.IsNullOrWhiteSpace(emplIds))
            {
                yield break;
            }

            foreach (string part in emplIds.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                string v = part?.Trim();
                if (!string.IsNullOrWhiteSpace(v))
                {
                    yield return v;
                }
            }
        }
        /// <summary>
        /// 根據語系回傳對應的表單名稱
        /// </summary>
        public static string GetFormName(List<BDForm> allBdForms, string formCode, string LgFlag)
        {
            // 查表單類型
            var form = allBdForms.FirstOrDefault(f => f.FormCode == formCode);
            if (form == null)
                return "";

            // 預設語系
            string name = form.FormNameEN;

            switch (LgFlag?.ToUpperInvariant())
            {
                case "CS":
                    name = form.FormNameCS;
                    break;
                case "EN":
                    name = form.FormNameEN;
                    break;
                case "ES":
                    name = form.FormNameES;
                    break;
                case "VN":
                    name = form.FormNameVN;
                    break;
                case "CN":
                    name = form.FormNameCN;
                    break;
                default:
                    name = form.FormNameEN;
                    break;
            }
            return name;
        }
        /// <summary>
        /// 工號-中文名/英文名
        /// </summary>
        private async Task<string> FormatCompanyTopExecutiveDisplayAsync(string keepEmplid)
        {
            if (string.IsNullOrWhiteSpace(keepEmplid))
            {
                return "";
            }
            var emp = await _employeeInfoRepository.QueryByEmplid(keepEmplid.Trim());
            if (emp == null)
            {
                return keepEmplid.Trim();
            }
            var ename = (emp.name_a ?? "").Trim();
            var s = emp.emplid + "-" + emp.name;
            if (!string.IsNullOrEmpty(ename))
            {
                s += "/" + ename;
            }
            return s;
        }

        /// <summary>
        /// 拋單
        /// </summary>
        public async Task<string> GenerateXMLData(ApplicationDto applicationDto, Result<List<ApprovalFlowDto>> signList, ApprovalFlowDto sign, string name, List<MobileSignFile> mobileSignFiles, string apid, IStringLocalizer L)
        {
            CashHeadDto head = applicationDto.head;
            List<CashDetailDto> detailList = applicationDto.detail;
            List<InvoiceDto> invoicesData = applicationDto.invList;
            CashAmountDto amount = applicationDto.amount ?? new CashAmountDto();
            // 計算個人承擔稅額
            decimal? individualAffordAmt = 0;
            decimal? companyAffordAmt = 0;
            decimal selfTaxAmt = 0;
            detailList.ForEach(detail =>
            {
                detail.invList.ForEach(i =>
                {
                    if (i.undertaker == "self")
                    {
                        individualAffordAmt += i.amount;
                        selfTaxAmt += i.taxloss;
                    }
                    else if (i.undertaker == "company")
                    {
                        companyAffordAmt += i.amount;
                    }
                });
                // 每條明細稅損
                detail.taxloss = selfTaxAmt;
                // 銷售方稅號
                InvoiceDto invoiceData = detail.invList.FirstOrDefault(i => i.invno == detail.invoice) ?? new InvoiceDto();
                // 若明細有發票 加上invoice的銷售方稅號
                detail.paymentNo = invoiceData.paymentNo;

            });
            // 單據總稅損
            amount.taxloss = selfTaxAmt;
            string companyTopExecutiveDisplay = null;
            if (head.formcode == "CASH_2A" && detailList != null && detailList.Count > 0)
            {
                companyTopExecutiveDisplay = await FormatCompanyTopExecutiveDisplayAsync(detailList[0]?.keep);
            }
            // 單據信息
            string subject = head.rno + "-" + head.payeeId + "-" + head.payeename;
            // 创建根节点
            XElement rootNode = new XElement("REQUEST");
            // 创建HEADER节点
            XElement headerNode = new XElement("HEADER",
                new XElement("SERVICEID", _configuration.GetSection("MCP:ServiceID").Value),
                  new XElement("WEBENABLE", "true"),
                new XElement("DATACREATEDTIME", GetNowDateToString()));
            rootNode.Add(headerNode);
            // 创建FORMDATA节点
            XElement formDataNode = new XElement("FORMDATA",
                new XElement("SYSTEMID", _configuration.GetSection("MCP:ServiceID").Value),
                new XElement("FORMTYPE", head.formcode),
                new XElement("FORMID", head.rno),
                new XElement("STEPID", sign.step),
                new XElement("StepName", sign.stepname),
                new XElement("ProcessruleID", head.rno),
                new XElement("UniqueID", "0000001"),
                new XElement("SerialID", head.rno),
                new XElement("SignerName", sign.assignedname),
                new XElement("FROMSITE", head.company),
                new XElement("FormName", name),
                new XElement("PRIORITY", "0"),
                new XElement("USERID", sign.aassignedemplid),
                new XElement("TITLE", name),
                new XElement("SUBJECT", subject)
            );
            //单据信息
            XElement summaryNode = new XElement("SUMMARY");
            switch (head.formcode)
            {
                case "CASH_1":  //一般费用报销
                    summaryNode.Add(generateFormXMLForCash1(head, amount, L));
                    summaryNode.Add(generateDetailXMLForCash1(detailList, invoicesData, L));
                    break;
                case "CASH_2":  //一般交际费
                    summaryNode.Add(generateFormXMLForCash2(head, amount, L));
                    summaryNode.Add(generateDetailXMLForCash2(detailList, L));
                    break;
                case "CASH_2A": //宴客交际费
                    summaryNode.Add(generateFormXMLForCash2A(head, amount, L));
                    summaryNode.Add(generateDetailXMLForCash2A(detailList, L));
                    summaryNode.Add(generateDetailXMLColForCash2A(head, amount, detailList, L, companyTopExecutiveDisplay));
                    break;
                case "CASH_3":  // 预支金
                    summaryNode.Add(generateFormXMLForCash3(head, amount, L));
                    summaryNode.Add(generateDetailXMLForCash3(detailList, L));
                    break;
                case "CASH_3A": // 预支金延期冲账
                    summaryNode.Add(generateFormXMLForCash3A(head, amount, L));
                    summaryNode.Add(generateDetailXMLForCash3A(detailList, L));
                    break;
                case "CASH_4":  // 批量报销
                    summaryNode.Add(generateFormXMLForCash4(head, amount, detailList, L));
                    summaryNode.Add(generateDetailXMLForCash4(detailList, L));
                    break;
                case "CASH_5":  // 廠商與總務報銷
                    summaryNode.Add(generateFormXMLForCash5(head, amount, L));
                    summaryNode.Add(generateDetailXMLForCash5(detailList, L));
                    break;
                case "CASH_6":  // 返台會議申請
                    summaryNode.Add(generateFormXMLForCash6(head, amount, L));
                    summaryNode.Add(generateDetailXMLForCash6(detailList, L));
                    break;
                case "CASH_X":  // 薪资请款申请
                    summaryNode.Add(generateFormXMLForCashX(head, amount, L));
                    summaryNode.Add(generateDetailXMLForCashX(detailList, L));
                    break;
                case "CASH_UBER":   // CASH_UBER
                    Result<UberApplicationDto> UberData = await _uberTransactionalDomainService.GetQueryApplications(head.rno);
                    // 交通車路線下拉：bd_busline type=N、deleted=false（申請原因用固定 i18n key，不查路線）
                    List<UberMobileSignXmlHelper.RadioOption> buslineOptions = await LoadUberBuslineOptionsAsync();
                    // LIST + 平級 RADIOCHECK（不可把 RADIOCHECK 塞進 LIST/Row）
                    foreach (XElement formSection in generateFormXMLForCashUBER(UberData, sign, L, buslineOptions))
                    {
                        summaryNode.Add(formSection);
                    }
                    summaryNode.Add(generateDetailXMLForCashUBER(head.company, detailList, L));
                    XElement shareDeptNode = generateShareDeptXMLForCashUBER(head.company, detailList, L);
                    if (shareDeptNode != null)
                    {
                        summaryNode.Add(shareDeptNode);
                    }
                    break;
            }

            //异常提示
            summaryNode.Add(generateTotalWarningXML(detailList, L));

            // 檢查是否有簽核記錄
            if (signList?.data != null && signList.data.Any())
            {
                //签核
                XElement signNode = new XElement("section", new XAttribute("title", String.Format(L["signform.level"], signList.data.Count)),
                            new XAttribute("type", "table"));
                //签核明细
                List<XElement> signNodeList = new List<XElement>();
                signList.data.ForEach(flowItem =>
                {
                    XElement signXElement;
                    switch (flowItem.status)
                    {
                        case "approved":
                            signXElement = new XElement("Row",
                                new XElement("col", new XAttribute("title", L["signstep"]), flowItem.step),
                                new XElement("col", new XAttribute("title", L["Deptid"]), flowItem.assigneddeptid ?? ""),
                                new XElement("col", new XAttribute("title", L["approvingofficer"]), flowItem.assignedname ?? ""),
                                new XElement("col", new XAttribute("title", L["ActualSigner"]), flowItem.assignedname ?? ""),
                                new XElement("col", new XAttribute("title", L["SignStatus"]), L["ReportStep-Finish"]),
                                new XElement("col", new XAttribute("title", L["signopinion"]), flowItem.comment ?? ""),
                                new XElement("col", new XAttribute("title", L["signdate"]), flowItem.approvedate)
                            );
                            break;
                        case "pending_approval":
                            signXElement = new XElement("Row",
                                new XElement("col", new XAttribute("title", L["signstep"]), flowItem.step),
                                new XElement("col", new XAttribute("title", L["Deptid"]), flowItem.assigneddeptid ?? ""),
                                new XElement("col", new XAttribute("title", L["approvingofficer"]), flowItem.assignedname ?? ""),
                                new XElement("col", new XAttribute("title", L["ActualSigner"]), flowItem.assignedname ?? ""),
                                new XElement("col", new XAttribute("title", L["SignStatus"]), L["InProgress"]),
                                new XElement("col", new XAttribute("title", L["signopinion"]), flowItem.comment ?? ""),
                                new XElement("col", new XAttribute("title", L["signdate"]), flowItem.approvedate)
                            );
                            break;
                        case "future_approval":
                            signXElement = new XElement("Row",
                                new XElement("col", new XAttribute("title", L["signstep"]), flowItem.step),
                                new XElement("col", new XAttribute("title", L["Deptid"]), flowItem.assigneddeptid ?? ""),
                                new XElement("col", new XAttribute("title", L["approvingofficer"]), flowItem.assignedname ?? ""),
                                new XElement("col", new XAttribute("title", L["ActualSigner"]), flowItem.assignedname ?? ""),
                                new XElement("col", new XAttribute("title", L["SignStatus"]), L["AwaitingApproval"]),
                                new XElement("col", new XAttribute("title", L["signopinion"]), flowItem.comment ?? ""),
                                new XElement("col", new XAttribute("title", L["signdate"]), flowItem.approvedate)
                            );
                            break;
                        default:
                            signXElement = new XElement("Row",
                                new XElement("col", new XAttribute("title", L["signstep"]), flowItem.step),
                                new XElement("col", new XAttribute("title", L["Deptid"]), flowItem.assigneddeptid ?? ""),
                                new XElement("col", new XAttribute("title", L["approvingofficer"]), flowItem.assignedname ?? ""),
                                new XElement("col", new XAttribute("title", L["ActualSigner"]), flowItem.assignedname ?? ""),
                                new XElement("col", new XAttribute("title", L["SignStatus"]), flowItem.status ?? ""),
                                new XElement("col", new XAttribute("title", L["signopinion"]), flowItem.comment ?? ""),
                                new XElement("col", new XAttribute("title", L["signdate"]), flowItem.approvedate)
                            );
                            break;
                    }
                    signNodeList.Add(signXElement);
                });

                signNode.Add(signNodeList);
                summaryNode.Add(signNode);
            }
            else
            {
                // 沒有簽核記錄，插一個空的簽核節點
                XElement emptySignNode = new XElement("section",
                    new XAttribute("title", L["signform.level"]),
                    new XAttribute("type", "table"));
                summaryNode.Add(emptySignNode);
            }

            formDataNode.Add(summaryNode);
            //文件列表
            List<CashFileDto> cashFileDtos = new List<CashFileDto>();
            List<InvoiceDto> invoiceDtos = new List<InvoiceDto>();
            detailList.ForEach(x =>
            {
                if (x.fileList.Count > 0)
                {
                    cashFileDtos.AddRange(x.fileList);
                }
                if (x.invList.Count > 0)
                {
                    invoiceDtos.AddRange(x.invList);
                }
            });
            //文件节点
            if (mobileSignFiles.Count > 0)
            {
                List<MobileSignFile> xmlFileList = new List<MobileSignFile>();
                mobileSignFiles.ForEach(fileInfo =>
                {
                    xmlFileList.Add(new MobileSignFile()
                    {
                        fileName = fileInfo.fileName,
                        fileSize = fileInfo.fileSize,
                    });
                });
                //文件节点
                XElement attachListElement = new XElement("ATTACHLIST");
                xmlFileList.ForEach(file =>
                {
                    XElement fileElement = new XElement("FILE",
                                    new XElement("ATTACH_NAME", file.fileName),
                                    new XElement("ATTACH_SIZE", file.fileSize));
                    attachListElement.Add(fileElement);
                });
                formDataNode.Add(attachListElement);
            }
            // 添加 CASH_2A 超支警告提示
            if (head.formcode == "CASH_2A")
            {
                XElement overspendingWarning = generateOverspendingWarningXMLForCash2A(detailList, L);
                if (overspendingWarning != null)
                {
                    summaryNode.Add(overspendingWarning);
                }
            }
            //签核节点
            // 添加子元素并设置文本内容
            formDataNode.Add(new XElement("MESSAGEID"));
            formDataNode.Add(new XElement("CHKRESULT"));
            formDataNode.Add(new XElement("APPRSUMMARY"));
            formDataNode.Add(new XElement("APPROVALCOMMENT"));
            rootNode.Add(formDataNode);
            // 清理整個 XElement 樹，移除非法 XML 字元
            SanitizeXElement(rootNode);
            string xmlstrNode = rootNode.ToString(SaveOptions.OmitDuplicateNamespaces | SaveOptions.DisableFormatting);
            return xmlstrNode;
        }

        private static string SanitizeXmlString(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            // 移除 XML 1.0 不允許的控制字元（保留 \t,\n,\r）
            return System.Text.RegularExpressions.Regex.Replace(input, @"[\x00-\x08\x0B\x0C\x0E-\x1F]", "");
        }

        private static void SanitizeXElement(XElement root)
        {
            if (root == null) return;

            // 1) 清理所有文字節點（XText）
            foreach (var textNode in root.DescendantNodes().OfType<XText>().ToList())
            {
                if (textNode.Value != null)
                {
                    textNode.Value = SanitizeXmlString(textNode.Value);
                }
            }

            // 2) 清理所有屬性值
            foreach (var attr in root.DescendantsAndSelf().Attributes().ToList())
            {
                if (attr.Value != null)
                {
                    attr.Value = SanitizeXmlString(attr.Value);
                }
            }

            // 3) 清理註解（若使用）
            foreach (var comment in root.DescendantNodes().OfType<XComment>().ToList())
            {
                if (comment.Value != null)
                {
                    comment.Value = SanitizeXmlString(comment.Value);
                }
            }
        }
        /// <summary>
        /// 文件转base64
        /// </summary>
        public static string ConvertFileInfoToBinaryString(FileInfo fileInfo)
        {
            byte[] fileBytes = File.ReadAllBytes(fileInfo.FullName);
            string base64String = Convert.ToBase64String(fileBytes);
            return base64String;
        }
        public static string FileToBase64String(string fileUrl)
        {
            byte[] fileBytes = File.ReadAllBytes(fileUrl);
            string base64String = Convert.ToBase64String(fileBytes);
            return base64String;
        }
        public static string FileToBase64String(string fileUrl, out string fileSize)
        {
            byte[] fileBytes = File.ReadAllBytes(fileUrl);
            string base64String = Convert.ToBase64String(fileBytes);
            FileInfo fileInfo = new FileInfo(fileUrl);
            long fileSizeBytes = fileInfo.Length;
            fileSize = (fileSizeBytes / 1000).ToString() + "KB";
            return base64String;
        }
        /// <summary>
        /// 取附件位置
        /// </summary>
        public async Task<(string base64, string fileSize)> GetRemoteFileDetails(string path, string area)
        {
            try
            {
                await using var memoryStream = await _minioRepository.GetObjectAsync(path, area);
                if (memoryStream == null || memoryStream.Length == 0)
                    return (string.Empty, "0KB");

                var base64String = Convert.ToBase64String(memoryStream.ToArray());
                var fileSize = $"{Math.Ceiling(memoryStream.Length / 1000d)}KB";
                return (base64String, fileSize);
            }
            catch (ObjectNotFoundException)
            {
                await using var memoryStream = await _minioRepository.GetObjectAsync(path, area == "CN" ? "TW" : "CN");
                if (memoryStream == null || memoryStream.Length == 0)
                    return (string.Empty, "0KB");

                var base64String = Convert.ToBase64String(memoryStream.ToArray());
                var fileSize = $"{Math.Ceiling(memoryStream.Length / 1000d)}KB";
                return (base64String, fileSize); // 檔案不存在：回傳空值，避免程序崩潰重啟
            }
        }
        /// <summary>
        /// 取對應附件（逐筆循序處理，避免 DbContext 並行使用）
        /// </summary>
        public async Task<List<SignFile>> GetSignFileListAsync(List<CashFileDto> fileList, List<InvoiceDto> invList, List<CashDetailDto> detailList, string area)
        {
            List<SignFile> signFiles = new List<SignFile>();
            List<string> fileNames = new List<string>();
            //文件列表
            List<CashFileDto> cashFileDtos = new List<CashFileDto>();
            List<InvoiceDto> invoiceDtos = new List<InvoiceDto>();
            foreach (var x in detailList)
            {
                if (x.fileList != null && x.fileList.Count > 0)
                {
                    cashFileDtos.AddRange(x.fileList);
                }
                if (x.invList != null && x.invList.Count > 0)
                {
                    invoiceDtos.AddRange(x.invList);
                }
            }
            if (fileList.Count > 0 || cashFileDtos.Count > 0)
            {
                if (cashFileDtos.Count > 0)
                {
                    List<CashFileDto> invoicesList = cashFileDtos.Where(o => !string.IsNullOrEmpty(o.path) && IsInvoiceAttachmentPath(o.path)).ToList();
                    List<CashFileDto> attachList = cashFileDtos.Where(o => !string.IsNullOrEmpty(o.path) && !IsInvoiceAttachmentPath(o.path)).ToList();
                    if (invoicesList.Count > 0)
                    {
                        foreach (var file in invoicesList)
                        {
                            if (!string.IsNullOrEmpty(file.path))
                            {
                                string filename = file.filename;
                                // 處理文件名重複問題，若文件名已存在則添加一個隨機前綴。短一點的前綴，避免文件名過長導致的問題
                                if (fileNames.Contains(filename))
                                {
                                    filename = Guid.NewGuid().ToString("N").Substring(0, 4) + "_" + filename;
                                }
                                fileNames.Add(filename);
                                (string base64String, string fileSize) = await GetRemoteFileDetails(file.path, area);
                                SignFile signFile = new()
                                {
                                    fileName = filename,
                                    fileSize = fileSize,
                                    filestring = base64String,
                                };
                                signFiles.Add(signFile);
                            }
                        }
                    }
                    if (attachList.Count > 0)
                    {
                        foreach (var file in attachList)
                        {
                            if (!string.IsNullOrEmpty(file.path))
                            {
                                string filename = file.filename;
                                // 處理文件名重複問題，若文件名已存在則添加一個隨機前綴。短一點的前綴，避免文件名過長導致的問題
                                if (fileNames.Contains(filename))
                                {
                                    filename = Guid.NewGuid().ToString("N").Substring(0, 4) + "_" + filename;
                                }
                                fileNames.Add(filename);
                                (string base64String, string fileSize) = await GetRemoteFileDetails(file.path, area);
                                SignFile signFile = new()
                                {
                                    fileName = filename,
                                    fileSize = fileSize,
                                    filestring = base64String,
                                };
                                signFiles.Add(signFile);
                            }
                        }
                    }
                }
                if (fileList.Count > 0)
                {
                    foreach (var file in fileList)
                    {
                        if (!string.IsNullOrEmpty(file.path))
                        {
                            string filename = file.filename;
                            // 處理文件名重複問題，若文件名已存在則添加一個隨機前綴。短一點的前綴，避免文件名過長導致的問題
                            if (fileNames.Contains(filename))
                            {
                                filename = Guid.NewGuid().ToString("N").Substring(0, 4) + "_" + filename;
                            }
                            fileNames.Add(filename);
                            (string base64String, string fileSize) = await GetRemoteFileDetails(file.path, area);
                            SignFile signFile = new SignFile()
                            {
                                fileName = filename,
                                fileSize = fileSize,
                                filestring = base64String,
                            };
                            signFiles.Add(signFile);
                        }
                    }
                }
            }
            return signFiles;
        }

        private static bool IsInvoiceAttachmentPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            return path.IndexOf("/invoice/", StringComparison.OrdinalIgnoreCase) >= 0
                || path.IndexOf("/Invoices/", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// 获取文件
        /// </summary>
        public List<FileInfo> getFileInfoList(List<CashFileDto> fileList, List<InvoiceDto> invList, List<CashDetailDto> detailList)
        {
            List<FileInfo> fileInfos = new List<FileInfo>();
            List<string> fileNames = new List<string>();
            //文件列表
            List<CashFileDto> cashFileDtos = new List<CashFileDto>();
            List<InvoiceDto> invoiceDtos = new List<InvoiceDto>();
            detailList.ForEach(x =>
            {
                if (x.fileList.Count > 0)
                {
                    cashFileDtos.AddRange(x.fileList);
                }
                if (x.invList.Count > 0)
                {
                    invoiceDtos.AddRange(x.invList);
                }
            });
            if (fileList.Count > 0 || invList.Count > 0 || cashFileDtos.Count > 0 || invoiceDtos.Count > 0)
            {
                if (fileList.Count > 0)
                {
                    fileList.ForEach(async file =>
                    {
                        // 使用FileInfo类获取文件信息
                        if (!fileNames.Contains(file.filename))
                        {
                            FileInfo fileInfo = await GetFileInfoFromUrlAsync(file.url, file.filename);
                            fileInfos.Add(fileInfo);
                            fileNames.Add(file.filename);
                        }
                    });
                }
                if (invList.Count > 0)
                {
                    invList.ForEach(async file =>
                    {
                        if (!string.IsNullOrEmpty(file.fileurl) && !fileNames.Contains(file.invtypename + file.baseamt + ".pdf"))
                        {
                            FileInfo fileInfo = await GetFileInfoFromUrlAsync(file.fileurl, file.invtypename + file.baseamt + ".pdf");
                            fileInfos.Add(fileInfo);
                            fileNames.Add(file.invtypename + file.baseamt + ".pdf");
                        }
                    });
                }
                if (cashFileDtos.Count > 0)
                {
                    detailList[0].fileList.ForEach(async file =>
                    {
                        if (!fileNames.Contains(file.filename))
                        {
                            FileInfo fileInfo = await GetFileInfoFromUrlAsync(file.url, file.filename);
                            fileInfos.Add(fileInfo);
                            fileNames.Add(file.filename);
                        }
                    });
                }
                if (invoiceDtos.Count > 0)
                {
                    detailList[0].invList.ForEach(async file =>
                    {
                        if (!string.IsNullOrEmpty(file.fileurl) && !fileNames.Contains(file.invtypename + file.baseamt + ".pdf"))
                        {
                            FileInfo fileInfo = await GetFileInfoFromUrlAsync(file.fileurl, file.invtypename + file.baseamt + ".pdf");
                            fileInfos.Add(fileInfo);
                            fileNames.Add(file.invtypename + file.baseamt + ".pdf");
                        }
                    });
                }
            }
            return fileInfos;
        }
        /// <summary>
        /// 異常提示XML
        /// </summary>
        public static XElement generateTotalWarningXML(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            List<string> warningList = new List<string>();
            detailList.ForEach(detail =>
            {
                detail.invList.ForEach(i =>
                {
                    if (!string.IsNullOrEmpty(i.expcode))
                    {
                        warningList.Add(i.expcode);
                    }
                });
            });
            if (warningList.Count > 0)
            {
                XElement detailNode = new XElement("section", new XAttribute("title", L["exception-warning"]),
                                    new XAttribute("titlecolor", "red"), new XAttribute("titlesize", "large"),
                                    new XAttribute("type", "LIST"));
                List<XElement> detailNodeList = new List<XElement>();
                XElement rowNode = new XElement("Row");
                for (int i = 0; i < warningList.Count; i++)
                {
                    XElement colNode = new XElement("col",
                        new XAttribute("title", (i + 1).ToString()),
                        new XAttribute("titlecolor", "red"),
                        new XAttribute("titlesize", "large"),
                        new XAttribute("textsize", "large"),
                        new XAttribute("textcolor", "red"),
                        warningList[i]
                    );
                    rowNode.Add(colNode);
                }
                detailNodeList.Add(rowNode);
                detailNode.Add(detailNodeList);
                return detailNode;
            }
            else
            {
                return null;
            }
        }
        public static XElement generateFormXMLForCash1(CashHeadDto head, CashAmountDto amount, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                    new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                            new XElement("col", new XAttribute("title", L["Emplid"]), head.payeeId),
                            new XElement("col", new XAttribute("title", L["Deptid"]), head.deptid),
                            new XElement("col", new XAttribute("title", L["Report-rno"]), head.rno),
                            new XElement("col", new XAttribute("title", L["addPayeeStep"]), head.payeename),
                            new XElement("col", new XAttribute("title", L["ExpenseClassNo"]), head.dtype),
                            new XElement("col", new XAttribute("title", L["BDExp-Excel-Projectcode"]), head.projectcode),
                            new XElement("col", new XAttribute("title", L["company"]), head.company),
                            new XElement("col", new XAttribute("title", L["requestAmount"]), amount.currency + ":" + formatAmount(amount.amount, amount.currency)),
                            new XElement("col", new XAttribute("title", L["deductionAmount"]), amount.currency + ":" + formatAmount(amount.taxloss, amount.currency)),
                            new XElement("col", new XAttribute("title", L["ActPayment"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency))
                        );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCash1(List<CashDetailDto> detailList, List<InvoiceDto> invoicesData, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["reimbursement-description"]),
                    new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                if (detail.deptList.Count > 0)
                {
                    // 一般報銷為JSON格式且有可能有多部門
                    detail.deptList.ForEach(dept =>
                    {
                        XElement rowNode = new XElement("Row",
                                new XElement("col", new XAttribute("title", L["ReimbursementScene"]), detail.senarioname),
                                new XElement("col", new XAttribute("title", L["expdeptid"]), dept.deptId),
                                new XElement("col", new XAttribute("title", L["percent"]), dept.percent),
                                new XElement("col", new XAttribute("title", L["starting-place"]), detail.location),
                                new XElement("col", new XAttribute("title", L["ExpenseDate"]), detail.rdate?.ToString("yyyy/MM/dd")),
                                new XElement("col", new XAttribute("title", L["vehicle-type"]), detail.cartype),
                                new XElement("col", new XAttribute("title", L["kil"]), detail.journey),
                                new XElement("col", new XAttribute("title", L["currency"]), detail.currency),
                                new XElement("col", new XAttribute("title", L["ReimbursableAmount"]), dept.amount),
                                new XElement("col", new XAttribute("title", L["col.exchange-rate"]), detail.rate),
                                new XElement("col", new XAttribute("title", L["col.conversion-to-local-currency"]), dept.baseamount),
                                new XElement("col", new XAttribute("title", L["Summary"]), detail.summary),
                                new XElement("col", new XAttribute("title", L["advance-fund-no"]), detail.advancerno),
                                new XElement("col", new XAttribute("title", L["invoice-no"]), detail.invoice),
                                new XElement("col", new XAttribute("title", L["price-excluding-tax"]), detail.amount1 - detail.taxexpense),
                                new XElement("col", new XAttribute("title", L["tax-amount"]), detail.taxexpense),
                                new XElement("col", new XAttribute("title", L["total-amount-including-tax"]), detail.baseamt),
                                new XElement("col", new XAttribute("title", L["seller-tax-number"]), detail.paymentNo)
                        );
                        detailNodeList.Add(rowNode);
                    });
                }
                else
                {
                    XElement rowNode = new XElement("Row",
                            new XElement("col", new XAttribute("title", L["ReimbursementScene"]), detail.senarioname),
                            new XElement("col", new XAttribute("title", L["expdeptid"]), detail.deptid),
                            new XElement("col", new XAttribute("title", L["percent"]), "100"),
                            new XElement("col", new XAttribute("title", L["starting-place"]), detail.location),
                            new XElement("col", new XAttribute("title", L["ExpenseDate"]), detail.rdate?.ToString("yyyy/MM/dd")),
                            new XElement("col", new XAttribute("title", L["vehicle-type"]), detail.cartype),
                            new XElement("col", new XAttribute("title", L["kil"]), detail.journey),
                            new XElement("col", new XAttribute("title", L["currency"]), detail.currency),
                            new XElement("col", new XAttribute("title", L["ReimbursableAmount"]), detail.amount),
                            new XElement("col", new XAttribute("title", L["col.exchange-rate"]), detail.rate),
                            new XElement("col", new XAttribute("title", L["col.conversion-to-local-currency"]), detail.baseamt),
                            new XElement("col", new XAttribute("title", L["Summary"]), detail.summary),
                            new XElement("col", new XAttribute("title", L["advance-fund-no"]), detail.advancerno),
                            new XElement("col", new XAttribute("title", L["invoice-no"]), detail.invoice),
                            new XElement("col", new XAttribute("title", L["price-excluding-tax"]), detail.amount1 - detail.taxexpense),
                            new XElement("col", new XAttribute("title", L["tax-amount"]), detail.taxexpense),
                            new XElement("col", new XAttribute("title", L["total-amount-including-tax"]), detail.baseamt),
                            new XElement("col", new XAttribute("title", L["seller-tax-number"]), detail.paymentNo)
                    );
                    detailNodeList.Add(rowNode);
                }

            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }
        public static XElement generateFormXMLForCash2(CashHeadDto head, CashAmountDto amount, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                    new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["selfsignform.cuser"]), head.cuser),
                    new XElement("col", new XAttribute("title", L["applicant-name"]), head.cname),
                    new XElement("col", new XAttribute("title", L["deptid"]), head.deptid),
                    new XElement("col", new XAttribute("title", L["company"]), head.company),
                    new XElement("col", new XAttribute("title", L["ExpenseClassNo"]), head.dtype),
                    new XElement("col", new XAttribute("title", L["Report-rno"]), head.rno),
                    new XElement("col", new XAttribute("title", L["project-code"]), head.projectcode),
                    new XElement("col", new XAttribute("title", L["payeeid"]), head.payeeId),
                    new XElement("col", new XAttribute("title", L["payment-way"]), head.paymentname),
                    new XElement("col", new XAttribute("title", L["ExpenseAmountCount"]), amount.currency + ":" + formatAmount(amount.amount, amount.currency)),
                    new XElement("col", new XAttribute("title", L["ActualPayAmount"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency)),
                    new XElement("col", new XAttribute("title", L["ActPayment"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency))
                );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCash2(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["reimbursement-description"]),
                 new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                XElement rowNode = new XElement("Row",
                        new XElement("col", new XAttribute("title", L["form.fee-voucher-date"]), detail.rdate?.ToString("yyyy/MM/dd")),
                        new XElement("col", new XAttribute("title", L["entertainobject"]), detail.@object),
                        new XElement("col", new XAttribute("title", L["companyescort"]), detail.keep),
                        new XElement("col", new XAttribute("title", L["Summary"]), detail.summary),
                        new XElement("col", new XAttribute("title", L["expdeptid"]), detail.deptid),
                        new XElement("col", new XAttribute("title", L["currency"]), detail.currency),
                        new XElement("col", new XAttribute("title", L["Applyamount"]), detail.amount1),
                        new XElement("col", new XAttribute("title", L["col.conversion-to-local-currency"]), detail.baseamt),
                        new XElement("col", new XAttribute("title", L["col.exchange-rate"]), detail.rate),
                        new XElement("col", new XAttribute("title", L["deductionAmount"]), detail.taxloss),
                        new XElement("col", new XAttribute("title", L["ActualPayAmount"]), detail.amount)
                );
                detailNodeList.Add(rowNode);
            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }
        public static XElement generateFormXMLForCash2A(CashHeadDto head, CashAmountDto amount, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                    new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["selfsignform.cuser"]), head.cuser),
                    new XElement("col", new XAttribute("title", L["applicant-name"]), head.cname),
                    new XElement("col", new XAttribute("title", L["deptid"]), head.deptid),
                    new XElement("col", new XAttribute("title", L["Report-rno"]), head.rno),
                    new XElement("col", new XAttribute("title", L["payeeid"]), head.payeeId),
                    new XElement("col", new XAttribute("title", L["addPayeeStep"]), head.payeename),
                    new XElement("col", new XAttribute("title", L["ext"]), head.ext),
                    new XElement("col", new XAttribute("title", L["project-code"]), head.projectcode),
                    new XElement("col", new XAttribute("title", L["company"]), head.company),
                    new XElement("col", new XAttribute("title", L["payment-way"]), head.paymentname),
                    new XElement("col", new XAttribute("title", L["ActualExpenseAmount"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency))
                );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCash2A(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["001"]),
                 new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                // 發票明細
                detail.invList.ForEach(i =>
                {
                    // 承擔方
                    string undertaker = "";
                    if (i.undertaker == "self")
                    {
                        undertaker = L["individual-afford"];
                    }
                    else if (i.undertaker == "company")
                    {
                        undertaker = L["company-afford"];
                    }

                    XElement rowNode = new XElement("Row",
                            new XElement("col", new XAttribute("title", L["invoice-code"]), i.invcode),
                            new XElement("col", new XAttribute("title", L["invoice-no"]), i.invno),
                            new XElement("col", new XAttribute("title", L["total-amount-including-tax"]), i.oamount),
                            new XElement("col", new XAttribute("title", L["price-excluding-tax"]), i.amount),
                            new XElement("col", new XAttribute("title", L["tax-amount"]), i.taxamount),
                            new XElement("col", new XAttribute("title", L["currency"]), i.curr),
                            new XElement("col", new XAttribute("title", L["isAbnormalInvoice"]), i.abnormal),
                            new XElement("col", new XAttribute("title", L["responsibleParty"]), undertaker)
                    );
                    detailNodeList.Add(rowNode);
                });
            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }
        public static List<XElement> generateDetailXMLColForCash2A(CashHeadDto head, CashAmountDto amount, List<CashDetailDto> detailList, IStringLocalizer L, string companyTopExecutiveDisplay = null)
        {
            // 宴客時段
            CashDetailDto detail = detailList.FirstOrDefault(i => i.rno == head.rno);
            bool isWzs = new string[] { "WZS", "WTZS" }.Contains(head.company);
            string eatingTime = "";
            switch (detail.flag)
            {
                case 0:
                    eatingTime = isWzs ? L["lunch-on-weekdays"] : L["weekdays"];
                    break;
                case 1:
                    eatingTime = isWzs ? L["dinner-or-weekends-lunch"] : L["weekends"];
                    break;
                case 2:
                    eatingTime = L["outside-lunch"];
                    break;
            }
            List<XElement> sectionNodeList = new List<XElement>();
            // 宴客前是否已事先取得權責主管核准？
            XElement sectionNode1 = new XElement("section", new XAttribute("title", L["is-prior-approval"]),
                                        new XAttribute("type", "LIST"));
            // 依是否已核准決定要不要顯示「核准原因」欄位
            XElement rowNode1 = new XElement("Row");
            // 第一欄：是否已核准（必顯示）
            rowNode1.Add(new XElement("col", head.whetherapprove == "Y" ? L["yes"] : L["no"], new XAttribute("title", "")));
            // 第二欄：僅當 whetherapprove == "Y" 時才加入 approvereason 欄位
            if (head.whetherapprove != "Y")
            {
                rowNode1.Add(new XElement("col", head.approvereason, new XAttribute("title", L["give-a-reason"])));
            }
            sectionNode1.Add(rowNode1);

            // 餐飲宴客時間段
            XElement sectionNode2 = new XElement("section", new XAttribute("title", L["banquet-timespan"]),
                                        new XAttribute("type", "LIST"));
            XElement rowNode2 = new XElement("Row",
                                    new XElement("col", eatingTime, new XAttribute("title", ""))
            );
            sectionNode2.Add(rowNode2);
            // 宴客明細
            XElement sectionNode3 = new XElement("section", new XAttribute("title", L["banquetdetail"]),
                                        new XAttribute("type", "LIST"));
            XElement rowNode3 = new XElement("Row",
                                    new XElement("col", detailList[0].@object, new XAttribute("title", L["Banquetcustomer"])),
                                    new XElement("col", detailList[0].treataddress, new XAttribute("title", L["Banquetplace"])),
                                    new XElement("col", detailList[0].deptid, new XAttribute("title", L["expdeptid"])),
                                    new XElement("col", detailList[0].rdate?.ToString("yyyy/MM/dd"), new XAttribute("title", L["Banquetdate"])),
                                    new XElement("col", detailList[0].remarks, new XAttribute("title", L["reason"])),
                                    new XElement("col", detailList[0].currency, new XAttribute("title", L["currency"]))
                                );
            sectionNode3.Add(rowNode3);
            // 客戶參加人員
            XElement sectionNode4 = new XElement("section", new XAttribute("title", L["Customerparticipants"]),
                                        new XAttribute("type", "LIST"));
            XElement rowNode4 = new XElement("Row",
                                    new XElement("col", detailList[0].custsuperme, new XAttribute("title", L["Name/titleOfCustomerTopSupervisor"])),
                                    new XElement("col", detailList[0].otherobject, new XAttribute("title", L["other-members"])),
                                    new XElement("col", detailList[0].objectsum, new XAttribute("title", L["overall-number-of-people"]))
                                );
            sectionNode4.Add(rowNode4);
            // 公司參加人員
            string companyTopCol = !string.IsNullOrWhiteSpace(companyTopExecutiveDisplay)
                ? companyTopExecutiveDisplay
                : (detailList[0]?.keep ?? "");
            XElement sectionNode5 = new XElement("section", new XAttribute("title", L["Companyparticipants"]),
                                        new XAttribute("type", "LIST"));
            XElement rowNode5 = new XElement("Row",
                                    new XElement("col", companyTopCol, new XAttribute("title", L["Name/titleOfCompanyTopSupervisor"])),
                                    new XElement("col", detailList[0].keepcategory, new XAttribute("title", L["company-top-executive-category"])),
                                    new XElement("col", detailList[0].otherkeep, new XAttribute("title", L["other-members"])),
                                    new XElement("col", detailList[0].keepsum, new XAttribute("title", L["overall-number-of-people"]))
                                );
            sectionNode5.Add(rowNode5);
            // 是否符合我方人數規範(注1)?
            XElement sectionNode6 = new XElement("section", new XAttribute("title", L["is-it-accord-people-rule"]),
                                        new XAttribute("type", "LIST"));
            XElement rowNode6 = new XElement("Row",
                                    new XElement("col", detailList[0].isaccordnumber == "Y" ? L["accord"] : L["not-accord"], "")
                                );
            sectionNode6.Add(rowNode6);
            // 總費用
            XElement sectionNode7 = new XElement("section", new XAttribute("title", L["total-cost"]),
                            new XAttribute("type", "LIST"));
            XElement rowNode7 = new XElement("Row",
                                    new XElement("col", detailList[0].amount1, new XAttribute("title", L["totalbudgetbypeople"])),
                                    new XElement("col", detailList[0].paymentexpense, new XAttribute("title", L["actual-expense"]))
                                );
            sectionNode7.Add(rowNode7);
            // 是否符合費用規範(注2)?
            XElement sectionNode8 = new XElement("section", new XAttribute("title", L["is-it-accord-expense-rule"]),
                                        new XAttribute("type", "LIST"));
            // 處理方式描述
            string processMethodDescription = detailList[0].processmethod == "0"
                                            ? L["bear-own-burden"]
                                            : detailList[0].processmethod == "1"
                                            ? L["deduct-dept-bonus-budget"]
                                            : "";
            XElement rowNode8 = new XElement("Row",
                                    new XElement("col", detailList[0].isaccordcost == "Y" ? L["accord"] : L["not-accord"], ""),
                                    new XElement("col", detailList[0].overbudget, new XAttribute("title", L["total-exceeded-budget"])),
                                    new XElement("col", processMethodDescription, new XAttribute("title", L["amount-treatment"]))
                                    );
            sectionNode8.Add(rowNode8);

            sectionNodeList.Add(sectionNode1);
            sectionNodeList.Add(sectionNode2);
            sectionNodeList.Add(sectionNode3);
            sectionNodeList.Add(sectionNode4);
            sectionNodeList.Add(sectionNode5);
            sectionNodeList.Add(sectionNode6);
            sectionNodeList.Add(sectionNode7);
            sectionNodeList.Add(sectionNode8);

            return sectionNodeList;
        }
        public static XElement generateFormXMLForCash3(CashHeadDto head, CashAmountDto amount, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                  new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["selfsignform.cuser"]), head.cuser),
                    new XElement("col", new XAttribute("title", L["applicant-name"]), head.cname),
                    new XElement("col", new XAttribute("title", L["Deptid"]), head.deptid),
                    new XElement("col", new XAttribute("title", L["Report-rno"]), head.rno),
                    new XElement("col", new XAttribute("title", L["ExpenseClassNo"]), head.dtype),
                    new XElement("col", new XAttribute("title", L["project-code"]), head.projectcode),
                    new XElement("col", new XAttribute("title", L["company"]), head.company),
                    new XElement("col", new XAttribute("title", L["payeeid"]), head.payeeId),
                    new XElement("col", new XAttribute("title", L["payeename"]), head.payeename),
                    new XElement("col", new XAttribute("title", L["total-application-amount"]), amount.currency + ":" + formatAmount(amount.amount, amount.currency)),
                    new XElement("col", new XAttribute("title", L["ActPayment"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency))
            );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCash3(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["reimbursement-description"]),
                  new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                XElement rowNode = new XElement("Row",
                        new XElement("col", new XAttribute("title", L["AdvanceScene"]), detail.senarioname),
                        new XElement("col", new XAttribute("title", L["AdvanceDate"]), detail.rdate?.ToString("yyyy/MM/dd")),
                        new XElement("col", new XAttribute("title", L["Summary"]), detail.summary),
                        new XElement("col", new XAttribute("title", L["ChargeDate"]), detail.revsdate?.ToString("yyyy/MM/dd")),
                        new XElement("col", new XAttribute("title", L["PaymentMethod"]), detail.payname),
                        new XElement("col", new XAttribute("title", L["currency"]), detail.currency),
                        new XElement("col", new XAttribute("title", L["Applyamount"]), detail.amount1),
                        new XElement("col", new XAttribute("title", L["col.conversion-to-local-currency"]), detail.baseamt),
                        new XElement("col", new XAttribute("title", L["col.exchange-rate"]), detail.rate),
                        new XElement("col", new XAttribute("title", L["remarks"]), detail.remarks)
                );
                detailNodeList.Add(rowNode);
            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }
        public static XElement generateFormXMLForCash3A(CashHeadDto head, CashAmountDto amount, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                       new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["Emplid"]), head.cuser),
                    new XElement("col", new XAttribute("title", L["Deptid"]), head.deptid),
                    new XElement("col", new XAttribute("title", L["Report-rno"]), head.rno),
                    new XElement("col", new XAttribute("title", L["applicant"]), head.cname),
                    new XElement("col", new XAttribute("title", L["ext"]), head.ext),
                    new XElement("col", new XAttribute("title", L["company"]), head.company)
            );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCash3A(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["reimbursement-description"]),
                    new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                XElement rowNode = new XElement("Row",
                        new XElement("col", new XAttribute("title", L["advance-fund-no"]), detail.advancerno),
                        new XElement("col", new XAttribute("title", L["Summary"]), detail.summary),
                        new XElement("col", new XAttribute("title", L["Applyamount"]), detail.amount1),
                        new XElement("col", new XAttribute("title", L["not-charge-against-amount"]), detail.amount2),
                        new XElement("col", new XAttribute("title", L["ChargeDate"]), detail.revsdate?.ToString("yyyy/MM/dd")),
                        new XElement("col", new XAttribute("title", L["open-days"]), (int)Math.Ceiling(((TimeSpan)(DateTime.Now - detail.cdate)).TotalDays)),
                        new XElement("col", new XAttribute("title", L["delay-charge-against-days"]), detail.delaydays),
                        new XElement("col", new XAttribute("title", L["after-date"]), detail.revsdate?.AddDays(detail.delaydays).ToString("yyyy/MM/dd")),
                        new XElement("col", new XAttribute("title", L["delay-reason"]), detail.delayreason)
                );
                detailNodeList.Add(rowNode);
            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }
        public static XElement generateFormXMLForCash4(CashHeadDto head, CashAmountDto amount, List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                      new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["Emplid"]), head.cuser),
                    new XElement("col", new XAttribute("title", L["Deptid"]), head.deptid),
                    new XElement("col", new XAttribute("title", L["Report-rno"]), head.rno),
                    new XElement("col", new XAttribute("title", L["Scname"]), head.cname),
                    new XElement("col", new XAttribute("title", L["ExpenseClassNo"]), head.dtype),
                    new XElement("col", new XAttribute("title", L["BDExp-Excel-Projectcode"]), head.projectcode),
                    new XElement("col", new XAttribute("title", L["ext"]), head.ext),
                    new XElement("col", new XAttribute("title", L["company"]), head.company),
                    new XElement("col", new XAttribute("title", L["ReimbursementScene"]), detailList[0].senarioname),
                    new XElement("col", new XAttribute("title", L["TotalReimbursement"]), amount.currency + ":" + formatAmount(amount.amount, amount.currency)),
                    new XElement("col", new XAttribute("title", L["ActPayment"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency))
            );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCash4(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["reimbursement-description"]),
                      new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                XElement rowNode = new XElement("Row",
                        new XElement("col", new XAttribute("title", L["ExpenseDate"]), detail.rdate?.ToString("yyyy/MM/dd")),
                        new XElement("col", new XAttribute("title", L["payeeid"]), detail.payeeid),
                        new XElement("col", new XAttribute("title", L["addPayeeStep"]), detail.payeename),
                        new XElement("col", new XAttribute("title", L["payee-deptid"]), detail.payeedeptid),
                        new XElement("col", new XAttribute("title", L["Bank"]), detail.bank),
                        new XElement("col", new XAttribute("title", L["Summary"]), detail.summary),
                        new XElement("col", new XAttribute("title", L["expdeptid"]), detail.deptid),
                        new XElement("col", new XAttribute("title", L["currency"]), detail.currency),
                        new XElement("col", new XAttribute("title", L["ReimbursableAmount"]), detail.amount),
                        new XElement("col", new XAttribute("title", L["col.exchange-rate"]), detail.rate),
                        new XElement("col", new XAttribute("title", L["col.conversion-to-local-currency"]), detail.baseamt)
                );
                detailNodeList.Add(rowNode);
            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }

        public static XElement generateFormXMLForCash5(CashHeadDto head, CashAmountDto amount, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                                new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["Emplid"]), head.payeeId),
                    new XElement("col", new XAttribute("title", L["Deptid"]), head.deptid),
                    new XElement("col", new XAttribute("title", L["Report-rno"]), head.rno),
                    new XElement("col", new XAttribute("title", L["addPayeeStep"]), head.payeename),
                    new XElement("col", new XAttribute("title", L["ExpenseClassNo"]), head.dtype),
                    new XElement("col", new XAttribute("title", L["BDExp-Excel-Projectcode"]), head.projectcode),
                    new XElement("col", new XAttribute("title", L["company"]), head.company),
                    // 申請原因：來源 cash_head.applicationReason
                    new XElement("col", new XAttribute("title", L["creatReason"]), head.applicationReason ?? string.Empty),
                    new XElement("col", new XAttribute("title", L["requestAmount"]), amount.currency + ":" + formatAmount(amount.amount, amount.currency)),
                    new XElement("col", new XAttribute("title", L["deductionAmount"]), amount.currency + ":" + formatAmount(amount.taxloss, amount.currency)),
                    new XElement("col", new XAttribute("title", L["ActPayment"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency))
            );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCash5(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["reimbursement-description"]),
                                    new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["ReimbursementScene"]), detail.senarioname),
                    new XElement("col", new XAttribute("title", L["expdeptid"]), detail.deptList?.FirstOrDefault()?.deptId),
                    new XElement("col", new XAttribute("title", L["percent"]), detail.deptList?.FirstOrDefault()?.percent),
                    new XElement("col", new XAttribute("title", L["starting-place"]), detail.location),
                    new XElement("col", new XAttribute("title", L["ExpenseDate"]), detail.rdate?.ToString("yyyy/MM/dd")),
                    new XElement("col", new XAttribute("title", L["vehicle-type"]), detail.cartype),
                    new XElement("col", new XAttribute("title", L["kil"]), detail.journey),
                    new XElement("col", new XAttribute("title", L["currency"]), detail.currency),
                    new XElement("col", new XAttribute("title", L["ReimbursableAmount"]), detail.deptList?.FirstOrDefault()?.amount),
                    new XElement("col", new XAttribute("title", L["col.exchange-rate"]), detail.rate),
                    new XElement("col", new XAttribute("title", L["col.conversion-to-local-currency"]), detail.deptList?.FirstOrDefault()?.baseamount),
                    new XElement("col", new XAttribute("title", L["Summary"]), detail.summary),
                    new XElement("col", new XAttribute("title", L["advance-fund-no"]), detail.advancerno),
                    new XElement("col", new XAttribute("title", L["invoice-no"]), detail.invoice),
                    new XElement("col", new XAttribute("title", L["price-excluding-tax"]), detail.amount1 - detail.taxexpense),
                    new XElement("col", new XAttribute("title", L["tax-amount"]), detail.taxexpense),
                    new XElement("col", new XAttribute("title", L["total-amount-including-tax"]), detail.baseamt),
                    new XElement("col", new XAttribute("title", L["seller-tax-number"]), detail.paymentNo)
                );
                detailNodeList.Add(rowNode);
            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }
        public static XElement generateFormXMLForCash6(CashHeadDto head, CashAmountDto amount, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                    new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                new XElement("col", new XAttribute("title", L["company"]), head.company),
                new XElement("col", new XAttribute("title", L["ExpenseClassNo"]), head.dtype),
                    new XElement("col", new XAttribute("title", L["Report-rno"]), head.rno),
                new XElement("col", new XAttribute("title", L["BDExp-Excel-Projectcode"]), head.projectcode),
                new XElement("col", new XAttribute("title", L["payeeid"]), head.payeeId),
                new XElement("col", new XAttribute("title", L["Scname"]), head.payeename),
                new XElement("col", new XAttribute("title", L["ExpenseAmountCount"]), amount.currency + ":" + formatAmount(amount.amount, amount.currency)),
                new XElement("col", new XAttribute("title", L["ActualReimbursableAmount"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency)),
                new XElement("col", new XAttribute("title", L["ActPayment"]), amount.currency + ":" + formatAmount(amount.actamt, amount.currency))
            );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCash6(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["reimbursement-description"]),
                                    new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["ExpenseDate"]), detail.rdate?.ToString("yyyy/MM/dd")),
                    new XElement("col", new XAttribute("title", L["ExpenseCategory"]), detail.expname),
                    new XElement("col", new XAttribute("title", L["Summary"]), detail.summary),
                    new XElement("col", new XAttribute("title", L["expdeptid"]), detail.deptid),
                    new XElement("col", new XAttribute("title", L["currency"]), detail.currency),
                    new XElement("col", new XAttribute("title", L["Applyamount"]), detail.amount1),
                    new XElement("col", new XAttribute("title", L["col.exchange-rate"]), detail.rate),
                    new XElement("col", new XAttribute("title", L["col.conversion-to-local-currency"]), detail.baseamt),
                    new XElement("col", new XAttribute("title", L["remarks"]), detail.remarks),
                    new XElement("col", new XAttribute("title", L["PersonalTaxLiability"]), detail.taxloss),
                    new XElement("col", new XAttribute("title", L["ActualReimbursableAmount"]), detail.amount)
                );
                detailNodeList.Add(rowNode);
            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }
        public static XElement generateFormXMLForCashX(CashHeadDto head, CashAmountDto amount, IStringLocalizer L)
        {
            // 表單資料
            XElement formNode = new XElement("section", new XAttribute("title", L["form-details"]),
                        new XAttribute("type", "LIST"));

            XElement rowNode = new XElement("Row",
                new XElement("col", new XAttribute("title", L["company"]), head.company),
                new XElement("col", new XAttribute("title", L["ExpenseClassNo"]), head.dtype),
                new XElement("col", new XAttribute("title", L["BDExp-Excel-Projectcode"]), head.projectcode),
                new XElement("col", new XAttribute("title", L["payeeid"]), head.payeeId),
                new XElement("col", new XAttribute("title", L["Scname"]), head.payeename),
                new XElement("col", new XAttribute("title", L["total-application-amount"]), amount.currency + ":" + formatAmount(amount.amount, amount.currency)),
                new XElement("col", new XAttribute("title", L["ActPayment"]), formatAmount(amount.actamt, amount.currency))
            );
            formNode.Add(rowNode);
            return formNode;
        }
        public static XElement generateDetailXMLForCashX(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 明細資料
            XElement detailNode = new XElement("section", new XAttribute("title", L["reimbursement-description"]),
                    new XAttribute("type", "table"));
            List<XElement> detailNodeList = new List<XElement>();
            detailList.ForEach(detail =>
            {
                XElement rowNode = new XElement("Row",
                    new XElement("col", new XAttribute("title", L["CashX-CompanyCode"]), detail.companycode),
                    new XElement("col", new XAttribute("title", L["ReimbursementScene"]), detail.senarioname),
                    new XElement("col", new XAttribute("title", L["AdvanceDate"]), detail.rdate?.ToString("yyyy/MM/dd")),
                    new XElement("col", new XAttribute("title", L["CashX-SalaryPeriod"]), detail.summary),
                    new XElement("col", new XAttribute("title", L["CashX-Print-Bank"]), detail.bank),
                    new XElement("col", new XAttribute("title", L["PaymentMethod"]), detail.payname),
                    new XElement("col", new XAttribute("title", L["currency"]), detail.currency),
                    new XElement("col", new XAttribute("title", L["Applyamount"]), detail.amount1),
                    new XElement("col", new XAttribute("title", L["payment-amount"]), detail.amount),
                    new XElement("col", new XAttribute("title", L["Summary"]), detail.remarks)
                );
                detailNodeList.Add(rowNode);
            });
            detailNode.Add(detailNodeList);
            return detailNode;
        }
        /// <summary>
        /// CASH_UBER 表頭：申請人／方案／條件動態欄；申請人步驟嵌入 INPUTBOX／RADIOCHECK（預填 DB）。
        /// MCP：回傳 LIST（含 col 包 INPUTBOX）以及與 LIST 平級的 RADIOCHECK section 清單。
        /// </summary>
        public static IReadOnlyList<XElement> generateFormXMLForCashUBER(
            Result<UberApplicationDto> uberData,
            ApprovalFlowDto sign,
            IStringLocalizer L,
            IReadOnlyList<UberMobileSignXmlHelper.RadioOption> buslineOptions)
        {
            CashUberHeadDto uberHead = uberData?.data?.head ?? new CashUberHeadDto();
            return UberMobileSignXmlHelper.GenerateFormSections(uberHead, sign, L, buslineOptions);
        }

        /// <summary>
        /// 查詢有效交通車路線（僅供非 WIH·交通車無法搭乘的路線欄；申請原因不使用）
        /// </summary>
        private async Task<List<UberMobileSignXmlHelper.RadioOption>> LoadUberBuslineOptionsAsync()
        {
            // type='N' and deleted='false'；Value=buslineid、Label=linename
            List<BDBusLine> lines = (await _bDBuslineRepository.WithDetailsAsync())
                .AsNoTracking()
                .Where(w => w.type == "N"
                    && w.Deleted != null
                    && w.Deleted.ToLower() == "false")
                .OrderBy(w => w.OrderSeq)
                .ThenBy(w => w.LineName)
                .ToList();

            return lines
                .Where(w => !string.IsNullOrWhiteSpace(w.BuslineId))
                .Select(w => new UberMobileSignXmlHelper.RadioOption
                {
                    Value = w.BuslineId,
                    Label = string.IsNullOrWhiteSpace(w.LineName) ? w.BuslineId : w.LineName
                })
                .ToList();
        }

        /// <summary>
        /// CASH_UBER 報銷描述明細（對齊 web：billNoAndSummary／origin／destination）。
        /// </summary>
        public static XElement generateDetailXMLForCashUBER(
            string company,
            List<CashDetailDto> detailList,
            IStringLocalizer L)
        {
            return UberMobileSignXmlHelper.GenerateDetailSection(company, detailList, L, formatAmount);
        }

        /// <summary>
        /// CASH_UBER WIH 費用歸屬部門分攤明細；非 WIH 回傳 null。
        /// </summary>
        public static XElement generateShareDeptXMLForCashUBER(
            string company,
            List<CashDetailDto> detailList,
            IStringLocalizer L)
        {
            return UberMobileSignXmlHelper.GenerateShareDeptSection(company, detailList, L, formatAmount);
        }

        //Now日期转变
        public static string GetNowDateToString()
        {
            DateTime date = DateTime.Now;
            string date2 = date.ToString("yyyyMMddhhmmss");
            return date2;
        }
        //金额转换
        public static string formatAmount(decimal amount, string currency)
        {
            if (currency == "NTD")
            {
                // 台币金额，不保留小数并加入千分位
                return amount.ToString("N0");
            }
            else
            {
                // 其他金额，保留两位小数并加入千分位
                return amount.ToString("N2");
            }
        }
        public static async Task<Stream> GetFileStreamAsync(string url)
        {
            // 创建HTTPClient实例
            using (HttpClient client = new HttpClient())
            {
                // 发送GET请求并获取响应
                HttpResponseMessage response = await client.GetAsync(url);
                // 确保响应成功
                response.EnsureSuccessStatusCode();
                // 读取响应内容的流
                Stream stream = await response.Content.ReadAsStreamAsync();
                return stream;
            }
        }
        public static async Task<FileInfo> GetFileInfoFromUrlAsync(string url, string fileName)
        {
            // 创建一个临时文件名
            string tempFilePath = fileName;
            // 使用 HttpClient 下载文件
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                using (var fs = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await response.Content.CopyToAsync(fs);
                }
            }
            // 使用本地文件路径创建 FileInfo 对象
            FileInfo fileInfo = new FileInfo(tempFilePath);
            return fileInfo;
        }
        /// <summary>
        /// 測試拋送特定單據
        /// </summary>
        public async Task<string> MCPTest(string rno)
        {
            await SendMobileSignXMLData(rno);
            return "";
        }

        public void testMail(int no)
        {
            MailParam mailParam = new MailParam
            {
                company = "WAEK",
                rno = "U25112700119",
                cuser = "K24020137",
                formcode = "CASH_UBER",
                NextSign = "K24020137",
            };
            switch (no)
            {
                case 1:
                    _MailDomainService.NextLevelApprovalEmail(mailParam).Wait();
                    break;
                case 2:
                    mailParam.finishToSign = true;
                    _MailDomainService.NextLevelApprovalEmail(mailParam).Wait();
                    break;
                case 3:
                    mailParam.signUser = "K24020132";
                    _MailDomainService.RejectEmail(mailParam).Wait();
                    break;
                case 4:
                    _MailDomainService.CanceledEmail(mailParam).Wait();
                    break;
                case 5:
                    mailParam.rno = "P25070900023";
                    _MailDomainService.PayMentPendingApprovalEmail(mailParam).Wait();
                    break;
                case 6:
                    //_MailDomainService.SapErrorEmail(mailParam).Wait();
                    break;
                case 8:
                    mailParam.signUser = "K24020137";
                    _MailDomainService.RemindMail(mailParam).Wait();
                    break;
                case 7:
                    mailParam.signUser = "K24020132";
                    //_MailDomainService.SendMailToUserForPayment(mailParam, "2025/07/20").Wait();
                    break;
                case 9:
                    mailParam.finishToSign = true;
                    _MailDomainService.AgreeCreditEmail(mailParam).Wait();
                    break;
                case 10:
                    mailParam.signUser = "K24020137";
                    _MailDomainService.RejectCreditEmail(mailParam).Wait();
                    break;
                default:
                    _EmailHelper.SendEmail("ERS郵件測試：", "wiwi_wei@wistron.com", "", "Test");
                    break;
            }
        }
        /// <summary>
        /// 生成 CASH_2A 超支警告 XML
        /// </summary>
        /// <param name="detailList">明細資料</param>
        /// <param name="L">多語言本地化器</param>
        /// <returns>超支警告 XML 節點，如果沒有超支則返回 null</returns>
        public static XElement generateOverspendingWarningXMLForCash2A(List<CashDetailDto> detailList, IStringLocalizer L)
        {
            // 檢查是否有超支情況
            var detail = detailList.FirstOrDefault();
            if (detail == null || detail.overbudget == null || detail.overbudget <= 0)
            {
                return null;
            }
            // 獲取總預算和實際支出
            decimal totalBudget = detail.amount1 ?? 0;
            decimal actualExpense = detail.paymentexpense ?? 0;
            decimal overBudgetAmount = detail.overbudget ?? 0;

            var totalBudgetStr = $"{totalBudget:N2} ({detail.basecurr})";
            var actualExpenseStr = $"{actualExpense:N2} ({detail.currency})";
            var overBudgetAmountStr = $"{overBudgetAmount:N2} ({detail.currency})";

            // 生成警告訊息

            string warningMessage = string.Format(L["Overspendingwarning"],
                totalBudgetStr,
                actualExpenseStr,
                overBudgetAmountStr);

            // 創建警告節點
            XElement warningNode = new XElement("section",
                new XAttribute("title", warningMessage),
                new XAttribute("titlecolor", "red"),
                new XAttribute("titlesize", "large"),
                new XAttribute("textcolor", "red"),
                new XAttribute("textsize", "large"),
                new XAttribute("textstyle", "bold"),
                new XAttribute("type", "LIST"),
                warningMessage);
            // 欄位列有字數限制提示訊息會超過被截斷
            return warningNode;
        }

        public async Task<Result<string>> RecalllFormByMessageIds(List<string> messageIds)
        {
            string token = messageIds.Count > 0 ? await GetTokenAsync() : null;
            return await RecalllFormByMessageIds(messageIds, token);
        }

        private async Task<Result<string>> RecalllFormByMessageIds(List<string> messageIds, string token)
        {
            Result<string> result = new();
            foreach (var messageId in messageIds)
            {
                try
                {
                    MobileCancelFormRequset mobileCancelFormRequset = new MobileCancelFormRequset
                    {
                        serviceID = _configuration.GetSection("MCP:ServiceID").Value,
                        messageID = messageId
                    };
                    string datas = JsonConvert.SerializeObject(mobileCancelFormRequset);
                    _logger.LogError($"MCP:抽单参数 {datas.ToString()}");
                    HttpClient httpClient = _HttpClient.CreateClient();
                    var subscriptionKey = _configuration["MCP:Ocp-Apim-Subscription-Key"];
                    if (string.IsNullOrWhiteSpace(subscriptionKey))
                    {
                        throw new InvalidOperationException("MCP APIM subscription key is not configured.");
                    }
                    httpClient.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(token);
                    httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", subscriptionKey);
                    MobileCancelFormRespose response = await httpClient.PostHelperAsync<MobileCancelFormRespose>(_configuration.GetSection("MCP:SendMobileUrl").Value + "CancelApprovalForm", datas);
                    _logger.LogError($"MCP:抽单返回 ,Log訊息: {messageId} 回應: {response}");
                    if (response.rtnCode == 1)//抽单成功
                    {
                        result.message = "抽单成功";
                    }
                    else
                    {
                        result.status = -1;
                        result.message = "抽单失败";
                    }
                }
                catch (Exception e)
                {
                    _logger.LogError(e, result.ToString());
                    _EmailHelper.SendEmail($"ERS2.0 MCP:抽单失败", ErrorMailTo, ErrorMailcc, $"error:{e}");
                }
            }
            return result;
        }

        public async Task<string> GetTokenAsync()
        {
            var MCP = _configuration.GetSection("MCP");
            var tokenUrl = MCP["tokenUrl"];
            var clientId = MCP["client_id"];
            var clientSecret = MCP["client_secret"];
            var grantType = MCP["grant_type"];
            var scope = MCP["scope"];

            using var httpClient = _HttpClient.CreateClient();
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "grant_type", grantType },
                { "scope", scope }
            });

            using var response = await httpClient.PostAsync(tokenUrl, content);
            response.EnsureSuccessStatusCode();
            var responseStr = await response.Content.ReadAsStringAsync();
            var tokenObj = JObject.Parse(responseStr);
            var tokenType = tokenObj["token_type"]?.ToString() ?? "Bearer";
            var accessToken = tokenObj["access_token"]?.ToString();
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException("MCP token response does not contain an access token.");
            }
            return $"{tokenType} {accessToken}";
        }
    }
}
