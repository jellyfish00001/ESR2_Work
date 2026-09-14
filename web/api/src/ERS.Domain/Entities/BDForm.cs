using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("bd_form")]
    public class BDForm : BaseEntity
    {
        [Required]
        [StringLength(20)]
        [Column("form_code")]
        [Comment("单据Code")]
        public string FormCode { get; set; }

        [Required]
        [StringLength(30)]
        [Column("form_name")]
        [Comment("單據名稱 (TW)")]
        public string FormName { get; set; }

        [StringLength(30)]
        [Column("form_name_zhcn")]
        [Comment("單據名稱 (CN)")]
        public string FormNameCN { get; set; }

        [StringLength(200)]
        [Column("form_name_en")]
        [Comment("單據名稱 (EN)")]
        public string FormNameEN { get; set; }

        [StringLength(200)]
        [Column("form_name_vn")]
        [Comment("單據名稱 (VN)")]
        public string FormNameVN { get; set; }

        [StringLength(200)]
        [Column("form_name_es")]
        [Comment("單據名稱 (ES)")]
        public string FormNameES { get; set; }

        [StringLength(200)]
        [Column("form_name_cs")]
        [Comment("單據名稱 (CS)")]
        public string FormNameCS { get; set; }

        [StringLength(50)]
        [Column("application_menu_key")]
        [Comment("填单页面MenuKey")]
        public string ApplicationMenuKey { get; set; }

        [StringLength(50)]
        [Column("sign_menu_key")]
        [Comment("签核页面MenuKey")]
        public string SignMenuKey { get; set; }

        [StringLength(20)]
        [Column("no_format")]
        [Comment("单号格式")]
        public string NoFormat { get; set; }

        [StringLength(1)]
        [Column("valid")]
        [Comment("是否启用")]
        public string Valid { get; set; }
    }
}

