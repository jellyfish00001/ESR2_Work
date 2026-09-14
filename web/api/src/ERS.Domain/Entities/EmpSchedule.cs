using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace ERS.Entities
{
     [Table("emp_schedule")]
    public class EmpSchedule : BaseEntity
    {
        [StringLength(5)]
        [Comment("bu(例wsd/wt)")]
        [Column("bu")]
        public string bu { get; set; }

        [StringLength(4)]
        [Comment("bg(例cpbg/ebg)")]
        [Column("bg")]
        public string bg { get; set; }

        [StringLength(6)]
        [Comment("site id(例whc/wks/wzs)")]
        [Column("site")]
        public string site { get; set; }

        [StringLength(4)]
        [Comment("廠別代碼")]
        [Column("plant")]
        public string plant { get; set; }

        [StringLength(10)]
        [Comment("上班地代碼")]
        [Column("location")]
        public string location { get; set; }

        [StringLength(12)]
        [Comment("員工工號")]
        [Column("emplid")]
        public string emplid { get; set; }

        [StringLength(6)]
        [Comment("部門代碼")]
        [Column("deptid")]
        public string deptid { get; set; }
        
        [Comment("基準日期")]
        [Column("baseline_date")]
        public DateTime baseline_date { get; set; }

        [StringLength(16)]
        [Comment("schedule_id")]
        [Column("schedule_id")]
        public string schedule_id { get; set; }

        [StringLength(10)]
        [Comment("shift_id")]
        [Column("shift_id")]
        public string shift_id { get; set; }

        [StringLength(10)]
        [Comment("shift_type")]
        [Column("shift_type")]
        public string shift_type { get; set; }
        
        [Comment("shift_start_datetime")]
        [Column("shift_start_datetime")]
        public DateTime? shift_start_datetime { get; set; }

        [Comment("shift_end_datetime")]
        [Column("shift_end_datetime")]
        public DateTime? shift_end_datetime { get; set; }

        [Comment("scheduled_hours")]
        [Column(TypeName = "decimal(4, 2)")]
        public decimal? scheduled_hours { get; set; }

        [Comment("meal_start_datetime")]
        [Column("meal_start_datetime")]
        public DateTime? meal_start_datetime { get; set; }

        [Comment("meal_end_datetime")]
        [Column("meal_end_datetime")]
        public DateTime? meal_end_datetime { get; set; }

        [Comment("meal_hours")]
        [Column(TypeName = "decimal(4, 2)")]
        public decimal? meal_hours { get; set; }

        [StringLength(30)]
        [Comment("shift_descr")]
        [Column("shift_descr")]
        public string? shift_descr { get; set; }
        
    }
}