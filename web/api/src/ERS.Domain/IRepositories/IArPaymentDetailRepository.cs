using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArPaymentDetailRepository : IRepository<ArPaymentDetail, Guid>
    {
        /// <summary>
        /// 根據繳款單號查詢所有明細，按行號排序
        /// </summary>
        Task<List<ArPaymentDetail>> GetByRnoAsync(string rno);
        Task<List<ArPaymentDetail>> GetByRnosAsync(List<string> rnos);

        Task<List<ArPaymentDetail>> IssueTwVirtualAccountsAndMail(ArPaymentHead head);
    }
}
