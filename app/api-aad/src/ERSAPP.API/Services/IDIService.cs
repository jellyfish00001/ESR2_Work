using ERSAPP.API.Models.Entities.Common;

namespace ERSAPP.API.Services
{
	/// <summary>
	/// DI Service interface for retrieving IDM information.
	/// </summary>
	public interface IDIService
	{
		/// <summary>
		/// 解析发票文件上的QR Code.
		/// </summary>
		/// <param name="file">上传的发票文件.</param>
		/// <returns>解析结果.</returns>
		Task<string> AnalysisQRCode(IFormFile file);


		/// <summary>
		/// 根据发票文件读取ERS发票池信息.
		/// </summary>
		/// <param name="file">上传的发票文件.</param>
		/// <param name="token">授权令牌.</param>
		/// <param name="language">請求語言.</param>
		/// <param name="emplid"></param>
		/// <returns>读取结果.</returns>
		Task<string> ERSInvoiceRead(IFormFile file, string token, string language, string emplid);


		/// <summary>
		/// 调用DI API解析发票文件.
		/// </summary>
		/// <param name="file">上传的文件.</param>
		/// <param name="emplid">工号.</param>
		/// <param name="dIInfo">DI配置.</param>
		/// <returns>解析结果.</returns>
		Task<string> DIAnalysisFile(IFormFile file, string emplid, DIInfo dIInfo);
	}
}
