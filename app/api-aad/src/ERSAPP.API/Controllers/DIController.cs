using ERSAPP.API.Models.Entities.Common;
using ERSAPP.API.Models.Entities.Result;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using ERSAPP.API.Services;
using System.Text.Json;


namespace ERSAPP.API.Controllers
{
	/// <summary>
	/// 调用DI API解析前端上传的发票信息.
	/// </summary>
	[Route("[controller]")]
	public class DIController : ControllerBase
	{
		private readonly IDIService _DIService;
		private readonly ILogger<DIController> _logger;

		/// <summary>
		/// Constructor for DIController
		/// </summary>
		/// <param name="DIService">DI Service</param>
		/// <param name="logger">Logger</param>
		public DIController(IDIService DIService, ILogger<DIController> logger)
		{
			_DIService = DIService;
			_logger = logger;
		}

		/// <summary>
		/// 调用DI API解析发票文件.
		/// </summary>
		/// <param name="file">发票文件</param>
		/// <param name="dIInfo"></param>
		/// <returns>发票信息</returns>
		[HttpPost("AnalysisFile")]
		public async Task<IActionResult> AnalysisFile(IFormFile file, [FromForm] DIInfo dIInfo)
		{
			try
			{
				//從請求路由中獲取用戶工號
				var emplid = RouteData.Values["emplid"]?.ToString();
				_logger.LogInformation("從路由內讀取工號: {emplid}", emplid);

				DateTime start = DateTime.Now;
				_logger.LogInformation($"{emplid} 開始處理前端請求 {start.ToString("yyyy-MM-dd HH:mm:ss")}.");

				// 判斷文件流是否為空
				_logger.LogInformation("判斷上傳的發票文件是否為空.");
				if (file == null)
				{
					//上传的文件为空时报错
					_logger.LogWarning("上傳的發票文件為空.");
					HttpContext.Response.StatusCode = 999;
					return new JsonResult(new ResultData().fail(999, "File is empty."));
				}

				//讀取請求路由內的Token
				var token = RouteData.Values["token"]?.ToString();

				//判斷Token是否為空
				if (string.IsNullOrEmpty(token))
				{
					//Token為空時報錯
					_logger.LogWarning("Authorization token is missing");
					HttpContext.Response.StatusCode = 401;
					return new JsonResult(new ResultData().fail(401, "Authorization token is missing"));
				}


				var language = RouteData.Values["language"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶請求的語言");



                //Region不為CN時,直接調用OCR API解析發票
                if (dIInfo.InvoiceRegion.ToUpper() != "CN")
				{
                    //新生成的Token不為空時,調用OCR API解析发票文件
                    _logger.LogInformation("Region不為CN,直接調用OCR API進行解析發票文件.");
                    var res = await _DIService.DIAnalysisFile(file, emplid, dIInfo);

                    //轉換成Json格式,加入是否存在發票夾Flag
                    JObject jsonObject = JObject.Parse(res);
                    jsonObject["invoicefolder"] = "N";

                    //返回給前端DI API解析的結果
                    _logger.LogInformation("將數據返回給前端.");
                    DateTime end = DateTime.Now;

                    // 计算两个 DateTime 对象之间的差值
                    TimeSpan timeSpan = end - start;
                    // 获取差值的总秒数
                    double totalSeconds = timeSpan.TotalSeconds;
                    _logger.LogInformation($"{emplid} 本次API處理耗時: {start.ToString("yyyy-MM-dd HH:mm:ss")} ~ {end.ToString("yyyy-MM-dd HH:mm:ss")},共計 {totalSeconds} 秒,共計 {totalSeconds} 秒");

                    return Content(jsonObject.ToString(), "application/json");
                }
				else { 
				
					_logger.LogInformation("Region為CN,先判斷發票是否在發票池內.");
					//Token不為空時,先低調用Smart ERS API的Invoice Read接口,查看發票是否在發票池內
					string qrcode = await _DIService.ERSInvoiceRead(file, token, language, emplid);

					// 解析Smart ERS API返回的内容
					_logger.LogInformation("解析API返回的信息.");
					JsonElement obj = JsonSerializer.Deserialize<JsonElement>(qrcode);

					// 判断data字段是否为空
					bool isDataNull = obj.GetProperty("data").ValueKind == JsonValueKind.Null;

					// data字段为空时,调用OCR解析发票
					if (isDataNull)
					{
						_logger.LogInformation("data字段為空.");

						//新生成的Token不為空時,調用OCR API解析发票文件
						_logger.LogInformation("調用OCR API進行解析發票文件.");
						var res = await _DIService.DIAnalysisFile(file, emplid, dIInfo);

						//轉換成Json格式,加入是否存在發票夾Flag
						JObject jsonObject = JObject.Parse(res);
						jsonObject["invoicefolder"] = "N";

						//返回給前端DI API解析的結果
						_logger.LogInformation("將數據返回給前端.");
						DateTime end = DateTime.Now;

						// 计算两个 DateTime 对象之间的差值
						TimeSpan timeSpan = end - start;
						// 获取差值的总秒数
						double totalSeconds = timeSpan.TotalSeconds;
						_logger.LogInformation($"{emplid} 本次API處理耗時: {start.ToString("yyyy-MM-dd HH:mm:ss")} ~ {end.ToString("yyyy-MM-dd HH:mm:ss")},共計 {totalSeconds} 秒,共計 {totalSeconds} 秒");

						return Content(jsonObject.ToString(), "application/json");
					}
					else
					{

						_logger.LogInformation("data字段不為空.");

						// 提取 data 数组中的第一个对象
						JsonElement dataArray = obj.GetProperty("data");

						if (dataArray.GetArrayLength() > 0)
						{
							//提取對象中的isfill值
							JsonElement firstItem = dataArray[0];

							// 預設為trrue，如果有從 JSON 成功抓去再進行更改
							bool isFill = true;
                            if (firstItem.TryGetProperty("isfill", out JsonElement isFillElement) &&
								(isFillElement.ValueKind == JsonValueKind.True || isFillElement.ValueKind == JsonValueKind.False))
                            {
                                isFill = isFillElement.GetBoolean();
                            };

                            _logger.LogInformation("解析結果為: {IsFill}, true:ERS發票池內不存在,false:存在發票池.", isFill);

							//判斷isfill是否為true
							if (isFill)
							{
								//isfill為true時,代表發票信息不在發票池內,需調用DI API解析發票信息

								//新生成的Token不為空時,調用DI API解析发票文件
								_logger.LogInformation("調用DI API進行解析發票文件.");
								var res = await _DIService.DIAnalysisFile(file, emplid, dIInfo);

								//轉換成Json格式,加入是否存在發票夾Flag
								JObject jsonObject = JObject.Parse(res);
								jsonObject["invoicefolder"] = "N";

								//返回給前端DI API解析的結果
								_logger.LogInformation("將數據返回給前端.");
								DateTime end = DateTime.Now;

								// 计算两个 DateTime 对象之间的差值
								TimeSpan timeSpan = end - start;
								// 获取差值的总秒数
								double totalSeconds = timeSpan.TotalSeconds;
								_logger.LogInformation($"{emplid} 本次API處理耗時: {start.ToString("yyyy-MM-dd HH:mm:ss")} ~ {end.ToString("yyyy-MM-dd HH:mm:ss")},共計 {totalSeconds} 秒,共計 {totalSeconds} 秒");

								return Content(jsonObject.ToString(), "application/json");
							}
							else
							{
								//isfill不為true時,代表發票信息在發票池內,直接將結果返回給前端
								_logger.LogInformation("發票內容存在發票池內.");

								bool isPaymentStat = true;
								if (firstItem.TryGetProperty("paymentStat", out JsonElement paymentStat) &&
									(paymentStat.ValueKind == JsonValueKind.True || paymentStat.ValueKind == JsonValueKind.False))
								{
                                    isPaymentStat = paymentStat.GetBoolean();
								};

                                if (isPaymentStat)
								{
									//轉換成Json格式,加入是否存在發票夾Flag
									string res = JsonSerializer.Serialize(new ResultData().success(firstItem));
									JObject jsonObject = JObject.Parse(res);
									jsonObject["invoicefolder"] = "Y";

									_logger.LogInformation("將數據返回給前端.");
									DateTime end = DateTime.Now;

									// 计算两个 DateTime 对象之间的差值
									TimeSpan timeSpan = end - start;
									// 获取差值的总秒数
									double totalSeconds = timeSpan.TotalSeconds;
									_logger.LogInformation($"{emplid} 本次API處理耗時: {start.ToString("yyyy-MM-dd HH:mm:ss")} ~ {end.ToString("yyyy-MM-dd HH:mm:ss")},共計 {totalSeconds} 秒,共計 {totalSeconds} 秒");

									return Content(jsonObject.ToString(), "application/json");
								} else
								{
									string expinfo = firstItem.GetProperty("expinfo").GetString();
									_logger.LogInformation($"發票已被其他同仁使用.");

									DateTime end = DateTime.Now;

									// 计算两个 DateTime 对象之间的差值
									TimeSpan timeSpan = end - start;
									// 获取差值的总秒数
									double totalSeconds = timeSpan.TotalSeconds;
									_logger.LogInformation($"{emplid} 本次API處理耗時: {start.ToString("yyyy-MM-dd HH:mm:ss")} ~ {end.ToString("yyyy-MM-dd HH:mm:ss")},共計 {totalSeconds} 秒,共計 {totalSeconds} 秒");


									HttpContext.Response.StatusCode = 999;
									return new JsonResult(new ResultData().fail(999, expinfo));
								}
							}
						}
						else
						{
							_logger.LogInformation("提取data中的第一個對象為空.");

							//新生成的Token不為空時,調用DI API解析发票文件
							_logger.LogInformation("調用DI API進行解析發票文件.");
							var res = await _DIService.DIAnalysisFile(file, emplid, dIInfo);

							//轉換成Json格式,加入是否存在發票夾Flag
							JObject jsonObject = JObject.Parse(res);
							jsonObject["invoicefolder"] = "N";

							//返回給前端DI API解析的結果
							_logger.LogInformation("將數據返回給前端.");
							DateTime end = DateTime.Now;

							// 计算两个 DateTime 对象之间的差值
							TimeSpan timeSpan = end - start;
							// 获取差值的总秒数
							double totalSeconds = timeSpan.TotalSeconds;
							_logger.LogInformation($"{emplid} 本次API處理耗時: {start.ToString("yyyy-MM-dd HH:mm:ss")} ~ {end.ToString("yyyy-MM-dd HH:mm:ss")},共計 {totalSeconds} 秒,共計 {totalSeconds} 秒");

							return Content(jsonObject.ToString(), "application/json");
						}
					}
                }
            }
			catch (Exception e)
			{
				//异常报错
				_logger.LogError(e, $"解析發票文件時發生異常..${e.Message}");
				HttpContext.Response.StatusCode = 999;
				return new JsonResult(new ResultData().fail(999, e.Message));
			}
		}
	}
}
