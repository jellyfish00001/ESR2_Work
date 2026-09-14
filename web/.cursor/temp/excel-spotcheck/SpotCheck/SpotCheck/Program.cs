using System;
using System.IO;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

var path = args[0];
using var fs = File.OpenRead(path);
IWorkbook wb = new XSSFWorkbook(fs);
var sheet = wb.GetSheetAt(0);
var header = sheet.GetRow(0);
int cols = header.LastCellNum;
var headers = new System.Text.StringBuilder();
for (int i = 0; i < Math.Min(cols, 8); i++) headers.Append(header.GetCell(i)?.ToString()).Append("|");
var r1 = sheet.GetRow(1);
Console.WriteLine($"OK sheet={sheet.SheetName} rows={sheet.LastRowNum} cols={cols} headers={headers} r1c0={r1?.GetCell(0)} r1c1={r1?.GetCell(1)} r1c2={r1?.GetCell(2)} size={new FileInfo(path).Length}");
