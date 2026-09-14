using ERS.DTO;
using ERS.DTO.ArBankStmt;
using Volo.Abp.Application.Services;
using System.Threading.Tasks;

namespace ERS.DTO.ArBankStmt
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
        Task<Result<string>> UploadAsync(ArBankStmtUploadParamDto input, string userId);

        /// <summary>
        /// 下載對賬單 Excel
        /// </summary>
        Task<byte[]> GetArBankStmtExcel(Request<ArBankStmtQueryParamDto> request);

        /// <summary>
        /// 取得 Excel 匯入數據
        /// </summary>
        Task<Result<ExcelDto<dynamic>>> GetArBankStmtExcelData(Request<ArBankStmtQueryParamDto> request);
    }
}
