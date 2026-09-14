using System;
using System.Globalization;

namespace ERS.Domain.Shared.Common
{
    /// <summary>
    /// 日期時間解析共用方法
    /// 專門用於解析從 Excel 讀取的日期時間字串
    /// 支援語系: EN (英文), ES (西班牙文), CN (中文簡體), TW (中文繁體), VN (越南文)
    /// </summary>
    public static class DateParseHelper
    {
        private static readonly string[] SupportedFormats =
        {
            // 日期只有的格式
            "yyyy/MM/dd",
            "yyyy-MM-dd",
            "yyyy/M/d",
            "yyyy-M-d",
            "MM/dd/yyyy",
            "dd/MM/yyyy",
            "M/d/yyyy",
            "d/M/yyyy",
            "yyyyMMdd",
            
            // 24小時制：yyyy/MM/dd HH:mm[:ss]
            "yyyy/MM/dd HH:mm:ss",
            "yyyy/MM/dd HH:mm",
            "yyyy/MM/dd H:mm:ss",
            "yyyy/MM/dd H:mm",
            
            // 24小時制：yyyy-MM-dd HH:mm[:ss]
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd HH:mm",
            "yyyy-MM-dd H:mm:ss",
            "yyyy-MM-dd H:mm",
            
            // 24小時制：yyyy/M/d HH:mm[:ss]
            "yyyy/M/d HH:mm:ss",
            "yyyy/M/d HH:mm",
            "yyyy/M/d H:mm:ss",
            "yyyy/M/d H:mm",
            
            // 24小時制：yyyy-M-d HH:mm[:ss]
            "yyyy-M-d HH:mm:ss",
            "yyyy-M-d HH:mm",
            "yyyy-M-d H:mm:ss",
            "yyyy-M-d H:mm",
            
            // 24小時制：MM/dd/yyyy HH:mm[:ss]
            "MM/dd/yyyy HH:mm:ss",
            "MM/dd/yyyy HH:mm",
            "MM/dd/yyyy H:mm:ss",
            "MM/dd/yyyy H:mm",
            
            // 24小時制：dd/MM/yyyy HH:mm[:ss]
            "dd/MM/yyyy HH:mm:ss",
            "dd/MM/yyyy HH:mm",
            "dd/MM/yyyy H:mm:ss",
            "dd/MM/yyyy H:mm",
            
            // 24小時制：M/d/yyyy HH:mm[:ss]
            "M/d/yyyy HH:mm:ss",
            "M/d/yyyy HH:mm",
            "M/d/yyyy H:mm:ss",
            "M/d/yyyy H:mm",
            
            // 24小時制：d/M/yyyy HH:mm[:ss]
            "d/M/yyyy HH:mm:ss",
            "d/M/yyyy HH:mm",
            "d/M/yyyy H:mm:ss",
            "d/M/yyyy H:mm",
            
            // 12小時制（AM/PM）：yyyy/MM/dd hh:mm:ss tt
            "yyyy/MM/dd hh:mm:ss tt",
            "yyyy/MM/dd hh:mm tt",
            "yyyy/MM/dd h:mm:ss tt",
            "yyyy/MM/dd h:mm tt",
            
            // 12小時制（AM/PM）：yyyy-MM-dd hh:mm:ss tt
            "yyyy-MM-dd hh:mm:ss tt",
            "yyyy-MM-dd hh:mm tt",
            "yyyy-MM-dd h:mm:ss tt",
            "yyyy-MM-dd h:mm tt",
            
            // 12小時制（AM/PM）：yyyy/M/d hh:mm:ss tt
            "yyyy/M/d hh:mm:ss tt",
            "yyyy/M/d hh:mm tt",
            "yyyy/M/d h:mm:ss tt",
            "yyyy/M/d h:mm tt",
            
            // 12小時制（AM/PM）：yyyy-M-d hh:mm:ss tt
            "yyyy-M-d hh:mm:ss tt",
            "yyyy-M-d hh:mm tt",
            "yyyy-M-d h:mm:ss tt",
            "yyyy-M-d h:mm tt",
            
            // 12小時制（AM/PM）：MM/dd/yyyy hh:mm:ss tt
            "MM/dd/yyyy hh:mm:ss tt",
            "MM/dd/yyyy hh:mm tt",
            "MM/dd/yyyy h:mm:ss tt",
            "MM/dd/yyyy h:mm tt",
            
            // 12小時制（AM/PM）：dd/MM/yyyy hh:mm:ss tt
            "dd/MM/yyyy hh:mm:ss tt",
            "dd/MM/yyyy hh:mm tt",
            "dd/MM/yyyy h:mm:ss tt",
            "dd/MM/yyyy h:mm tt",
            
            // 12小時制（AM/PM）：M/d/yyyy hh:mm:ss tt
            "M/d/yyyy hh:mm:ss tt",
            "M/d/yyyy hh:mm tt",
            "M/d/yyyy h:mm:ss tt",
            "M/d/yyyy h:mm tt",
            
            // 12小時制（AM/PM）：d/M/yyyy hh:mm:ss tt
            "d/M/yyyy hh:mm:ss tt",
            "d/M/yyyy hh:mm tt",
            "d/M/yyyy h:mm:ss tt",
            "d/M/yyyy h:mm tt"
        };

        /// <summary>
        /// 嘗試解析日期時間字串，無法解析時回傳 null
        /// 按優先順序嘗試：精確解析 → 寬鬆解析，支援 5 種語系
        /// </summary>
        public static DateTime? TryParseDateTime(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            value = value.Trim();

            // 支持多個語系：EN, ES, CN, TW, VN
            var cultureCodes = new[] 
            { 
                CultureInfo.InvariantCulture,
                CultureInfo.GetCultureInfo("en-US"),
                CultureInfo.GetCultureInfo("es-ES"),
                CultureInfo.GetCultureInfo("zh-CN"),
                CultureInfo.GetCultureInfo("zh-TW"),
                CultureInfo.GetCultureInfo("vi-VN")
            };

            // 階段 1：精確解析（對應 SupportedFormats）
            foreach (var culture in cultureCodes)
            {
                try
                {
                    if (DateTime.TryParseExact(value, SupportedFormats, culture,
                            DateTimeStyles.None, out var exactResult))
                        return exactResult;
                }
                catch
                {
                    continue;
                }
            }

            // 階段 2：寬鬆解析（容納各語系的日期時間格式）
            foreach (var culture in cultureCodes)
            {
                try
                {
                    if (DateTime.TryParse(value, culture, DateTimeStyles.None, out var result))
                        return result;
                }
                catch
                {
                    continue;
                }
            }

            return null;
        }
    }
}
