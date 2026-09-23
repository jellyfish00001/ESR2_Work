using System;
namespace ERS.DTO.ApprovalProxy
{
    /// <summary>
    /// 查詢結果Dto
    /// </summary>
    public class ProxyDto
    {
        /// <summary>
        /// id
        /// </summary>
        /// <value></value>
        public Guid Id { get; set; }

        /// <summary>
        /// 系統
        /// </summary>
        /// <value></value>
        public string system { get; set; }

        /// <summary>
        /// 被代理人工號
        /// </summary>
        /// <value></value>
        public string requesid { get; set; }

        /// <summary>
        /// 被代理人姓名
        /// </summary>
        /// <value></value>
        public string requesName { get; set; }

        /// <summary>
        /// 代理人
        /// </summary>
        /// <value></value>
        public string proxyid { get; set; }

        /// <summary>
        /// 代理人姓名
        /// </summary>
        /// <value></value>
        public string proxyName { get; set; }

        /// <summary>
        /// 代理開始日
        /// </summary>
        /// <value></value>
        public DateTime? sdate { get; set; }

        /// <summary>
        /// 代理結束日
        /// </summary>
        /// <value></value>
        public DateTime? edate { get; set; }

        /// <summary>
        /// 代理狀態
        /// </summary>
        /// <value></value>
        public bool isproxy { get; set; }
    }
}