using System;
using System.Collections.Generic;
using System.IO;
using ERS;
using ERS.DTO.CashCarryDetail;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

var details = new List<CashCarryDetailDto> {
  new CashCarryDetailDto {
    seq = 1,
    docdate = new DateTime(2026,1,15),
    postdate = new DateTime(2026,1,16),
    companysap = "WZS",
    basecurr = "TWD",
    rate = 1m,
    actamt1 = 100m,
    actamt2 = 100m,
    taxamt1 = 0m,
    taxamt2 = 0m,
    wtaxamt1 = 0m,
    wtaxamt2 = 0m,
    baslindate = new DateTime(2026,1,15),
    sapmessage = "E001 test"
  }
};
var bytesNoMsg = SapErrorExcelHelper.CreateSapErrorDetailsExcel(details, false);
var bytesMsg = SapErrorExcelHelper.CreateSapErrorDetailsExcel(details, true);
File.WriteAllBytes(args[0], bytesMsg);
using var ms = new MemoryStream(bytesMsg);
IWorkbook wb = new XSSFWorkbook(ms);
var sheet = wb.GetSheetAt(0);
var lastHeader = sheet.GetRow(0).GetCell(41)?.ToString();
var seq = sheet.GetRow(1).GetCell(0).NumericCellValue;
var doc = sheet.GetRow(1).GetCell(1).ToString();
var msg = sheet.GetRow(1).GetCell(41)?.ToString();
var colCountNoMsg = 0;
using (var ms2 = new MemoryStream(bytesNoMsg)) {
  var wb2 = new XSSFWorkbook(ms2);
  colCountNoMsg = wb2.GetSheetAt(0).GetRow(0).LastCellNum;
}
Console.WriteLine($"OK sheet={sheet.SheetName} lastHeader={lastHeader} seq={seq} doc={doc} msg={msg} noMsgCols={colCountNoMsg} msgCols={sheet.GetRow(0).LastCellNum}");
if (sheet.SheetName != "SAP Error Details" || lastHeader != "SAP Error Message" || seq != 1 || doc != "20260115" || msg != "E001 test" || colCountNoMsg != 41)
{
  Console.WriteLine("FAIL");
  return 2;
}
return 0;
