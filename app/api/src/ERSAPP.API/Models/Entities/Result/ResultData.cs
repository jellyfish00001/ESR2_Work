namespace ERSAPP.API.Models.Entities.Result
{
	/// <summary>
	/// 返回给前端结果的数据模型
	/// </summary>
	public class ResultData
	{
		/// <summary>
		/// 状态码
		/// </summary>
		public int code { get; set; }

		/// <summary>
		/// 状态
		/// </summary>
		public string status { get; set; }

		/// <summary>
		/// 消息
		/// </summary>
		public string message { get; set; }

		/// <summary>
		/// 数据
		/// </summary>
		public object? body { get; set; }

		/// <summary>
		/// 时间戳
		/// </summary>
		public long timestamp { get; set; }


		/// <summary>
		/// 成功返回
		/// </summary>
		/// <param name="body"></param>
		/// <returns></returns>
		public ResultData success(object? body)
		{
			code = 200;
			status = "OK";
			message = "Success";
			this.body = body;
			//timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			this.timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			return this;
		}


		/// <summary>
		/// 成功返回,自定義Message
		/// </summary>
		/// <param name="message"></param>
		/// <param name="body"></param>
		/// <returns></returns>
		public ResultData success(string message, object? body)
		{
			this.code = 200;
			this.status = "OK";
			this.message = message;
			this.body = body;
			//this.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			this.timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			return this;
		}

		/// <summary>
		/// 失败返回
		/// </summary>
		/// <param name="code"></param>
		/// <param name="message"></param>
		/// <returns></returns>
		public ResultData fail(int code, string message)
		{
			this.code = code;
			this.status = "NG";
			this.message = message;
			this.body = null;
			//this.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			this.timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			return this;
		}
	}
}
