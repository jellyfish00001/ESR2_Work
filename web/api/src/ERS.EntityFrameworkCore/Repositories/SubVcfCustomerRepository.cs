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
    public class SubVcfCustomerRepository : EfCoreRepository<ERSDbContext, SubVcfCustomer, Guid>, ISubVcfCustomerRepository
    {
        public SubVcfCustomerRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 取得暫存表最大 last_update 作為增量水位
        /// </summary>
        public async Task<DateTime?> GetMaxLastUpdateAsync()
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.SubVcfCustomer
                .Where(x => !x.isdeleted && x.last_update != null)
                .MaxAsync(x => (DateTime?)x.last_update);
        }

        /// <summary>
        /// 依 customer_code 更新或新增暫存列
        /// </summary>
        public async Task UpsertByCustomerCodeAsync(List<SubVcfCustomer> rows)
        {
            if (rows == null || rows.Count == 0)
            {
                return;
            }

            var dbContext = await GetDbContextAsync();
            List<string> codes = rows
                .Where(r => !string.IsNullOrWhiteSpace(r.customer_code))
                .Select(r => r.customer_code.Trim())
                .Distinct()
                .ToList();

            if (codes.Count == 0)
            {
                return;
            }

            List<SubVcfCustomer> existingRows = await dbContext.SubVcfCustomer
                .Where(x => codes.Contains(x.customer_code))
                .ToListAsync();

            var existingByCode = existingRows.ToDictionary(x => x.customer_code.Trim(), StringComparer.Ordinal);

            foreach (SubVcfCustomer row in rows)
            {
                if (string.IsNullOrWhiteSpace(row.customer_code))
                {
                    continue;
                }

                string code = row.customer_code.Trim();
                if (existingByCode.TryGetValue(code, out SubVcfCustomer existing))
                {
                    CopySubVcfCustomerFields(row, existing);
                    existing.mdate = DateTime.Now;
                    existing.muser = "system";
                    existing.isdeleted = false;
                    continue;
                }

                SubVcfCustomer inserted = new SubVcfCustomer();
                CopySubVcfCustomerFields(row, inserted);
                inserted.customer_code = code;
                inserted.cdate = DateTime.Now;
                inserted.cuser = "system";
                inserted.mdate = DateTime.Now;
                inserted.muser = "system";
                inserted.isdeleted = false;
                await InsertAsync(inserted, autoSave: false);
                existingByCode[code] = inserted;
            }

            await dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// 清空暫存表
        /// </summary>
        public async Task TruncateSubVcfCustomer()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlRawAsync("TRUNCATE TABLE sub_vcf_customer");
        }

        /// <summary>
        /// 暫存同步至主表
        /// </summary>
        public async Task SyncToMain()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"CALL procedure_sub_vcf_customer_to_ar_sys_vcf_customer()");
        }

        /// <summary>
        /// 複製訂閱欄位至目標列
        /// </summary>
        private static void CopySubVcfCustomerFields(SubVcfCustomer source, SubVcfCustomer target)
        {
            target.acct_group = source.acct_group;
            target.city = source.city;
            target.corp_group = source.corp_group;
            target.country_code = source.country_code;
            target.cty_key = source.cty_key;
            target.customer_add1 = source.customer_add1;
            target.customer_add2 = source.customer_add2;
            target.customer_add3 = source.customer_add3;
            target.customer_add4 = source.customer_add4;
            target.customer_add5 = source.customer_add5;
            target.customer_code = source.customer_code;
            target.customer_name1 = source.customer_name1;
            target.customer_name2 = source.customer_name2;
            target.customer_name3 = source.customer_name3;
            target.customer_name4 = source.customer_name4;
            target.e_invoice_type = source.e_invoice_type;
            target.email = source.email;
            target.house_number = source.house_number;
            target.lang_key = source.lang_key;
            target.last_update = source.last_update;
            target.phone1 = source.phone1;
            target.phone2 = source.phone2;
            target.post_code = source.post_code;
            target.pre_customer_code = source.pre_customer_code;
            target.region = source.region;
            target.search_term1 = source.search_term1;
            target.search_term2 = source.search_term2;
            target.time_zone = source.time_zone;
            target.trade_partner = source.trade_partner;
            target.undeliverable = source.undeliverable;
            target.vat_no = source.vat_no;
            target.vendor_code = source.vendor_code;
        }
    }
}
