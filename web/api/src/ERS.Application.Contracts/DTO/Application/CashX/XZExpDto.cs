using System;

namespace ERS.DTO.Application.CashX
{
    public class XZExpDto
    {
        /// <summary>
        /// Id
        /// </summary>
        /// <value></value>
        public Guid Id { get; set; }
        /// <summary>
        /// 費用名稱
        /// </summary> <summary>
        public string senarioname { get; set; }
        /// <summary>
        /// 關鍵字
        /// </summary>
        public string keyword { get; set; }
        /// <summary>
        /// 費用代碼
        /// </summary>
        /// <value></value>
        public string expensecode { get; set; }
        /// <summary>
        /// 會計科目
        /// </summary>
        /// <value></value>
        public string accountcode { get; set; }
        /// <summary>
        /// 核決權限代碼
        /// </summary>
        /// <value></value>
        public string auditlevelcode { get; set; }
        /// <summary>
        /// 摘要提示
        /// </summary>
        /// <value></value>
        public string descriptionnotice { get; set; }
        /// <summary>
        /// 上傳附件提示
        /// </summary>
        /// <value></value>
        public string attachmentnotice { get; set; }
        /// <summary>
        /// 附件名稱
        /// </summary> <summary>
        public string attachmentname { get; set; }
        /// <summary>
        /// 是否需繳交紙本附件
        /// </summary>
        /// <value></value>
        public bool requirespaperattachment { get; set; }
        /// <summary>
        /// 是否需附上發票憑證
        /// </summary>
        /// <value></value>
        public bool requiresinvoice { get; set; }
        /// <summary>
        /// 是否可抵扣稅金
        /// </summary>
        /// <value></value>
        public bool isvatdeductable { get; set; }
        /// <summary>
        /// 是否可跳過會計簽核
        /// </summary>
        /// <value></value>
        public bool canbypassfinanceapproval { get; set; }
        /// <summary>
        /// 是否需上傳附件
        /// </summary>
        /// <value></value>
        public bool requiresattachment { get; set; }
        /// <summary>
        /// 報銷模塊
        /// </summary>
        /// <value></value>
        public int extraformcode { get; set; } = 0;
        /// <summary>
        /// 指派
        /// </summary>
        /// <value></value>
        public string assignment { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <value></value>
        public string costcenter { get; set; }
        /// <summary>
        /// 項目代碼
        /// </summary>
        /// <value></value>
        public string projectcode { get; set; }
        /// <summary>
        /// 分類 reimbursement/ advance/ payroll/ mass
        /// </summary>
        /// <value></value>
        public string category { get; set; }
        /// <summary>
        /// 计算方式：（1：今天-预支付款日期，2：今天-预期冲账日期）
        /// </summary>
        /// <value></value>
        public int calmethod { get; set; }
        /// <summary>
        /// 部门逾期天数
        /// </summary>
        /// <value></value>
        public int departday { get; set; }
        /// <summary>
        /// 处级逾期天数
        /// </summary>
        /// <value></value>
        public int sectionday { get; set; }
        /// <summary>
        /// 预支冲账日期是否卡关（Y/N）預支沖帳日期是否需限制於一個月內
        /// </summary>
        /// <value></value>
        public string datelevel { get; set; }
        /// <summary>
        /// 被授权人
        /// </summary>
        /// <value></value>
        public string authorized { get; set; }
        /// <summary>
        /// 授权人
        /// </summary>
        /// <value></value>
        public string authorizer { get; set; }
        /// <summary>
        /// 授权结束日期
        /// </summary>
        /// <value></value>
        public DateTime? edate { get; set; }
        /// <summary>
        /// 授权开始日期
        /// </summary>
        /// <value></value>
        public DateTime? sdate { get; set; }
    }
}