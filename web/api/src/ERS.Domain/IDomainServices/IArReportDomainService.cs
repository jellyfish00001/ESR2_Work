using ERS.DTO;
using ERS.DTO.ArApprover;
using ERS.DTO.ArFinancePendingAccount;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    public interface IArReportDomainService
    {
        /// <summary>
        /// 待簽核入賬列表分頁查詢
        /// </summary>
        Task<Result<List<ArFinancePendingAccountListDto>>> QueryList(
            Request<ArFinancePendingAccountQueryDto> request, string userId ,string stepname);

        /// <summary>
        /// 入帳明細查詢
        /// </summary>
        Task<Result<List<ArFinancePendingAccountDetailDto>>> QueryDetail(string carryheadId);

        /// <summary>
        /// 同意
        /// </summary>
        Task<Result<string>> Approve(List<string> rnoList, string approveRemark, string userId);

        /// <summary>
        /// 駁回
        /// </summary>
        Task<Result<string>> Reject(List<string> rnoList, string approveRemark, string userId);

        /// <summary>
        /// Reverse Review 同意
        /// </summary>
        Task<Result<string>> ReverseApprove(List<string> rnoList, string approveRemark, string userId);

        /// <summary>
        /// Reverse Review 駁回
        /// </summary>
        Task<Result<string>> ReverseReject(List<string> rnoList, string approveRemark, string userId);
    }
}
