using System;
using Volo.Abp.Domain.Repositories;
using ERS.Entities.Company;

namespace ERS.IRepositories
{
    public interface IDSPCompanyRepository : IRepository<Company, Guid>
    {
        
    }
}