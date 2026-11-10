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

        /// <summary>
        /// 過濾出不認列的Detial
        /// </summary>
        /// <param name="fileRno"></param>
        /// <param name="signStatus"></param>
        /// <param name="islist"></param>
        /// <returns></returns>
        Task<List<UberMonthlyStatusDetail>> GetUberMonthlyDetailFilterUnrecognized(string fileRno, bool islist);
    }
}