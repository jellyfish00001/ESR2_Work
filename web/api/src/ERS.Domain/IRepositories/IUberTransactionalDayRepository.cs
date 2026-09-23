using ERS.Entities.Uber;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IUberTransactionalDayRepository : IRepository<UberTransactionalDay, Guid>
    {
        Task<List<UberTransactionalDay>> GetUberTransactionalDayToSign(List<string> programList);

        Task<List<UberTransactionalDay>> GetUberTransactionalDayAdjustment();

        Task<UberTransactionalDay> GetUberTransactionalDayById(string tripID);

        Task<UberTransactionalDay> GetUberTransactionalDayByIdAndStatus(string tripID, string status);

        Task<UberTransactionalDay> GetUberTransactionalDayByIdAndAmount(string tripID, decimal? amount);

        Task<UberTransactionalDay> GetUberTransactionalDayByRno(string rno);
        Task<List<UberTransactionalDay>> GetUberTransactionalDayListByRno(string rno);

        Task<List<UberTransactionalDay>> GetUberTransactionalDayList(string tripID);

        Task<List<UberTransactionalDay>> GetUberTransactionalDayByMonth(string company, string monthly);
    }
}
