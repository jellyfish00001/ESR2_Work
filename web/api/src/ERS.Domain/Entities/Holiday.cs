using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("holiday")]
    public class Holiday : BaseEntity
    {
        [StringLength(6)]
        [Comment("holiday_schedule")]
        [Column("holiday_schedule")]
        public string HolidaySchedule { get; set; }

        [StringLength(30)]
        [Comment("holiday_schedule_descr")]
        [Column("holiday_schedule_descr")]
        public string HolidayScheduleDescr { get; set; }

        [Comment("holiday_date")]
        [Column("holiday_date")]
        public DateTime? HolidayDate { get; set; }

        [StringLength(30)]
        [Comment("holiday_descr")]
        [Column("holiday_descr")]
        public string HolidayDescr { get; set; }

        [StringLength(4)]
        [Comment("假日類型")]
        [Column("holiday_type")]
        public string HolidayType { get; set; }

        [StringLength(30)]
        [Comment("假日類型描述")]
        [Column("holiday_type_descr")]
        public string HolidayTypeDescr { get; set; }
        
    }
}
