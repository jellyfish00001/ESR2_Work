using ERSAPP.API.Models.Entities.Common;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ERSAPP.API.Utilities
{
	/// <summary>
	/// Helper class for generating and validating JWT tokens.
	/// </summary>
	public class JwtHelper
	{
		/// <summary>
		/// JWT 配置
		/// </summary>
		public static readonly JwtConfig jwtConfig = new()
		{
			Secret = AppSettingsHelper.GetAppConfig("Jwt:Secret"),
			Issuer = AppSettingsHelper.GetAppConfig("Jwt:Issuer"),
			Audience = AppSettingsHelper.GetAppConfig("Jwt:Audience"),
			Expiration = int.Parse(AppSettingsHelper.GetAppConfig("Jwt:Expiration"))
		};



		/// <summary>
		/// 生成JwtToken
		/// </summary>
		/// <param name="authInfo">前端Token解析的工号,英文名,邮箱等</param>
		/// <returns>New Token</returns>
		public static string? GenerateToken(AuthInfo authInfo)
		{
			try
			{
				var claims = new[]
				{
									new Claim(JwtRegisteredClaimNames.Name, authInfo.sub),
									new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
									new Claim(JwtRegisteredClaimNames.Iat, DateTime.Now.ToUniversalTime().ToString(), ClaimValueTypes.Integer64)
								};

				var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Secret));
				var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

				var token = new JwtSecurityToken(
					issuer: jwtConfig.Issuer,
					audience: jwtConfig.Audience,
					claims: claims,
					expires: DateTime.Now.AddMinutes(jwtConfig.Expiration),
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
