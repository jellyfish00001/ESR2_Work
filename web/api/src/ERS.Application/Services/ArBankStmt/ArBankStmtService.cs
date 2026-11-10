using ERS.DTO;
using ERS.DTO.ArBankStmt;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace ERS.Services.ArBankStmt
{
    /// <summary>
    /// ArBankStmt Application Service
    /// 委派業務邏輯給 DomainService，處理 DTO 轉換
    /// </summary>
    public class ArBankStmtService : ApplicationService, IArBankStmtService
    {
        private readonly IArBankStmtDomainService _ArBankStmtDomainService;

        public ArBankStmtService(IArBankStmtDomainService ArBankStmtDomainService)
        {
            _ArBankStmtDomainService = ArBankStmtDomainService;
        }

        /// <summary>
        /// 查詢對賬單分頁
        /// </summary>
        public async Task<Result<ArBankStmtDto>> QueryPageArBankStmt(Request<ArBankStmtQueryParamDto> request)
        {
            return await _ArBankStmtDomainService.QueryPageArBankStmt(request, false);
        }

        /// <summary>
        /// 更新狀態
        /// </summary>
        public async Task<Result<string>> UpdateStatusAsync(ArBankStmtUpdateStatusParamDto input, string userid)
        {
            return await _ArBankStmtDomainService.UpdateStatusAsync(input, userid);
        }

        /// <summary>
        /// 上傳對賬單
        /// </summary>
        public async Task<Result<List<ArBankStmtUploadErrorDto>>> UploadAsync(ArBankStmtUploadParamDto input, string userId)
        {
            return await _ArBankStmtDomainService.UploadAsync(input, userId);
        }

        /// <summary>
        /// 下載對賬單 Excel
        /// </summary>
        public async Task<byte[]> GetArBankStmtExcel(Request<ArBankStmtQueryParamDto> request)
        {
            return await _ArBankStmtDomainService.GetArBankStmtExcel(request);
        }

        /// <summary>
        /// 取得 Excel 匯入數據
        /// </summary>
        public async Task<Result<ExcelDto<dynamic>>> GetArBankStmtExcelData(Request<ArBankStmtQueryParamDto> request)
        {
            return await _ArBankStmtDomainService.GetArBankStmtExcelData(request);
        }

        /// <summary>
        /// 查詢已支付銀行單據（用於支付單據編輯）
        /// </summary>
        public async Task<Result<ArBankStmtDto>> QueryPaidDocumentsAsync(ArBankStmtPaidDocumentsQueryDto queryParam)
        {
            return await _ArBankStmtDomainService.QueryPaidDocumentsAsync(queryParam);
        }

        /// <summary>
        /// 將繳款單號寫入對帳單 rno
        /// </summary>
        public Task<Result<string>> BindPaymentSlipRnoAsync(Guid stmtId, string rno)
        {
            return _ArBankStmtDomainService.BindPaymentSlipRnoAsync(stmtId, rno);
        }

        /// <summary>
        /// 上傳富邦帳號金額 (DEV)
        /// </summary>
        public Task<Result<string>> fubonUpload(IFormFile file, string userid)
        {
            return _ArBankStmtDomainService.fubonUpload(file, userid);
        }
    }
}
