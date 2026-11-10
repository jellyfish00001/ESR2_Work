using ERS.Dapper;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Algorithm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class ArPaymentHeadRepository : EfCoreRepository<ERSDbContext, ArPaymentHead, Guid>, IArPaymentHeadRepository
    {
        private IDapperFactory _DapperFactory;
        public ArPaymentHeadRepository(IDbContextProvider<ERSDbContext> dbContextProvider, IDapperFactory dapperFactory) : base(dbContextProvider)
        {
            _DapperFactory = dapperFactory;
        }

        /// <summary>
        /// 根據繳款單號查詢 Head 資料
        /// </summary>
        public async Task<ArPaymentHead> GetByRnoAsync(string rno)
        {
            var dbContext = await GetDbContextAsync();
            return await dbContext.Set<ArPaymentHead>()
                .FirstOrDefaultAsync(x => x.rno == rno);
        }
        public async Task<ArPaymentHead> GetApprovedData(string rno,string status)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno&& w.status==status && !w.isdeleted ).AsNoTracking().FirstOrDefaultAsync();
        }

        /// <summary>
        /// 根據繳款單號查詢 Head 資料 (List)
        /// </summary>
        public async Task<List<ArPaymentHead>> GetByRnoAsyncList(List<string> rnos)
        {
            var dbContext = await GetDbContextAsync();

            return await dbContext.Set<ArPaymentHead>()
                .Where(x => rnos.Contains(x.rno))
                .ToListAsync();
        }

        /// <summary>
        /// 根據繳款單號與支付條件查詢 Head 資料（在 DB 層過濾）
        /// </summary>
        public async Task<List<ArPaymentHead>> GetByRnoWithPaymentFiltersAsync(
            List<string> rnos,
            string paymentType = null,
            string paymentSubject = null,
            bool fuzzySubject = false)
        {
            var dbContext = await GetDbContextAsync();
            string subjectKey = (paymentSubject ?? string.Empty).Trim();
            string upperSubjectKey = subjectKey.ToUpper();
            bool hasSubject = !string.IsNullOrWhiteSpace(subjectKey);
            return await dbContext.Set<ArPaymentHead>()
                .Where(x => rnos.Contains(x.rno))
                .WhereIf(!string.IsNullOrWhiteSpace(paymentType), x => x.payment_type == paymentType.Trim())
                .WhereIf(hasSubject && !fuzzySubject, x => (x.payment_subject ?? "") == subjectKey)
                .WhereIf(hasSubject && fuzzySubject, x => (x.payment_subject ?? "").ToUpper().Contains(upperSubjectKey))
                .ToListAsync();
        }
        public async Task<bool> UpdateArPaymentHeadStatusToPostedByDapper(string rno)
        {
            DapperHelper dapper = _DapperFactory.CreateConnection();

            var resultRows = await dapper.ExecuteAsync(@"update ar_payment_head set status='posted' where rno=@rno", new { rno = rno });
            return resultRows > 0;
        }
        public async Task<List<ArPaymentHead>> GetByCompaniesAndStatusAsyncList(List<string> companies, List<string> checkStatus)
        {
            var dbContext = await GetDbContextAsync();

            return await dbContext.Set<ArPaymentHead>()
                .Where(x => companies.Contains(x.company) && checkStatus.Contains(x.check_status))
                .ToListAsync();
        }

        public async Task<ArPaymentHead> GetByRno(string rno)
        {
            return (await GetDbSetAsync()).Where(x => x.rno == rno).FirstOrDefault();
        }

        public async Task<List<ArPaymentHead>> GetUserAndStatusAsyncList(string userid, string Status)
        {
            var dbContext = await GetDbContextAsync();

            return await dbContext.Set<ArPaymentHead>()
                .Where(x => x.cuser == userid && x.status == Status)
                .ToListAsync();
        }
    }
}
