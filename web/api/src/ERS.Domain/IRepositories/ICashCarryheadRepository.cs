using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface ICashCarryheadRepository : IRepository<CashCarryhead, Guid>
    {
        Task<CashCarryhead> GetById(Guid? id);
        Task<List<CashCarryhead>> GetListByCarryNo(string carryno);
        Task<List<CashCarryhead>> GetListByRno(string rno);
        Task<CashCarryhead> GetByRno(string rno);
        Task<List<CashCarryhead>> GetByDocno(string docno,string rno);
        Task<List<CashCarryhead>> GetByRnoList(string rno);
        Task<CashCarryhead> GetByCarryNo(string carryno);
        Task<List<CashCarryhead>> GetListByRef(string rno, string reference);
        Task<List<CashCarryhead>> GetCashCarryHead(List<string> companyList);
        Task<List<CashCarryhead>> GetCashCarryHeadNoNeedPost(List<string> companyList);

        Task<List<CashCarryhead>> SapGetHead(string postStatus);
        Task<List<CashCarryhead>> getPostErrorData(string rno);
        Task<List<CashCarryhead>> GetSaData(string rno);
        Task<List<CashCarryhead>> getPostingFailData(string postStatus);
        Task<List<CashCarryhead>> getReversingData(string rno,string postStatus);

        Task<bool> IsPosted(string rno);

    }
}
