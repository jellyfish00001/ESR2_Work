using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.Entities;
using ERS.IRepositories;
using Microsoft.Extensions.Localization;

namespace ERS.DomainServices
{
    /// <summary>
    /// cash_detail 費用類別與報銷情景欄位驗證。
    /// 不覆寫前端傳入值；必填欄位缺漏時回傳明確錯誤，避免靜默 fallback。
    /// </summary>
    public static class CashDetailExpenseFieldValidator
    {
        /// <summary>
        /// 補齊交際費預設報銷情景欄位（CASH_2 / CASH_2A 後端例外：使用者未經下拉選單，由系統帶入情景）。
        /// </summary>
        public static async Task ApplyEntertainmentDefaultSenarioAsync(
            IEnumerable<CashDetail> details,
            BDExpenseSenario senario,
            string area,
            IBDExpenseRepository expenseRepository)
        {
            if (senario == null || details == null)
            {
                return;
            }

            string expenseName = await expenseRepository.GetExpenseNameByCodeAndArea(senario.expensecode, area);
            foreach (CashDetail detail in details)
            {
                detail.senarioid = senario.Id;
                detail.senarioname = senario.senarioname;
                detail.expcode = senario.expensecode;
                detail.expname = expenseName;
            }
        }

        /// <summary>
        /// 驗證每筆明細的 senarioid、senarioname、expcode、expname 是否齊全。
        /// </summary>
        /// <param name="details">待驗證的明細列。</param>
        /// <param name="localizer">多語系資源。</param>
        /// <returns>驗證失敗時回傳錯誤訊息；全部通過則回傳 null。</returns>
        public static string Validate(IEnumerable<CashDetail> details, IStringLocalizer localizer)
        {
            if (details == null)
            {
                return null;
            }

            foreach (CashDetail detail in details)
            {
                int seq = detail.seq > 0 ? detail.seq : 0;
                string lineLabel = seq > 0 ? seq.ToString() : "?";

                if (!detail.senarioid.HasValue || detail.senarioid == Guid.Empty)
                {
                    return string.Format(localizer["CashDetailSenarioidRequired"], lineLabel);
                }

                if (string.IsNullOrWhiteSpace(detail.senarioname))
                {
                    return string.Format(localizer["CashDetailSenarionameRequired"], lineLabel);
                }

                if (string.IsNullOrWhiteSpace(detail.expcode))
                {
                    return string.Format(localizer["CashDetailExpcodeRequired"], lineLabel);
                }

                if (string.IsNullOrWhiteSpace(detail.expname))
                {
                    return string.Format(localizer["CashDetailExpnameRequired"], lineLabel);
                }
            }

            return null;
        }

        /// <summary>
        /// 驗證明細欄位；失敗時寫入 result 錯誤訊息。
        /// </summary>
        public static bool TryValidate<T>(
            IEnumerable<CashDetail> details,
            Result<T> result,
            IStringLocalizer localizer)
        {
            string errorMessage = Validate(details, localizer);
            if (errorMessage == null)
            {
                return true;
            }

            ResultHelper.Error(result, errorMessage);
            return false;
        }
    }
}
