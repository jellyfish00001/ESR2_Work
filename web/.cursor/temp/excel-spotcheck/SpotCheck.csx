using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

var sharedAsm = Assembly.LoadFrom(args[0]);
var npoiHelperType = sharedAsm.GetType("ERS.NPOIHelper");
var createExcelBytes = npoiHelperType.GetMethod("CreateExcelBytes", new[] { typeof(IList<string>), typeof(IList<object[]>), typeof(string) });
var headers = new List<string> { "#", "AccountCode", "AccountName", "Company" };
var rows = new List<object[]> {
  new object[] { 0, "1000", "Cash", "WZS" },
  new object[] { 1, "2000", "AP", "WZS" }
};
var bytes = (byte[])createExcelBytes.Invoke(null, new object[] { headers, rows, "sheet" });
var outPath = args[1];
File.WriteAllBytes(outPath, bytes);
using var ms = new MemoryStream(bytes);
IWorkbook wb = new XSSFWorkbook(ms);
var sheet = wb.GetSheetAt(0);
var h0 = sheet.GetRow(0).GetCell(1).ToString();
var r0 = sheet.GetRow(1).GetCell(1).ToString();
var r1 = sheet.GetRow(2).GetCell(2).ToString();
var last = sheet.LastRowNum;
Console.WriteLine($"OK headers={h0} row0code={r0} row1name={r1} lastRow={last} bytes={bytes.Length}");
if (h0 != "AccountCode" || r0 != "1000" || r1 != "AP" || last != 2) {
  Environment.ExitCode = 2;
  Console.WriteLine("FAIL content mismatch");
}
