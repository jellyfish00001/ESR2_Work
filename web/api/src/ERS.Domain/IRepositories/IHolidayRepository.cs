using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using ERS.Entities;

namespace ERS.IRepositories
{
    public interface IHolidayRepository : IRepository<Holiday, Guid>
    {
        Task<List<Holiday>> GetHolidaysByCompany(string company);
        Task<List<Holiday>> CheckIsHoliday(string company, DateTime? rdate);

        Task<bool> CheckIsHolidayByCompany(string company, DateTime? rdate);

    }
}