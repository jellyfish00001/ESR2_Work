using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO.ArApprover;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    /// <summary>
    /// 簽核人員維護 Repository
    /// </summary>
    public interface IArApproverRepository : IRepository<ArApprover, Guid>
    {
        /// <summary>
        /// 依公司與步驟名稱清單查詢簽核人
        /// </summary>
        Task<List<ArApprover>> GetByCompanyAndStepNames(string company, IEnumerable<string> stepNames);

        /// <summary>
        /// 依查詢條件取得簽核人查詢（分頁由呼叫端決定，便於日後列印全量等需求）
        /// </summary>
        Task<List<ArApprover>> GetQueryByConditionAsync(ArApproverParamDto condition);

        /// <summary>
        /// 判斷相同公司/工號/步驟的簽核資料是否已存在
        /// </summary>
        Task<bool> ExistsAsync(string company, string approverEmplid, string stepName);

        /// <summary>
        /// 依公司/工號/步驟取得單筆簽核資料
        /// </summary>
        Task<ArApprover> GetByKeyAsync(string company, string approverEmplid, string stepName);

        /// <summary>
        /// 根據 ID 查詢 List
        /// </summary>
        Task<List<ArApprover>> GetByIdAsync(List<string> ids);
        Task<IList<ArApprover>> GetFinanceApprover(string company, string plant, string category, string stepName);

    }
}
