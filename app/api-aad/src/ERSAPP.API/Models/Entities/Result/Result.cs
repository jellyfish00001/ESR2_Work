namespace ERSAPP.API.Models.Entities.Result
{
	/// <summary>
	/// Represents a result with a status, message, and data.
	/// </summary>
	/// <typeparam name="T">The type of the data.</typeparam>
	public class Result<T>
	{
		/// <summary>
		/// Gets or sets the status of the result.
		/// </summary>
		public int status { get; set; }

		/// <summary>
		/// Gets or sets the message of the result.
		/// </summary>
		public string message { get; set; }

		/// <summary>
		/// Gets or sets the data of the result.
		/// </summary>
		public T data { get; set; }
	}
}
