namespace ERSAPP.API.Models.Entities.Common
{
	/// <summary>
	/// 生成Token的相關配置.
	/// </summary>
	public class JwtConfig
	{
		/// <summary>
		/// JWT秘鑰
		/// </summary>
		public string Secret { get; set; }
		/// <summary>
		/// JWT issuer
		/// </summary>
		public string Issuer { get; set; }
		/// <summary>
		/// JWT audience
		/// </summary>
		public string Audience { get; set; }
		/// <summary>
		/// JWT expiration time
		/// </summary>
		public int Expiration { get; set; }
	}
}
