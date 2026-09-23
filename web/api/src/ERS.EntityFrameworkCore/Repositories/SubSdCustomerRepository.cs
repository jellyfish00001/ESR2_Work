using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    /// <summary>
    /// 客戶主檔訂閱暫存
    /// </summary>
    public class SubSdCustomerRepository : EfCoreRepository<ERSDbContext, SubSdCustomer, string>, ISubSdCustomerRepository
    {
        public SubSdCustomerRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 依 KUNNR 更新或新增暫存列
        /// </summary>
        public async Task UpsertByKunnrAsync(List<SubSdCustomer> rows)
        {
            if (rows == null || rows.Count == 0)
            {
                return;
            }

            var dbContext = await GetDbContextAsync();
            List<string> codes = rows
                .Where(r => !string.IsNullOrWhiteSpace(r.KUNNR))
                .Select(r => r.KUNNR.Trim())
                .Distinct()
                .ToList();

            if (codes.Count == 0)
            {
                return;
            }

            List<SubSdCustomer> existingRows = await dbContext.SubSdCustomer
                .Where(x => codes.Contains(x.KUNNR))
                .ToListAsync();

            var existingByCode = existingRows.ToDictionary(x => x.KUNNR.Trim(), StringComparer.Ordinal);

            foreach (SubSdCustomer row in rows)
            {
                if (string.IsNullOrWhiteSpace(row.KUNNR))
                {
                    continue;
                }

                string code = row.KUNNR.Trim();
                if (existingByCode.TryGetValue(code, out SubSdCustomer existing))
                {
                    existing.NAME1 = row.NAME1;
                    existing.KTOKD = row.KTOKD;
                    continue;
                }

                SubSdCustomer inserted = new SubSdCustomer
                {
                    KUNNR = code,
                    NAME1 = row.NAME1,
                    KTOKD = row.KTOKD
                };
                await InsertAsync(inserted, autoSave: false);
                existingByCode[code] = inserted;
            }

            await dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// 清空暫存表
        /// </summary>
        public async Task TruncateSubSdCustomer()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlRawAsync("TRUNCATE TABLE sub_sd_customer");
        }

        /// <summary>
        /// 暫存同步至主表
        /// </summary>
        public async Task SyncToMain()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"CALL procedure_sub_sd_customer_to_ar_sys_sd_customer()");
        }
    }
}
