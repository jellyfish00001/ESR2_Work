using System.Collections.Generic;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.MobileSign;
using ERS.Entities;
using Volo.Abp.Domain.Services;
namespace ERS.IDomainServices
{
    public interface IMobileSignSyncDomainService : IDomainService
    {
        /// <summary>
        /// MCP移动签到数据同步
        /// </summary>
        /// <returns></returns> <summary>
        Task MobileSignDataSync();
        /// <summary>
        /// MCP產生xml測試
        /// </summary>
        /// <returns></returns> <summary>
        Task<string> MCPTest(string rno);
        /// <summary>
        /// 依指定拋送紀錄批量抽單
        /// </summary>
        /// <param name="matchedLogs">未抽回之 SendMobileLog 清單</param>
        Task<Result<string>> RecalllFormAll(IList<SendMobileLog> matchedLogs);
        Task<Result<string>> RecalllForm(string rno);
        Task<Result<string>> RecalllFormAll();

        /// <summary>
        /// Minio 連線測試：查詢 PendingApproval 單據，依 cdate 排序取最新資料，逐筆嘗試 Minio 連線。可經由 API 或 Job 呼叫。
        /// </summary>
        /// <returns>測試結果摘要與錯誤明細</returns>
        Task<MinioConnectionTestResultDto> MinioConnectionTestJob();
        /// <summary>
        /// MCP 對賬
        /// </summary>
        Task MobileReconciliation();

        Task<Result<string>> RecalllFormByMessageIds(List<string> messageIds);

        Task<Result<string>> SendMobileSignXMLData(string rno);
        Task<string> GetTokenAsync();
    }
}

