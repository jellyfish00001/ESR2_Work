using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArCashCarryDetail;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款入賬明細檢視、會計編輯、重產與檢核（產製見 IArCashCarryHeadDetailDomainService）
    /// </summary>
    public interface IArCashCarryDomainService
    {
        /// <summary>
        /// 取回單張繳款單的入賬明細與目前使用者的檢視／編輯／重產權限
        /// </summary>
        Task<Result<ArCashCarryViewDto>> GetViewAsync(string rno, string userId);

        /// <summary>
        /// 會計編輯白名單欄位（權限、Unposted、欄寬檢核後就地更新並寫 history_update）
        /// </summary>
        Task<Result<string>> UpdateDetailsAsync(string rno, List<ArCashCarrydetailEditDto> edits, string userId);

        /// <summary>
        /// 手動重產（限具繳款管理角色的 Finance1 待簽人）
        /// </summary>
        Task<Result<List<ArCashCarryheadDto>>> RegenerateAsync(string rno, string userId);

        /// <summary>
        /// Finance 1 同意前檢核（ch 存在、借貸平衡（SA 除外）、42180000 必填、欄寬）
        /// </summary>
        Task<Result<List<string>>> ValidateForFinance1Async(string rno);

        /// <summary>
        /// 回壓 ch 與 cd 的 acctant
        /// </summary>
        Task<Result<string>> SetAcctantAsync(string rno, string acctant);
    }
}
