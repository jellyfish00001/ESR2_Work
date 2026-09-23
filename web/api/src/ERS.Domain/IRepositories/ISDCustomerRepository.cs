using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using ERS.Entities;


namespace ERS.IRepositories
{
    public interface ISDCustomerRepository : IRepository<ArSysSdCustomer, Guid>
    {
        Task SyncSDCustomerMaster();
    }
}