using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IMcpFormStatusRepository : IRepository<McpFormStatus, Guid>
    {
        Task<List<McpFormStatus>> GetMcpFormStatusesByMessageIdsAsync(List<string> messageIds);

        Task<string> GetMinMessageId();
    }
}
