using ERSAPP.API.Models.Entities.Common;
using ERSAPP.API.Models.Entities.Result;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using ERSAPP.API.Services;
using System.Net;

namespace ERSAPP.API.Utilities
{
	/// <summary>
	/// 授权过滤器类，用于处理请求的授权逻辑。
	/// </summary>
	public class AuthFilter : IAuthorizationFilter
	{
		private readonly IJWTService _JWTService;
		private readonly ILogger<AuthFilter> _logger;

		/// <summary>
		/// 初始化 <see cref="AuthFilter"/> 类的新实例。
		/// </summary>
		/// <param name="JWTService">JWT 服务接口。</param>
		/// <param name="logger"></param>
		public AuthFilter(IJWTService JWTService, ILogger<AuthFilter> logger)
		{
			_JWTService = JWTService;
			_logger = logger;
		}

		/// <summary>
		/// 检查Token是否生效并解析Token。
		/// </summary>
		/// <param name="context">授权过滤器上下文。</param>
		void IAuthorizationFilter.OnAuthorization(AuthorizationFilterContext context)
		{
			//获取请求的IP
			string? ClientIP = null;
			var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString();
			if (ip != null)
			{
				//当IP不为空时,将IP转换为IPv4格式
				IPAddress ipAddress = IPAddress.Parse(ip);
				IPAddress ipv4Address = ipAddress.MapToIPv4();
				ClientIP = ipv4Address.ToString();
			}
			

			try
			{
				//獲取請求的方法
				string? url = context.HttpContext.Request.Path.ToString();
				_logger.LogInformation("當前訪問的Url: {url}", url);

				//特定的请求路径无需验证Token
				if (url.ToUpper().Contains(("/ERS/GetImage/").ToUpper()))
				{
					return;
				}


				//獲取請求的Token
				context.HttpContext.Request.Headers.TryGetValue("Authorization", out var token);

				//判斷Token是否為空
				if (string.IsNullOrEmpty(token))
				{
					//Token為空時報錯
					_logger.LogWarning("Client IP: {ClientIP}, Get Token fail.", ClientIP);
					context.HttpContext.Response.StatusCode = 401;
					context.Result = new JsonResult(new ResultData().fail(401, "Get Token fail."));
					return;
				}
				else
				{
					//Token不為空時,調用IDM API解析Token
					AuthInfo authInfo = _JWTService.AnalysisTokenAsync(token.ToString()).Result;

					////判斷解析後的數據是否為空
					if (string.IsNullOrEmpty(authInfo.emplid))
					{
						//解析Token的數據為空時報錯
						_logger.LogWarning("Client IP: {ClientIP}, Token Invalid.", ClientIP);
						context.HttpContext.Response.StatusCode = 401;
						context.Result = new JsonResult(new ResultData().fail(401, "Token Invalid."));
						return;
					}
					else
					{

       //                 foreach (var item in context.HttpContext.Request.Headers)
       //                 {
							//Console.WriteLine(item.Key);
							//Console.WriteLine(item.Value);
       //                 }


                        //解析後的數據不為空,將工號與Token寫入到請求路由內.
                        context.RouteData.Values.Add("emplid", authInfo.emplid);
						context.RouteData.Values.Add("token", token);

						//獲取請求的Token
						context.HttpContext.Request.Headers.TryGetValue("Accept-Language", out var language);
						context.RouteData.Values.Add("language", language);

                        //獲取請求的Token
                        context.HttpContext.Request.Headers.TryGetValue("timezone", out var timezone);
                        context.RouteData.Values.Add("timezone", timezone);
                    }
				}
			}
			catch (Exception e)
			{
				//異常報錯
				_logger.LogError("Client IP: {ClientIP}, {Message}", ClientIP, e.Message);
				context.HttpContext.Response.StatusCode = 999;
				context.Result = new JsonResult(new ResultData().fail(999, e.Message));
				return;
			}
		}
	}
}
