using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("vcf_code")]
    public class VCFCode : BaseEntity
    {
        [StringLength(50)]
        [Comment("RFC整合時間戳記")]
        [Column("timestamp")]
        public string? Timestamp { get; set; }

        [StringLength(10)]
        [Comment("操作模式")]
        [Column("operation_mode")]
        public string? OperationMode { get; set; }

        [StringLength(10)]
        [Comment("客戶端")]
        [Column("client")]
        public string? Client { get; set; }

        [StringLength(20)]
        [Comment("供應商或債權人帳戶號碼")]
        [Column("account_number")]
        public string? AccountNumber { get; set; }

        [StringLength(20)]
        [Comment("第一電話號碼")]
        [Column("telephone_number")]
        public string? TelephoneNumber { get; set; }

        [Comment("通訊連結備註")]
        [Column("remark")]
        public string? Remark { get; set; }

        [StringLength(30)]
        [Comment("傳真號碼")]
        [Column("fax_number")]
        public string? FaxNumber { get; set; }

        [StringLength(20)]
        [Comment("增值稅登記號碼")]
        [Column("vat_number")]
        public string? VatNumber { get; set; }

        [StringLength(10)]
        [Comment("供應商帳戶組")]
        [Column("account_group")]
        public string? AccountGroup { get; set; }

        [StringLength(1)]
        [Comment("主記錄中央刪除標誌")]
        [Column("central_deletion_flag")]
        public string? CentralDeletionFlag { get; set; }

        [StringLength(3)]
        [Comment("國家代碼")]
        [Column("country_key")]
        public string? CountryKey { get; set; }

        [StringLength(50)]
        [Comment("城市")]
        [Column("city")]
        public string? City { get; set; }

        [StringLength(50)]
        [Comment("名稱1")]
        [Column("name1")]
        public string? Name1 { get; set; }

        [StringLength(50)]
        [Comment("名稱2")]
        [Column("name2")]
        public string? Name2 { get; set; }

        [StringLength(50)]
        [Comment("名稱3")]
        [Column("name3")]
        public string? Name3 { get; set; }

        [StringLength(50)]
        [Comment("名稱4")]
        [Column("name4")]
        public string? Name4 { get; set; }

        [StringLength(10)]
        [Comment("郵遞區號")]
        [Column("postal_code")]
        public string? PostalCode { get; set; }

        [StringLength(10)]
        [Comment("門牌號碼")]
        [Column("house_number")]
        public string? HouseNumber { get; set; }

        [StringLength(60)]
        [Comment("街道1")]
        [Column("street1")]
        public string? Street1 { get; set; }

        [StringLength(60)]
        [Comment("街道2")]
        [Column("street2")]
        public string? Street2 { get; set; }

        [StringLength(60)]
        [Comment("街道3")]
        [Column("street3")]
        public string? Street3 { get; set; }

        [StringLength(60)]
        [Comment("街道4")]
        [Column("street4")]
        public string? Street4 { get; set; }

        [StringLength(10)]
        [Comment("記錄創建日期")]
        [Column("create_date")]
        public string? CreateDate { get; set; }

        [StringLength(50)]
        [Comment("創建者名稱")]
        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [StringLength(20)]
        [Comment("客戶號碼")]
        [Column("customer_number")]
        public string? CustomerNumber { get; set; }

        [StringLength(1)]
        [Comment("中央過帳限制")]
        [Column("central_posting_block")]
        public string? CentralPostingBlock { get; set; }

        [StringLength(1)]
        [Comment("中央採購限制")]
        [Column("central_purchasing_block")]
        public string? CentralPurchasingBlock { get; set; }

        [StringLength(10)]
        [Comment("確認變更日期")]
        [Column("confirmed_changes_date")]
        public string? ConfirmedChangesDate { get; set; }

        [StringLength(8)]
        [Comment("最後變更確認時間")]
        [Column("confirmed_changes_time")]
        public string? ConfirmedChangesTime { get; set; }

        [StringLength(1)]
        [Comment("主記錄中央刪除限制")]
        [Column("central_deletion_block")]
        public string? CentralDeletionBlock { get; set; }

        [StringLength(20)]
        [Comment("搜尋詞1")]
        [Column("search_term1")]
        public string? SearchTerm1 { get; set; }

        [StringLength(20)]
        [Comment("搜尋詞2")]
        [Column("search_term2")]
        public string? SearchTerm2 { get; set; }

        [StringLength(10)]
        [Comment("交易夥伴公司ID")]
        [Column("company_id")]
        public string? CompanyId { get; set; }

        [StringLength(255)]
        [Comment("電子郵件地址")]
        [Column("email_address")]
        public string? EmailAddress { get; set; }
    }
}
