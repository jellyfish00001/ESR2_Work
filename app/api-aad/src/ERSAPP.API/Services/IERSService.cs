using Microsoft.AspNetCore.Mvc;

namespace ERSAPP.API.Services
{
	/// <summary>
	/// Interface for ERS service operations.
	/// </summary>
	public interface IERSService
	{
        /// <summary>
        /// Performs a GET request to the specified path.
        /// </summary>
        /// <param name="path">前端請求路徑.</param>
        /// <param name="token">前端請求Token.</param>
        /// <param name="language">前端請求語言.</param>
        /// <param name="timezone">前端請求时区.</param>
        /// <returns>請求結果.</returns>
        Task<string> ERSGet(string path, string token, string language, string timezone);


        /// <summary>
        /// Performs a GET request to the specified path.
        /// </summary>
        /// <param name="path">The path to send the GET request to.</param>
        /// <param name="timezone">前端請求时区.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the response string.</returns>
        Task<IActionResult> ERSGetImage(string path, string timezone);


        /// <summary>
        /// Performs a POST request to the specified path with the provided data.
        /// </summary>
        /// <param name="path">前端請求路徑.</param>
        /// <param name="token">前端請求Token.</param>
        /// <param name="data">前端請求的數據.</param>
        /// <param name="language">前端請求的語言.</param>
        /// <param name="timezone">前端請求时区.</param>
        /// <returns>請求結果.</returns>
        Task<string> ERSPost(string path, string token, [FromBody] object data, string language, string timezone);


        /// <summary>
        /// Performs a POST request to the specified path with the provided data.
        /// </summary>
        /// <param name="path">前端請求路徑.</param>
        /// <param name="token">前端請求Token.</param>
        /// <param name="data">前端請求的數據.</param>
        /// <param name="language">前端請求的語言.</param>
        /// <param name="timezone">前端請求时区.</param>
        /// <returns>請求結果.</returns>
        Task<string> ERSSubmit(string path, string token, IFormCollection data, string language, string timezone);  //[FromBody] object

        /// <summary>
        /// Performs a PUT request to the specified path with the provided data.
        /// </summary>
        /// <param name="path">前端請求路徑.</param>
        /// <param name="token">前端請求Token.</param>
        /// <param name="data">前端請求的數據.</param>
        /// <param name="language">前端請求的語言.</param>
        /// <param name="timezone">前端請求时区.</param>
        /// <returns>請求結果.</returns>
        Task<string> ERSPut(string path, string token, [FromForm] object data, string language, string timezone);

        /// <summary>
        /// Performs a DELETE request to the specified path.
        /// </summary>
        /// <param name="path">前端請求路徑.</param>
        /// <param name="token">前端請求Token.</param>
        /// <param name="language">前端請求的語言.</param>
        /// <param name="timezone">前端請求时区.</param>
        /// <returns>請求結果.</returns>
        Task<string> ERSDelete(string path, string token, string language, string timezone);
	}


	
}
