using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArAccountReport;
using ERS.DTO.ArFinancePendingAccount;
using ERS.DTO.ArPayment;
using NPOI.XSSF.UserModel;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款入賬清單明細報表
    /// </summary>
    public interface IArAccountReportDomainService
    {
        /// <summary>
        /// 入賬清單分頁查詢
        /// </summary>
        Task<Result<List<ArAccountReportListDto>>> QueryList(
            Request<ArAccountReportQueryDto> request, string userId);

        /// <summary>
        /// 登入者有權限公司別
        /// </summary>
        Task<Result<List<string>>> GetAuthorizedCompanies(string userId);

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes();

        /// <summary>
        /// 入賬明細查詢
        /// </summary>
        Task<Result<List<ArFinancePendingAccountDetailDto>>> QueryDetail(
            string rno, string carryNo, string userId);

        /// <summary>
        /// 下載入賬清單 Excel
        /// </summary>
        Task<XSSFWorkbook> Download(
            Request<ArAccountReportQueryDto> request, string userId, string allPage);

        /// <summary>
        /// 發起 Reverse（Posted → Reversing + Reverse Review）
        /// </summary>
        Task<Result<string>> Reverse(string carryNo, string reverseReason, string userId);

        /// <summary>
        /// 更新 Reverse 傳票號（ApprovedReversed → Reversed）
        /// </summary>
        Task<Result<string>> UpdateReverseDocNo(string carryNo, string docNo, string userId);
    }
}
