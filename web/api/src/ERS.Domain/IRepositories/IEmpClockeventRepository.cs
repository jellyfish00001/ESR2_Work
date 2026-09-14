using ERS.Entities;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IEmpClockeventRepository : IRepository<EmpClockevent, Guid>
    {
        Task<EmpClockevent> GetEmplidClock(string emplid, string baselineDate);
    }
}
