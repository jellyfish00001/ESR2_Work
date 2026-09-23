using Abp.Application.Services;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace ERS.Data
{
    public class BankCodeSyncService : ApplicationService, IBankCodeSyncService
    {
        private ISubBankinfoRepository _SubBankInfoRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IHttpClientFactory _httpClientFactory;
        private IConfiguration _configuration;
        private Common.EmailHelper _EmailHelper;

        public BankCodeSyncService(
            ISubBankinfoRepository iSubBankInfoRepository,
            IEmployeeInfoRepository iEmployeeInfoRepository,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            Common.EmailHelper emailHelper)
        {
            _SubBankInfoRepository = iSubBankInfoRepository;
            _EmployeeInfoRepository = iEmployeeInfoRepository;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _EmailHelper = emailHelper;
        }

        public async Task DownloadBankCodeAndSync()
        {
            List<EmployeeInfo> empInfo = (await _EmployeeInfoRepository.WithDetailsAsync()).ToList();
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
            string apiUrl =_configuration.GetSection("BankInfo:apiUrl").Value;
            var accessToken = "Bearer " + token;
            string SubscriptionKey = _configuration.GetSection("BankInfo:Ocp-Apim-Subscription-Key").Value;
            var apiClient = _httpClientFactory.CreateClient();
            apiClient.DefaultRequestHeaders.Add("Authorization", accessToken);
            apiClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", SubscriptionKey);
            // 分批處理
            try{
              for (int i = 0; i < totalBatches; i++){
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
                  if (bodyArray != null){
                      if(i==0)
                        await  _SubBankInfoRepository.TruncateSubBankinfo(); //第一批時先清空資料
                      foreach (var item in bodyArray){
                          string emplid = item["EMPLID"]?.ToString();
                          var multiBankArray = item["MULTI_BANK"] as JArray;
                          if (multiBankArray != null){
                              foreach (var bank in multiBankArray){
                                  var bankInfo = new SubBankinfo{
                                      emplid = emplid,
                                      bankDesc = bank["BANK_DESC"]?.ToString(),
                                      bankId = bank["BANK_ID"]?.ToString(),
                                      bankEffdt = bank["BANK_EFFDT"]?.ToString(),
                                      currency = bank["CURRENCY"]?.ToString()
                                  };
                                  bankInfoList.Add(bankInfo);
                              }
                          }
                      }
                  }                
                  await _SubBankInfoRepository.InsertManyAsync(bankInfoList, true);
              }
            }catch(Exception ex){                
               Console.WriteLine($"GetBankinfo() Exception: {ex.Message}");
               throw;
            }

            try{
              await _SubBankInfoRepository.SyncBankinfo();
            }catch(Exception ex){
               Console.WriteLine($"SyncBankinfo() Exception: {ex.Message}");
               throw;
            }
        }
    }
}
