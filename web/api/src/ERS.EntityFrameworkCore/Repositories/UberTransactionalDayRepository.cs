﻿using ERS.DTO;
using ERS.Entities.Uber;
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
    public class UberTransactionalDayRepository : EfCoreRepository<ERSDbContext, UberTransactionalDay, Guid>, IUberTransactionalDayRepository
    {
        public UberTransactionalDayRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {

        }
        public async Task<List<UberTransactionalDay>> GetUberTransactionalDayToSign(List<string> programList)
        {
            return await (await GetDbSetAsync())
                .Where(w =>
                    w.rno == null &&
                    w.SignStatus == ERSConsts.FormStatus.Temporary.ToValue() &&
                    programList.Contains(w.Program))
                .ToListAsync();
        }

        public async Task<List<UberTransactionalDay>> GetUberTransactionalDayAdjustment()
        {
            return await (await GetDbSetAsync())
                .Where(w =>
                    w.rno == null &&
                    w.SignStatus == ERSConsts.FormStatus.Temporary.ToValue() &&
                    w.TransactionType == ERSConsts.Uber_TransactionType_Adjustment)
                .ToListAsync();
        }

        public async Task<UberTransactionalDay> GetUberTransactionalDayById(string tripID)
        {
            return await (await GetDbSetAsync()).Where(w => w.TripId == tripID && !w.isdeleted).FirstOrDefaultAsync();
        }

        public async Task<UberTransactionalDay> GetUberTransactionalDayByIdAndStatus(string tripID, string status)
        {
            return await (await GetDbSetAsync()).Where(w => w.TripId == tripID && w.SignStatus == status && !w.isdeleted).FirstOrDefaultAsync();
        }

        public async Task<UberTransactionalDay> GetUberTransactionalDayByIdAndAmount(string tripID, decimal? amount)
        {
            return await (await GetDbSetAsync()).Where(w => w.TripId == tripID && w.TransactionAmountInHomeCurrency == amount && !w.isdeleted).FirstOrDefaultAsync();
        }

        public async Task<UberTransactionalDay> GetUberTransactionalDayByRno(string rno)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno && !w.isdeleted).FirstOrDefaultAsync();
        }

        public async Task<List<UberTransactionalDay>> GetUberTransactionalDayListByRno(string rno)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno && !w.isdeleted).ToListAsync();
        }

        public async Task<List<UberTransactionalDay>> GetUberTransactionalDayList(string tripID)
        {
            return await (await GetDbSetAsync()).Where(w => w.TripId == tripID && !w.isdeleted).ToListAsync();
        }

        public async Task<List<UberTransactionalDay>> GetUberTransactionalDayByMonth(string company, string monthly)
        {
            var parts = monthly.Split('-');
            int year = int.Parse(parts[0]);
            int month = int.Parse(parts[1]);

            return await (await GetDbSetAsync())
                .Where(w => w.Company == company
                            && w.TransactionTimestamp.HasValue
                            && w.TransactionTimestamp.Value.Year == year
                            && w.TransactionTimestamp.Value.Month == month)
                .ToListAsync();
        }
    }
}
