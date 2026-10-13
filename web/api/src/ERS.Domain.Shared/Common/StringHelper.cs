using System;
using System.Collections.Generic;
using System.Linq;

namespace ERS
{
    /// <summary>
    /// 字串共用方法（欄寬限制、取尾碼、代碼正規化、列舉字面比對、工號清單比對）
    /// </summary>
    public static class StringHelper
    {
        /// <summary>
        /// 代碼正規化（去空白、轉大寫，null 回空字串），例如公司別地區
        /// </summary>
        public static string NormalizeCode(string value)
        {
            return (value ?? string.Empty).Trim().ToUpperInvariant();
        }

        /// <summary>
        /// 字串是否等於列舉名稱（不分大小寫），例如入賬狀態
        /// </summary>
        public static bool EqualsEnum<TEnum>(string value, TEnum expected) where TEnum : struct, Enum
        {
            return string.Equals(value, expected.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 超過長度時保留前 maxLength 字元，null 回 null
        /// </summary>
        public static string Truncate(string value, int maxLength)
        {
            if (value == null || value.Length <= maxLength)
            {
                return value;
            }

            return value.Substring(0, maxLength);
        }

        /// <summary>
        /// 取最後 length 個字元，長度不足回原字串，null 回 null
        /// </summary>
        public static string TakeRight(string value, int length)
        {
            if (value == null || value.Length <= length)
            {
                return value;
            }

            return value.Substring(value.Length - length, length);
        }

        /// <summary>
        /// 以 ; 或 , 拆分工號清單；每段只取第一個空白前的工號（舊資料為「工號 姓名」），去重不分大小寫
        /// </summary>
        public static List<string> SplitIds(string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
            {
                return new List<string>();
            }

            return ids.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// 工號清單（規則同 SplitIds）是否包含指定工號（去空白、不分大小寫）
        /// </summary>
        public static bool ContainsId(string ids, string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            string target = id.Trim();
            return SplitIds(ids).Any(x => string.Equals(x, target, StringComparison.OrdinalIgnoreCase));
        }
    }
}
