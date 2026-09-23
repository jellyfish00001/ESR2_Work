using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
namespace ERS.IRepositories
{
    public interface IUberMonthlyStatusRepository : IRepository<UberMonthlyStatus, Guid>
    {
        Task<UberMonthlyStatus> GetUberMonthByRno(string fileRNo);
        Task<List<UberMonthlyStatus>> GetUberMonthQuery();

        Task<List<UberMonthlyStatus>> GetUberMonthByPending();

        /// <summary>
        /// 是否已有已確認的 月結檔案資料
        /// </summary>
        Task<bool> checkFileByCompany(string cuser, string company, string monthly, string status);

        /// <summary>
        /// 是否已有 FTP 傳入 DB 的 月結檔案資料
        /// </summary>
        Task<UberMonthlyStatus> checkFileFTP(string company, string monthly);

        Task<bool> checkFileRNo(string fileRno);
    }
}
