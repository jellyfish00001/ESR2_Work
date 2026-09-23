using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IBDFormRepository : IRepository<BDForm, Guid>
    {
        Task<string> GetNameByFormcode(string formcode);
        Task<BDForm> GetEnNameByFormcode(string formcode);
        Task<List<BDForm>> GetByFormcodeList(List<string> formcodeList);

    }
}
