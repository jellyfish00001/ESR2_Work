using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IOutSapMessageRepository : IRepository<OutSapMessage, Guid>
    {

        Task<List<OutSapMessage>> GetMessageList(string zsstatus);

        Task<List<OutSapMessage>> GetMessagesByRno(string rno);

        Task<List<OutSapMessage>> GetAllList();
        Task<List<OutSapMessage>> GetDataByMesgId(string zmsgId);

    }
}

