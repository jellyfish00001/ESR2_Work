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
        private readonly ISubVcfCustomerRepository _subVcfCustomerRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IERSUtilityDomainService _iersUtilityDomainService;

        public VcfCustomerSyncDomainService(
            ISubVcfCustomerRepository subVcfCustomerRepository,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IUnitOfWorkManager unitOfWorkManager,
            IERSUtilityDomainService iersUtilityDomainService)
        {
            _subVcfCustomerRepository = subVcfCustomerRepository;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _unitOfWorkManager = unitOfWorkManager;
            _iersUtilityDomainService = iersUtilityDomainService;
        }

        /// <summary>
        /// 自訂閱 API 增量寫入 sub_vcf_customer 後 CALL procedure 更新主表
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

            DateTime? watermark;
            using (var uow = _unitOfWorkManager.Begin())
            {
                // sub 表最大 last_update 作為增量水位（null = 首次全量）
                watermark = await _subVcfCustomerRepository.GetMaxLastUpdateAsync();
                await uow.CompleteAsync();
            }

            string initialPageUrl = BuildInitialApiUrl(apiUrl, watermark);
            bool isFullSync = !watermark.HasValue;
            Console.WriteLine(isFullSync
                ? "VcfCustomer sync mode: full (sub_vcf_customer has no last_update)"
                : $"VcfCustomer sync mode: incremental, watermark={watermark:O}");

            int totalFetched = 0;
            try
            {
                // 分頁呼叫訂閱 API，逐頁 upsert 至 sub_vcf_customer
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
                // API 無增量時仍執行 procedure，補齊主表
                Console.WriteLine("VcfCustomer API returned 0 rows, continue SyncToMain from existing sub_vcf_customer");
            }

            try
            {
                // CALL procedure，sub → ar_sys_vcf_customer
                using (var syncUow = _unitOfWorkManager.Begin())
                {
                    await _subVcfCustomerRepository.SyncToMain();
                    await syncUow.CompleteAsync();
                }

                string summary = totalFetched == 0
                    ? "增量查詢無新資料，已執行 procedure 同步主表"
                    : $"寫入 sub_vcf_customer rows={totalFetched}，已執行 procedure 同步主表";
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
        /// 分頁取得 OData 並逐頁 upsert 至 sub_vcf_customer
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
                List<SubVcfCustomer> pageRows = ParseODataValueArray(responseString);

                if (pageRows.Count > 0)
                {
                    using (var insertUow = _unitOfWorkManager.Begin())
                    {
                        await _subVcfCustomerRepository.UpsertByCustomerCodeAsync(pageRows);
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
        /// 解析 OData value 陣列
        /// </summary>
        private static List<SubVcfCustomer> ParseODataValueArray(string responseString)
        {
            var result = new List<SubVcfCustomer>();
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
                string customerCode = ReadString(item, "customer_code", "CUSTOMER_CODE", "CustomerCode");
                if (string.IsNullOrWhiteSpace(customerCode))
                {
                    continue;
                }

                result.Add(new SubVcfCustomer
                {
                    customer_code = customerCode.Trim(),
                    customer_name1 = ReadString(item, "customer_name1", "CUSTOMER_NAME1", "CustomerName1", "customer_name"),
                    customer_name2 = ReadString(item, "customer_name2", "CUSTOMER_NAME2"),
                    customer_name3 = ReadString(item, "customer_name3", "CUSTOMER_NAME3"),
                    customer_name4 = ReadString(item, "customer_name4", "CUSTOMER_NAME4"),
                    acct_group = ReadString(item, "acct_group", "ACCT_GROUP"),
                    city = ReadString(item, "city", "CITY"),
                    corp_group = ReadString(item, "corp_group", "CORP_GROUP"),
                    country_code = ReadString(item, "country_code", "COUNTRY_CODE"),
                    cty_key = ReadString(item, "cty_key", "CTY_KEY"),
                    customer_add1 = ReadString(item, "customer_add1", "CUSTOMER_ADD1"),
                    customer_add2 = ReadString(item, "customer_add2", "CUSTOMER_ADD2"),
                    customer_add3 = ReadString(item, "customer_add3", "CUSTOMER_ADD3"),
                    customer_add4 = ReadString(item, "customer_add4", "CUSTOMER_ADD4"),
                    customer_add5 = ReadString(item, "customer_add5", "CUSTOMER_ADD5"),
                    e_invoice_type = ReadString(item, "e_invoice_type", "E_INVOICE_TYPE"),
                    email = ReadString(item, "email", "EMAIL"),
                    house_number = ReadString(item, "house_number", "HOUSE_NUMBER"),
                    lang_key = ReadString(item, "lang_key", "LANG_KEY"),
                    phone1 = ReadString(item, "phone1", "PHONE1"),
                    phone2 = ReadString(item, "phone2", "PHONE2"),
                    post_code = ReadString(item, "post_code", "POST_CODE"),
                    pre_customer_code = ReadString(item, "pre_customer_code", "PRE_CUSTOMER_CODE"),
                    region = ReadString(item, "region", "REGION"),
                    search_term1 = ReadString(item, "search_term1", "SEARCH_TERM1"),
                    search_term2 = ReadString(item, "search_term2", "SEARCH_TERM2"),
                    time_zone = ReadString(item, "time_zone", "TIME_ZONE"),
                    trade_partner = ReadString(item, "trade_partner", "TRADE_PARTNER"),
                    undeliverable = ReadString(item, "undeliverable", "UNDELIVERABLE"),
                    vat_no = ReadString(item, "vat_no", "VAT_NO"),
                    vendor_code = ReadString(item, "vendor_code", "VENDOR_CODE"),
                    last_update = ReadDateTime(item, "last_update", "LAST_UPDATE")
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
