using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace ERS
{
    /// <summary>
    /// 依「屬性名稱 → 最大長度」對照表檢核物件欄寬（SAP 拋送前檢核共用）
    /// </summary>
    public static class FieldLengthHelper
    {
        /// <summary>
        /// 回傳超過長度的屬性名稱與上限；屬性名稱不分大小寫，null 值略過
        /// </summary>
        public static List<KeyValuePair<string, int>> FindExceeded(object target, Dictionary<string, int> limits)
        {
            List<KeyValuePair<string, int>> exceeded = new List<KeyValuePair<string, int>>();
            if (target == null || limits == null)
            {
                return exceeded;
            }

            Type type = target.GetType();
            foreach (KeyValuePair<string, int> limit in limits)
            {
                PropertyInfo property = type.GetProperty(
                    limit.Key, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (property == null)
                {
                    continue;
                }

                string text = ToText(property.GetValue(target));
                if (text != null && text.Length > limit.Value)
                {
                    exceeded.Add(limit);
                }
            }

            return exceeded;
        }

        /// <summary>
        /// 屬性值轉成拋送字串（整數金額不帶小數）
        /// </summary>
        private static string ToText(object value)
        {
            if (value == null)
            {
                return null;
            }

            if (value is decimal amount)
            {
                if (amount == Math.Floor(amount))
                {
                    return ((long)amount).ToString(CultureInfo.InvariantCulture);
                }

                return amount.ToString(CultureInfo.InvariantCulture);
            }

            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }
    }
}
