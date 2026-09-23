using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArPaymentProjectRepository : IRepository<ArPaymentProject, Guid>
    {
        Task<List<ArPaymentProject>> GetProjectsByRnoAsync(string rno);
    }
}
