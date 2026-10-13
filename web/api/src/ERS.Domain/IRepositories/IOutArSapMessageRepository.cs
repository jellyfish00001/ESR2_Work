using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
//using ERS.Entities;

namespace ERS.IRepositories
{
    public interface IOutArSapMessageRepository : IRepository<OutArSapMessage, Guid>
    {

        Task<List<OutArSapMessage>> GetMessageList(string zsstatus);

        Task<List<OutArSapMessage>> GetMessagesByRno(string rno);

        Task<List<OutArSapMessage>> GetAllList();
        Task<List<OutArSapMessage>> GetDataByMesgId(string zmsgId);

    }
}

