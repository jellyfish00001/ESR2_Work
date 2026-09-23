using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    /// <summary>
    /// 載具條碼拋送 Airflow（pub_airflow_barcode）
    /// </summary>
    [Table("pub_airflow_barcode")]
    [Index(nameof(emplid), Name = "pub_airflow_barcode_idx_emplid")]
    public class PubAirflowBarcode : SuperBaseEntity
    {
        [Required]
        [StringLength(20)]
        [Comment("員工代號（來自 ar_sys_barcode.emplid）")]
        public string emplid { get; set; }

        [Required]
        [StringLength(20)]
        [Comment("載具條碼（來自 ar_sys_barcode.barcode_id）")]
        public string barcodeid { get; set; }
    }
}
