using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArPaymentItemRepository : IRepository<ArSysPaymentItem, Guid>
    {
        Task<ArSysPaymentItem> FindPaymentItem(ArPaymentHead head);
    }
}
