using ERSAPP.API.Models.Entities.Common;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using ERSAPP.API.Utilities;
using System.Text.Json;
using System.Text;
using System.Net;


namespace ERSAPP.API.Services.Impl
{
	/// <summary>
	/// JWT服务类，提供生成和解析JWT的方法。
	/// </summary>
	public class JWTService : IJWTService
	{
		private readonly JwtConfig _JWTConfig = new()
		{
			Secret = AppSettingsHelper.GetAppConfig("Jwt:Secret"),
			Issuer = AppSettingsHelper.GetAppConfig("Jwt:Issuer"),
			Audience = AppSettingsHelper.GetAppConfig("Jwt:Audience"),
			Expiration = int.Parse(AppSettingsHelper.GetAppConfig("Jwt:Expiration"))
		};
		private readonly string _AnalysisTokenApi = AppSettingsHelper.GetAppConfig("Apis:TokenAPI");
		private readonly HttpClient _HttpClient;

		/// <summary>
		/// 初始化JWTService实例。
		/// </summary>
		/// <param name="HttpClientFactory">HttpClient</param>
		public JWTService(IHttpClientFactory HttpClientFactory)
		{
			_HttpClient = HttpClientFactory.CreateClient();
		}

		/// <summary>
		/// 解析JWT令牌。
		/// </summary>
		/// <param name="token">JWT令牌。</param>
		/// <returns>返回解析后的认证信息。</returns>
		public async Task<AuthInfo> AnalysisTokenAsync(string token)
		{
			try
			{
				//定義新的HttpRequestMessage
				HttpRequestMessage requestMessage = new(HttpMethod.Get, _AnalysisTokenApi);

				// 添加Token到请求头
				requestMessage.Headers.Add("Authorization", token);

				//執行請求
				HttpResponseMessage response = await _HttpClient.SendAsync(requestMessage);

				//判斷返回的Status Code
				if (response.StatusCode == HttpStatusCode.OK)
				{
					//Status Code為200時,返回解析的數據
					var content = await response.Content.ReadAsStringAsync();
					AuthInfo? authInfo = JsonSerializer.Deserialize<AuthInfo>(content.ToString());

					return authInfo ?? new AuthInfo();
				}
				else
				{
					//Status Code不為200,返回空的對象
					return new AuthInfo();
				}
			}
			catch (Exception)
			{
				//異常情況時返回空的對象
				return new AuthInfo();
			}
		}

		/// <summary>
		/// 生成JWT令牌。
		/// </summary>
		/// <param name="emplid">员工ID。</param>
		/// <returns>返回生成的JWT令牌。</returns>
		public async Task<string?> GenerateToken(string emplid)
		{
			try
			{
				var claims = new[]
				{
						new Claim(JwtRegisteredClaimNames.Name, emplid),
						new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
						new Claim(JwtRegisteredClaimNames.Iat, DateTime.Now.ToUniversalTime().ToString(), ClaimValueTypes.Integer64)
					};

				SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(_JWTConfig.Secret));
				SigningCredentials creds = new(key, SecurityAlgorithms.HmacSha256);

				JwtSecurityToken token = new(
					issuer: _JWTConfig.Issuer,
					audience: _JWTConfig.Audience,
					claims: claims,
					expires: DateTime.Now.AddMinutes(_JWTConfig.Expiration),
					signingCredentials: creds);

				return new JwtSecurityTokenHandler().WriteToken(token);
			}
			catch (Exception)
			{
				return null;
			}
		}
	}
}
