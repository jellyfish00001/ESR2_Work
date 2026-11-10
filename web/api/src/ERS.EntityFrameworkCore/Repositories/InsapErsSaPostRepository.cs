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
    public class InsapErsSaPostRepository : EfCoreRepository<ERSDbContext, InsapErsSaPost, Guid>, IInsapErsSaPostRepository
    {
        public InsapErsSaPostRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
        public async Task<List<InsapErsSaPost>> GetAllList()
        {
            return await (await GetDbSetAsync())
                .Where(w => w.status == "N"&& w.zstat !=null && w.zstat!="" && !w.isdeleted).ToListAsync();
        }

        public async Task<bool> IsSAdetailAllSucess(string rno,string refno)
        {
            // 查询所有符合条件的记录
            var dataList = (await GetDbSetAsync())
                .Where(b => b.zzimpn == rno && b.xblnr==refno && !b.isdeleted ).ToList();

            bool isAllSuccessful = dataList.All(b => b.zstat =="S");

            return isAllSuccessful;
        }
        public async Task<bool> IsSAdetailAllSucessByRno(string rno)
        {
            // AR 版：只用 rno 判断，忽略 xblnr
            var dataList = (await GetDbSetAsync())
                .Where(b => b.zzimpn == rno && !b.isdeleted).ToList();

            bool isAllSuccessful = dataList.All(b => b.zstat == "S");

            return isAllSuccessful;
        }
        public async Task<List<InsapErsSaPost>> GetInsapErsSaPostByRnoAndRef(string rno, string refno)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.zzimpn==rno && w.xblnr==refno && !w.isdeleted).ToListAsync();
        }
    }
        
}
