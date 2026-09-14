using ERS.Entities.Uber;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IUberGroupRepository : IRepository<UberGroup, Guid>
    {
        public Task<List<UberGroup>> GetUberGroupByConpanyAndSite(string company, string site);
        public Task<List<UberGroup>> GetAllUberGroup();
    }
}