using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    /// <summary>
    /// bd_tax_category 查詢介面
    /// </summary>
    public interface IBDTaxCategoryRepository : IRepository<BDTaxCategory, Guid>
    {
        /// <summary>
        /// 依公司代碼查詢稅金類型清單（未刪除且稅金代碼不為空）
        /// </summary>
        /// <param name="companySap">公司代碼</param>
        /// <returns>符合條件的 BDTaxCategory 清單</returns>
        Task<List<BDTaxCategory>> GetByCompanySapAsync(string companySap);
    }
}
