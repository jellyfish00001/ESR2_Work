using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("emp_clockevent")]
    public class EmpClockevent : BaseEntity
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

        [StringLength(20)]
        [Comment("基準日期")]
        [Column("baseline_date")]
        public string baseline_date { get; set; }

        [StringLength(10)]
        [Comment("刷進日期")]
        [Column("f_punch_date")]
        public string f_punch_date { get; set; }

        [StringLength(8)]
        [Comment("刷進時間")]
        [Column("f_punch_time")]
        public string f_punch_time { get; set; }

        [StringLength(10)]
        [Comment("刷出日期")]
        [Column("l_punch_date")]
        public string l_punch_date { get; set; }

        [StringLength(8)]
        [Comment("刷出時間")]
        [Column("l_punch_time")]
        public string l_punch_time { get; set; }

        [StringLength(8)]
        [Comment("班別定義上班時間")]
        [Column("shift_start_time")]
        public string shift_start_time { get; set; }

        [StringLength(8)]
        [Comment("班別定義下班時間")]
        [Column("shift_end_time")]
        public string shift_end_time { get; set; }

        [Comment("刷卡區間時數")]
        [Column(TypeName = "decimal(3, 1)")]
        public decimal duration { get; set; }
    }
}