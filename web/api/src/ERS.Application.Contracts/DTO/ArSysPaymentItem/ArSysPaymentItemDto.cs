using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ERS.DTO;

namespace ERS.DTO.ArSysPaymentItem
{
    /// <summary>
    /// 繳款事項 Dto
    /// </summary>
    public class ArSysPaymentItemDto
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 公司
        /// </summary>
        public string company { get; set; }

        /// <summary>
        /// 繳款類別代碼
        /// </summary>
        public string payment_type_code { get; set; }

        /// <summary>
        /// 依語系帶出的繳款類別名稱
        /// </summary>
        public string payment_type_name { get; set; }

        /// <summary>
        /// 繳款事項（query 條件可空；新增／編輯必填由 Domain 檢核）
        /// </summary>
        [StringLength(100)]
        public string payment_subject { get; set; }

        /// <summary>
        /// 維護事項客製模組：繳款事項在繳款單套用哪種額外的輸入項
        /// </summary>
        public string payment_subject_module { get; set; }

        /// <summary>
        /// 列表顯示：模組名稱
        /// </summary>
        public string payment_subject_module_text { get; set; }

        /// <summary>
        /// 加簽步驟（ar_sys_payment_approval_step，payment_subject_id 對應繳款事項 Id）
        /// </summary>
        public List<AssignStep> assignSteps { get; set; }

        /// <summary>
        /// 查詢用公司別清單
        /// </summary>
        public List<string> companyList { get; set; }

        /// <summary>
        /// 編輯時是否清除 SOP
        /// </summary>
        public bool clear_sop { get; set; }

        /// <summary>
        /// 客戶代碼
        /// </summary>
        public string customer_code { get; set; }

        /// <summary>
        /// 客戶名稱（下拉顯示）
        /// </summary>
        public string customer_name { get; set; }

        /// <summary>
        /// 發票品名
        /// </summary>
        [StringLength(256)]
        public string invoice_name { get; set; }

        /// <summary>
        /// 會計科目
        /// </summary>
        public string gl_account { get; set; }

        /// <summary>
        /// 稅金科目
        /// </summary>
        public string tax_gl_account { get; set; }

        /// <summary>
        /// 稅率
        /// </summary>
        public decimal? tax_rate { get; set; }

        /// <summary>
        /// 稅碼
        /// </summary>
        public string tax_code { get; set; }

        /// <summary>
        /// 任務
        /// </summary>
        public string assignment { get; set; }

        /// <summary>
        /// 財務1工號
        /// </summary>
        public string finance1_pic { get; set; }

        /// <summary>
        /// 財務1姓名（列表／編輯顯示，與 finance1_pic 工號順序對應，分號分隔）
        /// </summary>
        public string finance1_pic_name { get; set; }

        /// <summary>
        /// 財務2工號
        /// </summary>
        public string finance2_pic { get; set; }

        /// <summary>
        /// 財務2姓名（列表／編輯顯示，與 finance2_pic 工號順序對應，分號分隔）
        /// </summary>
        public string finance2_pic_name { get; set; }

        /// <summary>
        /// 承辦人工號
        /// </summary>
        public string person_in_charge { get; set; }

        /// <summary>
        /// 承辦人姓名（列表／編輯顯示，與 person_in_charge 工號順序對應，分號分隔）
        /// </summary>
        public string person_in_charge_name { get; set; }

        /// <summary>
        /// 備註（填單提示）
        /// </summary>
        public string comments { get; set; }

        /// <summary>
        /// 是否生效
        /// </summary>
        public string isenable { get; set; }

        /// <summary>
        /// 成本中心
        /// </summary>
        public string cost_center { get; set; }

        /// <summary>
        /// 利潤中心
        /// </summary>
        public string profit_center { get; set; }

        /// <summary>
        /// 成本中心名稱（下拉顯示）
        /// </summary>
        public string cost_center_name { get; set; }

        /// <summary>
        /// 利潤中心名稱（下拉顯示）
        /// </summary>
        public string profit_center_name { get; set; }

        /// <summary>
        /// SOP檔案 MinIO 存放路徑
        /// </summary>
        public string sop_path { get; set; }

        /// <summary>
        /// SOP檔案原始名稱
        /// </summary>
        public string sop_filename { get; set; }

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
