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
    public class EmployeeInfoRepository : EfCoreRepository<ERSDbContext, EmployeeInfo, Guid>, IEmployeeInfoRepository
    {
        public EmployeeInfoRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<List<EmployeeInfo>> QueryByEmplidOrEngName(string keyword)
        {
            return await (await GetDbSetAsync()).Where(w => w.emplid.ToLower().Contains(keyword.ToLower()) || w.name_a.ToLower().Contains(keyword.ToLower()) || w.name.ToLower().Contains(keyword.ToLower())).AsNoTracking().Take(10).ToListAsync();
        }
        /// <summary>
        /// 檢核員工ID存在
        /// </summary>
        /// <param name="emplid"></param>
        /// <returns></returns>
        public async Task<bool> EmpIsExist(string emplid)
        {
            bool result = false;
            var query = (await GetDbSetAsync()).Where(w => w.emplid == emplid).FirstOrDefault();
            if (query != null)
            {
                result = true;
            }
            return result;
        }

        public async Task<EmployeeInfo> QueryByEmail(string email)
        {
            var query = (await GetDbSetAsync())
                      .Where(w => w.email_address_a.ToUpper() == email.ToUpper() && (w.termination_dt == null|| w.termination_dt>=DateTime.Now))
                      .FirstOrDefault();
            return query;
        }

        public async Task<EmployeeInfo> QueryByCname(string cname)
        {
            var query = (await GetDbSetAsync())
                      .Where(w => w.name == cname)
                      .FirstOrDefault();
            return query;
        }

        public async Task<EmployeeInfo> QueryByEmplid(string emplid)
        {
            var query = (await GetDbSetAsync())
                      .Where(w => w.emplid == emplid).AsNoTracking()
                      .FirstOrDefault();
            return query;
        }

        public async Task<EmployeeInfo> QueryByEmplidTermination(string emplid)
        {
            var query = (await GetDbSetAsync())
                      .Where(w => w.emplid == emplid && w.termination_dt == null).AsNoTracking()
                      .FirstOrDefault();
            return query;
        }

        public async Task<string> GetNameByEmplid(string emplid)
        {
            var query = (await GetDbSetAsync())
                      .Where(w => w.emplid == emplid)
                      .Select(w => w.name)
                      .FirstOrDefault();
            return query;
        }

        public async Task<string> GetCompanyCodeByUser(string emplid)
        {
            return (await GetDbSetAsync()).Where(w => w.emplid == emplid).Select(w => w.company).FirstOrDefault();
        }

        public async Task<List<EmployeeInfo>> QueryByEmplids(List<string> emplids)
        {
            return await (await GetDbSetAsync())
                .Where(w => emplids.Contains(w.emplid))
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<string> GetMangerIdByEmplid(string emplid)
        {
            return (await GetDbSetAsync()).Where(w => w.emplid == emplid && w.tree_level >= 6).Select(w => w.supervisor_id).FirstOrDefault();
        }

        public async Task<List<string>> GetEmailByUser(IList<string> emplids)
        {
            if (emplids == null || !emplids.Any())
                return new List<string>();

            return await (await GetDbSetAsync())
                .Where(w => emplids.Contains(w.email_address_a) &&
                           !string.IsNullOrEmpty(w.email_address_a))
                .Select(w => w.email_address_a)
                .ToListAsync();
        }

        public async Task<bool> IsApproverResigned(string emplid)
        {
            var dbSet = await GetDbSetAsync();

            // 先抓出符合 emplid 的資料
            var approver = await dbSet
                .Where(w => w.emplid == emplid)
                .FirstOrDefaultAsync();

            if (approver == null)
                return true;

            // 如果 termination_dt 有值，且小於今天，代表已離職
            if (approver.termination_dt.HasValue &&
                approver.termination_dt.Value.Date < DateTime.Today)
            {
                return true;
            }

            return false;
        }

        public async Task<List<string>> GetPlantByCompany(string company)
        {
            if (company == null || !company.Any())
                return new List<string>();

            return await (await GetDbSetAsync())
                .Where(w => w.site== company &&
                           !string.IsNullOrEmpty(w.plant))
                .Select(w => w.plant)
                .Distinct() // 去重
                .ToListAsync();
        }

        public async Task<string> GetEmplidByEmailAndName(string mail, string name)
        {
            // 查詢資料集
            var dataset = await GetDbSetAsync();

            // 優先用 email 查詢，忽略大小寫
            var emplidByEmail = await dataset
                .Where(w => mail != null &&
                            w.email_address_a.ToLower() == mail.ToLower()) // 使用 ToLower() 忽略大小寫
                .Select(w => w.emplid)
                .FirstOrDefaultAsync();

            // 如果用 email 查無結果，則用 name 查詢
            if (emplidByEmail == null)
            {
                var emplidByName = await dataset
                    .Where(w => w.name.ToLower() == name.ToLower()) // 使用 ToLower() 忽略大小寫
                    .Select(w => w.emplid)
                    .FirstOrDefaultAsync();

                return emplidByName;
            }

            return emplidByEmail;
        }

        //可以用L code取得對應的site，用於HR員工所屬site 查詢
        public async Task<List<EmployeeInfo>> GetLastMonthNewEmpByCompanySap(string companySap){
            var currentMonthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var lastMonthStart = currentMonthStart.AddMonths(-1);
            var dbContext = await GetDbContextAsync();
            return await dbContext.EmployeeInfo
                     .Where(e =>
                            dbContext.BDCompanySite.Any(cs =>
                                                        cs.Site == e.site 
                                                     && dbContext.BDCompanyCategory.Any(cc =>
                                                                                        cc.company == cs.CompanyCategory &&
                                                                                        cc.CompanySap == companySap))
                         && e.hire_dt >= lastMonthStart
                         && e.hire_dt < currentMonthStart
                         && e.termination_dt == null
                         && e.email_address_a != "NONE"
                         && !e.isdeleted
                     ).ToListAsync();
        }


        public async Task SyncEmployee()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_employeeinfo_to_employeeinfo()"
             );
        }

        public async Task SyncEmpOrg()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_organization_to_emp_org()"
             );
        }

        public async Task SyncCostCenter()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_costcenter_to_df_costcenter()"
             );
        }

        public async Task SyncCohead()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_emp_org_cohead_to_emp_org_cohead()"
             );
        }

        public async Task SyncCross()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_emp_org_cross_to_emp_org_cross()"
             );
        }

        public async Task SyncTreelevel()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_treelevel_to_bd_treelevel()"
             );
        }

        public async Task SyncPjcode()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_pmcs_pjcode_to_pmcs_pjcode()"
             );
        }

        public async Task SyncExrate()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_sap_exrate_to_sap_exch_rate()"
             );
        }

        public async Task SyncCompany()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_company_to_company()"
             );
        }

        public async Task SyncHoliday()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_holiday_to_holiday()"
             );
        }

        public async Task SyncVCFCode()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_vcf_code_to_vcf_code()"
             );
        }

        public async Task SyncBusLine()
        {
            var dbContext = await GetDbContextAsync();
            await dbContext.Database.ExecuteSqlInterpolatedAsync(
             $"CALL procedure_sub_busline_to_bd_busline()"
             );
        }

        public async Task<List<EmployeeInfo>> QueryByEmplidLs(List<string> emplidLs)
        {
            var query = (await GetDbSetAsync())
                      .Where(w => emplidLs.Contains(w.emplid)).AsNoTracking()
                      .ToList();
            return query;
        }
    }
}
