﻿using ERS.Entities;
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
    public class EmpOrgRepository : EfCoreRepository<ERSDbContext, EmpOrg, Guid>, IEmpOrgRepository
    {
        public EmpOrgRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
        public async Task<IList<EmpOrg>> GetDeptidList(string company)
        {
            return (await GetDbSetAsync()).Where(b => b.company == company).AsNoTracking().ToList();
        }
        public async Task<IList<EmpOrg>> GetDeptidList(int number)
        {
            return (await GetDbSetAsync()).Take(number).AsNoTracking().ToList();
        }

        public async Task<EmpOrg> GetDeptid(string deptid, string company) => (await GetDbSetAsync()).Where(b => b.deptid == deptid && b.company == company).AsNoTracking().FirstOrDefault();

        public async Task<EmpOrg> GetDeptid(string deptid) => (await GetDbSetAsync()).Where(b => b.deptid == deptid).AsNoTracking().FirstOrDefault();

        public async Task<IEnumerable<EmpOrg>> QueryVagues(string deptid, string company)
        {
            return await (await GetDbSetAsync()).Where(b => b.sal_location_a.Contains(company.ToUpper()) && b.tree_level <= 9  && b.deptid.Contains(deptid.ToUpper())).AsNoTracking().OrderBy(b => b.deptid).Take(10).ToListAsync();
        }

        public async Task<IEnumerable<EmpOrg>> QueryVaguesByDept(string deptid)
        {
            return await (await GetDbSetAsync()).Where(b => b.tree_level <= 9 && b.deptid.Contains(deptid.ToUpper())).AsNoTracking().OrderBy(b => b.deptid).Distinct().Take(100).ToListAsync();
        }
        public async Task<string> GetCostDeptid(string deptid, string company)
        {
            EmpOrg empOrg = await this.GetDeptid(deptid);
            string _deptid = "";

            if (empOrg != null)
            {
                _deptid = empOrg.deptid;

                if (empOrg.tree_level > 9)
                    _deptid = await GetCostDeptid(empOrg.uporg_code_a, company);
            }

            return _deptid;
        }
        public async Task<string> GetPlantByDeptid(string deptid)
        {
            return await (await GetDbSetAsync()).Where(b => b.deptid == deptid).AsNoTracking().Select(i => i.plant_id_a).FirstOrDefaultAsync();
        }

        public async Task<string> GetBGByDeptid(string deptid)
        {
            EmpOrg empOrg = await this.GetDeptid(deptid);
            string _emplid = empOrg.manager_id;
            if (empOrg.tree_level > 4)
                _emplid = await GetBGByDeptid(empOrg.uporg_code_a);
            return _emplid;
        }

        public async Task<string> GetCompanyCodeByDeptid(string deptid)
        {
            return await (await GetDbSetAsync()).Where(w => w.deptid == deptid).AsNoTracking().Select(s => s.company).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<EmpOrg>> QueryVagues(string deptid, string company, string sal_location_a)
        {
            return await(await GetDbSetAsync()).Where(b => b.sal_location_a.ToUpper().Contains(sal_location_a.ToUpper()) && b.company.ToUpper().Contains(company.ToUpper()) && b.tree_level <= 9 && b.deptid.Contains(deptid.ToUpper())).AsNoTracking().OrderBy(b => b.deptid).Take(10).ToListAsync();
        }

        public async Task<List<EmpOrg>> GetDeptidListByTreeLevel(string deptid, int tree_level_to)
        {
            EmpOrg empOrg=(await GetDbSetAsync()).Where(w => w.deptid == deptid).AsNoTracking().FirstOrDefault();

            if (empOrg is null)
            {
                return new List<EmpOrg>();
            }

            List<EmpOrg> empOrgs = new List<EmpOrg>();
            while (empOrg.tree_level >= tree_level_to)
            {
                empOrgs.Add(empOrg);
                empOrg = (await GetDbSetAsync()).Where(w => w.deptid == empOrg.uporg_code_a).AsNoTracking().FirstOrDefault();
                if (empOrg==null)
                {
                    break;
                }
            }
            return empOrgs;
        }
    }
}
