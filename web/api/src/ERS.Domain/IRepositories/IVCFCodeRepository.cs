using System;
using Volo.Abp.Domain.Repositories;
using ERS.Entities;
namespace ERS.IRepositories
{
    public interface IVCFCodeRepository : IRepository<VCFCode, Guid>
    {
        
    }
}