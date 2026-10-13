using ERS.Dapper;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class CashHeadRepository : EfCoreRepository<ERSDbContext, CashHead, Guid>, ICashHeadRepository
    {
        private IDapperFactory _DapperFactory;

        public CashHeadRepository(IDbContextProvider<ERSDbContext> dbContextProvider, IDapperFactory DapperFactory) : base(dbContextProvider)
        {
            _DapperFactory = DapperFactory;
        }

        public async Task<CashHead> GetByNo(string rno) => await (await GetDbSetAsync()).Where(i => i.rno == rno).FirstOrDefaultAsync();

        //判断单据是否为同一人提交
        public async Task<bool> IsSelfCreate(string rno, string user)
        {
            CashHead cachHead = await (await GetDbSetAsync()).AsNoTracking().FirstOrDefaultAsync(b => b.rno == rno);
            // 無單據資料代表新增不檢核， 有單據資料檢核是否為同一人
            if (cachHead == null || (cachHead != null && cachHead.cuser == user))
            {
                return false;
            }
            else
            {
                return true;
            }

        }
        //查詢部門下所有單據
        public async Task<IList<CashHead>> ReadByDeptid(List<string> deptid)
        {
            return (await GetDbSetAsync()).Where(b => deptid.Any(c => c.Equals(b.deptid))).AsNoTracking().ToList();
        }

        public async Task<IList<CashHead>> GetUserHead(string user)
        {
            return (await GetDbSetAsync()).Where(b => b.cuser == user).AsNoTracking().ToList();
        }

        public async Task<IList<CashHead>> GetCashHead(List<string> rnolist)
        {
            return (await GetDbSetAsync()).Where(b => rnolist.Contains(b.rno)).ToList();
        }
        public async Task<CashHead> GetCashHeadByNo(string rno) => await (await GetDbSetAsync()).Where(i => i.rno == rno && !i.isdeleted).FirstOrDefaultAsync();

        public async Task<string> GetPrCodefromCASH_HEAD(string rno)
        {
            var result = string.Empty;
            if (result != null)
            {
                result = await (await GetDbSetAsync()).Where(w => w.rno == rno).AsNoTracking().Select(w => w.projectcode).FirstOrDefaultAsync();
            }
            return result;
        }

        public async Task<string> GetBCurrency(string rno)
        {
            var basecurr = (await GetDbSetAsync()).Where(w => w.rno == rno).Select(w => w.currency).FirstOrDefault();
            return basecurr;
        }

        public async Task<string> GetRnoStatus(string rno)
        {
            var status = (await GetDbSetAsync()).Where(w => w.rno == rno && !w.isdeleted && w.status != ERSConsts.FormStatus.Canceled.ToValue()).Select(w => w.status).FirstOrDefault();
            return status;
        }

        public async Task<List<CashHead>> GetCashHeadsByNo(string rno)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno).ToListAsync();
        }
        public async Task<CashHead> ReadCashHeadsByNo(string rno) => await (await GetDbSetAsync()).Where(w => w.rno == rno).AsNoTracking().FirstOrDefaultAsync();

        public async Task<List<string>> ReadCuserByRno(List<string> rnos) => await (await GetDbSetAsync()).Where(i => rnos.Contains(i.rno)).Select(i => i.cuser).AsNoTracking().Distinct().ToListAsync();

        public async Task<bool> NotAllowEdit(string rno)
        {
            var dbSet = await GetDbSetAsync();
            var editableStatus = new[] {
                ERSConsts.FormStatus.Temporary.ToValue(),
                ERSConsts.FormStatus.Rejected.ToValue()
            };
            return !dbSet.Any(b => b.rno == rno && editableStatus.Contains(b.status));
        }

        public async Task<List<CashHead>> CashHeadsByformcode(string formcode)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.formcode == formcode && !w.isdeleted)
                .ToListAsync();
        }
        public async Task<List<CashHead>> CashHeadsByformcodeAndCuser(string formcode, string cuser)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.formcode == formcode && w.cuser == cuser && !w.isdeleted)
                .ToListAsync();
        }
        public async Task<List<CashHead>> GetCashHeadsApproved(string status)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.status == status && !w.isdeleted && string.IsNullOrEmpty(w.Archivestatus) && w.formcode != "CASH_3A")
                .ToListAsync();
        }

        public async Task<List<CashHead>> GetCashHeadsArchivestatus(string Archivestatus , List<string> companyList)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.Archivestatus == Archivestatus && !w.isdeleted && companyList.Contains(w.company))
                .ToListAsync();
        }

        public async Task<CashHead> GetApprovedData(string rno,string status)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno&& w.status==status && !w.isdeleted ).AsNoTracking().FirstOrDefaultAsync();
        }
        public async Task<List<CashHead>> GetPendingData(string status)
        {
            return await (await GetDbSetAsync()).Where(w => w.status == status && !w.isdeleted).ToListAsync();
        }

        public async Task<List<CashHead>> GetFinance1PendingData(string status, List<string> companyList)
        {
            return await (await GetDbSetAsync()).Where(w => w.status == status && companyList.Contains(w.company) && !w.isdeleted).ToListAsync();
        }

        public async Task<List<CashHead>> getValidList(List<string> rnos)
        {
            List<string> invalidStatus = new List<string> { ERSConsts.FormStatus.Rejected.ToValue(), ERSConsts.FormStatus.Canceled.ToValue(), ERSConsts.FormStatus.Returned.ToValue() };
            return await (await GetDbSetAsync()).Where(w => !invalidStatus.Contains(w.status) && rnos.Contains(w.rno) && !w.isdeleted).ToListAsync();

        }

        public async Task<CashHead> GetCashHeadByRnoAndStatuses(string rno, List<string> statuses)
        {
            return await(await GetDbSetAsync()).Where(w => w.rno == rno && statuses.Contains(w.status)).AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<bool> UpdatCashheadStatusToPostedByDapper(string rno)
        {
            DapperHelper dapper = _DapperFactory.CreateConnection();

            var resultRows = await dapper.ExecuteAsync(@"update cash_head set status='posted' where rno=@rno", new { rno = rno });
            return resultRows > 0;
        }
    }
}
