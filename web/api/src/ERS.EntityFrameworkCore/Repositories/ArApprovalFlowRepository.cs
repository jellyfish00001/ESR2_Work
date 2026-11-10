using ERS.Entities.Approval;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using NPOI.Util;
using SharpCifs.Util.Sharpen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    /// <summary>
    /// 繳款簽核流程主檔 Repository
    /// </summary>
    public class ArApprovalFlowRepository : EfCoreRepository<ERSDbContext, ArApprovalFlow, Guid>, IArApprovalFlowRepository
    {
        public ArApprovalFlowRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 依單號取得全部流程（對齊請款：count／order／step／nextflowid）
        /// </summary>
        public async Task<List<ArApprovalFlow>> GetByRno(string rno)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.rno == rno)
                .OrderBy(w => w.count)
                .ThenBy(w => w.order)
                .ThenBy(w => w.step)
                .ThenByDescending(w => w.nextflowid != Guid.Empty)
                .ThenByDescending(w => w.assigneddeptid)
                .ThenBy(w => w.cdate)
                .ToListAsync();
        }

        /// <summary>
        /// 依單號取得最新一輪（最大 count）流程，排序同 GetByRno
        /// </summary>
        public async Task<List<ArApprovalFlow>> GetCurrentCountByRno(string rno)
        {
            List<ArApprovalFlow> all = await GetByRno(rno);
            if (all.Count == 0)
            {
                return all;
            }

            decimal maxCount = all.Max(w => w.count);
            return all.Where(w => w.count == maxCount).ToList();
        }

        /// <summary>
        /// 依單號與狀態取得流程
        /// </summary>
        public async Task<List<ArApprovalFlow>> GetByRnoAndStatus(string rno, string status)
        {
            return await (await GetDbSetAsync())
                .Where(w => w.rno == rno && w.status == status)
                .OrderBy(w => w.count)
                .ThenBy(w => w.order)
                .ThenBy(w => w.step)
                .ThenByDescending(w => w.nextflowid != Guid.Empty)
                .ThenByDescending(w => w.assigneddeptid)
                .ThenBy(w => w.cdate)
                .ToListAsync();
        }

        /// <summary>
        /// 取得單號目前最大 count
        /// </summary>
        public async Task<decimal> GetMaxCount(string rno)
        {
            List<ArApprovalFlow> list = await (await GetDbSetAsync())
                .Where(w => w.rno == rno)
                .ToListAsync();
            if (list.Count == 0)
            {
                return 0;
            }

            return list.Max(w => w.count);
        }

        /// <summary>
        /// 登入者待簽的指定關卡流程；簽核人多人以分號併存，rno 不分大小寫模糊比對
        /// </summary>
        public async Task<List<ArApprovalFlow>> GetFlowByStepNameAndStepCount(string status, string stepname, string aassignedemplid, string rno)
        {
            string rnoKey = rno?.Trim().ToUpperInvariant();
            string assigneeToken = ";" + (aassignedemplid ?? string.Empty).Trim() + ";";

            return await (await GetDbSetAsync())
                .Where(w => w.status == status
                         && w.stepname == stepname
                         && w.aassignedemplid != null
                         && (";" + w.aassignedemplid.Replace(" ", "") + ";").Contains(assigneeToken))
                // ToUpperInvariant 無法轉成 SQL，DB 端只能用 ToUpper
                .WhereIf(!string.IsNullOrWhiteSpace(rnoKey),
                    c => c.rno != null &&
                         c.rno.ToUpper().Contains(rnoKey))
                .ToListAsync();
        }

        /// <summary>
        /// 登入者在指定單號的待簽關卡；簽核人多人以分號併存，與列表查詢同規則
        /// </summary>
        public async Task<List<ArApprovalFlow>> GetFlowRnoListCount(string status, string stepname, string aassignedemplid, List<string> rnoList)
        {
            string assigneeToken = ";" + (aassignedemplid ?? string.Empty).Trim() + ";";

            return await (await GetDbSetAsync())
                .Where(w => w.status == status
                         && w.stepname == stepname
                         && w.aassignedemplid != null
                         && (";" + w.aassignedemplid.Replace(" ", "") + ";").Contains(assigneeToken))
                .WhereIf(rnoList.Any(),
                         w => rnoList.Contains(w.rno))
                .ToListAsync();
        }

        /// <summary>
        /// 根據簽核帳號過濾出公司別並去重
        /// </summary>
        public async Task<List<string>> GetCompanyListByEmplid(string approveremplid)
        {
            if (string.IsNullOrEmpty(approveremplid))
                return new List<string>();

            return await (await GetDbSetAsync())
                .Where(w => w.approveremplid == approveremplid)
                .Select(w => w.company)
                .Distinct()
                .ToListAsync();
        }


        /// <summary>
        /// 可簽核人 & 狀態
        /// </summary>
        public async Task<List<string>> GetCompanyListByEmplidAndStatus(string aassignedemplid, List<string> status)
        {
            if (string.IsNullOrEmpty(aassignedemplid))
                return new List<string>();

            return await (await GetDbSetAsync())
                .Where(w => w.aassignedemplid == aassignedemplid)
                .WhereIf(
                    status != null && status.Count > 0,
                    w => status.Contains(w.status))
                .Select(w => w.company)
                .Distinct()
                .ToListAsync();
        }

    }
}
