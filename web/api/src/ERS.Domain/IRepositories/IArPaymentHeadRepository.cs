using System;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArPaymentHeadRepository : IRepository<ArPaymentHead, Guid>
    {
        /// <summary>
        /// 根據繳款單號查詢 Head 資料
        /// </summary>
        Task<ArPaymentHead> GetByRnoAsync(string rno);
    }
}
