namespace ERSAPP.API.Models.Entities.Common
{
	/// <summary>
	/// 請求信息
	/// </summary>
	public class LimitInfo
	{
		/// <summary>
		/// 請求次數
		/// </summary>
		public int Count { get; set; }

		/// <summary>
		/// 請求開始時間
		/// </summary>
		public DateTime StartTime { get; set; }
	}
}
