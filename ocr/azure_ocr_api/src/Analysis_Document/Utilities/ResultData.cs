namespace Analysis_Document.Utilities
{
    public class ResultData
    {
        public int code { get; set; }
        public string status { get; set; }
        public string message { get; set; }
        public object body { get; set; }
        public long timestamp { get; set; }

        public static ResultData Success(object data)
        {
            var resultData = new ResultData
            {
                code = ReturnCode.RC100.Code?? 0,
                status = ReturnCode.RC100.Status ?? "Unknown",
                message = ReturnCode.RC100.Message?? "Unknown",
                body = data ?? new List<object>(),
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return resultData;
        }

        public static ResultData Success(object data, string message)
        {
            var resultData = new ResultData
            {
                code = ReturnCode.RC100.Code?? 0,
                status = ReturnCode.RC100.Status?? "Unknown",
                message = message,
                body = data ?? new List<object>(),
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return resultData;
        }

        public static ResultData Success(object data1,object data2, string message)
        {
            var resultData = new ResultData
            {
                code = ReturnCode.RC100.Code?? 0,
                status = ReturnCode.RC100.Status?? "Unknown",
                message = message,
                body = new List<object> { data1, data2 },
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return resultData;
        }

         public static ResultData Success(object data1,object data2,object data3, string message)
        {
            var resultData = new ResultData
            {
                code = ReturnCode.RC100.Code?? 0,
                status = ReturnCode.RC100.Status?? "Unknown",
                message = message,
                body = new List<object> { data1, data2, data3 },
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return resultData;
        }
         public static ResultData Success(object data1,object data2,object data3,object data4, string message)
        {
            var resultData = new ResultData
            {
                code = ReturnCode.RC100.Code?? 0,
                status = ReturnCode.RC100.Status?? "Unknown",
                message = message,
                body = new List<object> { data1, data2, data3, data4 },
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return resultData;
        }

        public static ResultData Fail(int code, string message)
        {
            var resultData = new ResultData
            {
                code = code,
                message = message,
                status = "NG",
                body = new List<object>(),
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return resultData;
        }

        public static ResultData Fail(ReturnCode returnCode)
        {
            var resultData = new ResultData
            {
                code = returnCode.code,
                message = returnCode.message,
                status = returnCode.status,
                body = new List<object>(),
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            return resultData;
        }
    }
}
