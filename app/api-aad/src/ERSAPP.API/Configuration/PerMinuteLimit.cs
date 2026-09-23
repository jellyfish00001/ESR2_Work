using Microsoft.Extensions.Caching.Memory;
using ERSAPP.API.Models.Entities.Common;
using ERSAPP.API.Models.Entities.Result;
using System.Text.Json;
using System.Net;

namespace ERSAPP.API.Configuration
{
	/// <summary>
	/// 攔截器,限制IP每分鐘的請求次數
	/// </summary>
	public class PerMinuteLimit
	{
		private readonly RequestDelegate _next;
		private readonly IMemoryCache _cache;
		private readonly ILogger<PerMinuteLimit> _logger;
		private readonly int requestLimit = 100;

		/// <summary>
		/// 初始化PerMinuteLimit
		/// </summary>
		/// <param name="next"></param>
		/// <param name="cache"></param>
		/// <param name="logger">用於打印log</param>
		public PerMinuteLimit(RequestDelegate next, IMemoryCache cache, ILogger<PerMinuteLimit> logger)
		{
			_next = next;
			_cache = cache;
			_logger = logger;
		}

		/// <summary>
		/// 调用中间件来检查和限制请求的数量.
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		public async Task Invoke(HttpContext context)
		{
			var ClientIP = context.Connection.RemoteIpAddress?.ToString();

			if (ClientIP == null)
			{
				await _next(context);
				return;
			}

			IPAddress ipAddress = IPAddress.Parse(ClientIP);
			IPAddress ipv4Address = ipAddress.MapToIPv4();
			_logger.LogInformation("Client IP: {IP}", ipv4Address.ToString());

			
			TimeSpan timeSpan = TimeSpan.FromMinutes(1);

			var cacheEntry = _cache.GetOrCreate(ipv4Address.ToString(), entry =>
			{
				entry.AbsoluteExpirationRelativeToNow = timeSpan;
				return new LimitInfo { Count = 0, StartTime = DateTime.Now };
			});

			if (cacheEntry != null)
			{
				cacheEntry.Count++;
			}

			if (cacheEntry != null && cacheEntry.Count > requestLimit)
			{
				string msg = $"Client IP:{ipv4Address} Too many requests, please try again later.Limit: {requestLimit}; Request: {cacheEntry.Count}";
				_logger.LogWarning(msg);
				context.Response.ContentType = "application/json";
				context.Response.StatusCode = 429;
				var result = new ResultData().fail(429, msg);
				await context.Response.WriteAsync(JsonSerializer.Serialize(result));
				return;
			}
			_cache.Set(ipv4Address.ToString(), cacheEntry, timeSpan);
			await _next(context);
		}
	}
}
