using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace ERS.Common
{
    public class IDMHelper : IScopedDependency
    {
        private IConfiguration _configuration;
        private IHttpClientFactory _httpClient;

        public IDMHelper() { }

        public IDMHelper(IConfiguration Configuretion, IHttpClientFactory HttpClient)
        {
            _configuration = Configuretion;
            _httpClient = HttpClient;
        }

        public virtual async Task<IList<string>> GetDataScopeByCompany(string user, string token)
        {
            HttpClient httpClient = _httpClient.CreateClient();
            if (httpClient != null)
                httpClient.DefaultRequestHeaders.Add("Authorization", token);
            FormUrlEncodedContent datap = new FormUrlEncodedContent(new List<KeyValuePair<string, string>>
        {
            KeyValuePair.Create<string, string>("userId", user),
            KeyValuePair.Create<string, string>("permissionRequired", _configuration.GetSection("IDM:DataScopeSitePermission").Value)
        });
            HttpResponseMessage response = httpClient.PostAsync($"{_configuration.GetSection("IDM:DataScopeAPI").Value}?userId={user}&permissionRequired={_configuration.GetSection("IDM:DataScopeSitePermission").Value}", datap).Result;
            Console.WriteLine($"get companyCode:(status:{response.StatusCode.ToString()}),user:{user}");
            if (response.StatusCode != HttpStatusCode.OK)
                return null;
            string _result = await response.Content.ReadAsStringAsync();

            if (!string.IsNullOrEmpty(_result))
            {
                Dictionary<string, List<string>> data = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(_result);
                return data["company"];
            }
            return new List<string>();
        }

        public static async Task<TokenResponse> GetIDMTokenAsync(string authorityUrl)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    // 构建请求参数
                    var tokenRequestParams = new Dictionary<string, string>
                    {
                        { "grant_type", "client_credentials" },
                        { "client_id", "ElectronicDoc" },
                        { "client_secret", "secret" },
                        { "scope", "api1" }
                    };

                    // 设置 Header 和请求内容
                    var requestContent = new FormUrlEncodedContent(tokenRequestParams);
                    var requestMessage = new HttpRequestMessage(HttpMethod.Post, authorityUrl)
                    {
                        Content = requestContent
                    };

                    var response = await httpClient.SendAsync(requestMessage);
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception("IDM token获取失败: " +
                            response.StatusCode + " - " + response.ReasonPhrase);
                    }

                    var content = await response.Content.ReadAsStringAsync();
                    var tokenData = System.Text.Json.JsonSerializer.Deserialize<TokenResponse>(content);

                    if (tokenData == null || string.IsNullOrEmpty(tokenData.AccessToken))
                    {
                        throw new Exception("IDM token获取失败: 返回数据无法解析");
                    }

                    return tokenData;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("获取IDM token时发生错误: " + ex.Message, ex);
            }
        }

        public class TokenResponse
        {
            [System.Text.Json.Serialization.JsonPropertyName("access_token")]
            public string AccessToken { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("token_type")]
            public string TokenType { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("scope")]
            public string Scope { get; set; }
        }
    }
}

