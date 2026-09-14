using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IToSapLogRepository : IRepository<ToSapLog, Guid>
    {
        Task<List<ToSapLog>> GetAllList(List<string> rnoList);

    }
}

