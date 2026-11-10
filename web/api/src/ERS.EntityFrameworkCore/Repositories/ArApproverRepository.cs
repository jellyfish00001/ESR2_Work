using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO.ArApprover;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    /// <summary>
    /// 簽核人員維護 Repository
    /// </summary>
    public class ArApproverRepository : EfCoreRepository<ERSDbContext, ArApprover, Guid>, IArApproverRepository
    {
        public ArApproverRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 依公司與步驟名稱清單查詢簽核人
        /// </summary>
        public async Task<List<ArApprover>> GetByCompanyAndStepNames(string company, IEnumerable<string> stepNames)
        {
            List<string> names = stepNames?
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            if (names.Count == 0)
            {
                return new List<ArApprover>();
            }

            List<ArApprover> all = await (await GetDbSetAsync())
                .Where(w => w.company == company)
                .ToListAsync();

            return all
                .Where(w => names.Any(n =>
                    string.Equals(w.step_name, n, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        /// <summary>
        /// 依查詢條件取得簽核人查詢（分頁由呼叫端決定，便於日後列印全量等需求）
        /// </summary>
        public async Task<List<ArApprover>> GetQueryByConditionAsync(ArApproverParamDto condition)
        {
            var dbSet = await GetDbSetAsync();

            return dbSet
                .WhereIf(condition.companyList?.Any() == true,
                    w => condition.companyList.Contains(w.company))
                .WhereIf(condition.stepnameList?.Any() == true,
                    w => condition.stepnameList.Contains(w.step_name))
                .WhereIf(
                    condition.signlevelList?.Any() == true,
                    w => condition.signlevelList
                        .Select(x => x.ToLower())
                        .Contains(w.category.ToLower())
                )
                .OrderBy(w => w.company)
                .ThenBy(w => w.step_name)
                .ThenBy(w => w.approver_emplid)
                .ToList();
        }

        /// <summary>
        /// 判斷相同公司/工號/步驟的簽核資料是否已存在
        /// </summary>
        public async Task<bool> ExistsAsync(string company, string approverEmplid, string stepName)
        {
            var dbSet = await GetDbSetAsync();

            return await dbSet.AnyAsync(w =>
                w.company == company &&
                w.approver_emplid == approverEmplid &&
                w.step_name == stepName);
        }

        /// <summary>
        /// 依公司/工號/步驟取得單筆簽核資料
        /// </summary>
        public async Task<ArApprover> GetByKeyAsync(string company, string approverEmplid, string stepName)
        {
            var dbSet = await GetDbSetAsync();

            return await dbSet.FirstOrDefaultAsync(w =>
                w.company == company &&
                w.approver_emplid == approverEmplid &&
                w.step_name == stepName);
        }

        /// <summary>
        /// 根據 ID 查詢 List
        /// </summary>
        public async Task<List<ArApprover>> GetByIdAsync(List<string> ids)
        {
            var dbContext = await GetDbSetAsync();

            // 轉 GUID
            var guidIds = ids
                .Where(x => Guid.TryParse(x, out _))
                .Select(Guid.Parse)
                .ToList();

            return await dbContext
                .Where(x => guidIds.Contains(x.Id))
                .ToListAsync();
        }
        /// <summary>
        /// 取得財務簽核人員
        /// </summary>
        public async Task<IList<ArApprover>> GetFinanceApprover(string company, string plant, string category, string stepName)
        {
            return await (await GetDbSetAsync()).
               Where(w => w.company == company && w.category == category
                  && w.plant.Trim().ToLower() == plant.ToLower()
                   && w.step_name == stepName)
                .AsNoTracking().ToListAsync();
        }
    }
}
