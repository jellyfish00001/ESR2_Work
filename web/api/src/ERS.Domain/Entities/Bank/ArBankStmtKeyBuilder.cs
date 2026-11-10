using System;
using System.Globalization;

namespace ERS.Entities.Bank
{
    /// <summary>
    /// 對賬單上傳 Key 值組合規則；Domain 與 Repository 共用，確保比對格式一致
    /// </summary>
    public static class ArBankStmtKeyBuilder
    {
        /// <summary>
        /// ICBC：company + txnTime（精確到分）+ balance
        /// </summary>
        public static string Icbc(ArBankStmtIcbc e)
        {
            if (e.txnTime == null || e.balance == null)
                return null;

            return string.Join("|", e.company, Minute(e.txnTime.Value), Amount(e.balance.Value));
        }

        /// <summary>
        /// Unified：company + txnTime（精確到分）+ ourAccount + amount
        /// </summary>
        public static string Unified(ArBankStmtUnified e)
        {
            if (e.txnTime == null || e.amount == null || string.IsNullOrWhiteSpace(e.ourAccount))
                return null;

            return string.Join("|", e.company, Minute(e.txnTime.Value), e.ourAccount, Amount(e.amount.Value));
        }

        private static string Minute(DateTime time) => time.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);

        // 資料庫欄位為 numeric(15,2)，以兩位小數比對
        private static string Amount(decimal value) => Math.Round(value, 2).ToString("0.00", CultureInfo.InvariantCulture);
    }
}
