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
    public class OutArSapMessageRepository : EfCoreRepository<ERSDbContext, OutArSapMessage, Guid>, IOutArSapMessageRepository
    {
        public OutArSapMessageRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }

        public async Task<List<OutArSapMessage>> GetMessageList(string status)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.status == "N" && w.zzstatus == status && !w.isdeleted)
                .ToListAsync();
        }

        public async Task<List<OutArSapMessage>> GetAllList()
        {
            return await (await GetDbSetAsync())
                .Where(w => w.status == "N")
                .ToListAsync();
        }

        public async Task<List<OutArSapMessage>> GetMessagesByRno(string rno)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.rno == rno && !w.isdeleted)
                .ToListAsync();
        }

        public async Task<List<OutArSapMessage>> GetDataByMesgId(string zmsgId)
        {
            return await (await GetDbSetAsync())
                 .Where(w => w.zzstatus == "E" && !w.isdeleted)
                .ToListAsync();
        }

    }
}

