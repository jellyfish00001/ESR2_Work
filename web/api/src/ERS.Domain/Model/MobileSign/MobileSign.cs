using System;
using System.Collections.Generic;
using System.IO;
namespace ERS.Model.MobileSign
{
    public class MobileSignFile
    {
        public string fileName { get; set; }
        public string fileSize { get; set; }
    }
    public class SignFile
    {
        public string fileName { get; set; }
        public string filestring { get; set; }
        public string fileSize { get; set; }
    }
    public class MobileSignFileRequset
    {
        public string messageID { get; set; }
        public string File { get; set; }
    }
    public class MobileSignFileRespose
    {
        public MobileSignFileResposeData data { get; set; }
        public int rtnCode { get; set; }
        public string rtnMsg { get; set; }
    }
    public class MobileSignFileResposeData
    {
        public string fileId { get; set; }
        public string messageId { get; set; }
        public string fileName { get; set; }
    }
    public class MobileSignFileForm
    {
        public FileInfo File { get; set; }
        public string MessageId { get; set; }
    }
    public class MobileSendReturn
    {
        public string data { get; set; }
        public int rtnCode { get; set; }
        public string rtnMsg { get; set; }
    }
    public class MobileCancelFormRequset
    {
        public string serviceID { get; set; }
        public string messageID { get; set; }
    }
    public class MobileReconciliationRequset
    {
        public string serviceId { get; set; }
        public string authCode { get; set; }
        public string startMessageId { get; set; }
        public string endMessageId { get; set; }
    }
    public class MobileReconciliationRespose
    {
        public int rtnCode { get; set; }
        public string rtnMsg { get; set; }
        public MobileReconciliationData data { get; set; }
    }
    public class MobileReconciliationData
    {
        public DateTimeOffset queryDate { get; set; }
        public int total { get; set; }
        public List<string> fields { get; set; }
        public List<List<object>> dataRows { get; set; }

        public List<MobileReconciliationRow> BuildRows()
        {
            var result = new List<MobileReconciliationRow>();
            if (fields == null || fields.Count == 0 || dataRows == null || dataRows.Count == 0)
            {
                return result;
            }

            var indexMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < fields.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(fields[i]) && !indexMap.ContainsKey(fields[i]))
                {
                    indexMap.Add(fields[i], i);
                }
            }

            foreach (var row in dataRows)
            {
                if (row == null)
                {
                    continue;
                }

                result.Add(new MobileReconciliationRow
                {
                    messageid = GetValue(row, indexMap, "messageid"),
                    formid = GetValue(row, indexMap, "formid"),
                    userid = GetValue(row, indexMap, "userid"),
                    status = GetValue(row, indexMap, "status"),
                    result = GetValue(row, indexMap, "result"),
                });
            }

            return result;
        }

        private static string GetValue(List<object> row, Dictionary<string, int> indexMap, string fieldName)
        {
            if (!indexMap.TryGetValue(fieldName, out int idx))
            {
                return null;
            }

            if (idx < 0 || idx >= row.Count)
            {
                return null;
            }

            return row[idx]?.ToString();
        }
    }
    public class MobileReconciliationRow
    {
        public string messageid { get; set; }
        public string formid { get; set; }
        public string userid { get; set; }
        public string status { get; set; }
        public string result { get; set; }
    }
    public class MobileCancelFormRespose
    {
        public int rtnCode { get; set; }
        public string rtnMsg { get; set; }
    }
    public class MobileAttInfoRequest
    {
        public string serviceID { get; set; }
        public string authCode { get; set; }
        public string formID { get; set; }
    }
    public class MobileAttInfoRespose
    {
        public List<MobileFile> data { get; set; }
        public string rtnMsg { get; set; }
        public int rtnCode { get; set; }
    }
    public class MobileFile
    {
        public string fileId { get; set; }
        public string fileName { get; set; }
        public string fileSize { get; set; }
        public string procCode { get; set; }
        public string convertFileName { get; set; }
        public object[] details { get; set; }
    }
}
