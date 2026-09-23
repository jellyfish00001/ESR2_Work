using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Threading.Tasks;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ERS.Entities.Approval;

namespace ERS.Repositories
{
    public class ApprovalFlowRepository : EfCoreRepository<ERSDbContext, ApprovalFlow, Guid>, IApprovalFlowRepository
    {
        public ApprovalFlowRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
        public async Task<ApprovalFlow> GetApprovalFlowById(Guid? id)
        {
            return await (await GetDbSetAsync()).Where(w => w.Id == id).FirstOrDefaultAsync();
        }
        public async Task<List<ApprovalFlow>> GetApprovalFlowByRno(string rno)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno).OrderByDescending(w => w.step).ToListAsync();
        }

        public async Task<ApprovalFlow> GetApprovalFlowByRnoStep(string rno)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno && (w.stepname == ERSConsts.FinanceSignType.Finance1.ToValue()|| w.stepname == ERSConsts.FinanceSignType.Finance2.ToValue())).OrderByDescending(w => w.step).FirstOrDefaultAsync();
        }

        public async Task<ApprovalFlow> GetApprovalFlowByRnoStatus(string rno, string status)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno && w.status == status).FirstOrDefaultAsync();
        }

        public async Task<bool> CallInsertToSAPProcedure(string rno, string approver,string reference, string docType)
        {
            try
            {
                var dbContext = await GetDbContextAsync();
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                            $"CALL tosapdata_by_rno({rno}::varchar, {approver}::varchar,{reference}::varchar,{docType}::varchar)"
                );
                // 如果存储过程返回值大于 0，视为执行成功
                // 一般Npgsql 通常只會回傳 -1 直接改為true
                Console.WriteLine($"SQL执行KR: {rno}::varchar, {approver}::varchar,{reference}::varchar,{docType}::varchar");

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

        public async Task<bool> CallInsertToSAPProcedure_SA(string rno, string approver,string reference)
        {
            try
            {
                var dbContext = await GetDbContextAsync();
                await dbContext.Database.ExecuteSqlInterpolatedAsync(
                            $"CALL tosapdata_by_rno_sa({rno}::varchar, {approver}::varchar,{reference}::varchar)"
                );
                // 如果存储过程返回值大于 0，视为执行成功
                Console.WriteLine($"SQL执行SA: {rno}::varchar, {approver}::varchar,{reference}::varchar");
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

        public async Task<List<ApprovalFlow>> GetOverThreeDayNotSign(string status, List<string> rnoLis, DateTime overThreeDay)
        {
            return await (await GetDbSetAsync())
                .Where(w =>
                    w.status == status && rnoLis.Contains(w.rno) &&
                    ((w.mdate == null && w.cdate.Value.Date <= overThreeDay) || (w.mdate != null && w.mdate.Value.Date <= overThreeDay))
                )
                .ToListAsync();
        }

        public async Task<List<ApprovalFlow>> GetPendingList(string status, List<string> rnoLis)
        {
            return await (await GetDbSetAsync()).Where(w =>  w.status == status && rnoLis.Contains(w.rno) && w.stepname!= ERSConsts.FinanceSignType.Finance1.ToValue()).ToListAsync();
        }
        public async Task<List<ApprovalFlow>> GetFinance1PendingList( List<string> rnoLis)
        {
            return await (await GetDbSetAsync()).Where(w => w.stepname== ERSConsts.FinanceSignType.Finance1.ToValue() && rnoLis.Contains(w.rno) && w.status== ERSConsts.FormStatus.PendingApproval.ToValue()).ToListAsync();
        }

        public async Task<List<ApprovalFlow>> GetApprovalFlowByRnoAndStatus(string rno , string status)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno && w.status == status).ToListAsync();
        }

        public async Task<List<ApprovalFlow>> GetApprovalFlowByEmlid(List<string> rnoLis ,string emplid)
        {
            return await (await GetDbSetAsync())
                .Where(w => 
                w.aassignedemplid == emplid && 
                w.status == ERSConsts.FormStatus.PendingApproval.ToValue() &&
                rnoLis.Contains(w.rno)).ToListAsync();
        }

        public async Task<List<ApprovalFlow>> GetRnoPendingList(string status, List<string> rnoLis)
        {
            return await (await GetDbSetAsync()).Where(w => w.status == status && rnoLis.Contains(w.rno) && !w.isdeleted).ToListAsync();
        }

        public async Task<List<ApprovalFlow>> GetApprovalFlowByRnoAndStepNameAndStatus(string rno, string stepname, string status)
        {
            return await(await GetDbSetAsync()).Where(w => w.rno == rno && w.stepname == stepname && w.status == status).ToListAsync();
        }

        public async Task<List<ApprovalFlow>> GetApprovalFlowByRnoAndStatuses(string rno, List<string> statuses)
        {
            return await(await GetDbSetAsync()).Where(w => w.rno == rno && statuses.Contains(w.status) && !w.isdeleted).ToListAsync();
        }

        public async Task<List<ApprovalFlow>> GetApprovalFlowByRnoAndStatusesList(List<string> rno, List<string> statuses)
        {
            return await (await GetDbSetAsync()).Where(w => rno.Contains(w.rno) && statuses.Contains(w.status) && !w.isdeleted).ToListAsync();
        }

        public async Task<List<ApprovalFlow>> GetApprovalFlowList()
        {
            return await (await GetDbSetAsync()).AsNoTracking().ToListAsync();
        }

        public async Task<bool> CheckCanEdit(string rno, List<string> status,List<string> stepname)
        {
            return await (await GetDbSetAsync())
                .AsNoTracking()
                .AnyAsync(x =>
                    x.rno == rno
                    && status.Contains(x.status)
                    && stepname.Contains(x.stepname));
        }
    }
}
