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
using System.Data.SqlClient;

namespace ERS.Repositories
{
    /// <summary>
    /// 繳款簽核流程主檔 Repository
    /// </summary>
    public class ArCashCarryheadRepository : EfCoreRepository<ERSDbContext, ArCashCarryhead, Guid>, IArCashCarryheadRepository
    {
        public ArCashCarryheadRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 依單號取得全部流程（對齊請款：count／order／step／nextflowid）
        /// </summary>
        public async Task<List<ArCashCarryhead>> GetByRnoAsyncList(List<string> rnos)
        {
            return await (await GetDbSetAsync())
                .Where(w => rnos.Contains(w.Rno))
                .ToListAsync();
        }
        public async Task<List<ArCashCarryhead>> GetUnpostedList()
        {
            return await (await GetDbSetAsync())
                .Where(w => w.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString())
                .ToListAsync();
        }
        public async Task<List<ArCashCarryhead>> GetUnpostedListByRno(string rno, string postStatus)
        {
            return await (await GetDbSetAsync()).Where(b =>b.Rno==rno && b.PostStatus == postStatus).ToListAsync();
        }


        /// <summary>
        /// 依單號與條件過濾取得入帳資料（公司別、會計、日期範圍）
        /// </summary>
        public async Task<List<ArCashCarryhead>> GetByRnoWithFiltersAsync(
            List<string> rnos,
            string company = null,
            string acctant = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            return await (await GetDbSetAsync())
                .Where(w => rnos.Contains(w.Rno))
                .WhereIf(!string.IsNullOrWhiteSpace(company), c => c.company == company.Trim())
                .WhereIf(!string.IsNullOrWhiteSpace(acctant), c => c.Acctant == acctant.Trim())
                .WhereIf(startDate.HasValue, c => c.PostDate != null && c.PostDate.Value.Date >= startDate.Value.Date)
                .WhereIf(endDate.HasValue, c => c.PostDate != null && c.PostDate.Value.Date <= endDate.Value.Date)
                .ToListAsync();
        }

        public async Task<List<ArCashCarryhead>> SapGetHead(string postStatus)
        {
            return (await GetDbSetAsync()).Where(b => b.PostStatus == postStatus && b.isdeleted == false).ToList();
        }
        public async Task<bool> ArIsPosted(string rno)
        {
            // SAP 回傳在獨立 UoW 更新狀態，避免讀到外層已追蹤的舊值。
            var dataList = await (await GetDbSetAsync())
                .AsNoTracking()
                .Where(b => b.Rno == rno && !b.isdeleted)
                .ToListAsync();

            bool isAllSuccessful = dataList.All(b => b.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Posted.ToString());

            return isAllSuccessful;
        }
        public async Task<List<ArCashCarryhead>> GetListByRno(string rno)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.Rno == rno && !w.isdeleted)
                .ToListAsync();
        }

        public async Task<List<ArCashCarryhead>> GetListByRef(string rno, string reference)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.Rno == rno && w.Reference == reference && !w.isdeleted)
                .ToListAsync();
        }

        // public async Task<List<ArCashCarryhead>> getPostingFailData(string postStatus)
        // {
        //     return await (await GetDbSetAsync())
        //         .Where(w => w.PostStatus == postStatus && !w.isdeleted)
        //         .ToListAsync();
        // }


        public async Task<bool> CallInsertToSAPProcedure_DR(string rno, string approver,string reference) 
        {
            try
            {
                var dbContext = await GetDbContextAsync();
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                            $"CALL tosapdata_dr({rno}::varchar, {approver}::varchar,{reference}::varchar)"
                );
                // 如果存储过程返回值大于 0，视为执行成功
                // 一般Npgsql 通常只會回傳 -1 直接改為true
                Console.WriteLine($"SQL执行DR: {rno}::varchar, {approver}::varchar,{reference}::varchar");

                return true;
            }
            catch (SqlException sqlEx)
            {
                // 捕获与 SQL Server 相关异常
                Console.WriteLine($"SQL Error during procedure execution: {sqlEx.Message}");
                return false; // 或根据需求，抛出异常或其他处理方式
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during procedure execution: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CallInsertToSAPProcedure_SA(string rno, string approver)
        {
            try
            {
                var dbContext = await GetDbContextAsync();
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                            $"CALL tosapdata_ar_sa({rno}::varchar, {approver}::varchar)"
                );
                // 如果存储过程返回值大于 0，视为执行成功
                Console.WriteLine($"SQL执行AR_SA: {rno}::varchar, {approver}::varchar");
                return true;
            }
            catch (SqlException sqlEx)
            {
                // 捕获与 SQL Server 相关异常
                Console.WriteLine($"SQL Error during procedure execution: {sqlEx.Message}");
                return false; // 或根据需求，抛出异常或其他处理方式
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during procedure execution: {ex.Message}");
                return false;
            }
        }

    }

}
