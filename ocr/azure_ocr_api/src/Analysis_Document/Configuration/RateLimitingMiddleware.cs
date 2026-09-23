using Analysis_Document.Models;
using Microsoft.Extensions.Caching.Memory;

public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IMemoryCache _memoryCache;

    public RateLimitingMiddleware(RequestDelegate next, IMemoryCache memoryCache)
    {
        _next = next;
        _memoryCache = memoryCache;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        int requestLimit = 10000; // 設置時間段內的最大請求數
        TimeSpan timeSpan = TimeSpan.FromMinutes(1); // 設置時間段

        var cacheEntry = _memoryCache.GetOrCreate(clientIp, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = timeSpan;
            return new ClientRequestInfo { Count = 0, StartTime = DateTime.UtcNow };
        });

        if (cacheEntry != null)
        {
            cacheEntry.Count++;
            Console.WriteLine($"Client IP: {clientIp} - Count: {cacheEntry.Count}");
        }

        if (cacheEntry != null && cacheEntry.Count > requestLimit)
        {
            context.Response.StatusCode = 429; // Too Many Requests
            await context.Response.WriteAsync("Too many requests, please try again later.");
            return;
        }
        _memoryCache.Set(clientIp, cacheEntry, timeSpan);
        await _next(context);
    }
}


