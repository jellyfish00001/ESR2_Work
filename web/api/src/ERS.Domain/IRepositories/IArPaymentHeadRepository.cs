using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.Entities;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IArPaymentHeadRepository : IRepository<ArPaymentHead, Guid>
    {
        /// <summary>
        /// 根據繳款單號查詢 Head 資料
        /// </summary>
        Task<ArPaymentHead> GetByRnoAsync(string rno);

        Task<ArPaymentHead> GetApprovedData(string rno,string status);

        /// <summary>
        /// 根據繳款單號查詢 Head 資料 (List)
        /// </summary>
        Task<List<ArPaymentHead>> GetByRnoAsyncList(List<string> rnos);

        /// <summary>
        /// 根據繳款單號與支付條件查詢 Head 資料（繳款類別、繳款事項；fuzzySubject 為事項不分大小寫模糊比對）
        /// </summary>
        Task<List<ArPaymentHead>> GetByRnoWithPaymentFiltersAsync(
            List<string> rnos,
            string paymentType = null,
            string paymentSubject = null,
            bool fuzzySubject = false);
        
        Task<bool> UpdateArPaymentHeadStatusToPostedByDapper(string rno);

        Task<List<ArPaymentHead>> GetByCompaniesAndStatusAsyncList(List<string> companies, List<string> checkStatus);

        Task<ArPaymentHead> GetByRno(string rno);

        Task<List<ArPaymentHead>> GetUserAndStatusAsyncList(string userid, string checkStatus);
    }
}
