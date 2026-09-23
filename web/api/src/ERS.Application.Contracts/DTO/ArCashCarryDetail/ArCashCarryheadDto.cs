using System;

namespace ERS.DTO.ArCashCarryDetail
{
    /// <summary>
    /// 繳款入賬主檔 Dto
    /// </summary>
    public class ArCashCarryheadDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 入賬編號
        /// </summary>
        public string CarryNo { get; set; }

        /// <summary>
        /// 入賬日期
        /// </summary>
        public DateTime? PostDate { get; set; }

        /// <summary>
        /// 會計人員
        /// </summary>
        public string Acctant { get; set; }

        /// <summary>
        /// 公司代碼
        /// </summary>
        public string CompanyCode { get; set; }

        /// <summary>
        /// 銀行
        /// </summary>
        public string Bank { get; set; }

        /// <summary>
        /// 狀態 A=有效 / I=無效
        /// </summary>
        public string Stat { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 基準幣別
        /// </summary>
        public string BaseCurr { get; set; }

        /// <summary>
        /// SAP公司代碼
        /// </summary>
        public string CompanySap { get; set; }

        /// <summary>
        /// 憑證日期
        /// </summary>
        public DateTime? DocDate { get; set; }

        /// <summary>
        /// 憑證類型
        /// </summary>
        public string Doctyp { get; set; }

        /// <summary>
        /// 匯率
        /// </summary>
        public decimal? Rate { get; set; }

        /// <summary>
        /// 參考號
        /// </summary>
        public string Reference { get; set; }

        /// <summary>
        /// 關聯繳款單號
        /// </summary>
        public string Rno { get; set; }

        /// <summary>
        /// 憑證編號
        /// </summary>
        public string DocNo { get; set; }

        /// <summary>
        /// 過賬狀態
        /// </summary>
        public string PostStatus { get; set; }

        /// <summary>
        /// 序號
        /// </summary>
        public int Seq { get; set; }

        /// <summary>
        /// SAP消息ID
        /// </summary>
        public string Zmesgid { get; set; }

        /// <summary>
        /// 沖銷憑證號
        /// </summary>
        public string ReverseDocNo { get; set; }

        /// <summary>
        /// 系統編號
        /// </summary>
        public string SysNo { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime? cdate { get; set; }

        /// <summary>
        /// 建立人
        /// </summary>
        public string cuser { get; set; }

        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime? mdate { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string muser { get; set; }
    }
}
