using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.ArCashCarryDetail;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 繳款入賬明細（ar_cash_carryhead／ar_cash_carrydetail）產製；檢視、編輯與檢核見 IArCashCarryDomainService
    /// </summary>
    public interface IArCashCarryHeadDetailDomainService
    {
        /// <summary>
        /// 產生或重產入賬明細（僅無 ch 或全部 ch 為 Unposted 時允許；DR、SA 各最多一筆 ch）
        /// </summary>
        Task<Result<List<ArCashCarryheadDto>>> GenerateAsync(string rno, string userId);

        /// <summary>
        /// 將符合條件的繳款入賬明細抛送至 SAP
        /// </summary>
        Task SendArToSap();
    }
}
