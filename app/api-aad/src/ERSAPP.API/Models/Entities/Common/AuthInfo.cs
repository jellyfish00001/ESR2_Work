namespace ERSAPP.API.Models.Entities.Common
{
	/// <summary>
	/// IDM信息
	/// </summary>
	public class AuthInfo
	{
		/// <summary>
		/// 工号
		/// </summary>
		public string emplid { get; set; }

		/// <summary>
		/// 部门
		/// </summary>
		public string deptid { get; set; }

		/// <summary>
		/// 中文名
		/// </summary>
		public string cname { get; set; }

        /// <summary>
        /// 英文名
        /// </summary>
        public string ename { get; set; }

        /// <summary>
        /// 用户邮箱
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string phone { get; set; }

		/// <summary>
		/// 
		/// </summary>
		public bool isaccount { get; set; }

		/// <summary>
		/// 公司代码
		/// </summary>
		public string company { get; set; }

    }
}
