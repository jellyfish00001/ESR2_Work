namespace ERSAPP.API.Models.Entities.Common
{
	/// <summary>
	/// IDM信息
	/// </summary>
	public class AuthInfo
	{
		/// <summary>
		/// 用户ID
		/// </summary>
		public string sub { get; set; }

		/// <summary>
		/// 用户英文名
		/// </summary>
		public string name { get; set; }

		/// <summary>
		/// 用户邮箱
		/// </summary>
		public string email { get; set; }

		/// <summary>
		/// 未知
		/// </summary>
		public string act_sub { get; set; }
	}
}
