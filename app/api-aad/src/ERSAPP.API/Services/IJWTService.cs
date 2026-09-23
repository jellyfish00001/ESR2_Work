using ERSAPP.API.Models.Entities.Common;

namespace ERSAPP.API.Services
{
	/// <summary>
	/// Interface for JWT Service
	/// </summary>
	public interface IJWTService
	{
		/// <summary>
		/// Analyzes the given token asynchronously.
		/// </summary>
		/// <param name="token">The token to analyze.</param>
		/// <returns>A task that represents the asynchronous operation. The task result contains the authentication information.</returns>
		Task<AuthInfo> AnalysisTokenAsync(string token);

		/// <summary>
		/// Generates a token for the given employee ID.
		/// </summary>
		/// <param name="emplid">The employee ID.</param>
		/// <returns>A task that represents the asynchronous operation. The task result contains the generated token.</returns>
		Task<string> GenerateToken(string emplid);
	}
}
