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
    public class CashCarrydetailRepository : EfCoreRepository<ERSDbContext, CashCarrydetail, Guid>, ICashCarrydetailRepository
    {
        public CashCarrydetailRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<CashCarrydetail> GetById(Guid? id)
        {
            return (await GetDbSetAsync()).Where(w => w.Id == id).FirstOrDefault();
        }

        public async Task<List<CashCarrydetail>> GetListByRno(string rno)
        {
            return (await GetDbSetAsync()).AsNoTracking().Where(w => w.rno == rno).ToList();
        }

        public async Task<List<CashCarrydetail>> GetListByCashHeadId(Guid cashHeadId)
        {
            return (await GetDbSetAsync()).AsNoTracking().Where(w => w.CashCarryHeadID == cashHeadId).ToList();
        }
        public async Task<List<CashCarrydetail>> GetListByCarryNo(string carryno)
        {
            return (await GetDbSetAsync()).Where(w => w.CarryNo == carryno).ToList();
        }
        public async Task<List<CashCarrydetail>> GetListBydocType(string rno,string doctype)
        {
            return (await GetDbSetAsync()).Where(w => w.CarryNo == rno && w.DocTyp==doctype).ToList();
        }
        public async Task<List<CashCarrydetail>> GetListByRnoAndItemAnddoctype(string rno, int item, string reference, string doctype)
        {
            return (await GetDbSetAsync()).Where(w => w.rno == rno && w.item == item  && w.@ref == reference && w.DocTyp == doctype).ToList();
        }
        public async Task<List<CashCarrydetail>> GetListByRnoAndRef(string rno,string reference)
        {
            return (await GetDbSetAsync()).Where(w => w.rno == rno  && w.@ref == reference).ToList();
        }

        public async Task<List<CashCarrydetail>> GetListByCarryNosAndRnoAsync(List<string> carryNos, string rno)
        {
            return (await GetDbSetAsync()).Where(detail => carryNos.Contains(detail.CarryNo) && !detail.isdeleted && detail.rno == rno)
                .ToList();
        }

    }
}