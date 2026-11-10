using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArBankStmt;
using ERS.IDomainServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERS.Controllers
{
#if DEBUG
    [AllowAnonymous]
#endif
    [Route("api/[controller]")]
    public class ArBankStmtController : BaseController
    {
        private IArBankStmtService _arBankStmtService;

        public ArBankStmtController(IArBankStmtService arBankStmtService)
        {
            _arBankStmtService = arBankStmtService;
        }

        /// <summary>
        /// 查詢銀行對賬單分頁
        /// </summary>
        [HttpPost("query")]
        public async Task<Result<ArBankStmtDto>> Query([FromBody] Request<ArBankStmtQueryParamDto> request)
        {
            return await _arBankStmtService.QueryPageArBankStmt(request);
        }

        /// <summary>
        /// 更新對賬單狀態（無須開單）
        /// </summary>
        [HttpPost("update-status")]
        public async Task<Result<string>> UpdateStatus([FromBody] ArBankStmtUpdateStatusParamDto request)
        {
            return await _arBankStmtService.UpdateStatusAsync(request,this.userId);
        }

        /// <summary>
        /// 上傳銀行對賬單
        /// </summary>
        [HttpPost("upload")]
        public async Task<Result<List<ArBankStmtUploadErrorDto>>> Upload([FromForm] ArBankStmtUploadParamDto request)
        {
            return await _arBankStmtService.UploadAsync(request, this.userId);
        }

        /// <summary>
        /// 下載銀行對賬單 Excel
        /// </summary>
        [HttpPost("download")]
        public async Task<FileResult> Download([FromBody] Request<ArBankStmtQueryParamDto> request)
        {
            byte[] data = await _arBankStmtService.GetArBankStmtExcel(request);
            return ExcelFile(data, "ar-bank-stmt.xlsx");
        }

        /// <summary>
        /// 取得對賬單 Excel 匯入數據
        /// </summary>
        [HttpPost("exportdata")]
        public async Task<Result<ExcelDto<dynamic>>> GetExcelData([FromBody] Request<ArBankStmtQueryParamDto> request)
        {
            return await _arBankStmtService.GetArBankStmtExcelData(request);
        }

        /// <summary>
        /// 查詢已支付銀行單據（用於支付單據編輯）
        /// </summary>
        [HttpPost("query-paid-documents")]
        public async Task<Result<ArBankStmtDto>> QueryPaidDocuments([FromBody] ArBankStmtPaidDocumentsQueryDto queryParam)
        {
            return await _arBankStmtService.QueryPaidDocumentsAsync(queryParam);
        }


        /// <summary>
        /// 上傳富邦帳號金額 (DEV)
        /// </summary>
        [HttpPost("fubonUpload")]
        public async Task<Result<string>> fubonUpload([FromForm] IFormFile file)
        {
            return await _arBankStmtService.fubonUpload(file, this.userId);
        }
    }
}
