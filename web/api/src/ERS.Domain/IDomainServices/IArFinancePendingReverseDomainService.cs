using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArFinancePendingReverse;
using ERS.DTO.ArPayment;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款待簽核 Reverse 清單（Reverse Review）
    /// </summary>
    public interface IArFinancePendingReverseDomainService
    {
        /// <summary>
        /// 待簽核 Reverse 列表分頁查詢
        /// </summary>
        Task<Result<List<ArFinancePendingReverseListDto>>> QueryList(
            Request<ArFinancePendingReverseQueryDto> request, string userId);

        /// <summary>
        /// Reverse Review 待簽公司別下拉
        /// </summary>
        Task<Result<List<string>>> GetCompanies(string userId);

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes();

        /// <summary>
        /// 入賬明細查詢
        /// </summary>
        Task<Result<List<ArFinancePendingReverseDetailDto>>> QueryDetail(
            string rno, string carryNo, string userId);

        /// <summary>
        /// 批次同意 Reverse Review
        /// </summary>
        Task<Result<string>> Approve(List<string> rnoList, string approveRemark, string userId);

        /// <summary>
        /// 批次駁回 Reverse Review
        /// </summary>
        Task<Result<string>> Reject(List<string> rnoList, string approveRemark, string userId);
    }
}
