﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace ERS.Repositories
{
    public class BDInvoiceFolderRepository : EfCoreRepository<ERSDbContext, BDInvoiceFolder, Guid>, IBDInvoiceFolderRepository
    {
        public BDInvoiceFolderRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public async Task<bool> IsExist(string invno, string invcode)
        {
            return (await GetDbSetAsync()).Where(w => w.invno == invno && w.invcode == invcode).ToList().Count > 0;
        }
        public async Task<List<BDInvoiceFolder>> GetBDInvoiceFolderList()
        {
            return await (await GetDbSetAsync()).AsNoTracking().ToListAsync();
        }
        public async Task<List<string>> GetPayTypeList()
        {
            return await (await GetDbSetAsync()).Select(w => w.paytype).Where(i => !string.IsNullOrEmpty(i)).Distinct().AsNoTracking().ToListAsync();
        }
        public async Task<List<BDInvoiceFolder>> GetInvInfoListById(List<Guid?> ids)
        {
            return await (await GetDbSetAsync()).Where(w => ids.Contains(w.Id)).ToListAsync();
        }
        public async Task<BDInvoiceFolder> GetInvInfoById(Guid? id)
        {
            return await (await GetDbSetAsync()).Where(w => w.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<BDInvoiceFolder>> GetInvInfoByRno(string rno)
        {
            return await (await GetDbSetAsync()).Where(w => w.rno == rno && w.paytype == ERSConsts.InvoicePayTypeEnum.Requested.ToValue() && !w.isdeleted).ToListAsync();
        }

        public async Task InsertRno(List<Guid?> ids, string rno, string status)
        {
            if (ids.Count == 0) return;
            List<BDInvoiceFolder> data = await (await GetDbSetAsync()).Where(i => ids.Contains(i.Id)).ToListAsync();
            foreach (BDInvoiceFolder item in data)
            {
                item.rno = rno;
                if ("P".Equals(status))
                {
                    item.paytype = ERSConsts.InvoicePayTypeEnum.Requested.ToValue();
                }
            }
            if (data.Count > 0)
                (await GetDbSetAsync()).UpdateRange(data);
        }
        public async Task CancelRno(List<Guid?> ids)
        {
            if (ids.Count == 0) return;
            List<BDInvoiceFolder> data = await (await GetDbSetAsync()).Where(i => ids.Contains(i.Id)).ToListAsync();
            foreach (BDInvoiceFolder item in data)
            {
                item.rno = "";
                item.paytype = ERSConsts.InvoicePayTypeEnum.Unrequested.ToValue();
            }
            if (data.Count > 0)
                (await GetDbSetAsync()).UpdateRange(data);
        }
        public async Task CancelRno(string rno)
        {
            List<BDInvoiceFolder> data = await (await GetDbSetAsync()).Where(i => i.rno == rno).ToListAsync();
            foreach (BDInvoiceFolder item in data)
            {
                item.rno = "";
                item.paytype = ERSConsts.InvoicePayTypeEnum.Unrequested.ToValue();
            }
            if (data.Count > 0)
                (await GetDbSetAsync()).UpdateRange(data);
        }
        /// <summary>
        /// 选择的发票是否存在异常（已删、已报、已分享、已编辑）
        /// </summary>
        public async Task<bool> CheckInvoiceIsAbnormal(List<Guid?> ids, string cuser)
        {
            if (ids.Count == 0) return false;
            List<BDInvoiceFolder> data = await (await GetDbSetAsync()).Where(i => ids.Contains(i.Id)).AsNoTracking().ToListAsync();
            if (data.Count != ids.Count) return true;
            return data.Where(i => !string.IsNullOrEmpty(i.rno) || i.emplid != cuser).Count() > 0;

        }

        //細分錯誤訊息
        public async Task<(bool, List<(Guid Id, string Issue)> AbnormalDetails)> CheckAllInvoiceIsAbnormal(List<Guid?> ids, string cuser)
        {
            if (ids.Count == 0) return (false, new List<(Guid, string)>());
            List<BDInvoiceFolder> data = await (await GetDbSetAsync()).Where(i => ids.Contains(i.Id)).AsNoTracking().ToListAsync();
            var abnormalDetails = new List<(Guid Id, string Issue)>();
            var foundIds = data.Select(d => d.Id).ToHashSet();
            var missingIds = ids.Where(id => id.HasValue && !foundIds.Contains(id.Value)).ToList();
            foreach (var missingId in missingIds)
            {
                abnormalDetails.Add((missingId.Value, "InvoiceNotFound"));
            }

            // 檢查其他異常情況
            foreach (var item in data)
            {
                if (!string.IsNullOrEmpty(item.rno))
                    abnormalDetails.Add((item.Id, "InvoiceAlreadyUsed"));
                if (item.emplid != cuser)
                    abnormalDetails.Add((item.Id, "InvoiceUserMismatch"));
            }

            return (abnormalDetails.Any(), abnormalDetails);
        }

        /// <summary>
        /// 透過發票號碼跟代碼查詢
        /// </summary>
        /// <param name="invno"> 發票號碼</param>
        /// <param name="invcode"> 發票代碼</param>
        public async Task<bool> CheckInvoiceExistAutopa(string invno, string invcode)
        {
            var query = await GetDbSetAsync();

            if (string.IsNullOrEmpty(invcode))
            {
                return await query.Where(i => i.invno == invno && i.existpool).AnyAsync();
            }
            else
            {
                return await query.Where(i => i.invno == invno && i.invcode == invcode && i.existpool).AnyAsync();
            }
        }

        public async Task<bool> CheckInvNoDuplicate(string invno, string id)
        {
            return (await GetDbSetAsync()).Where(w => w.invno == invno && w.Id.ToString() != id).ToList().Count > 0;
        }
    }
}
