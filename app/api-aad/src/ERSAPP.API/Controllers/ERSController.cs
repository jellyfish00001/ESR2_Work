using ERSAPP.API.Models.Entities.Common;
using ERSAPP.API.Models.Entities.Result;
using ERSAPP.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace ERSAPP.API.Controllers
{
	/// <summary>
	/// 转发请求到Smart ERS API
	/// </summary>
	[Route("[controller]")]
	public class ERSController : ControllerBase
	{
		private readonly IERSService _ERSService;
		private readonly ILogger<ERSController> _logger;


		/// <summary>
		/// 构造函数
		/// </summary>
		/// <param name="eRSService"></param>
		/// <param name="logger"></param>
		public ERSController(IERSService eRSService, ILogger<ERSController> logger)
		{
			_ERSService = eRSService;
			_logger = logger;
		}


		/// <summary>
		/// Get请求
		/// </summary>
		/// <param name="path">请求路径</param>
		/// <returns>请求结果</returns>
		[HttpGet("{*path}")]
		public async Task<IActionResult> Get(string path)
		{
			try
			{
				//獲取請求中的參數
				var queryString = Request.QueryString.Value;

				//轉換請求的路徑
				var decodedPath = Uri.UnescapeDataString(path);

				//生成完整的請求路徑
				var url = $"{(decodedPath.StartsWith("/") ? decodedPath : "/" + decodedPath)}{queryString}";
				_logger.LogInformation("請求路徑為: {PATH}", url);

				//從請求路由中獲取用戶工號
				var emplid = RouteData.Values["emplid"]?.ToString();
				_logger.LogInformation("從路由內讀取工號: {emplid}", emplid);

				//從請求路由中讀取Token
				var token = RouteData.Values["token"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶的Token");

				//判斷讀取到的Token是否為空
				if (string.IsNullOrEmpty(token))
				{
					//Token為空時報錯
					_logger.LogWarning("Authorization token is missing");
					HttpContext.Response.StatusCode = 401;
					return new JsonResult(new ResultData().fail(401, "Authorization token is missing"));
				}

				var language = RouteData.Values["language"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶請求的語言: {language}", language);

                var timezone = RouteData.Values["timezone"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶請求的時區: {timezone}", timezone);


                //調用Service執行Get請求
                var response = await _ERSService.ERSGet(url, token, language, timezone);

				//返回前端請求的結果
				return Content(response, "application/json");
			}
			catch (Exception e)
			{
				//異常時返回前端異常信息
				_logger.LogError(e.Message);
				HttpContext.Response.StatusCode = 999;
				return new JsonResult(new ResultData().fail(999, e.Message));
			}
		}


		/// <summary>
		/// 获取ERS Minio上的发票图片
		/// </summary>
		/// <param name="path">请求路径</param>
		/// <returns>请求结果</returns>
		[HttpGet("GetImage/{*path}")]
		public async Task<IActionResult> GetImage(string path)
		{
			try
			{
				//獲取請求中的參數
				var queryString = Request.QueryString.Value;

				//轉換請求的路徑
				var decodedPath = Uri.UnescapeDataString(path);

				//生成完整的請求路徑
				var url = $"{decodedPath}{queryString}";
				_logger.LogInformation("請求路徑為: {PATH}", url);

                var timezone = RouteData.Values["timezone"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶請求的時區: {timezone}", timezone);

                //調用Service執行Get請求
                return await _ERSService.ERSGetImage(url, timezone);
			}
			catch (Exception e)
			{
				//異常時返回前端異常信息
				_logger.LogError(e.Message);
				HttpContext.Response.StatusCode = 999;
				return new JsonResult(new ResultData().fail(999, e.Message));
			}
		}


		/// <summary>
		/// Post请求
		/// </summary>
		/// <param name="path">请求路径</param>
		/// <param name="data">请求参数</param>
		/// <returns>请求结果</returns>
		[HttpPost("{*path}")]
		//[DisableRequestSizeLimit]
		//[RequestSizeLimit(100_000_000)]
		public async Task<IActionResult> Post(string path, [FromBody] object data)
		{
			try
			{
				//轉換請求的路徑
				var decodedPath = Uri.UnescapeDataString(path);

				//獲取請求中的參數
				var queryString = Request.QueryString.Value;

				//生成完整的請求路徑
				var url = $"{(decodedPath.StartsWith("/") ? decodedPath : "/" + decodedPath)}{queryString}";
				_logger.LogInformation("請求路徑為: {PATH}", url);

				//從請求路由中獲取用戶工號
				var emplid = RouteData.Values["emplid"]?.ToString();
				_logger.LogInformation("從路由內讀取工號: {emplid}", emplid);

				//從請求路由中讀取Token
				var token = RouteData.Values["token"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶的Token");

				//判斷讀取的Token是否為空
				if (string.IsNullOrEmpty(token))
				{
					//Token為空時報錯
					_logger.LogWarning("Authorization token is missing");
					HttpContext.Response.StatusCode = 401;
					return new JsonResult(new ResultData().fail(401, "Authorization token is missing"));
				}

				var language = RouteData.Values["language"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶請求的語言: {language}", language);

                var timezone = RouteData.Values["timezone"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶請求的時區: {timezone}", timezone);

                //調用Service執行Post請求
                var response = await _ERSService.ERSPost(url, token.ToString(), data, language, timezone);

				//返回前端請求的結果
				return Content(response, "application/json");
			}
			catch (Exception e)
			{
				//異常時返回给前端異常信息
				_logger.LogError(e.Message);
				HttpContext.Response.StatusCode = 999;
				return new JsonResult(new ResultData().fail(999, e.Message));
			}
		}

		[HttpPost("OCR/{*path}")]
		public async Task<IActionResult> AnalysisFile(string path, [FromForm] IFormCollection formCollection)
		{
            try
            {
                //轉換請求的路徑
                var decodedPath = Uri.UnescapeDataString(path);

                //獲取請求中的參數
                var queryString = Request.QueryString.Value;

                //生成完整的請求路徑
                var url = $"{(decodedPath.StartsWith("/") ? decodedPath : "/" + decodedPath)}{queryString}";
                _logger.LogInformation("請求路徑為: {PATH}", url);

                //從請求路由中獲取用戶工號
                var emplid = RouteData.Values["emplid"]?.ToString();
                _logger.LogInformation("從路由內讀取工號: {emplid}", emplid);

                //從請求路由中讀取Token
                var token = RouteData.Values["token"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶的Token");

                //判斷讀取的Token是否為空
                if (string.IsNullOrEmpty(token))
                {
                    //Token為空時報錯
                    _logger.LogWarning("Authorization token is missing");
                    HttpContext.Response.StatusCode = 401;
                    return new JsonResult(new ResultData().fail(401, "Authorization token is missing"));
                }

                var language = RouteData.Values["language"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶請求的語言: {language}", language);

                var timezone = RouteData.Values["timezone"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶請求的時區: {timezone}", timezone);

                //調用Service執行Post請求
                var response = await _ERSService.ERSSubmit(url, token.ToString(), formCollection, language, timezone);

                //返回前端請求的結果
                return Content(response, "application/json");
            }
            catch (Exception e)
            {
                //異常時返回给前端異常信息
                _logger.LogError(e.Message);
                HttpContext.Response.StatusCode = 999;
                return new JsonResult(new ResultData().fail(999, e.Message));
            }
        }

        /// <summary>
        /// Post请求,暂存或提交申请数据
        /// </summary>
        /// <param name="path">请求路径</param>
        /// <param name="data">请求参数</param>
        /// <returns>请求结果</returns>
        [HttpPost("Submit/{*path}")]
		//[DisableRequestSizeLimit]
		[RequestSizeLimit(100_000_000)]
		public async Task<IActionResult> Submit(string path, IFormCollection data)  //[FromForm] object data   IFormCollection
		{
			try
			{
				//轉換請求的路徑
				var decodedPath = Uri.UnescapeDataString(path);

				//獲取請求中的參數
				var queryString = Request.QueryString.Value;

				//生成完整的請求路徑
				var url = $"{(decodedPath.StartsWith("/") ? decodedPath : "/" + decodedPath)}{queryString}";
				_logger.LogInformation("請求路徑為: {PATH}", url);

				//從請求路由中獲取用戶工號
				var emplid = RouteData.Values["emplid"]?.ToString();
				_logger.LogInformation("從路由內讀取工號: {emplid}", emplid);

				//從請求路由中讀取Token
				var token = RouteData.Values["token"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶的Token");

				//判斷讀取的Token是否為空
				if (string.IsNullOrEmpty(token))
				{
					//Token為空時報錯
					_logger.LogWarning("Authorization token is missing");
					HttpContext.Response.StatusCode = 401;
					return new JsonResult(new ResultData().fail(401, "Authorization token is missing"));
				}

				var language = RouteData.Values["language"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶請求的語言: {language}", language);

                var timezone = RouteData.Values["timezone"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶請求的時區: {timezone}", timezone);

                //調用Service執行Post請求
                var response = await _ERSService.ERSSubmit(url, token.ToString(), data, language, timezone);

				//返回前端請求的結果
				return Content(response, "application/json");
			}
			catch (Exception e)
			{
				//異常時返回给前端異常信息
				_logger.LogError(e.Message);
				HttpContext.Response.StatusCode = 999;
				return new JsonResult(new ResultData().fail(999, e.Message));
			}
		}


		/// <summary>
		/// Put请求
		/// </summary>
		/// <param name="path">请求路径</param>
		/// <param name="data">请求参数</param>
		/// <returns>请求结果</returns>
		[HttpPut("{*path}")]
		public async Task<IActionResult> Put(string path, [FromBody] object data)
		{
			try
			{
				//轉換請求的路徑
				var decodedPath = Uri.UnescapeDataString(path);

				// 獲取請求中的參數
				var queryString = Request.QueryString.Value;

				//生成完整的請求路徑
				var url = $"{(decodedPath.StartsWith("/") ? decodedPath : "/" + decodedPath)}{queryString}";
				_logger.LogInformation("請求路徑為: {PATH}", url);

				//從請求路由中獲取用戶工號
				var emplid = RouteData.Values["emplid"]?.ToString();
				_logger.LogInformation("從路由內讀取工號: {emplid}", emplid);

				//從請求路由中讀取Token
				var token = RouteData.Values["token"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶的Token");

				//判斷讀取的Token是否為空
				if (string.IsNullOrEmpty(token))
				{
					//Token為空時報錯
					_logger.LogWarning("Authorization token is missing");
					HttpContext.Response.StatusCode = 401;
					return new JsonResult(new ResultData().fail(401, "Authorization token is missing"));
				}

				var language = RouteData.Values["language"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶請求的語言: {language}", language);

                var timezone = RouteData.Values["timezone"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶請求的時區: {timezone}", timezone);

                //調用Service執行Put請求
                var response = await _ERSService.ERSPut(url, token.ToString(), data, language, timezone);

				//返回前端請求的結果
				return Content(response, "application/json");
			}
			catch (Exception e)
			{
				//異常時返回前端異常信息
				_logger.LogError(e.Message);
				HttpContext.Response.StatusCode = 999;
				return new JsonResult(new ResultData().fail(999, e.Message));
			}
		}

		/// <summary>
		/// Delete请求
		/// </summary>
		/// <param name="path">请求路径</param>
		/// <returns>请求结果</returns>
		[HttpDelete("{*path}")]
		public async Task<IActionResult> Delete(string path)
		{
			try
			{
				//轉換請求的路徑
				var decodedPath = Uri.UnescapeDataString(path);

				// 獲取請求中的參數
				var queryString = Request.QueryString.Value;

				//生成完整的請求路徑
				var url = $"{(decodedPath.StartsWith("/") ? decodedPath : "/" + decodedPath)}{queryString}";
				_logger.LogInformation("請求路徑為: {PATH}", url);

				//從請求路由中獲取用戶工號
				var emplid = RouteData.Values["emplid"]?.ToString();
				_logger.LogInformation("從路由內讀取工號: {emplid}", emplid);

				//從請求路由中讀取Token
				var token = RouteData.Values["token"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶的Token");

				//判斷讀取的Token是否為空
				if (string.IsNullOrEmpty(token))
				{
					//Token為空時報錯
					_logger.LogWarning("Authorization token is missing");
					HttpContext.Response.StatusCode = 401;
					return new JsonResult(new ResultData().fail(401, "Authorization token is missing"));
				}

				var language = RouteData.Values["language"]?.ToString();
				_logger.LogInformation("從路由內讀取用戶請求的語言: {language}", language);

                var timezone = RouteData.Values["timezone"]?.ToString();
                _logger.LogInformation("從路由內讀取用戶請求的時區: {timezone}", timezone);

                //調用Service執行Delete請求
                var response = await _ERSService.ERSDelete(url, token.ToString(),language, timezone);

				//返回前端請求的結果
				return Content(response, "application/json");
			}
			catch (Exception e)
			{
				//異常時返回前端異常信息
				_logger.LogError(e.Message);
				HttpContext.Response.StatusCode = 999;
				return new JsonResult(new ResultData().fail(999, e.Message));
			}
		}
	}
}
