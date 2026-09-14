using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/**************************************************************************
 * Author: Andy YA Chung
 * Date: 2025-05-15
 * Name: 發票類型 Entity
 * Description:
 **************************************************************************/

namespace ERS.Entities
{
    [Table("bd_invoice_type")]
    public class BDInvoiceType : BaseEntity
    {
        [Required]
        [StringLength(10)]
        [Column("inv_type_code")]
        [Comment("发票類型代码")]
        public string InvTypeCode { get; set; }

        [Required]
        [StringLength(100)]
        [Column("inv_type")]
        [Comment("发票类型名稱")]
        public string InvType { get; set; }

        /// <summary>
        /// 目前此欄位只有TW在使用：
        /// 電子發票：是指發票上有稅局的發票號碼，并不是系統產生的發票流水號碼
        ///           如果是電子發票：報銷情景 是否繳交紙本Y就判斷單據發票是否是電子發票，是不需要發郵件，不是就要發提醒繳交紙本郵件
        /// </summary>
        [Required]
        [StringLength(100)]
        [Column("rail_inv_type")]
        [Comment("發票字軌类型名稱")]
        public string RailInvType { get; set; }

        [Required]
        [Column("need_check_rail")]
        [Comment("是否需要檢核發票字軌")]
        public bool NeedCheckRail { get; set; } = false;

        [StringLength(30)]
        [Column("seller_tax_id")]
        [Comment("賣方統編/稅號")]
        public string SellerTaxId { get; set; }

        [Required]
        [StringLength(5)]
        [Column("area")]
        [Comment("区域")]
        public string Area { get; set; }

        [Required]
        [StringLength(3)]
        [Column("category")]
        [Comment("分类")]
        public string Category { get; set; }

        [StringLength(10)]
        [Column("tax_code")]
        [Comment("SAP稅別")]
        public string TaxCode { get; set; }

        [Required]
        [Column("need_exist_pool")]
        [Comment("發票是否需要存在于發票池")]
        public bool NeedExistPool { get; set; } = false;
    }
}