using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IUberMonthlyStatusDetailRepository : IRepository<UberMonthlyStatusDetail, Guid>
    {
        Task<List<UberMonthlyStatusDetail>> GetUberMonthlyDetailByFileRno(string fileRno);

        Task<List<UberMonthlyStatusDetail>> GetUberMonthlyDetailByRno(string rno);
        Task<UberMonthlyStatusDetail> GetUberMonthlyDetailByTrypId(string tripId, string company, decimal? amount);
    }
}