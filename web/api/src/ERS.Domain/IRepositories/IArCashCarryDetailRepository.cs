using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArCashCarryDetailRepository : IRepository<ArCashCarrydetail, Guid>
    {
        /// <summary>
        /// 依據 CarryNo 查詢 Detail
        /// </summary>
        Task<List<ArCashCarrydetail>> GetByCarryNoAsyncList(List<string> carryno);

        /// <summary>
        /// 依據 CarryNo 查詢 Detail
        /// </summary>
        Task<List<ArCashCarrydetail>> GetByCarryHeadIdAsyncList(Guid? headId);
        Task<List<ArCashCarrydetail>> GetListByCashHeadId(Guid cashHeadId);
        Task<List<ArCashCarrydetail>> GetListByRnoAndRef(string rno, string reference);
        Task<List<ArCashCarrydetail>> GetListByCarryNosAndRnoAsync(List<string> carryNos, string rno);
    }
}
