using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;
using Microsoft.AspNetCore.Http;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款待簽核
    /// </summary>
    public interface IArPaymentPendingDomainService
    {
        /// <summary>
        /// 待簽核列表分頁查詢
        /// </summary>
        Task<Result<List<ArPaymentPendingListDto>>> QueryPendingList(Request<ArPaymentPendingQueryDto> request, string userId);

        /// <summary>
        /// 公司別下拉（待簽核資料中出現的公司）
        /// </summary>
        Task<Result<List<string>>> GetPendingCompanies(string userId);

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes();

        /// <summary>
        /// 下載分攤 Excel
        /// </summary>
        Task<byte[]> DownloadAllocateExcel(ArPaymentAllocateDownloadDto request, string userId);

        /// <summary>
        /// 上傳分攤 Excel
        /// </summary>
        Task<Result<string>> UploadAllocateExcel(IFormFile excelFile, string userId);
    }
}
