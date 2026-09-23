﻿using ERS.DTO;
using ERS.DTO.BDExpenseSenario;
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
using Volo.Abp.ObjectMapping;

namespace ERS.Repositories
{
    public class BDExpenseSenarioRepository : EfCoreRepository<ERSDbContext, BDExpenseSenario, Guid>, IBDExpenseSenarioRepository
    {
        private readonly IObjectMapper _ObjectMapper;
        private IRedisRepository _RedisRepository;
        public BDExpenseSenarioRepository(IDbContextProvider<ERSDbContext> dbContextProvider, IRedisRepository RedisRepository, IObjectMapper iObjectMapper) : base(dbContextProvider)
        {
            _RedisRepository = RedisRepository;
            _ObjectMapper = iObjectMapper;
        }
        public async Task<List<BDExpenseSenario>> GetBdExps(string companycategory, IList<string> expcodes, IList<string> acctcodes)
        {

            return (await GetDbSetAsync()).Where(b => b.company == companycategory && expcodes.Any(c => c.Equals(b.expensecode)) && acctcodes.Any(d => d.Equals(b.accountcode))).ToList();
        }

        public async Task<List<BDExpenseSenario>> GetBDExpenseSenarioList(string category , string companyCode)
        {

            return (await GetDbSetAsync()).Where(b => b.company == companyCode && b.category == category ).ToList();
        }



        public async Task<List<string>> GetAcctcodeByCompany(string companycategory)
        {
            var result = (await GetDbSetAsync()).Where(w => w.company == companycategory).AsNoTracking().Select(w => w.accountcode).Distinct().ToListAsync();
            return await result;
        }
        public async Task<BDExpenseSenario> GetBDExpByCode(string expcode, string companycategory)
        {
            return (await GetDbSetAsync()).Where(w => w.company == companycategory && w.expensecode == expcode).FirstOrDefault();
        }
        public async Task<BDExpenseSenario> GetBDExpById(Guid? Id)
        {
            return await (await GetDbSetAsync()).Where(w => w.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<List<BDExpenseSenario>> GetBDExpByIds(IList<Guid?> Ids, string company)
        {
            return await (await GetDbSetAsync()).Where(w => w.company == company && Ids.Contains(w.Id)).ToListAsync();
        }

        public async Task<BDSenarioDto> GetBDSenarioById(Guid Id)
        {

            DbSet<ExpenseSenarioExtraSteps> extraStepsDbSet = (await GetDbContextAsync()).Set<ExpenseSenarioExtraSteps>();

            BDExpenseSenario bDSenario = await (await GetDbSetAsync())
                        .Where(bs => bs.Id == Id).FirstOrDefaultAsync();

            List<ExpenseSenarioExtraSteps> extraSteps = await extraStepsDbSet
                .Where(es => bDSenario.Id == es.bdexp_id)
                .ToListAsync();

            BDSenarioDto bDSenarioDto = _ObjectMapper.Map<BDExpenseSenario, BDSenarioDto>(bDSenario);
            bDSenarioDto.extraSteps = _ObjectMapper.Map<List<ExpenseSenarioExtraSteps>, List<ExpenseSenarioExtraStepsDto>>(extraSteps);

            return bDSenarioDto;
        }

        public async Task<List<BDExpenseSenario>> SearchBDSenariosByKeywordAsync(string companyCategory, string category, string keyword)
        {
            // 將空字串視為未提供條件，並去除前後空白
            var comp = string.IsNullOrWhiteSpace(companyCategory) ? null : companyCategory.Trim();
            var cat = string.IsNullOrWhiteSpace(category) ? null : category.Trim();
            var kw = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();

            var set = await GetDbSetAsync();
            var query = set.AsNoTracking().AsQueryable();
            // 公司別不區分大小寫比較
            if (comp != null)
            {
                query = query.Where(bs => bs.company == comp);
            }
            // 類別不區分大小寫比較
            if (cat != null)
            {
                query = query.Where(bs => bs.category == cat);
            }
            // 關鍵字不區分大小寫模糊查詢
            if (kw != null)
            {
                var pattern = $"%{kw}%";
                query = query.Where(bs =>
                    (bs.keyword != null && EF.Functions.ILike(bs.keyword, pattern)) ||
                    (bs.senarioname != null && EF.Functions.ILike(bs.senarioname, pattern))
                );
            }
            return await query.ToListAsync();
        }

        public async Task<PagedResultDto<BDSenarioDto>> GetBDSenarios(Request<BDSenarioFilterDto> request)
        {

            DbSet<ExpenseSenarioExtraSteps> extraStepsDbSet = (await GetDbContextAsync()).Set<ExpenseSenarioExtraSteps>();
            BDSenarioFilterDto filter = request.data;

            List<BDExpenseSenario> bDSenarios = await (await GetDbSetAsync())
                .Where(bs => (filter == null ||
                    (filter.CompanyCategory == null || bs.company == filter.CompanyCategory) &&
                        (filter.ExpenseCode == null || bs.expensecode == filter.ExpenseCode) &&
                        (filter.SenarioName == null || bs.senarioname == filter.SenarioName)))
                .Skip((request.pageIndex - 1) * request.pageSize)
                .Take(request.pageSize)
                .ToListAsync();

            List<Guid> senarioIds = bDSenarios.Select(bs => bs.Id).ToList();
            List<ExpenseSenarioExtraSteps> extraSteps = await extraStepsDbSet
                .Where(es => senarioIds.Contains(es.bdexp_id))
                .ToListAsync();

            List<BDSenarioDto> bDSenarioDtos = bDSenarios.Select(bs =>
            {
                BDSenarioDto bsd = _ObjectMapper.Map<BDExpenseSenario, BDSenarioDto>(bs);

                bsd.extraSteps = _ObjectMapper.Map<List<ExpenseSenarioExtraSteps>, List<ExpenseSenarioExtraStepsDto>>(
                    extraSteps.Where(es => es.bdexp_id == bs.Id).ToList()
                );

                return bsd;
            }).ToList();

            int totalCount = await (await GetDbSetAsync()).CountAsync();

            PagedResultDto<BDSenarioDto> pagedResultDto = new()
            {
                Data = bDSenarioDtos,
                TotalCount = totalCount,
                PageIndx = request.pageIndex,
                PageSize = request.pageSize
            };

            return pagedResultDto;
        }

        public async Task<List<BDExpenseSenario>> GetSenarioByExpenseCode(BDSenariCodeDto bDSenarioOptionDto)
        {
            var dbSet = await GetDbSetAsync();

            // 使用綜合查詢，在一個 Where 條件內操作
            var query = dbSet.Where(w =>
                (string.IsNullOrEmpty(bDSenarioOptionDto.company) || w.company == bDSenarioOptionDto.company) &&
                (bDSenarioOptionDto.ExpenseCodeList == null || bDSenarioOptionDto.ExpenseCodeList.Contains(w.expensecode)) &&
                (string.IsNullOrEmpty(bDSenarioOptionDto.category) || w.category == bDSenarioOptionDto.category)
            );

            return await query.ToListAsync();
        }
    }
}
