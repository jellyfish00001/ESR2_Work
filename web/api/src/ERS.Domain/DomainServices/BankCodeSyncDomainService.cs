using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace ERS.DomainServices
{
    public class BankCodeSyncDomainService : CommonDomainService, IBankCodeSyncDomainService
    {
        private readonly ISubBankinfoRepository _SubBankInfoRepository;
        private readonly IEmployeeInfoRepository _EmployeeInfoRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BankCodeSyncDomainService> _logger;
        private readonly Common.EmailHelper _EmailHelper;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private IERSUtilityDomainService _IERSUtilityDomainService;

        public BankCodeSyncDomainService(
            ISubBankinfoRepository iSubBankInfoRepository,
            IEmployeeInfoRepository iEmployeeInfoRepository,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<BankCodeSyncDomainService> logger,
            Common.EmailHelper emailHelper,
            IUnitOfWorkManager unitOfWorkManager,
            IERSUtilityDomainService IERSUtilityDomainService)
        {
            _SubBankInfoRepository = iSubBankInfoRepository;
            _EmployeeInfoRepository = iEmployeeInfoRepository;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
            _EmailHelper = emailHelper;
            _unitOfWorkManager = unitOfWorkManager;
            _IERSUtilityDomainService = IERSUtilityDomainService;
        }

        public async Task DownloadBankCodeAndSync()
        {
            List<EmployeeInfo> empInfo;
            using (var uow = _unitOfWorkManager.Begin())
            {
                empInfo = await (await _EmployeeInfoRepository.WithDetailsAsync())
                                       .Where(e => e.termination_dt == null)
                                       .AsNoTracking()
                                       .ToListAsync();
                await uow.CompleteAsync();
            }

            if (empInfo == null || empInfo.Count == 0)
                return;

            int batchSize = int.Parse(_configuration.GetSection("BankInfo:BatchSize").Value); //每批處理數量
            int totalRecords = empInfo.Count;
            int totalBatches = (int)Math.Ceiling((double)totalRecords / batchSize); //分多少批處理

            /****需要先取得token****/
            string tokenUrl = _configuration.GetSection("BankInfo:tokenUrl").Value;
            string client_id = _configuration.GetSection("BankInfo:client_id").Value;
            string client_secret = _configuration.GetSection("BankInfo:client_secret").Value;
            string grant_type = _configuration.GetSection("BankInfo:grant_type").Value;
            string scope = _configuration.GetSection("BankInfo:scope").Value;

            var formData = new[]    {
                new KeyValuePair<string, string>("client_id", client_id),
                new KeyValuePair<string, string>("client_secret", client_secret),
                new KeyValuePair<string, string>("grant_type", grant_type),
                new KeyValuePair<string, string>("scope", scope)
            };

            var tokenClient = _httpClientFactory.CreateClient();
            var requestContent = new FormUrlEncodedContent(formData);
            var tokenResponse = await tokenClient.PostAsync(tokenUrl, requestContent);
            tokenResponse.EnsureSuccessStatusCode();
            var tokenResponseContent = await tokenResponse.Content.ReadAsStringAsync();
            var responseJson = JsonDocument.Parse(tokenResponseContent);
            var token = responseJson.RootElement.GetProperty("access_token").GetString();

            /****取得BankInfo****/
            string apiUrl = _configuration.GetSection("BankInfo:apiUrl").Value;
            var accessToken = "Bearer " + token;
            string SubscriptionKey = _configuration.GetSection("BankInfo:Ocp-Apim-Subscription-Key").Value;
            var apiClient = _httpClientFactory.CreateClient();
            apiClient.Timeout = TimeSpan.FromMinutes(100);  // 設定100分鐘！
            apiClient.DefaultRequestHeaders.Add("Authorization", accessToken);
            apiClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", SubscriptionKey);
            // 分批處理
            try
            {
                var processedCount = 0;
                for (int i = 0; i < totalBatches; i++)
                {
                    var batchEmplIds = empInfo
                        .Skip(i * batchSize)
                        .Take(batchSize)
                        .Select(e => e.emplid)
                        .ToList();
                    var body = new StringContent(System.Text.Json.JsonSerializer.Serialize(batchEmplIds), System.Text.Encoding.UTF8, "application/json");
                    var response = await apiClient.PostAsync(apiUrl, body);
                    response.EnsureSuccessStatusCode();
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var jObject = JObject.Parse(responseContent);
                    var bodyArray = jObject["body"] as JArray;
                    var bankInfoList = new List<SubBankinfo>();
                    if (bodyArray != null)
                    {
                        if (i == 0)
                            using (var clearUow = _unitOfWorkManager.Begin())
                            {
                                await _SubBankInfoRepository.TruncateSubBankinfo(); //第一批時先清空資料
                                await clearUow.CompleteAsync();
                            }
                        foreach (var item in bodyArray)
                        {
                            string emplid = item["EMPLID"]?.ToString();
                            var multiBankArray = item["MULTI_BANK"] as JArray;
                            if (multiBankArray != null)
                            {
                                foreach (var bank in multiBankArray)
                                {
                                    var bankInfo = new SubBankinfo
                                    {
                                        emplid = emplid,
                                        bankDesc = bank["BANK_DESC"]?.ToString(),
                                        bankId = bank["BANK_ID"]?.ToString(),
                                        bankEffdt = bank["BANK_EFFDT"]?.ToString(),
                                        currency = bank["CURRENCY"]?.ToString(),
                                        cdate = DateTime.Now
                                    };
                                    bankInfoList.Add(bankInfo);
                                }
                            }
                        }
                    }
                    using (var insertUow = _unitOfWorkManager.Begin())
                    {
                        await _SubBankInfoRepository.InsertManyAsync(bankInfoList, true);
                        await _unitOfWorkManager.Current.SaveChangesAsync();  // 明確 save
                        await insertUow.CompleteAsync();
                    }

                    processedCount += batchEmplIds.Count;
                    _logger.LogInformation(
                        "BankInfo批次處理完成：第 {CurrentBatch}/{TotalBatches} 批，本次處理 {BatchCount} 筆員工，累計處理 {ProcessedCount}/{TotalRecords} 筆員工，本次寫入 {InsertedCount} 筆銀行資料",
                        i + 1,
                        totalBatches,
                        batchEmplIds.Count,
                        processedCount,
                        totalRecords,
                        bankInfoList.Count);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetBankinfo() Exception: {ex.Message}");
                await _IERSUtilityDomainService.SendMessageToTeams("BankInfo同步失敗", ex.Message, isError: true);
                throw;
            }

            try
            {
                using (var syncUow = _unitOfWorkManager.Begin())
                {
                    await _SubBankInfoRepository.SyncBankinfo();
                    await syncUow.CompleteAsync();
                }
                await _IERSUtilityDomainService.SendMessageToTeams("SubBankInfo同步完成", "SubBankInfo同步完成");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SyncBankinfo() Exception: {ex.Message}");
                await _IERSUtilityDomainService.SendMessageToTeams("SubBankInfo同步失敗", ex.Message, isError: true);
                throw;
            }
        }
    }
}
