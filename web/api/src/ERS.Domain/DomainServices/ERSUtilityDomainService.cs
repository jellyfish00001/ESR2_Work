using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ERS.IDomainServices;
using Microsoft.Extensions.Configuration;

namespace ERS.DomainServices
{
    public class ERSUtilityDomainService : IERSUtilityDomainService
    {
        private IConfiguration _configuration;

        private IHttpClientFactory _HttpClient;

        public ERSUtilityDomainService(
            IConfiguration configuration,
            IHttpClientFactory HttpClient
        )
        {
            _configuration = configuration;

            _HttpClient = HttpClient;
        }

        public async Task SendMessageToTeams(string title, string message, bool isError = false)
        {
            string apiUrl = _configuration.GetSection("Teams:url").Value;
            string version = _configuration.GetSection("Teams:version").Value;

            if (string.IsNullOrWhiteSpace(apiUrl) || !Uri.TryCreate(apiUrl, UriKind.Absolute, out var teamsUri))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(version))
            {
                version = "1.2";
            }

            var httpClient = _HttpClient.CreateClient();
            string textColor = isError ? "Attention" : "Default";

            // 定义Adaptive Card内容
            var body = new
            {
                Schema = "http://adaptivecards.io/schemas/adaptive-card.json",
                type = "AdaptiveCard",
                version = version,
                body = new object[]
                {
                    new
                    {
                        type = "TextBlock",
                        text = title,
                        weight = "Bolder",
                        size = "Medium",
                        color = textColor
                    },
                    new
                    {
                        type = "TextBlock",
                        text =  message,
                        wrap = true,
                        color = textColor
                    },
                    new
                    {
                        type = "TextBlock",
                        text = "此消息由系統發出",
                        wrap = true
                    }
                }
            };

            // 定义Teams消息内容
            var httpMessage = new
            {
                type = "message",
                attachments = new[]
                {
                    new
                    {
                        contentType = "application/vnd.microsoft.card.adaptive",
                        content = body
                    }
                }
            };
            // 转换为 JSON
            string jsonMessage = JsonSerializer.Serialize(httpMessage, new JsonSerializerOptions
            {
                WriteIndented = true  // 格式化 JSON
            });

            // 序列化为 JSON
            var jsonContent = new StringContent(jsonMessage, Encoding.UTF8, "application/json");

            // 发送 POST 请求
            await httpClient.PostAsync(teamsUri, jsonContent);
        }
    }
}
