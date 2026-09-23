using System;

/**************************************************************************
 * Author: Andy YA Chung
 * Date: 2025-05-21
 * Name: 報銷情景選項 DTO
 * Description:
 **************************************************************************/

namespace ERS.DTO.BDExpenseSenario
{
    /// <summary>
    /// 報銷情景選項 DTO
    /// </summary>
    public class BDSenarioOptionDto
    {
        public Guid Id { get; set; }
        /// <summary>
        /// 公司別
        /// </summary>
        public string companycategory { get; set; }
        /// <summary>
        /// 報銷情景名稱
        /// </summary>
        public string senarioname { get; set; }
        /// <summary>
        /// 關鍵字
        /// </summary>
        public string keyword { get; set; }
        /// <summary>
        /// 費用類別代碼
        /// </summary>
        public string expensecode { get; set; }
        /// <summary>
        /// 提醒文字長
        /// </summary>
        public string descriptionnotice { get; set; }
        /// <summary>
        /// 提醒文字短
        /// </summary>
        public string attachmentnotice { get; set; }
        /// <summary>
        /// 附件旁文字
        /// </summary>
        public string attachmentname { get; set; }
        /// <summary>
        /// 報銷成本中心
        /// </summary>
        public string costcenter { get; set; }
        
        public string category { get; set; }
        /// <summary>
        /// 情境類別(客製化欄位顯示用途)
        /// </summary>
        public string extraformcode { get; set; }
        /// <summary>
        /// 是否上傳附件
        /// </summary>
        public bool requiresattachment { get; set; }

        /// <summary>
        /// 是否上傳紙本
        /// </summary>
        public bool requirespaperattachment { get; set; }

        /// <summary>
        /// 是否需要上傳發票
        /// </summary>
        public bool requiresinvoice { get; set; }
        /// <summary>
        /// 會計科目
        /// </summary>
        public string accountcode { get; set; }
        /// <summary>
        /// 是否為VAT
        /// </summary>
        public bool isvat { get; set; }
        /// <summary>
        /// 是否可抵扣稅金（TW 時用於計算不含稅/稅額）
        /// </summary>
        public bool isvatdeductable { get; set; }
        public string? invtypecode { get; set; }
        /// <summary>
        /// 预支金要用
        /// </summary>
        public string? datelevel { get; set; }

    }
}
