using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArFinancePendingAccount;
using ERS.DTO.ArPayment;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款待簽核入賬清單（Post Review）
    /// </summary>
    public interface IArFinancePendingAccountDomainService
    {
        /// <summary>
        /// 待簽核入賬列表分頁查詢
        /// </summary>
        Task<Result<List<ArFinancePendingAccountListDto>>> QueryList(
            Request<ArFinancePendingAccountQueryDto> request, string userId);

        /// <summary>
        /// Post Review 待簽公司別下拉
        /// </summary>
        Task<Result<List<string>>> GetCompanies(string userId);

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
        /// 批次同意 Post Review
        /// </summary>
        Task<Result<string>> Approve(List<string> rnoList, string approveRemark, string userId);

        /// <summary>
        /// 批次駁回 Post Review
        /// </summary>
        Task<Result<string>> Reject(List<string> rnoList, string approveRemark, string userId);
    }
}
