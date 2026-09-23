using ERS.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ERS.Middleware
{
    /// <summary>
    /// 通过实现IMiddleware，在每个请求时设置用户上下文信息
    /// </summary>
    public class RequestContextMiddleware : IMiddleware
    {
        public IMemoryCache _memoryCache { get; set; }
        public RequestContextMiddleware()
        {
        }

        /// <summary>
        /// 将身份验证后的用户ID存到RequestContext上下文
        /// </summary>
        public virtual async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var requestContext = new RequestContext();
            using (RequestContext.SetContext(requestContext))
            {
                var claims = context.User.Claims;
                requestContext.userid = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
                requestContext.email = claims.FirstOrDefault(c => c.Type == "email")?.Value;
                requestContext.token = context.Request.Headers["Authorization"];
                if (!string.IsNullOrEmpty(context.Request.Headers["timezone"]))
                    requestContext.timezone = Convert.ToDecimal(context.Request.Headers["timezone"]);
                else
                    requestContext.timezone = 8;
                await next(context);
            }
        }
    }
}

