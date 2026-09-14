using ERS.DTO;
using ERS.DTO.ArSysBarcode;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 手機條碼主檔領域服務
    /// </summary>
    public interface IArSysBarcodeDomainService
    {
        /// <summary>
        /// 查詢指定工號的手機條碼
        /// </summary>
        Task<Result<ArSysBarcodeDto>> GetMine(string emplid);

        /// <summary>
        /// 有效愛心碼下拉
        /// </summary>
        Task<Result<List<ArSysCharityOptionDto>>> GetCharities();

        /// <summary>
        /// 儲存登入者手機條碼
        /// </summary>
        Task<Result<string>> Save(ArSysBarcodeSaveDto request, string userId);

        /// <summary>
        /// 大量上傳
        /// </summary>
        Task<Result<string>> BatchUpload(IFormFile excelFile, string userId);
    }
}
