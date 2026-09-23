using System;
using System.Collections.Generic;

namespace ERS.DTO.MobileSign
{
    /// <summary>
    /// Minio 連線測試結果（API 回傳或 Job 統計）
    /// </summary>
    public class MinioConnectionTestResultDto
    {
        /// <summary>待測試 rno 總數（PendingApproval 取出的不重複單號數）</summary>
        public int TotalRnoCount { get; set; }

        /// <summary>實際執行 GetObjectAsync 的筆數（有 path 的）</summary>
        public int TestedWithPathCount { get; set; }

        /// <summary>連線成功筆數</summary>
        public int SuccessCount { get; set; }

        /// <summary>連線失敗筆數</summary>
        public int FailCount { get; set; }

        /// <summary>略過筆數（無表單/無 cuser/無 path）</summary>
        public int SkippedCount { get; set; }

        /// <summary>總耗時（秒）</summary>
        public double TotalElapsedSeconds { get; set; }

        /// <summary>失敗明細（僅有錯誤時有內容）</summary>
        public List<MinioConnectionTestErrorItemDto> Errors { get; set; } = new List<MinioConnectionTestErrorItemDto>();
    }

    /// <summary>
    /// 單筆 Minio 連線測試錯誤明細
    /// </summary>
    public class MinioConnectionTestErrorItemDto
    {
        public string Rno { get; set; }
        public string Path { get; set; }
        public string Area { get; set; }
        public string ExceptionType { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public double? ElapsedSeconds { get; set; }
    }
}
