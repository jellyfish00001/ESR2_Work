using System;
using System.Collections.Generic;
using System.Linq;
using ERS;

namespace ERS.DomainServices
{
    /// <summary>
    /// 繳款表頭／明細 check_status 對照與彙總
    /// </summary>
    public static class ArPaymentCheckStatusHelper
    {
        /// <summary>
        /// 依實繳與應繳判定明細狀態
        /// </summary>
        public static string ResolveDetailStatus(decimal expectedAmount, decimal actualAmount)
        {
            if (actualAmount == expectedAmount)
            {
                return ERSConsts.ArPaymentDetailCheckStatus.Even.ToValue();
            }

            if (actualAmount > expectedAmount)
            {
                return ERSConsts.ArPaymentDetailCheckStatus.Overpaid.ToValue();
            }

            return ERSConsts.ArPaymentDetailCheckStatus.Shortfall.ToValue();
        }

        /// <summary>
        /// 由明細狀態彙總表頭狀態；尚無收款明細時回傳 Unpaid
        /// </summary>
        public static string AggregateHeadStatus(IEnumerable<string> detailStatuses)
        {
            List<string> statuses = (detailStatuses ?? Enumerable.Empty<string>())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(NormalizeDetailStatus)
                .ToList();

            if (statuses.Count == 0)
            {
                return ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue();
            }

            bool anyMismatch = statuses.Any(IsDetailMismatch);
            if (anyMismatch)
            {
                return ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue();
            }

            bool allEven = statuses.All(IsDetailEven);
            bool anyUnpaid = statuses.Any(IsDetailUnpaid);

            if (allEven && !anyUnpaid)
            {
                return ERSConsts.ArPaymentCheckStatus.Paid.ToValue();
            }

            if (anyUnpaid && statuses.All(s => IsDetailUnpaid(s) || IsDetailEven(s)))
            {
                if (statuses.Any(IsDetailEven))
                {
                    return ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue();
                }

                return ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue();
            }

            return ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue();
        }

        /// <summary>
        /// 表頭狀態對應寫入明細的預設值（Paid→Even；IncorrectAmount 無法拆溢短時維持舊值映射為 Even 不適用，改保留呼叫端判斷）
        /// </summary>
        public static string MapDetailFromHead(string headStatus)
        {
            if (string.Equals(headStatus, ERSConsts.ArPaymentCheckStatus.Paid.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return ERSConsts.ArPaymentDetailCheckStatus.Even.ToValue();
            }

            if (string.Equals(headStatus, ERSConsts.ArPaymentCheckStatus.Unpaid.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return ERSConsts.ArPaymentDetailCheckStatus.Unpaid.ToValue();
            }

            // IncorrectAmount：無實繳時無法區分溢／短；stub／送出沿用 Shortfall 佔位不適合，保留 IncorrectAmount 供顯示相容後由比對覆寫
            if (string.Equals(headStatus, ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue();
            }

            return NormalizeDetailStatus(headStatus);
        }

        /// <summary>
        /// 舊明細 Paid→Even；其餘原樣（含 IncorrectAmount 相容）
        /// </summary>
        public static string NormalizeDetailStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return ERSConsts.ArPaymentDetailCheckStatus.Unpaid.ToValue();
            }

            if (string.Equals(status, ERSConsts.ArPaymentCheckStatus.Paid.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return ERSConsts.ArPaymentDetailCheckStatus.Even.ToValue();
            }

            return status.Trim();
        }

        /// <summary>
        /// 明細是否金額一致（含舊 Paid）
        /// </summary>
        public static bool IsDetailEven(string status)
        {
            string normalized = NormalizeDetailStatus(status);
            return string.Equals(normalized, ERSConsts.ArPaymentDetailCheckStatus.Even.ToValue(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 明細是否溢繳或短缺（含舊 IncorrectAmount）
        /// </summary>
        public static bool IsDetailMismatch(string status)
        {
            string normalized = NormalizeDetailStatus(status);
            if (string.Equals(normalized, ERSConsts.ArPaymentDetailCheckStatus.Overpaid.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(normalized, ERSConsts.ArPaymentDetailCheckStatus.Shortfall.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return string.Equals(normalized, ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 明細是否未繳款
        /// </summary>
        public static bool IsDetailUnpaid(string status)
        {
            string normalized = NormalizeDetailStatus(status);
            return string.Equals(normalized, ERSConsts.ArPaymentDetailCheckStatus.Unpaid.ToValue(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 讀單時是否需查實繳金額（已繳／溢／短／舊金額有誤）
        /// </summary>
        public static bool NeedsActualAmount(string detailStatus)
        {
            if (IsDetailEven(detailStatus))
            {
                return true;
            }

            return IsDetailMismatch(detailStatus);
        }

        /// <summary>
        /// 讀單時是否走富邦加總（溢／短／舊 IncorrectAmount）；Even／舊 Paid 走對帳單實繳
        /// </summary>
        public static bool UseFubonActualAmount(string detailStatus)
        {
            return IsDetailMismatch(detailStatus);
        }

        /// <summary>
        /// 明細是否溢繳
        /// </summary>
        public static bool IsDetailOverpaid(string status)
        {
            string normalized = NormalizeDetailStatus(status);
            return string.Equals(
                normalized,
                ERSConsts.ArPaymentDetailCheckStatus.Overpaid.ToValue(),
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 明細是否舊金額有誤（尚未拆成溢／短）
        /// </summary>
        public static bool IsLegacyIncorrectAmount(string status)
        {
            string normalized = NormalizeDetailStatus(status);
            return string.Equals(
                normalized,
                ERSConsts.ArPaymentCheckStatus.IncorrectAmount.ToValue(),
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
