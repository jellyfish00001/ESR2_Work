using ERSAPP.API.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Net.Http.Headers;
using System.Text;



namespace ERSAPP.API.Services.Impl
{
	/// <summary>
	/// ERS服务类，实现IERSRService接口
	/// </summary>
	public class ERSService : IERSService
	{
		private readonly HttpClient _HttpClient;
		private readonly HttpClient _client;
		private readonly ILogger<ERSService> _logger;
		private readonly string ersapi = AppSettingsHelper.GetAppConfig("Apis:ERS");

		/// <summary>
		/// 构造函数
		/// </summary>
		/// <param name="HttpClientFactory">The HTTP client factory.</param>
		public ERSService(IHttpClientFactory HttpClientFactory, HttpClient client, ILogger<ERSService> logger)
		{
			_HttpClient = HttpClientFactory.CreateClient();
			_client = client;
			_logger = logger;
		}

        /// <summary>
        /// 发送GET请求到Smart API.
        /// </summary>
        /// <param name="path">請求路徑.</param>
        /// <param name="token">請求Token.</param>
        /// <param name="language">請求語言.</param>
        /// <param name="timezone">請求时区.</param>
        /// <returns>響應內容</returns>
        public async Task<string> ERSGet(string path, string token, string language, string timezone)
		{
			try
			{
				//生成完整的請求Url
				string url = $"{ersapi}{path}";

				//定義HttpRequestMessage
				HttpRequestMessage requestMessage = new(HttpMethod.Get, url);

				// 添加Token到请求头
				requestMessage.Headers.Add("Authorization", token.ToString());

				//添加請求語言到請求頭,為空時默認為中文       en-US,en;q=0.9
				requestMessage.Headers.Add("Accept-Language", language ?? "zh-CN,zh;q=0.9");

                //添加請求时区
                requestMessage.Headers.Add("Timezone", timezone);

                //執行調用Smart API
                HttpResponseMessage response = await _HttpClient.SendAsync(requestMessage);

				//判斷API響應的Status Code
				if (response.StatusCode == HttpStatusCode.OK)
				{
					//Status Code為200時返回響應的數據
					return await response.Content.ReadAsStringAsync();
				}
				else
				{   //Status Code不為200時返回報錯
					throw new Exception(response.ReasonPhrase?.ToString() ?? response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				//異常時返回報錯
				throw new Exception(e.Message.ToString());
			}
		}

        /// <summary>
        /// 获取ERS Minio上的发票图片
        /// </summary>
        /// <param name="path">請求路徑.</param>
        /// <param name="timezone">請求时区.</param>
        /// <returns>響應內容</returns>
        public async Task<IActionResult> ERSGetImage(string path, string timezone)
		{
			try
			{
				//定义URL对象
				string url = "";

				//判断前端给的路径是否以http或https开头
				if (path.ToUpper().StartsWith("HTTP://") || path.ToUpper().StartsWith("HTTPS://"))
				{
					//以http或https开头的路径直接调用
					url = path;
				}
				else {
					// 不以http或https开头的路径需在前面加上url
					url = $"{ersapi}{(path.StartsWith("/") ? path : "/" + path)}";
				}

				//定義HttpRequestMessage
				HttpRequestMessage requestMessage = new(HttpMethod.Get, url);

                //添加請求时区
                requestMessage.Headers.Add("Timezone", timezone);

                //執行調用Smart API
                var response = await _client.SendAsync(requestMessage);

				//判斷API響應的Status Code
				if (response.StatusCode == HttpStatusCode.OK)
				{
					// 获取响应内容
					var stream = await response.Content.ReadAsStreamAsync();

					// 返回响应内容
					return new FileStreamResult(stream, response.Content.Headers.ContentType.MediaType);
				}
				else
				{   //Status Code不為200時返回報錯
					throw new Exception(response.ReasonPhrase?.ToString() ?? response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				//異常時返回報錯
				throw new Exception(e.Message.ToString());
			}
		}

        /// <summary>
        /// 使用前端上拋的数据向Smart API指定路径发送POST请求
        /// </summary>
        /// <param name="path">請求路徑</param>
        /// <param name="token">請求Token</param>
        /// <param name="data">請求數據</param>
        /// <param name="language">請求語言.</param>
        /// <param name="timezone">請求时区.</param>
        /// <returns>響應內容</returns>
        public async Task<string> ERSPost(string path, string token, [FromBody] object data, string language, string timezone)
		{
			try
			{
				//生成完整的請求Url
				string url = $"{ersapi}{path}";

				//定義HttpRequestMessage
				HttpRequestMessage requestMessage = new(HttpMethod.Post, url);

				// 添加Token到请求头
				requestMessage.Headers.Add("Authorization", token.ToString());

				//添加請求語言到請求頭,為空時默認為中文       en-US,en;q=0.9
				requestMessage.Headers.Add("Accept-Language", language ?? "zh-CN,zh;q=0.9");

                //添加請求时区
                requestMessage.Headers.Add("Timezone", timezone);

                // 设置请求數據
                string jsonBody = data?.ToString() ?? string.Empty;
				requestMessage.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

				//執行調用Smart API
				HttpResponseMessage response = await _HttpClient.SendAsync(requestMessage);

				//判斷API響應的Status Code
				if (response.StatusCode == HttpStatusCode.OK)
				{
					//Status Code為200時返回響應的數據
					return await response.Content.ReadAsStringAsync();				}
				else
				{
					//Status Code不為200時返回報錯
					throw new Exception(response.ReasonPhrase?.ToString() ?? response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				//異常時返回報錯
				throw new Exception(e.Message.ToString());
			}
		}


        /// <summary>
        /// 使用前端上拋的数据向Smart API指定路径发送POST请求
        /// </summary>
        /// <param name="path">請求路徑</param>
        /// <param name="token">請求Token</param>
        /// <param name="data">請求數據</param>
        /// <param name="language">請求語言.</param>
        /// <param name="timezone">請求时区.</param>
        /// <returns>響應內容</returns>
        public async Task<string> ERSSubmit(string path, string token, IFormCollection data, string language, string timezone)  //[FromForm] object
		{
			try
			{
				//生成完整的請求Url
				string url = $"{ersapi}{path}";
				_logger.LogInformation($"生成請求路徑 {url}");

				//定義HttpRequestMessage
				HttpRequestMessage requestMessage = new(HttpMethod.Post, url);

				// 添加Token到请求头
				_logger.LogInformation($"添加Token到請求頭.");
				requestMessage.Headers.Add("Authorization", token.ToString());

				//添加請求語言到請求頭,為空時默認為中文       en-US,en;q=0.9
				requestMessage.Headers.Add("Accept-Language", language ?? "zh-CN,zh;q=0.9");

                //添加請求时区
                requestMessage.Headers.Add("Timezone", timezone);

                // 设置请求數據
                string jsonBody = data?.ToString() ?? string.Empty;
				var content = new MultipartFormDataContent();

				_logger.LogInformation($"獲取請求數據中的file.");
				foreach (var file in data.Files)
				{
					_logger.LogInformation($"處理文件 {file.Name}");

					// 创建 StreamContent 用于文件内容
					var fileStreamContent = new StreamContent(file.OpenReadStream());
					fileStreamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

					// 添加文件到 MultipartFormDataContent
					_logger.LogInformation($"添加文件到 content");
					content.Add(fileStreamContent, file.Name, file.FileName);
				}

				_logger.LogInformation($"獲取請求數據中的字符串.");
				foreach (var key in data.Keys)
				{
					_logger.LogInformation($"處理字符串: {key}");
					if (data.TryGetValue(key, out var value))
					{
						_logger.LogInformation($"根據字符串讀取Value: {value}");

						_logger.LogInformation($"將key與value添加到content");
						content.Add(new StringContent(value), key);
					}
				}

				requestMessage.Content = content;

				//執行調用Smart API
				_logger.LogInformation($"發送請求到Smarrt ERS API.");
				HttpResponseMessage response = await _HttpClient.SendAsync(requestMessage);

				//判斷API響應的Status Code
				if (response.StatusCode == HttpStatusCode.OK)
				{
					//Status Code為200時返回響應的數據
					return await response.Content.ReadAsStringAsync();
				}
				else
				{
					//Status Code不為200時返回報錯
					throw new Exception(response.ReasonPhrase?.ToString() ?? response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				//異常時返回報錯
				throw new Exception(e.Message.ToString());
			}
		}


        /// <summary>
        /// 使用前端上拋的数据向Smart API指定路径发送PUT请求
        /// </summary>
        /// <param name="path">請求路徑.</param>
        /// <param name="token">請求Token.</param>
        /// <param name="data">請求數據.</param>
        /// <param name="language">請求語言.</param>
        /// <param name="timezone">請求时区.</param>
        /// <returns>響應內容.</returns>
        public async Task<string> ERSPut(string path, string token, [FromBody] object data, string language, string timezone)
		{
			try
			{
				//生成完整的請求Url
				string url = $"{ersapi}{path}";

				//定義HttpRequestMessage
				HttpRequestMessage requestMessage = new(HttpMethod.Put, url);

				// 添加Token到请求头
				requestMessage.Headers.Add("Authorization", token.ToString());

				//添加請求語言到請求頭,為空時默認為中文       en-US,en;q=0.9
				requestMessage.Headers.Add("Accept-Language", language ?? "zh-CN,zh;q=0.9");

                //添加請求时区
                requestMessage.Headers.Add("Timezone", timezone);

                // 设置请求數據
                string jsonBody = data?.ToString() ?? string.Empty;
				requestMessage.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

				//執行調用Smart API
				HttpResponseMessage response = await _HttpClient.SendAsync(requestMessage);

				//判斷API響應的Status Code
				if (response.StatusCode == HttpStatusCode.OK)
				{
					//Status Code為200時返回響應的數據
					return await response.Content.ReadAsStringAsync();
				}
				else
				{
					//Status Code不為200時返回報錯
					throw new Exception(response.ReasonPhrase?.ToString() ?? response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				//異常時返回報錯
				throw new Exception(e.Message.ToString());
			}
		}

        /// <summary>
        /// 發送Delete請求到Smart API.
        /// </summary>
        /// <param name="path">請求路徑.</param>
        /// <param name="token">請求token.</param>
        /// <param name="language">請求語言.</param>
        /// <param name="timezone">請求时区.</param>
        /// <returns>響應內容.</returns>
        public async Task<string> ERSDelete(string path, string token, string language, string timezone)
		{
			try
			{
				//生成完整的請求Url
				string url = $"{ersapi}{path}";

				//定義HttpRequestMessage
				HttpRequestMessage requestMessage = new(HttpMethod.Delete, url);

				// 添加Token到请求头
				requestMessage.Headers.Add("Authorization", token.ToString());

				//添加請求語言到請求頭,為空時默認為中文       en-US,en;q=0.9
				requestMessage.Headers.Add("Accept-Language", language ?? "zh-CN,zh;q=0.9");

                //添加請求时区
                requestMessage.Headers.Add("Timezone", timezone);

                //執行調用Smart API
                HttpResponseMessage response = await _HttpClient.SendAsync(requestMessage);

				//判斷API響應的Status Code
				if (response.StatusCode == HttpStatusCode.OK)
				{
					//Status Code為200時返回響應的數據
					return await response.Content.ReadAsStringAsync();
				}
				else
				{
					//Status Code不為200時返回報錯
					throw new Exception(response.ReasonPhrase?.ToString() ?? response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				//異常時返回報錯
				throw new Exception(e.Message.ToString());
			}
		}
	}

}