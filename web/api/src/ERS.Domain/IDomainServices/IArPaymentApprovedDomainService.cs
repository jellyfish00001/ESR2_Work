using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArPayment;
using NPOI.XSSF.UserModel;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款已簽核查詢
    /// </summary>
    public interface IArPaymentApprovedDomainService
    {
        /// <summary>
        /// 已簽核列表分頁查詢
        /// </summary>
        Task<Result<List<ArPaymentApprovedListDto>>> QueryApprovedList(
            Request<ArPaymentApprovedQueryDto> request, string userId);

        /// <summary>
        /// 有權限公司別（可填單 ∪ 管理角色公司）
        /// </summary>
        Task<Result<List<string>>> GetAuthorizedCompanies(string userId);

        /// <summary>
        /// 繳款類別下拉
        /// </summary>
        Task<Result<List<ArPaymentPendingOptionDto>>> GetPaymentTypes();

        /// <summary>
        /// 下載已簽核列表 Excel
        /// </summary>
        Task<XSSFWorkbook> DownloadApprovedList(Request<ArPaymentApprovedQueryDto> request, string userId);
    }
}
