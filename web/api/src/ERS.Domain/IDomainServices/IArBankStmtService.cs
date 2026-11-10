using ERS.DTO;
using ERS.DTO.ArBankStmt;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace ERS.IDomainServices
{
    /// <summary>
    /// ArBankStmt Service Interface
    /// </summary>
    public interface IArBankStmtService : IApplicationService
    {
        /// <summary>
        /// 查詢對賬單分頁
        /// </summary>
        Task<Result<ArBankStmtDto>> QueryPageArBankStmt(Request<ArBankStmtQueryParamDto> request);

        /// <summary>
        /// 更新狀態
        /// </summary>
        Task<Result<string>> UpdateStatusAsync(ArBankStmtUpdateStatusParamDto input, string userid);

        /// <summary>
        /// 上傳對賬單
        /// </summary>
        Task<Result<List<ArBankStmtUploadErrorDto>>> UploadAsync(ArBankStmtUploadParamDto input, string userId);

        /// <summary>
        /// 下載對賬單 Excel
        /// </summary>
        Task<byte[]> GetArBankStmtExcel(Request<ArBankStmtQueryParamDto> request);

        /// <summary>
        /// 取得 Excel 匯入數據
        /// </summary>
        Task<Result<ExcelDto<dynamic>>> GetArBankStmtExcelData(Request<ArBankStmtQueryParamDto> request);

        /// <summary>
        /// 查詢已支付銀行單據（用於支付單據編輯）
        /// 根據支付方式查詢相應的已支付銀行單據
        /// </summary>
        Task<Result<ArBankStmtDto>> QueryPaidDocumentsAsync(ArBankStmtPaidDocumentsQueryDto queryParam);

        /// <summary>
        /// 將繳款單號寫入對帳單 rno
        /// </summary>
        Task<Result<string>> BindPaymentSlipRnoAsync(Guid stmtId, string rno);

        /// <summary>
        /// 上傳富邦帳號金額 (DEV)
        /// </summary>
        Task<Result<string>> fubonUpload(IFormFile file, string userid);
    }
}
