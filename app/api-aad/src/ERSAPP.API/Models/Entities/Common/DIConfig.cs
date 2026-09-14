namespace ERSAPP.API.Models.Entities.Common
{
	/// <summary>
	/// DI API的相關配置
	/// </summary>
	public class DIConfig
	{
		/// <summary>
		/// DI API的URL
		/// </summary>
		public string url { get; set; }

		/// <summary>
		/// DI API的方法
		/// </summary>
		public string method { get; set; }

		/// <summary>
		/// 從DI API申請的Client ID
		/// </summary>
		public string clientId { get; set; }
	}
}
