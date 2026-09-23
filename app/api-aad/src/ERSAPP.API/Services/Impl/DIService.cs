using ERSAPP.API.Models.Entities.Common;
using ERSAPP.API.Models.Entities.Result;
using ERSAPP.API.Utilities;
using Newtonsoft.Json.Linq;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

using System.Drawing.Imaging;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;


namespace ERSAPP.API.Services.Impl
{
	/// <summary>
	/// DI服务类，实现IDIRService接口
	/// </summary>
	public class DIService: IDIService
	{
		private readonly HttpClient _HttpClientFactory;
		private readonly HttpClient _HttpClient;
		private readonly IJWTService _JWTService;
		private readonly ILogger<DIService> _logger;
		private readonly string _ersapi = AppSettingsHelper.GetAppConfig("Apis:ERS");
		private readonly string _qrcodeapi = AppSettingsHelper.GetAppConfig("QRCodeScan:Url");
		private readonly DIConfig DIConfig = new()
		{
			url = AppSettingsHelper.GetAppConfig("DIService:Url"),
			method = AppSettingsHelper.GetAppConfig("DIService:Method"),
			clientId = AppSettingsHelper.GetAppConfig("DIService:ClientId")
		};


		/// <summary>
		/// 构造函数
		/// </summary>
		/// <param name="HttpClientFactory"></param>
		/// <param name="httpClient"></param>
		/// <param name="jWTService"></param>
		public DIService(IHttpClientFactory HttpClientFactory, HttpClient httpClient, IJWTService jWTService, ILogger<DIService> logger)
		{
			_HttpClientFactory = HttpClientFactory.CreateClient();
			_HttpClient = httpClient;
			_JWTService = jWTService;
			_logger = logger;

		}



		/// <summary>
		///	解析发票文件上的QR Code
		/// </summary>
		/// <param name="file">上传的发票文件</param>
		/// <returns>解析结果</returns>
		public async Task<string> AnalysisQRCode(IFormFile file)
		{
			try
			{
				HttpRequestMessage requestMessage = new(HttpMethod.Post, _qrcodeapi);

				MemoryStream stream = new();
				await file.CopyToAsync(stream);
				stream.Seek(0, SeekOrigin.Begin);

				MultipartFormDataContent multipartContent = new();
				StreamContent fileContent = new(stream);
				fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
				multipartContent.Add(fileContent, "file", file.FileName);

				requestMessage.Content = multipartContent;

				HttpResponseMessage response = await _HttpClientFactory.SendAsync(requestMessage);
				if (response.StatusCode == HttpStatusCode.OK)
				{
					string res = await response.Content.ReadAsStringAsync();
					Result<IList<string>> result = JsonSerializer.Deserialize<Result<IList<string>>>(res) ?? new Result<IList<string>>();

					return result != null && result.data != null && result.data.Count > 0 ? result.data[0] : string.Empty;
				}
				else
				{
					throw new Exception(response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				throw new Exception(e.Message?.ToString());
			}
		}


		/// <summary>
		/// 根据发票文件读取ERS发票池信息
		/// </summary>
		/// <param name="file">上传的发票文件</param>
		/// <param name="token">授权令牌</param>
		/// <param name="language">請求語言</param>
		/// <param name="emplid"></param>
		/// <returns>读取结果</returns>
		public async Task<string> ERSInvoiceRead(IFormFile file, string token, string language, string emplid)
		{
			try
			{
				string url = $"{_ersapi}/api/invoice/read";

				HttpRequestMessage requestMessage = new(HttpMethod.Post, url);

				// 添加Token到请求头
				requestMessage.Headers.Add("Authorization", token);

				//添加請求語言到請求頭,為空時默認為中文       en-US,en;q=0.9
				requestMessage.Headers.Add("Accept-Language", language ?? "zh-CN,zh;q=0.9");

				var multipartContent = new MultipartFormDataContent();
				var fileContent = new StreamContent(IsImageFile(file) ? ReduceImageQuality(file) : file.OpenReadStream());

				fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
				{
					Name = "file",
					FileName = file.FileName
				};
				fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
				multipartContent.Add(fileContent);

				requestMessage.Content = multipartContent;

				DateTime start = DateTime.Now;
				_logger.LogInformation($"發送請求信息 {start.ToString("yyyy-MM-dd HH:mm:ss")}.");
				HttpResponseMessage response = await _HttpClient.SendAsync(requestMessage);
				DateTime end = DateTime.Now;

				// 计算两个 DateTime 对象之间的差值
				TimeSpan timeSpan = end - start;
				// 获取差值的总秒数
				double totalSeconds = timeSpan.TotalSeconds;

				_logger.LogInformation($"{emplid} 請求Smart ERS API判斷發票是否在發票池 {start.ToString("yyyy-MM-dd HH:mm:ss")} ~ {end.ToString("yyyy-MM-dd HH:mm:ss")},共計 {totalSeconds} 秒");

				_logger.LogInformation($"請求返回Status Code: {response.StatusCode}.");
				if (response.StatusCode == HttpStatusCode.OK)
				{
					//获取DI Service返回的数据
					var res = await response.Content.ReadAsStringAsync();
					if (IsJson(res))
					{
						//return数据
						return res.ToString();
					}
					else
					{
						_logger.LogWarning($"Smart ERS API返回的信息不是標準的Json: {res}.");
						throw new Exception($"Smart ERS API返回的信息不是標準的Json: {res}.");
					}
				}
				else
				{
					_logger.LogError($"請求報錯 {response.RequestMessage?.ToString()}.");
					throw new Exception(response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				_logger.LogError($"DIAnalysisFile Service Error: {e.Message?.ToString()}.");
				throw new Exception(e.Message?.ToString());
			}
		}


		/// <summary>
		/// 调用DI API解析发票文件
		/// </summary>
		/// <param name="file">上传的文件</param>
		/// <param name="emplid">工号</param>
		/// <param name="dIInfo">DI配置</param>
		/// <returns>解析结果</returns>
		public async Task<string> DIAnalysisFile(IFormFile file, string emplid, DIInfo dIInfo)
		{
			try
			{
				//判斷獲取的用戶工號是否為空
				if (string.IsNullOrEmpty(emplid))
				{
					//獲取的用戶工號為空時報錯
					_logger.LogWarning("OCR解析,判斷提取的emplid為空.");
					throw new Exception("emplid is null.");
				}

				//獲取的用戶工號不為空時,調用JWT Service生成新的Token
				string DItoken = await _JWTService.GenerateToken(emplid);

				//判斷新生成的Token是否為空
				if (string.IsNullOrEmpty(DItoken))
				{
					//新生成的Token為空時報錯
					_logger.LogWarning("生成DI API所需的Token失敗.");
					throw new Exception("Token generate fail.");
				}

				// 创建请求消息
				HttpRequestMessage requestMessage = new(HttpMethod.Post, $"{DIConfig.url}{DIConfig.method}");

				// 添加Token到请求头
				requestMessage.Headers.Add("Authorization", $"Bearer {DItoken}");

				// 使用压缩后的流构建MultipartContent
				var multipartContent = new MultipartFormDataContent();
				
				var fileContent = new StreamContent(IsImageFile(file) ? ReduceImageQuality(file) : file.OpenReadStream());

				var fileType = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1).ToLower();
				var fileName = file.FileName.Substring(0, file.FileName.LastIndexOf("."));
				var newFileName = fileType == "png" ? fileName + ".jpg" : file.FileName;

				fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
				{
					Name = "file",
					FileName = newFileName
				};
				fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType == "image/png" ? "image/jpg" : file.ContentType);

				multipartContent.Add(fileContent, "file", newFileName);

				//添加body到multipartContent中
				multipartContent.Add(new StringContent(DIConfig.clientId), "clientId");
				multipartContent.Add(new StringContent(dIInfo.InvoiceRegion), "invoiceRegion");
				multipartContent.Add(new StringContent(dIInfo.InvoiceType), "invoiceType");

				requestMessage.Content = multipartContent;

				// 发送请求到第三方接口				
				DateTime start = DateTime.Now;
				_logger.LogInformation($"發送請求信息 {start.ToString("yyyy-MM-dd HH:mm:ss")}."); ;
				HttpResponseMessage response = await _HttpClientFactory.SendAsync(requestMessage);
				DateTime end = DateTime.Now;

				// 计算两个 DateTime 对象之间的差值
				TimeSpan timeSpan = end - start;
				// 获取差值的总秒数
				double totalSeconds = timeSpan.TotalSeconds;

				_logger.LogInformation($"{emplid} 請求OCR API解析發票 {start.ToString("yyyy-MM-dd HH:mm:ss")} ~ {end.ToString("yyyy-MM-dd HH:mm:ss")},共計 {totalSeconds} 秒,共計 {totalSeconds} 秒");

				
				//判断请求返回的Status Code
				_logger.LogInformation($"請求返回Status Code: {response.StatusCode}.");
				if (response.StatusCode == HttpStatusCode.OK)
				{
					//将DI API的结果返回给前端
					_logger.LogInformation("返回請求結果給Controller.");

					//获取DI Service返回的数据
					var res = await response.Content.ReadAsStringAsync();

					if (IsJson(res))
					{
						//将数据转换格式
						JObject parsedJson = JObject.Parse(res);

						//替换掉数据内的no_value
						ReplaceValue(parsedJson);

						//return数据
						return parsedJson.ToString();
					}
					else {
						_logger.LogWarning($"DIAnalysisFile返回的信息不是標準的Json: {res}.");
						throw new Exception($"DIAnalysisFile返回的信息不是標準的Json: {res}.");
					}
				}
				else
				{
					//非200报错
					_logger.LogError($"請求報錯 {response.RequestMessage?.ToString()}.");
					throw new Exception(response.RequestMessage?.ToString());
				}
			}
			catch (Exception e)
			{
				_logger.LogError($"DIAnalysisFile Service Error: {e.Message?.ToString()}.");
				throw new Exception(e.Message?.ToString());
			}
		}




		public Stream ReduceImageQuality(IFormFile file)
		{
			try
			{
				DateTime CurrentTime = DateTime.Now;
				_logger.LogInformation($"開始壓縮圖片大小 {CurrentTime.ToString("yyyy-MM-dd HH:mm:ss")}.");

				using var image = Image.Load(file.OpenReadStream());
				var memoryStream = new MemoryStream();
				var encoder = new JpegEncoder { Quality = 20 };
				if (file.ContentType.ToLower() == "image/png")
				{
					image.SaveAsJpegAsync(memoryStream, encoder);
				}
				else
				{
					image.Save(memoryStream, encoder);
				}

				memoryStream.Position = 0;

				CurrentTime = DateTime.Now;
				_logger.LogInformation($"壓縮完成 {CurrentTime.ToString("yyyy-MM-dd HH:mm:ss")}.");
				return memoryStream;
			}
			catch (Exception)
			{
				return file.OpenReadStream();
			}
			
		}


		// 判断是否为图片类型
		bool IsImageFile(IFormFile file) => file.ContentType.StartsWith("image/");


		// 判断是否为JSON
		static bool IsJson(string str)
		{
			try
			{
				// 尝试解析JSON字符串
				using (JsonDocument.Parse(str)) { }
				return true; // 如果解析成功，返回true
			}
			catch (JsonException)
			{
				return false; // 如果解析失败，返回false
			}
		}


		/// <summary>
		/// 将Value内的no_vaule替换为""
		/// </summary>
		/// <param name="token"></param>
		static void ReplaceValue(JToken token)
		{
			if (token.Type == JTokenType.Object)
			{
				foreach (var property in token.Children<JProperty>())
				{
					if (property.Name == "value" && (string)property.Value == "no_vaule")
					{
						property.Value = "";
					}
					else
					{
						ReplaceValue(property.Value);
					}
				}
			}
			else if (token.Type == JTokenType.Array)
			{
				foreach (var item in token.Children())
				{
					ReplaceValue(item);
				}
			}
		}
	}
}
