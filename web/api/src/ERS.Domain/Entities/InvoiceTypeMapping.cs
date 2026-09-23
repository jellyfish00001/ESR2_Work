using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ERS.Entities
{
    /// <summary>
    /// AutoPA發票類型與ERS2.0發票類型mapping
    /// </summary>
    [Table("invoice_type_mapping")]
    [Index(nameof(InvoiceTypeCode),Name = "invoice_type_mapping_type_code_idx")]
    public class InvoiceTypeMapping : SuperBaseEntity
    {
        [Required]
        [StringLength(10)]
        [Column("invoice_type_code")]
        [Comment("我方發票類型代碼")]
        public string InvoiceTypeCode { get; set; }

        [Required]
        [StringLength(30)]
        [Column("external_system_id")]
        [Comment("他方系統ID")]
        public string ExternalSystemId { get; set; }

        [Required]
        [StringLength(30)]
        [Column("external_invoice_type_code")]
        [Comment("他方發票類型代碼")]
        public string ExternalInvoiceTypeCode { get; set; }
    }
}
