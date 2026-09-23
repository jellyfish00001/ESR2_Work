using System;
using System.Globalization;
using NPOI.SS.UserModel;

namespace ERS
{
    /// <summary>
    /// Excel 儲存格讀取與解析共用方法（依 NPOI ICell）。
    /// </summary>
    public static class ExcelHelper
    {
        /// <summary>
        /// 取得 Excel 儲存格字串值，支援 String、Numeric、Boolean、Formula。
        /// </summary>
        public static string GetCellStringValue(ICell cell)
        {
            if (cell == null) return string.Empty;
            switch (cell.CellType)
            {
                case CellType.String: return cell.StringCellValue ?? "";
                case CellType.Numeric:
                    if (DateUtil.IsCellDateFormatted(cell))
                        return $"{cell.DateCellValue:yyyy-MM-dd}";
                    return cell.NumericCellValue.ToString(CultureInfo.InvariantCulture);
                case CellType.Boolean: return cell.BooleanCellValue.ToString();
                case CellType.Formula:
                    try
                    {
                        var evaluator = cell.Sheet.Workbook.GetCreationHelper().CreateFormulaEvaluator();
                        var evaluated = evaluator.Evaluate(cell);
                        if (evaluated?.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                            return $"{cell.DateCellValue:yyyy-MM-dd}";
                        return evaluated?.FormatAsString() ?? "";
                    }
                    catch { return cell.ToString() ?? ""; }
                default: return cell.ToString() ?? "";
            }
        }

        /// <summary>
        /// 將儲存格解析為 DateTime?。欄位為空回傳 null；欄位有值但解析失敗時回傳當天日期。
        /// 支援：Excel 日期格式、OLE 序列日、字串 yyyy-MM-dd、以及 YYYYMMDD 數字或字串（如 20260209）。
        /// </summary>
        public static DateTime? ParseCellToDateTime(ICell cell)
        {
            if (cell == null) return null;

            // Excel 儲存為日期格式時直接取 DateCellValue
            if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
            {
                try { return cell.DateCellValue; } catch { }
            }

            // 數字儲存為 YYYYMMDD（如 20260209）時：整數且在合理範圍則解析為日期
            if (cell.CellType == CellType.Numeric)
            {
                double n = cell.NumericCellValue;
                if (n == (long)n && n >= 19000101 && n <= 99991231)
                {
                    if (TryParseYyyyMmDd(((long)n).ToString(), out var dt)) return dt;
                }
                // Excel OLE 序列日（約 1 ~ 2958465）
                if (n >= 1 && n < 2958466)
                {
                    try { return DateTime.FromOADate(n); } catch { }
                }
            }

            var s = GetCellStringValue(cell)?.Trim();
            if (string.IsNullOrWhiteSpace(s)) return null;

            if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) return d;
            // 字串為 8 碼數字時視為 yyyyMMdd
            if (TryParseYyyyMmDd(s, out var d2)) return d2;
            return DateTime.Today;
        }

        /// <summary>解析 yyyyMMdd 字串（8 位數字）。</summary>
        private static bool TryParseYyyyMmDd(string s, out DateTime result)
        {
            result = default;
            if (string.IsNullOrEmpty(s) || s.Length != 8) return false;
            foreach (char c in s) if (!char.IsDigit(c)) return false;
            return DateTime.TryParseExact(s, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }

        /// <summary>
        /// 將儲存格解析為 decimal，無法解析或為空則回傳 defaultValue。
        /// </summary>
        public static decimal ParseCellToDecimal(ICell cell, decimal defaultValue = 0m)
        {
            if (cell == null) return defaultValue;
            if (cell.CellType == CellType.Numeric) return (decimal)cell.NumericCellValue;
            var s = GetCellStringValue(cell);
            if (string.IsNullOrWhiteSpace(s)) return defaultValue;
            return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : defaultValue;
        }

        /// <summary>
        /// 將儲存格解析為 decimal?，無法解析或為空則回傳 null。
        /// </summary>
        public static decimal? ParseCellToNullableDecimal(ICell cell)
        {
            if (cell == null) return null;
            var s = GetCellStringValue(cell);
            if (string.IsNullOrWhiteSpace(s)) return null;
            return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : (decimal?)null;
        }
    }
}
