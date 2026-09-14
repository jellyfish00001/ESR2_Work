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
    public class CashFileRepository : EfCoreRepository<ERSDbContext, CashFile, Guid>, ICashFileRepository
    {
        public CashFileRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
        public async Task<IEnumerable<CashFile>> GetByNo(string rno) => await (await GetDbSetAsync()).Where(i => i.rno == rno).ToListAsync();

        public async Task<IEnumerable<CashFile>> GetByCuser(string cuser) => await (await GetDbSetAsync()).Where(i => i.cuser == cuser).ToListAsync();
        public async Task<IEnumerable<CashFile>> ReadOnlyByCuser(string cuser) => await (await GetDbSetAsync()).Where(i => i.cuser == cuser).AsNoTracking().ToListAsync();

        public async Task<IEnumerable<CashFile>> FindByRnoAndIsDeletedAsync(string rno) => await (await GetDbSetAsync())
            .Where(i => i.rno == rno && !i.isdeleted)
            .ToListAsync();

        public async Task<IEnumerable<CashFile>> FindByRnoAndIsHeadAsync(string rno) => await (await GetDbSetAsync())
            .Where(i => i.rno == rno && i.ishead == "Y" && !i.isdeleted)
            .ToListAsync();

        public async Task<CashFile> FindById(Guid id) => await (await GetDbSetAsync()).Where(i => i.Id == id && !i.isdeleted).FirstOrDefaultAsync();

        public async Task<IEnumerable<CashFile>> FindByIdRange(IEnumerable<Guid> ids)
        {
            // 確認 ids 是否為空或 null，若為空回傳空集合
            if (ids == null || !ids.Any())
            {
                return Enumerable.Empty<CashFile>();
            }

            // 從資料庫查詢符合條件的實體
            return await (await GetDbSetAsync())
                .Where(i => ids.Contains(i.Id) && !i.isdeleted) // 篩選符合條件的實體
                .ToListAsync(); // 轉換為 List 並執行查詢
        }

        public async Task<List<CashFile>> GetFileByRnoByStatus(string rno, string ishead, string status) 
            => await (await GetDbSetAsync()).Where(i => i.rno == rno && i.ishead == ishead && i.status == status && !i.isdeleted && !string.IsNullOrEmpty(i.path)).ToListAsync();
    }
}
