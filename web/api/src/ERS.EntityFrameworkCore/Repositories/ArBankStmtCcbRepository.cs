using ERS.Entities.Bank;
using ERS.Entities.Company;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.EntityFrameworkCore.Repositories.Bank
{
    public class ArBankStmtCcbRepository : EfCoreRepository<ERSDbContext, ArBankStmtCcb, Guid>, IArBankStmtCcbRepository
    {
        public ArBankStmtCcbRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider) { }

        public async Task<ArBankStmtCcb> GetByRnoAsync(string rno)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.ArBankStmtCcb.FirstOrDefaultAsync(x => x.rno == rno && !x.isdeleted);
        }

        public async Task<List<ArBankStmtCcb>> GetByStatusAsync(string status, List<string> companylist, string rno)
        {
            var dbContext = await GetDbContextAsync();

            return await dbContext.ArBankStmtCcb
                .Where(x => !x.isdeleted)
                .WhereIf(!string.IsNullOrWhiteSpace(status), x => x.status == status)
                .WhereIf(companylist != null && companylist.Any(), x => companylist.Contains(x.company))
                .WhereIf(!string.IsNullOrWhiteSpace(rno), x => x.rno == rno)
                .OrderByDescending(x => x.cdate)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<(List<ArBankStmtCcb> items, int total)> QueryAsync(List<string> companies, string status, string rno, int pageIndex, int pageSize)
        {
            var dbContext = await GetDbContextAsync();
            var query = dbContext.ArBankStmtCcb.Where(x => !x.isdeleted);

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
            var records = await dbContext.ArBankStmtCcb.Where(x => ids.Contains(x.Id) && !x.isdeleted).ToListAsync();

            foreach (var record in records)
            {
                record.status = newStatus;
                record.mdate = DateTime.UtcNow;
                record.muser = userid;
            }

            await dbContext.SaveChangesAsync();
        }

        public async Task<List<ArBankStmtCcb>> QueryPaidDocumentsAsync(DateTime paymentDate, string company, string payerName = null)
        {
            var dbContext = await GetDbContextAsync();
            string upperCompany = (company ?? string.Empty).ToUpper();
            return await dbContext.ArBankStmtCcb
                .Where(x => !x.isdeleted &&
                           x.company.ToUpper() == upperCompany &&
                           x.txnTime.HasValue &&
                           x.txnTime.Value.Date == paymentDate.Date &&
                           x.status == ERSConsts.ArPaymentBankStmtStatus.unposted.ToString() &&
                           (string.IsNullOrEmpty(payerName) || (x.counterName ?? "").Contains(payerName)))
                .ToListAsync();
        }

        public async Task<HashSet<string>> GetExistingDetailNosAsync(List<string> detailNos)
        {
            var dbContext = await GetDbContextAsync();
            var existing = await dbContext.ArBankStmtCcb
                .Where(x => !x.isdeleted && detailNos.Contains(x.detailNo))
                .Select(x => x.detailNo)
                .ToListAsync();
            return existing.ToHashSet();
        }
    }
}
