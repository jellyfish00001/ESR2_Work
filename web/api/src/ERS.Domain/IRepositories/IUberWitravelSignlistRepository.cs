using ERS.Entities.Uber;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IUberWitravelSignlistRepository : IRepository<UberWitravelSignlist, Guid>
    {
        Task<UberWitravelSignlist> GetWitravelById(string tripID);

        Task<UberWitravelSignlist> GetWitravelByNumber(string rno);

        Task<List<UberWitravelSignlist>> GetWitravelByIds(List<string> tripIds);
    }
}
