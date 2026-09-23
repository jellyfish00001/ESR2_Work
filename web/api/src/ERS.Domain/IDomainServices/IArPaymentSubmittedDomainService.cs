using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;
using NPOI.XSSF.UserModel;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款已申請查詢
    /// </summary>
    public interface IArPaymentSubmittedDomainService
    {
        /// <summary>
        /// 已申請列表分頁查詢
        /// </summary>
        Task<Result<List<ArPaymentSubmittedListDto>>> QuerySubmittedList(
            Request<ArPaymentSubmittedQueryDto> request, string userId);

        /// <summary>
        /// 有權限公司別（可填單 ∪ 管理角色公司）
        /// </summary>
        Task<Result<List<string>>> GetAuthorizedCompanies(string userId);

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes();

        /// <summary>
        /// 下載已申請列表 Excel
        /// </summary>
        Task<XSSFWorkbook> DownloadSubmittedList(Request<ArPaymentSubmittedQueryDto> request, string userId);

        /// <summary>
        /// 取消繳款單（temporary／pending_approval；申請人本人）
        /// </summary>
        Task<Result<string>> Cancel(string rno, string userId);
    }
}
