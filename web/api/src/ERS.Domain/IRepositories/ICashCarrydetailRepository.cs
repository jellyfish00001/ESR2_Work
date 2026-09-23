using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface ICashCarrydetailRepository : IRepository<CashCarrydetail, Guid>
    {
        Task<CashCarrydetail> GetById(Guid? id);
        Task<List<CashCarrydetail>> GetListByRno(string rno);
        Task<List<CashCarrydetail>> GetListByCashHeadId(Guid cashHeadId);
        Task<List<CashCarrydetail>> GetListByCarryNo(string carryno);
        Task<List<CashCarrydetail>> GetListBydocType(string rno, string doctype);
        Task<List<CashCarrydetail>> GetListByRnoAndItemAnddoctype(string rno, int item, string reference, string doctype);
        Task<List<CashCarrydetail>> GetListByRnoAndRef(string rno, string reference);
        Task<List<CashCarrydetail>> GetListByCarryNosAndRnoAsync(List<string> carryNos, string rno);

    }
}
