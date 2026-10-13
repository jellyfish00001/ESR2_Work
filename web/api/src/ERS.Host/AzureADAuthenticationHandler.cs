using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.IRepositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace ERS
{
    /// <summary>
    /// 实现了基于JWT的自定义认证逻辑（如校验token、查找用户、缓存用户信息等）
    /// </summary>
    public class AzureADAuthenticationHandler : AuthenticationHandler<JwtBearerOptions>
    {
        private const string UserIDClaimType = "unique_name";

        public IEmployeeInfoRepository _employeeInfoRepository;
        private readonly IMemoryCache _memoryCache;

        /// <summary>
        /// 代理人清單不再於認證時查詢，改由前端傳送 Alluserid header，以減少每次 API 呼叫的負擔。
        /// </summary>
        public AzureADAuthenticationHandler(
            IOptionsMonitor<JwtBearerOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            IMemoryCache memoryCache,
            IEmployeeInfoRepository employeeInfoRepository)
            : base(options, logger, encoder, clock)
        {
            _memoryCache = memoryCache;
            _employeeInfoRepository = employeeInfoRepository;
        }

        /// <summary>
        /// 重写 HandleAuthenticateAsync() 方法，实现自己的认证方式（如JWT、Cookie、第三方OAuth等）
        /// </summary>
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // 判断是否 AllowAnonymous
            var endpoint = Context.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<Microsoft.AspNetCore.Authorization.IAllowAnonymous>() != null && !Request.Headers.ContainsKey(HeaderNames.Authorization))
            {
                return AuthenticateResult.NoResult();
            }
            //check header first
            if (!Request.Headers.ContainsKey(HeaderNames.Authorization))
            {
                var errorMsg = $"Missing header: {HeaderNames.Authorization}";
                return AuthenticateResult.Fail(errorMsg);
            }

            //get the header and validate
            string authString = Request.Headers[HeaderNames.Authorization];
            if (string.IsNullOrEmpty(authString) || !authString.StartsWith(JwtBearerDefaults.AuthenticationScheme))
            {
                var errorMsg = "Invalid token.";
                Logger.LogWarning(errorMsg);
                return AuthenticateResult.Fail(errorMsg);
            }

            string token = authString.Substring(JwtBearerDefaults.AuthenticationScheme.Length + 1);
            var jwtHandler = new JwtSecurityTokenHandler();
            JwtSecurityToken jwtToken = jwtHandler.ReadJwtToken(token);

            if (DateTime.UtcNow < jwtToken.ValidFrom || DateTime.UtcNow > jwtToken.ValidTo)
            {
                var errorMsg = "Invalid token. The access token has expired.";
                Logger.LogWarning(errorMsg);
                return AuthenticateResult.Fail(errorMsg);
            }

            var appId = jwtToken.Claims.FirstOrDefault(x => x.Type == "appid")?.Value;
            Console.WriteLine("appId: " + appId);
            // 放行特定 appid，直接返回登入成功
            if ("073d409e-aaa3-4cdc-b3ef-b9ada344a9ac".Equals(appId))
            {
                return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(new ClaimsIdentity(Scheme.Name)), Scheme.Name));
            }
            var loginUserEmail = jwtToken.Claims.FirstOrDefault(x => x.Type == UserIDClaimType)?.Value;
            if (string.IsNullOrEmpty(loginUserEmail))
            {
                var errorMsg = "Invalid token. Get user email failed.";
                Logger.LogWarning(errorMsg);
                return AuthenticateResult.Fail(errorMsg);
            }

            // AAD token解析后只有邮箱地址信息，需要串出emplid存到memoryCache
            var emplid = "";
            var claims = new List<Claim>();
            string MockUserId = Request.Headers["MockUserId"];
            if (!string.IsNullOrEmpty(loginUserEmail))
            {
                EmployeeInfo employeeEntity = new EmployeeInfo();
                if (!string.IsNullOrEmpty(MockUserId))
                {
                    employeeEntity = await _employeeInfoRepository.QueryByEmplid(MockUserId);
                }
                else
                {
                    employeeEntity = await _employeeInfoRepository.QueryByEmail(loginUserEmail);
                }
                emplid = employeeEntity?.emplid;
                claims = new List<Claim>
                {
                     new Claim(ClaimTypes.Name, emplid),
                     new Claim("email", loginUserEmail),
                     new Claim("userName", employeeEntity?.name_a ?? ""),
                     new Claim("appid", appId ?? "")
                };
            }
            if (string.IsNullOrEmpty(emplid))
            {
                var errorMsg = "Invalid token. Get user emplid failed.";
                Logger.LogWarning(errorMsg);
                return AuthenticateResult.Fail(errorMsg);
            }

            var claimsIdentity = new ClaimsIdentity(claims, Scheme.Name);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            return AuthenticateResult.Success(new AuthenticationTicket(claimsPrincipal, Scheme.Name));
        }
    }
}

