using System;
using System.Collections.Generic;
using ERS.DTO.Fubon;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    /// <summary>
    /// 富邦相關領域服務（虛擬帳號／TWQRP／後續收款對帳等）
    /// </summary>
    public interface IFubonDomainService : IDomainService
    {
        /// <summary>
        /// 富邦銀行代碼（appsettings Fubon:BankCode；TWQRP D5、寫入 d.bank_name）
        /// </summary>
        string BankCode { get; }

        /// <summary>
        /// 富邦銀行名稱（appsettings Fubon:BankName；畫面／彈窗顯示）
        /// </summary>
        string BankName { get; }

        /// <summary>
        /// 依流水與產生日組出 16 碼富邦虛擬帳號
        /// </summary>
        string GenerateVirtualAccount(int bankAcctSeq, DateTime? generateDate = null);

        /// <summary>
        /// 金額逾 3 萬先拆帳，再依對應流水一次產生多組虛擬帳號與 TWQRP
        /// </summary>
        IReadOnlyList<FubonVirtualAccountItemDto> GenerateVirtualAccounts(
            decimal amount,
            IReadOnlyList<int> bankAcctSeqs,
            DateTime? generateDate = null);

        /// <summary>
        /// 規則 M：由委託單位代號 + 繳款人識別碼計算檢查碼
        /// </summary>
        string ComputeCheckDigit(string digitsWithoutCheck);

        /// <summary>
        /// 檢核虛擬帳號長度與規則 M 檢查碼
        /// </summary>
        bool IsValidVirtualAccount(string bankAccount);

        /// <summary>
        /// 依 3 萬上限拆分繳款金額（末筆為餘額）
        /// </summary>
        IReadOnlyList<decimal> SplitPaymentAmounts(decimal amount);

        /// <summary>
        /// 多組虛擬帳號以分號串成 ar_payment_detail.bank_account
        /// </summary>
        string JoinBankAccounts(IEnumerable<string> bankAccounts);

        /// <summary>
        /// 由 bank_account 以分號拆出虛擬帳號清單
        /// </summary>
        IReadOnlyList<string> ParseBankAccounts(string bankAccount);

        /// <summary>
        /// 組成可開啟富邦 App 轉帳的 TWQRP 字串
        /// </summary>
        string BuildTwqrpPayload(decimal amount, string virtualAccount);

        /// <summary>
        /// 由明細金額與已存 bank_account 還原各帳號的 TWQRP（金額依 3 萬拆帳對齊）
        /// </summary>
        IReadOnlyList<FubonVirtualAccountItemDto> BuildTwqrpItems(decimal detailAmount, string bankAccount);

        /// <summary>
        /// 將 TWQRP 字串轉成 QR Code PNG
        /// </summary>
        byte[] GenerateQrCodePng(string payload);

        /// <summary>
        /// 取得下一號 bank_acct_seq（呼叫端組多組帳號前先取）
        /// </summary>
        Task<int> NextBankAcctSeq();
    }
}
