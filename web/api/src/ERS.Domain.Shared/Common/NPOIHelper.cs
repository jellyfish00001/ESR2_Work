using System;
using System.Collections.Generic;
using System.Linq;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System.Data;
using System.IO;
using Microsoft.AspNetCore.Http;
using System.Reflection;

namespace ERS
{
    /// <summary>
    /// NPOI Excel 讀寫共用（匯入 DataTable、依實體／表頭列匯出）
    /// </summary>
    public class NPOIHelper
    {
        /// <summary>
        /// 以表頭與資料列建立單一 sheet 的 XSSFWorkbook（適用列表下載等簡易匯出）
        /// </summary>
        public static XSSFWorkbook CreateWorkbook(
            IList<string> headers, IList<object[]> rows, string sheetName = "sheet")
        {
            XSSFWorkbook workbook = new XSSFWorkbook();
            string name = string.IsNullOrWhiteSpace(sheetName) ? "sheet" : sheetName;
            ISheet sheet = workbook.CreateSheet(name);
            IRow headerRow = sheet.CreateRow(0);

            if (headers != null)
            {
                for (int i = 0; i < headers.Count; i++)
                {
                    headerRow.CreateCell(i).SetCellValue(headers[i] ?? "");
                }
            }

            if (rows == null)
            {
                return workbook;
            }

            for (int i = 0; i < rows.Count; i++)
            {
                object[] cells = rows[i] ?? Array.Empty<object>();
                IRow dataRow = sheet.CreateRow(i + 1);
                for (int c = 0; c < cells.Length; c++)
                {
                    SetCellValue(dataRow.CreateCell(c), cells[c]);
                }
            }

            return workbook;
        }

        /// <summary>
        /// 將 XSSFWorkbook 寫入 byte[]（供 Controller File 下載）
        /// </summary>
        public static byte[] ToBytes(IWorkbook workbook)
        {
            if (workbook == null)
            {
                return Array.Empty<byte>();
            }

            using (MemoryStream ms = new MemoryStream())
            {
                workbook.Write(ms);
                ms.Flush();
                return ms.ToArray();
            }
        }

        /// <summary>
        /// 以表頭與資料列建立 Excel 並回傳 byte[]
        /// </summary>
        public static byte[] CreateExcelBytes(
            IList<string> headers, IList<object[]> rows, string sheetName = "sheet")
        {
            return ToBytes(CreateWorkbook(headers, rows, sheetName));
        }

        /// <summary>
        /// 建立 SAP Error Details Excel（列資料由呼叫端組裝）
        /// </summary>
        public static byte[] CreateSapErrorDetailsExcel(
            IList<object[]> rows, bool includeSapMessage = false)
        {
            List<string> headers = new List<string>
            {
                "SequenceNo", "DocumentDate", "PostingDate", "Company", "Currency",
                "ExchangeRate", "Reference", "DocumentHeaderText", "DocumentType",
                "PostingKey", "AccountNumber", "SpecialGLIndicator", "AmountInDocumentCurrency",
                "AmountInLocalCurrency", "PaymentTerm", "PaymentMethod", "BaseLineDate", "TaxCode",
                "TaxBaseAmount", "LCTaxBaseAmount", "WithholdingTaxType", "WithholdingTaxCode",
                "WithholdingTaxBaseAmount", "Withholdingtaxamount", "CostCenter", "Order", "LineText",
                "AssignmentNumber", "ProfitCenter", "PartnerProfitCenter", "CustomerCode", "Plant",
                "BusinessType", "EndCustomer", "MaterialDivision", "SalesDivision", "Reference1",
                "Reference2", "Reference3", "UnifyCode", "Certificate"
            };
            if (includeSapMessage)
            {
                headers.Add("SAP Error Message");
            }
            return CreateExcelBytes(headers, rows ?? new List<object[]>(), "SAP Error Details");
        }

        /// <summary>
        /// 依值型別寫入儲存格
        /// </summary>
        private static void SetCellValue(ICell cell, object value)
        {
            if (value == null)
            {
                cell.SetCellValue("");
                return;
            }

            if (value is double doubleValue)
            {
                cell.SetCellValue(doubleValue);
                return;
            }

            if (value is decimal decimalValue)
            {
                cell.SetCellValue(Convert.ToDouble(decimalValue));
                return;
            }

            if (value is int intValue)
            {
                cell.SetCellValue(intValue);
                return;
            }

            if (value is long longValue)
            {
                cell.SetCellValue(longValue);
                return;
            }

            if (value is DateTime dateValue)
            {
                cell.SetCellValue(dateValue.ToString("yyyy/MM/dd HH:mm:ss"));
                return;
            }

            cell.SetCellValue(value.ToString());
        }

        public static IList<string> GetColumnsName(DataTable dt)
        {
            IList<string> result = new List<string>();
            if (dt != null)
            {
                if (dt.Columns.Count > 0)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        result.Add(dt.Columns[i].ColumnName);
                    }
                }
            }
            return result;
        }
        /// <summary>
        /// 取Excel資料
        /// </summary>
        /// <param name="file">檔案</param>
        /// <param name="checkCellNum">標頭</param>
        /// *若沒有對齊Excel標頭所在位置，資料為空會造成無法取得資料
        public static DataTable GetDataTableFromExcel(IFormFile file, int checkCellNum = 0)
        {
            IWorkbook fileWorkbook = WorkbookFactory.Create(file.OpenReadStream());
            ISheet sheet = fileWorkbook.GetSheetAt(0);
            DataTable dt = new DataTable();
            IRow headerRow = sheet.GetRow(0);
            int cellCount = headerRow.LastCellNum;
            for (int j = 0; j < cellCount; j++)
            {
                ICell cell = headerRow.GetCell(j);
                dt.Columns.Add(cell.ToString());
            }
            for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row != null)
                {
                    if (row.GetCell(checkCellNum) != null && row.GetCell(checkCellNum).ToString().Length > 0)
                    {
                        DataRow dataRow = dt.NewRow();
                        for (int k = row.FirstCellNum; k < cellCount; k++)
                        {
                            if (row.GetCell(k) != null)
                            {
                                if (row.GetCell(k).CellType.ToString() == "Numeric" && DateUtil.IsCellDateFormatted(row.GetCell(k)))
                                {
                                    dataRow[k] = row.GetCell(k).DateCellValue;
                                }
                                else if (row.GetCell(k).CellType.ToString() == "Numeric")
                                {
                                    Decimal value = Convert.ToDecimal(row.GetCell(k).NumericCellValue);
                                    dataRow[k] = value.ToString();
                                }
                                else if (row.GetCell(k).CellType.ToString() == "Formula")
                                {
                                    if (row.GetCell(k).CachedFormulaResultType.ToString() == "Numeric")
                                    {
                                        dataRow[k] = row.GetCell(k).NumericCellValue.ToString();
                                    }
                                    else if (row.GetCell(k).CachedFormulaResultType.ToString() == "String")
                                    {
                                        dataRow[k] = row.GetCell(k).StringCellValue;
                                    }
                                }
                                else
                                {
                                    dataRow[k] = row.GetCell(k).ToString();
                                }
                            }
                        }
                        dt.Rows.Add(dataRow);
                    }
                }
            }

            return dt;
        }

        public static byte[] ExportExcelByByte<T>(IList<T> entities, string headerColumns, int[] numbericColumns = null, int[] dateColums = null, string[] ignoreColumns = null)
        {
            MemoryStream ms = RenderToExcel(entities, headerColumns, numbericColumns, dateColums, ignoreColumns);
            ms.Seek(0, SeekOrigin.Begin);
            return ms.ToArray();
        }

        public static MemoryStream RenderToExcelMultiSheet<T1, T2>(IList<T1> entities1, string headerColumns1, string sheetName1, int[] numbericColumns1, int[] dateColumns1, string[] ignoreColumns1, int[] commaColumns1,
                                                                   IList<T2> entities2, string headerColumns2, string sheetName2, int[] numbericColumns2, int[] dateColumns2, string[] ignoreColumns2, int[] commaColumns2)
        {
            XSSFWorkbook workbook = new XSSFWorkbook();

            // Create first sheet
            CreateSheet(workbook, entities1, headerColumns1, sheetName1, numbericColumns1, dateColumns1, ignoreColumns1, commaColumns1);

            // Create second sheet
            CreateSheet(workbook, entities2, headerColumns2, sheetName2, numbericColumns2, dateColumns2, ignoreColumns2, commaColumns2);

            var ms = new NpoiMemoryStream();
            ms.AllowClose = false;
            workbook.Write(ms);
            ms.Flush();
            ms.Position = 0;
            return ms;
        }

        private static void CreateSheet<T>(XSSFWorkbook workbook, IList<T> entities, string headerColumns, string sheetName, int[] numbericColumns, int[] dateColumns, string[] ignoreColumns, int[] commaColumns)
        {
            string[] thNameArr = headerColumns.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            ISheet sheet = workbook.CreateSheet(sheetName);
            sheet.DefaultRowHeight = 30 * 20;
            IRow dataRow = sheet.CreateRow(0);

            //设置单元格的样式
            ICellStyle style = workbook.CreateCellStyle();
            style.VerticalAlignment = VerticalAlignment.Center; //垂直对齐居中
            style.WrapText = true; //设置换行

            //设置单元格的样式 numbericStyle.DataFormat = XSSFDataFormat .xlsx
            ICellStyle numbericStyle = workbook.CreateCellStyle();
            numbericStyle.VerticalAlignment = VerticalAlignment.Center; //垂直对齐居中
            numbericStyle.Alignment = HorizontalAlignment.Right; //数字居右

            ICellStyle dateStyle = workbook.CreateCellStyle();
            dateStyle.VerticalAlignment = VerticalAlignment.Center; //垂直对齐居中
            dateStyle.Alignment = HorizontalAlignment.Left; //数字居右
            dateStyle.DataFormat = workbook.CreateDataFormat().GetFormat("yyyy/MM/dd");

            for (int i = 0; i < thNameArr.Length; i++)
            {
                dataRow.CreateCell(i).SetCellValue(thNameArr[i].ToString());
                sheet.SetColumnWidth(i, 16 * 300);
            }

            //获取 实体类 类型对象
            Type t = typeof(T);
            //获取 实体类 所有的 公有属性
            List<PropertyInfo> proInfos = t.GetProperties(BindingFlags.Instance | BindingFlags.Public).ToList();
            
            for (int i = 0; i < entities.Count; i++)
            {
                dataRow = sheet.CreateRow(i + 1); //创建行
                dataRow.HeightInPoints = 20;
                int columnIndex = 0;
                foreach (var item in proInfos)
                {
                    if (ignoreColumns != null && ignoreColumns.Contains(item.Name)) continue;
                    ICell icell = dataRow.CreateCell(columnIndex);
                    object value = item.GetValue(entities[i], null);
                    string cell_value = value == null ? "" : (value.GetType().Name == "List`1" ? String.Join(",", (List<string>)value) : value.ToString());
                    
                    if (commaColumns != null && numbericColumns != null && numbericColumns.Contains(columnIndex) && !string.IsNullOrEmpty(cell_value))
                    {
                        icell.CellStyle = numbericStyle;
                        var tempValue = Convert.ToDecimal(cell_value);
                        icell.SetCellValue(string.Format("{0:N2}", tempValue));
                    }
                    else if (numbericColumns != null && numbericColumns.Contains(columnIndex) && !string.IsNullOrEmpty(cell_value))
                    {
                        icell.CellStyle = numbericStyle;
                        icell.SetCellValue(Convert.ToDouble(cell_value));
                    }
                    else if (dateColumns != null && dateColumns.Contains(columnIndex) && !string.IsNullOrEmpty(cell_value))
                    {
                        DateTime dateV;
                        DateTime.TryParse(cell_value, out dateV);
                        cell_value = dateV.ToString("yyyy/M/d");
                        icell.SetCellValue(cell_value);
                    }
                    else
                    {
                        icell.CellStyle = style;
                        icell.SetCellValue(cell_value);
                    }

                    columnIndex++;
                }
            }
        }

        public static MemoryStream RenderToExcel<T>(IList<T> entities, string headerColumns, int[] numbericColumns = null, int[] dateColums = null, string[] ignoreColumns = null, int[] commaColumns = null)
        {
            string[] thNameArr = headerColumns.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet();
            sheet.DefaultRowHeight = 30 * 20;
            IRow dataRow = sheet.CreateRow(0);

            //设置单元格的样式
            ICellStyle style = workbook.CreateCellStyle();
            style.VerticalAlignment = VerticalAlignment.Center; //垂直对齐居中
            style.WrapText = true; //设置换行

            //设置单元格的样式 numbericStyle.DataFormat = XSSFDataFormat .xlsx
            ICellStyle numbericStyle = workbook.CreateCellStyle();
            numbericStyle.VerticalAlignment = VerticalAlignment.Center; //垂直对齐居中
            numbericStyle.Alignment = HorizontalAlignment.Right; //数字居右

            ICellStyle dateStyle = workbook.CreateCellStyle();
            dateStyle.VerticalAlignment = VerticalAlignment.Center; //垂直对齐居中
            dateStyle.Alignment = HorizontalAlignment.Left; //数字居右
            dateStyle.DataFormat = workbook.CreateDataFormat().GetFormat("yyyy/MM/dd");
            for (int i = 0; i < thNameArr.Length; i++)
            {
                dataRow.CreateCell(i).SetCellValue(thNameArr[i].ToString());
                sheet.SetColumnWidth(i, 16 * 300);
            }

            //获取 实体类 类型对象
            Type t = typeof(T); // model.GetType();
                                //获取 实体类 所有的 公有属性
            List<PropertyInfo> proInfos = t.GetProperties(BindingFlags.Instance | BindingFlags.Public).ToList();
            for (int i = 0; i < entities.Count; i++)
            {
                dataRow = sheet.CreateRow(i + 1); //创建行
                dataRow.HeightInPoints = 20;
                int columnIndex = 0;
                foreach (var item in proInfos)
                {
                    if (ignoreColumns != null && ignoreColumns.Contains(item.Name)) continue;
                    ICell icell = dataRow.CreateCell(columnIndex);
                    object value = item.GetValue(entities[i], null); //object newValue = model.uName;
                    string cell_value = value == null ? "" : (value.GetType().Name == "List`1" ? String.Join(",", (List<string>)value) : value.ToString());
                    if (commaColumns != null && numbericColumns.Contains(columnIndex) && !string.IsNullOrEmpty(cell_value))
                    {
                        icell.CellStyle = numbericStyle;
                        var tempValue = Convert.ToDecimal(cell_value);
                        icell.SetCellValue(string.Format("{0:N2}", tempValue));
                    }
                    else if (numbericColumns != null && numbericColumns.Contains(columnIndex) && !string.IsNullOrEmpty(cell_value))
                    {
                        icell.CellStyle = numbericStyle;
                        icell.SetCellValue(Convert.ToDouble(cell_value));
                    }
                    else if (dateColums != null && dateColums.Contains(columnIndex) && !string.IsNullOrEmpty(cell_value))
                    {
                        DateTime dateV;
                        DateTime.TryParse(cell_value, out dateV);
                        cell_value = dateV.ToString("yyyy/M/d");
                        icell.SetCellValue(cell_value);
                    }
                    else
                    {
                        icell.CellStyle = style;
                        icell.SetCellValue(cell_value);
                    }

                    columnIndex++;
                }
            }

            var ms = new NpoiMemoryStream();
            ms.AllowClose = false;
            workbook.Write(ms);
            ms.Flush();
            ms.Position = 0;
            return ms;
        }
    }

    public class NpoiMemoryStream : MemoryStream
    {
        public NpoiMemoryStream()
        {
            AllowClose = true;
        }

        public bool AllowClose { get; set; }

        public override void Close()
        {
            if (AllowClose)
                base.Close();
        }
    }
}

