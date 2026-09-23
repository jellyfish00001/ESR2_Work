using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArPaymentFileRepository : IRepository<ArPaymentFile, Guid>
    {
        /// <summary>
        /// 根據繳款單號查詢所有附件，按序號和項目排序
        /// </summary>
        Task<List<ArPaymentFile>> GetByRnoAsync(string rno);
    }
}
