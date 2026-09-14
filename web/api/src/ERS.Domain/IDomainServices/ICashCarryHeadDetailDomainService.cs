
using ERS.DTO;
using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    public interface ICashCarryHeadDetailDomainService : IDomainService
    {
        Task<Result<string>> SaveCashCarryHeadAndDetail(string rno, string userId);

        /// <summary>
        /// Reverse review 签核同意：將 Reversing 狀態的入賬 Head/Detail 改為先刪除再新增，
        /// 新 Head 狀態為 Reversed、Reference 與 Detail 的 ref 及對應 CashDetail 的 Reference 皆加上 "."。
        /// 回傳是否有處理到任一筆。
        /// </summary>
        Task<bool> SetReversedWithRefAsync(string rno, string userId, List<CashCarryhead> reversingHeads, string newPostStatus);

        public string GetInvoiceTaxCodeForTw(string invoiceNo, DateTime invoiceDate, List<BDInvoiceRail> BDInvoiceRails, List<BDInvoiceType> invoiceTypes);
    }
}
