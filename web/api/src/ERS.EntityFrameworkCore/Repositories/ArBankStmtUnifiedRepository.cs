using ERS.Entities.Bank;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.IRepositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERS.EntityFrameworkCore.Repositories.Bank
{
    public class ArBankStmtUnifiedRepository : EfCoreRepository<ERSDbContext, ArBankStmtUnified, Guid>, IArBankStmtUnifiedRepository
    {
        public ArBankStmtUnifiedRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider) { }

        public async Task<ArBankStmtUnified> GetByRnoAsync(string rno)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.ArBankStmtUnified.FirstOrDefaultAsync(x => x.rno == rno && !x.isdeleted);
        }

        public async Task<List<ArBankStmtUnified>> GetByStatusAsync(string status, List<string> companylist, string rno)
        {
            var dbContext = await GetDbContextAsync();

            return await dbContext.ArBankStmtUnified
                .Where(x => !x.isdeleted)
                .WhereIf(!string.IsNullOrWhiteSpace(status), x => x.status == status)
                .WhereIf(companylist != null && companylist.Any(), x => companylist.Contains(x.company))
                .WhereIf(!string.IsNullOrWhiteSpace(rno), x => x.rno == rno)
                .OrderByDescending(x => x.cdate)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<(List<ArBankStmtUnified> items, int total)> QueryAsync(List<string> companies, string status, string rno, int pageIndex, int pageSize)
        {
            var dbContext = await GetDbContextAsync();
            var query = dbContext.ArBankStmtUnified.Where(x => !x.isdeleted);

            if (companies != null && companies.Count > 0) query = query.Where(x => companies.Contains(x.company));
            if (!string.IsNullOrEmpty(status)) query = query.Where(x => x.status == status);
            if (!string.IsNullOrEmpty(rno)) query = query.Where(x => x.rno.Contains(rno));

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.cdate).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

            return (items, total);
        }

        public async Task UpdateStatusAsync(List<Guid> ids, string newStatus, string userid)
        {
            var dbContext = await GetDbContextAsync();
            var records = await dbContext.ArBankStmtUnified.Where(x => ids.Contains(x.Id) && !x.isdeleted).ToListAsync();

            foreach (var record in records)
            {
                record.status = newStatus;
                record.mdate = DateTime.UtcNow;
                record.muser = userid;
            }

            await dbContext.SaveChangesAsync();
        }

        public async Task<List<ArBankStmtUnified>> QueryPaidDocumentsAsync(DateTime paymentDate, string company, string payerName = null)
        {
            var dbContext = await GetDbContextAsync();
            string upperCompany = (company ?? string.Empty).ToUpper();
            return await dbContext.ArBankStmtUnified
                .Where(x => !x.isdeleted &&
                           x.company.ToUpper() == upperCompany &&
                           x.txnTime.HasValue &&
                           x.txnTime.Value.Date == paymentDate.Date &&
                           x.status == ERSConsts.ArPaymentBankStmtStatus.unposted.ToString() &&
                           (string.IsNullOrEmpty(payerName) || (x.payerName ?? "").Contains(payerName)))
                .ToListAsync();
        }

        public async Task<HashSet<string>> GetExistingTxnTimeAccountAmountKeysAsync(string company, List<ArBankStmtUnified> items)
        {
            var candidates = items.Where(x => ArBankStmtKeyBuilder.Unified(x) != null).ToList();
            if (!candidates.Any())
                return new HashSet<string>();

            var requestedKeys = candidates.Select(ArBankStmtKeyBuilder.Unified).ToHashSet();
            var minTime = candidates.Min(x => x.txnTime.Value);
            minTime = new DateTime(minTime.Year, minTime.Month, minTime.Day, minTime.Hour, minTime.Minute, 0);
            var maxTime = candidates.Max(x => x.txnTime.Value);
            var upperTime = new DateTime(maxTime.Year, maxTime.Month, maxTime.Day, maxTime.Hour, maxTime.Minute, 0).AddMinutes(1);
            var accounts = candidates.Select(x => x.ourAccount).Distinct().ToList();
            var amounts = candidates.Select(x => x.amount.Value).Distinct().ToList();

            var dbContext = await GetDbContextAsync();
            var existing = await dbContext.ArBankStmtUnified
                .Where(x => !x.isdeleted &&
                            x.company == company &&
                            x.txnTime >= minTime && x.txnTime < upperTime &&
                            accounts.Contains(x.ourAccount) &&
                            x.amount.HasValue && amounts.Contains(x.amount.Value))
                .ToListAsync();

            return existing
                .Select(ArBankStmtKeyBuilder.Unified)
                .Where(k => k != null && requestedKeys.Contains(k))
                .ToHashSet();
        }
    }
}
