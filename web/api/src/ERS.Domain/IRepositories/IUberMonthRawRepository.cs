using ERS.Entities.Uber;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IUberMonthRawRepository : IRepository<UberMonthRaw, Guid>
    {
        Task<List<UberMonthRaw>> GetUberMonthQuery();

        Task<List<UberMonthRaw>> GetUberMonthByfileName(string fileName, string cuser, string company);
        Task<UberMonthRaw> GetUberMonthByfileNameTripID(string tripID, string fileName);

        Task<bool> checkFileName (string fileName, string cuser);
        Task<bool> checkFileNameAndTripid(string fileName, string tripID);
    }
}
