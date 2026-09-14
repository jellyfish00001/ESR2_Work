using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ERS.Entities.Uber
{
    [Table("uber_witravel_signlist")]
    public class UberWitravelSignlist : SuperBaseEntity
    {
        [StringLength(100)]
        [Column("trip_id")]
        [Comment("Trip/Eats ID")]
        public string TripId { get; set; }

        [StringLength(1)]
        [Column("status_code")]
        public string StatusCode { get; set; }

        [StringLength(20000)]
        [Column("status_name")]
        public string StatusName { get; set; }

        [StringLength(13)]
        [Column("uber_form_number")]
        public string UberFormNumber { get; set; }

        [StringLength(11)]
        [Column("emplid")]
        public string EmplId { get; set; }

        [StringLength(10)]
        [Column("expense_code")]
        public string ExpenseCode { get; set; }

        [Column("uber_form_apply_date")]
        public DateTime? UberFormApplyDate { get; set; }

        [StringLength(20000)]
        [Column("reject_reason")]
        public string RejectReason { get; set; }
    }
}