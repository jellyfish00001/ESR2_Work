using ERS.DTO;
using ERS.DTO.ArBankStmt;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    /// <summary>
    /// ArBankStmt DomainService Interface - 定義業務服務方法簽名
    /// </summary>
    public interface IArBankStmtDomainService
    {
        /// <summary>
        /// 查詢對賬單分頁數據
        /// </summary>
        Task<Result<ArBankStmtDto>> QueryPageArBankStmt(Request<ArBankStmtQueryParamDto> request, bool isExcel = false);

        /// <summary>
        /// 更新狀態（無須開單）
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
