using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface ICashHeadRepository : IRepository<CashHead, Guid>
    {
        Task<CashHead> GetByNo(string rno);
        Task<bool> IsSelfCreate(string rno, string user);
        Task<IList<CashHead>> ReadByDeptid(List<string> deptid);
        Task<IList<CashHead>> GetUserHead(string user);
        Task<IList<CashHead>> GetCashHead(List<string> rnolist);
        Task<CashHead> GetCashHeadByNo(string rno);
        Task<string> GetPrCodefromCASH_HEAD(string rno);
        Task<string> GetBCurrency(string rno);
        Task<string> GetRnoStatus(string rno);
        Task<List<CashHead>> GetCashHeadsByNo(string rno);
        Task<List<string>> ReadCuserByRno(List<string> rnos);
        Task<CashHead> ReadCashHeadsByNo(string rno);
        Task<bool> NotAllowEdit(string rno);

        // 依據單據類別查詢
        Task<List<CashHead>> CashHeadsByformcode(string formcode);

        // 依據單據類別和申請人查詢
        Task<List<CashHead>> CashHeadsByformcodeAndCuser(string formcode, string cuser);

        // Job 拋 wishare
        Task<List<CashHead>> GetCashHeadsApproved(string status);

        Task<List<CashHead>> GetCashHeadsArchivestatus(string Archivestatus , List<string> companyList);
        Task<List<CashHead>> GetPendingData(string status);
        Task<List<CashHead>> GetFinance1PendingData(string status, List<string> companyList);

        Task<CashHead> GetApprovedData(string rno, string status);
        Task<List<CashHead>> getValidList(List<string> rnos);

        Task<CashHead> GetCashHeadByRnoAndStatuses(string rno, List<string> statuses);

        Task<bool> UpdatCashheadStatusToPostedByDapper(string rno);
    }
}
