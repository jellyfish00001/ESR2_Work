using System;
using System.ComponentModel.DataAnnotations;

namespace ERS.DTO.ArPayment
{
    /// <summary>
    /// 繳款單明細 Dto
    /// </summary>
    public class ArPaymentDetailDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 繳款單號
        /// </summary>
        public string rno { get; set; }

        /// <summary>
        /// 明細行號
        /// </summary>
        public string line_no { get; set; }

        /// <summary>
        /// 項目說明
        /// </summary>
        public string item_desc { get; set; }

        /// <summary>
        /// 收款部門
        /// </summary>
        public string payee_dept { get; set; }

        /// <summary>
        /// 對帳單id，對齊銀行對帳單 Table 的 Id
        /// </summary>
        public Guid? stmt_id { get; set; }

        /// <summary>
        /// 繳款金額
        /// </summary>
        public decimal? amount { get; set; }

        /// <summary>
        /// 稅額
        /// </summary>
        public decimal? tax_amount { get; set; }

        /// <summary>
        /// 繳款人/廠商名稱
        /// </summary>
        public string payer_name { get; set; }

        /// <summary>
        /// 預支金經辦人
        /// </summary>
        public string advance_agent { get; set; }

        /// <summary>
        /// 預支事項
        /// </summary>
        public string advance_item { get; set; }

        /// <summary>
        /// 預支單號
        /// </summary>
        public string advance_rno { get; set; }

        /// <summary>
        /// 社保辦理人
        /// </summary>
        public string social_agent { get; set; }

        /// <summary>
        /// 社保辦理人部門
        /// </summary>
        public string social_agent_dept { get; set; }

        /// <summary>
        /// 廠商名稱
        /// </summary>
        public string vendor_name { get; set; }

        /// <summary>
        /// 理賠人
        /// </summary>
        public string claim_person { get; set; }

        /// <summary>
        /// 理賠人部門
        /// </summary>
        public string claim_person_dept { get; set; }

        /// <summary>
        /// 培訓費掛賬部門
        /// </summary>
        public string training_dept { get; set; }

        /// <summary>
        /// 料號
        /// </summary>
        public string material_no { get; set; }

        /// <summary>
        /// 報廢單號
        /// </summary>
        public string scrap_rno { get; set; }

        /// <summary>
        /// 政府單位
        /// </summary>
        public string gov_unit { get; set; }

        /// <summary>
        /// 補助事項
        /// </summary>
        public string subsidy_item { get; set; }

        /// <summary>
        /// 訂單編號
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 產品名稱
        /// </summary>
        public string product_name { get; set; }

        /// <summary>
        /// 薪資歸屬年月
        /// </summary>
        [StringLength(6)]
        public string payroll_month { get; set; }

        /// <summary>
        /// 開立收據
        /// </summary>
        public string issue_receipt { get; set; }

        /// <summary>
        /// 繳款日期
        /// </summary>
        public DateTime? payment_date { get; set; }

        /// <summary>
        /// 繳款狀態（Unpaid／Even／Overpaid／Shortfall）
        /// </summary>
        public string check_status { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 銀行名稱
        /// </summary>
        public string bank_name { get; set; }

        /// <summary>
        /// 虛擬帳號/收款帳號
        /// </summary>
        public string bank_account { get; set; }

        /// <summary>
        /// 專案代碼
        /// </summary>
        public string project_code { get; set; }

        /// <summary>
        /// 備註說明
        /// </summary>
        public string description { get; set; }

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

        /// <summary>
        /// 實際繳款金額
        /// </summary>
        public string actual_amount { get; set; }
    }
}
