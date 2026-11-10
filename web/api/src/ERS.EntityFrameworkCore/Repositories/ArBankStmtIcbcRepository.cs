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
    public class ArBankStmtIcbcRepository : EfCoreRepository<ERSDbContext, ArBankStmtIcbc, Guid>, IArBankStmtIcbcRepository
    {
        public ArBankStmtIcbcRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider) { }

        public async Task<ArBankStmtIcbc> GetByRnoAsync(string rno)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.ArBankStmtIcbc.FirstOrDefaultAsync(x => x.rno == rno && !x.isdeleted);
        }

        public async Task<List<ArBankStmtIcbc>> GetByStatusAsync(string status, List<string> companylist, string rno)
        {
            var dbContext = await GetDbContextAsync();

            return await dbContext.ArBankStmtIcbc
                .Where(x => !x.isdeleted)
                .WhereIf(!string.IsNullOrWhiteSpace(status), x => x.status == status)
                .WhereIf(companylist != null && companylist.Any(), x => companylist.Contains(x.company))
                .WhereIf(!string.IsNullOrWhiteSpace(rno), x => x.rno == rno)
                .OrderByDescending(x => x.cdate)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<(List<ArBankStmtIcbc> items, int total)> QueryAsync(List<string> companies, string status, string rno, int pageIndex, int pageSize)
        {
            var dbContext = await GetDbContextAsync();
            var query = dbContext.ArBankStmtIcbc.Where(x => !x.isdeleted);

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
            var records = await dbContext.ArBankStmtIcbc.Where(x => ids.Contains(x.Id) && !x.isdeleted).ToListAsync();

            foreach (var record in records)
            {
                record.status = newStatus;
                record.mdate = DateTime.UtcNow;
                record.muser = userid;
            }

            await dbContext.SaveChangesAsync();
        }

        public async Task<List<ArBankStmtIcbc>> QueryPaidDocumentsAsync(DateTime paymentDate, string company, string payerName = null)
        {
            var dbContext = await GetDbContextAsync();
            string upperCompany = (company ?? string.Empty).ToUpper();
            return await dbContext.ArBankStmtIcbc
                .Where(x => !x.isdeleted &&
                           x.company.ToUpper() == upperCompany &&
                           x.txnTime.HasValue &&
                           x.txnTime.Value.Date == paymentDate.Date &&
                           x.status == ERSConsts.ArPaymentBankStmtStatus.unposted.ToString() &&
                           (string.IsNullOrEmpty(payerName) || (x.counterName ?? "").Contains(payerName)))
                .ToListAsync();
        }

        public async Task<HashSet<string>> GetExistingTxnTimeBalanceKeysAsync(List<ArBankStmtIcbc> items)
        {
            var requestedKeys = items.Select(ArBankStmtKeyBuilder.Icbc).Where(k => k != null).ToHashSet();
            if (!requestedKeys.Any())
                return new HashSet<string>();

            var candidates = items.Where(x => ArBankStmtKeyBuilder.Icbc(x) != null).ToList();
            var minTime = candidates.Min(x => x.txnTime.Value);
            minTime = new DateTime(minTime.Year, minTime.Month, minTime.Day, minTime.Hour, minTime.Minute, 0);
            var maxTime = candidates.Max(x => x.txnTime.Value);
            var upperTime = new DateTime(maxTime.Year, maxTime.Month, maxTime.Day, maxTime.Hour, maxTime.Minute, 0).AddMinutes(1);
            var balances = candidates.Select(x => x.balance.Value).Distinct().ToList();

            var dbContext = await GetDbContextAsync();
            var existing = await dbContext.ArBankStmtIcbc
                .Where(x => !x.isdeleted &&
                            x.txnTime >= minTime && x.txnTime < upperTime &&
                            x.balance.HasValue && balances.Contains(x.balance.Value))
                .ToListAsync();

            return existing
                .Select(ArBankStmtKeyBuilder.Icbc)
                .Where(k => k != null && requestedKeys.Contains(k))
                .ToHashSet();
        }
    }
}
