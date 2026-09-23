﻿using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class CashCarryheadRepository : EfCoreRepository<ERSDbContext, CashCarryhead, Guid>, ICashCarryheadRepository
    {
        public CashCarryheadRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
        public async Task<CashCarryhead> GetById(Guid? id)
        {
            return (await GetDbSetAsync()).Where(w => w.Id == id).FirstOrDefault();
        }
        public async Task<List<CashCarryhead>> GetListByCarryNo(string carryno)
        {
            return (await GetDbSetAsync()).Where(w => w.CarryNo == carryno).ToList();
        }
        public async Task<List<CashCarryhead>> GetListByRno(string rno)
        {
            return (await GetDbSetAsync()).Where(w => w.Rno == rno && w.isdeleted == false).ToList();
        }

        public async Task<CashCarryhead> GetByRno(string rno)
        {
            return (await GetDbSetAsync()).Where(w => w.Rno == rno && w.isdeleted == false).FirstOrDefault();
        }
        public async Task<List<CashCarryhead>> GetByDocno(string docno,string rno)
        {
            return (await GetDbSetAsync()).Where(w =>w.DocNo == docno && w.Rno ==rno && w.isdeleted == false).ToList();
        }

        public async Task<List<CashCarryhead>> GetByRnoList(string rno)
        {
            return (await GetDbSetAsync()).AsNoTracking().Where(w => w.Rno == rno && w.isdeleted == false).ToList();
        }

        public async Task<CashCarryhead> GetByCarryNo(string carryno)
        {
            return (await GetDbSetAsync()).Where(w => w.CarryNo == carryno && w.isdeleted == false).FirstOrDefault();
        }

        public async Task<List<CashCarryhead>> GetListByRef(string rno, string reference)
        {
            return (await GetDbSetAsync()).Where(w => w.Rno == rno && w.Reference == reference).AsNoTracking().ToList();
        }

        public async Task<List<CashCarryhead>> GetCashCarryHead(List<string> companyList)
        {
            return (await GetDbSetAsync()).Where(b => b.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString() && !companyList.Contains(b.company) && b.isdeleted == false ).ToList();
        }
        public async Task<List<CashCarryhead>> GetCashCarryHeadNoNeedPost(List<string> companyList)
        {
            return (await GetDbSetAsync()).Where(b => b.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Unposted.ToString() && companyList.Contains(b.company) && b.isdeleted == false ).ToList();
        }
        public async Task<List<CashCarryhead>> SapGetHead(string postStatus)
        {
            return (await GetDbSetAsync()).Where(b => b.PostStatus == postStatus && b.isdeleted == false).ToList();
        }
        public async Task<List<CashCarryhead>> getPostErrorData(string rno)
        {
            return (await GetDbSetAsync()).Where(b => b.Rno == rno &&
            b.isdeleted == false && (b.PostStatus == ERSConsts.CashCarryDetailStatusEnum.PostFail.ToString() ||
            b.PostStatus == ERSConsts.CashCarryDetailStatusEnum.PostingFail.ToString() ||
            b.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Reversed.ToString()
            )).ToList();
        }
        public async Task<List<CashCarryhead>> GetSaData(string rno)
        {
            return (await GetDbSetAsync()).Where(b => b.Rno == rno && b.Doctyp=="SA" && b.isdeleted == false && b.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Posting.ToString()).ToList();
        }
        public async Task<List<CashCarryhead>> getPostingFailData(string postStatus)
        {
            return (await GetDbSetAsync()).Where(b => b.PostStatus == postStatus && !b.isdeleted).ToList();
        }
        public async Task<List<CashCarryhead>> getReversingData(string rno, string postStatus)
        {
            return (await GetDbSetAsync()).Where(b =>b.Rno==rno && b.PostStatus == postStatus && !b.isdeleted).ToList();
        }

        public async Task<bool> IsPosted(string rno)
        {
            // 查询所有符合条件的记录
            var dataList = (await GetDbSetAsync())
                .Where(b => b.Rno == rno && !b.isdeleted).ToList();

            bool isAllSuccessful = dataList.All(b => b.PostStatus == ERSConsts.CashCarryDetailStatusEnum.Posted.ToString());

            return isAllSuccessful;
        }

    }
}
