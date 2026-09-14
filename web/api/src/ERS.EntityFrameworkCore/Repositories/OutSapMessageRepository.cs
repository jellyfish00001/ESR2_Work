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
    public class OutSapMessageRepository : EfCoreRepository<ERSDbContext, OutSapMessage, Guid>, IOutSapMessageRepository
    {
        public OutSapMessageRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<OutSapMessage>> GetMessageList(string status)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.status == "N" && w.zzstatus == status && !w.isdeleted)
                .ToListAsync();
        }

        public async Task<List<OutSapMessage>> GetAllList()
        {
            return await (await GetDbSetAsync())
                .Where(w => w.status == "N")
                .ToListAsync();
        }

        public async Task<List<OutSapMessage>> GetMessagesByRno(string rno)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.rno == rno && !w.isdeleted)
                .ToListAsync();
        }

        public async Task<List<OutSapMessage>> GetDataByMesgId(string zmsgId)
        {
            return await (await GetDbSetAsync())
                 .Where(w => w.zzstatus == "E" && !w.isdeleted)
                .ToListAsync();
        }

    }
}

