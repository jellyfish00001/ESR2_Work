using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using Volo.Abp.Uow;

namespace ERS.DomainServices
{
    /// <summary>
    /// 客戶主檔訂閱同步
    /// </summary>
    public class VcfCustomerSyncDomainService : CommonDomainService, IVcfCustomerSyncDomainService
    {
        private readonly ISubSdCustomerRepository _subSdCustomerRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IERSUtilityDomainService _iersUtilityDomainService;

        public VcfCustomerSyncDomainService(
            ISubSdCustomerRepository subSdCustomerRepository,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IUnitOfWorkManager unitOfWorkManager,
            IERSUtilityDomainService iersUtilityDomainService)
        {
            _subSdCustomerRepository = subSdCustomerRepository;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _unitOfWorkManager = unitOfWorkManager;
            _iersUtilityDomainService = iersUtilityDomainService;
        }

        /// <summary>
        /// 自訂閱 API 寫入 sub_sd_customer 後 CALL procedure 更新主表
        /// </summary>
        public async Task DownloadAndSync()
        {
            // 設定檢查：缺任一必填即略過，避免 Job 其他步驟連帶失敗
            string tokenUrl = _configuration.GetSection("VcfCustomer:tokenUrl").Value;
            string apiUrl = _configuration.GetSection("VcfCustomer:apiUrl").Value;
            string clientId = _configuration.GetSection("VcfCustomer:client_id").Value;
            string clientSecret = _configuration.GetSection("VcfCustomer:client_secret").Value;
            string grantType = _configuration.GetSection("VcfCustomer:grant_type").Value;
            string header = _configuration.GetSection("VcfCustomer:header").Value;
            string headerkey = _configuration.GetSection("VcfCustomer:headerkey").Value;

            if (string.IsNullOrWhiteSpace(tokenUrl)
                || string.IsNullOrWhiteSpace(apiUrl)
                || string.IsNullOrWhiteSpace(clientId)
                || string.IsNullOrWhiteSpace(clientSecret)
                || string.IsNullOrWhiteSpace(headerkey))
            {
                Console.WriteLine("VcfCustomer sync skipped: required settings are empty");
                await _iersUtilityDomainService.SendMessageToTeams(
                    "VcfCustomer同步略過",
                    "VcfCustomer 連線設定尚未完整",
                    isError: false);
                return;
            }

            if (string.IsNullOrWhiteSpace(grantType))
            {
                grantType = "client_credentials";
            }

            if (string.IsNullOrWhiteSpace(header))
            {
                header = "Ocp-Apim-Subscription-Key";
            }

            string bearerToken;
            try
            {
                // OAuth client_credentials 換 Bearer token
                bearerToken = await GetAccessTokenAsync(tokenUrl, clientId, clientSecret, grantType);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"VcfCustomer token Exception: {ex.Message}");
                await _iersUtilityDomainService.SendMessageToTeams("VcfCustomer取得Token失敗", ex.Message, isError: true);
                throw;
            }

            // sub_sd_customer 僅三欄，改為全量同步
            string initialPageUrl = BuildInitialApiUrl(apiUrl, null);
            Console.WriteLine("VcfCustomer sync mode: full (sub_sd_customer)");

            int totalFetched = 0;
            try
            {
                totalFetched = await FetchAndUpsertAllPagesAsync(
                    initialPageUrl,
                    apiUrl,
                    bearerToken,
                    header,
                    headerkey);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"VcfCustomer HTTP Exception: {ex.Message}");
                await _iersUtilityDomainService.SendMessageToTeams("VcfCustomer同步失敗", ex.Message, isError: true);
                throw;
            }

            if (totalFetched == 0)
            {
                Console.WriteLine("VcfCustomer API returned 0 rows, continue SyncToMain from existing sub_sd_customer");
            }

            try
            {
                using (var syncUow = _unitOfWorkManager.Begin())
                {
                    await _subSdCustomerRepository.SyncToMain();
                    await syncUow.CompleteAsync();
                }

                string summary = totalFetched == 0
                    ? "查詢無新資料，已執行 procedure 同步主表"
                    : $"寫入 sub_sd_customer rows={totalFetched}，已執行 procedure 同步主表";
                await _iersUtilityDomainService.SendMessageToTeams(
                    "VcfCustomer同步完成",
                    summary,
                    isError: false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"VcfCustomer SyncToMain Exception: {ex.Message}");
                await _iersUtilityDomainService.SendMessageToTeams("VcfCustomer同步主表失敗", ex.Message, isError: true);
                throw;
            }
        }

        /// <summary>
        /// 以 client credentials 取得 Bearer token
        /// </summary>
        private async Task<string> GetAccessTokenAsync(
            string tokenUrl,
            string clientId,
            string clientSecret,
            string grantType)
        {
            var formData = new[]
            {
                new KeyValuePair<string, string>("grant_type", grantType),
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("client_secret", clientSecret)
            };

            var tokenClient = _httpClientFactory.CreateClient();
            var requestContent = new FormUrlEncodedContent(formData);
            var tokenResponse = await tokenClient.PostAsync(tokenUrl, requestContent);
            tokenResponse.EnsureSuccessStatusCode();

            string tokenResponseContent = await tokenResponse.Content.ReadAsStringAsync();
            using JsonDocument responseJson = JsonDocument.Parse(tokenResponseContent);
            return responseJson.RootElement.GetProperty("access_token").GetString();
        }

        /// <summary>
        /// 依暫存水位組 OData 查詢 URL；無水位則全量
        /// </summary>
        private static string BuildInitialApiUrl(string apiUrl, DateTime? watermark)
        {
            if (!watermark.HasValue)
            {
                return apiUrl;
            }

            string watermarkText = watermark.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
            string filter = $"last_update gt {watermarkText}";
            string query = "$filter=" + Uri.EscapeDataString(filter);

            if (apiUrl.Contains('?', StringComparison.Ordinal))
            {
                return apiUrl + "&" + query;
            }

            return apiUrl + "?" + query;
        }

        /// <summary>
        /// 分頁取得 OData 並逐頁 upsert 至 sub_sd_customer
        /// </summary>
        private async Task<int> FetchAndUpsertAllPagesAsync(
            string initialPageUrl,
            string apiUrl,
            string bearerToken,
            string headerName,
            string headerKey)
        {
            int totalFetched = 0;
            string pageUrl = initialPageUrl;
            string apiUrlRoot = GetApiUrlRoot(apiUrl);
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromMinutes(30);

            while (!string.IsNullOrWhiteSpace(pageUrl))
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, pageUrl);
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + bearerToken);
                request.Headers.TryAddWithoutValidation(headerName, headerKey);
                request.Headers.TryAddWithoutValidation("Accept", "application/json");

                HttpResponseMessage response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();

                string responseString = await response.Content.ReadAsStringAsync();
                List<SubSdCustomer> pageRows = ParseODataValueArray(responseString);

                if (pageRows.Count > 0)
                {
                    using (var insertUow = _unitOfWorkManager.Begin())
                    {
                        await _subSdCustomerRepository.UpsertByKunnrAsync(pageRows);
                        await insertUow.CompleteAsync();
                    }
                }

                totalFetched += pageRows.Count;
                Console.WriteLine($"VcfCustomer page fetched={pageRows.Count}, total={totalFetched}");

                JObject root = JObject.Parse(responseString);
                string nextLink = root["@nextLink"]?.ToString();
                pageUrl = ResolveNextPageUrl(apiUrlRoot, nextLink);
            }

            return totalFetched;
        }

        /// <summary>
        /// 解析 OData value 陣列（KUNNR／NAME1／KTOKD）
        /// </summary>
        private static List<SubSdCustomer> ParseODataValueArray(string responseString)
        {
            var result = new List<SubSdCustomer>();
            if (string.IsNullOrWhiteSpace(responseString))
            {
                return result;
            }

            JToken root = JToken.Parse(responseString);
            JArray bodyArray = root["value"] as JArray;
            if (bodyArray == null)
            {
                bodyArray = root as JArray;
            }
            if (bodyArray == null)
            {
                bodyArray = root["body"] as JArray;
            }
            if (bodyArray == null)
            {
                bodyArray = root["data"] as JArray;
            }
            if (bodyArray == null)
            {
                return result;
            }

            foreach (JToken item in bodyArray)
            {
                string kunnr = ReadString(item, "KUNNR", "kunnr", "customer_code", "CUSTOMER_CODE", "CustomerCode");
                if (string.IsNullOrWhiteSpace(kunnr))
                {
                    continue;
                }

                result.Add(new SubSdCustomer
                {
                    KUNNR = kunnr.Trim(),
                    NAME1 = ReadString(item, "NAME1", "name1", "customer_name1", "CUSTOMER_NAME1", "customer_name"),
                    KTOKD = ReadString(item, "KTOKD", "ktokd", "acct_group", "ACCT_GROUP")
                });
            }

            return result;
        }

        /// <summary>
        /// 取得 API 路徑根目錄供 nextLink 拼接
        /// </summary>
        private static string GetApiUrlRoot(string apiUrl)
        {
            int queryIndex = apiUrl.IndexOf('?', StringComparison.Ordinal);
            string path = queryIndex >= 0 ? apiUrl.Substring(0, queryIndex) : apiUrl;
            int lastSlash = path.LastIndexOf('/');
            if (lastSlash < 0)
            {
                return path;
            }

            return path.Substring(0, lastSlash + 1);
        }

        /// <summary>
        /// 將 OData nextLink 轉為完整 URL
        /// </summary>
        private static string ResolveNextPageUrl(string apiUrlRoot, string nextLink)
        {
            if (string.IsNullOrWhiteSpace(nextLink))
            {
                return null;
            }

            if (nextLink.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || nextLink.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return nextLink;
            }

            return apiUrlRoot + nextLink.TrimStart('/');
        }

        /// <summary>
        /// 依候選欄位名依序取值
        /// </summary>
        private static string ReadString(JToken item, params string[] names)
        {
            foreach (string name in names)
            {
                JToken token = item[name];
                if (token != null && token.Type != JTokenType.Null)
                {
                    return token.ToString();
                }
            }

            return null;
        }

        /// <summary>
        /// 讀取日期欄位；無法解析時回傳 null
        /// </summary>
        private static DateTime? ReadDateTime(JToken item, params string[] names)
        {
            string raw = ReadString(item, names);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime value))
            {
                return value;
            }

            return null;
        }
    }
}
