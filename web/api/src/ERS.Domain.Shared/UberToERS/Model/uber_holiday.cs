using System;

namespace ERS.UberToERS.Model
{

    /// <summary>
    /// 國定假日
    /// </summary>
    public class uber_holiday
    {
        //[Comment("holiday_schedule")]
        public string HolidaySchedule { get; set; }

        //[Comment("holiday_schedule_descr")]
        public string HolidayScheduleDescr { get; set; }

        //[Comment("holiday_date")]
        public DateTime? HolidayDate { get; set; }

        //[Comment("holiday_descr")]
        public string HolidayDescr { get; set; }

        //[Comment("假日類型")]
        public string HolidayType { get; set; }

        //[Comment("假日類型描述")]
        public string HolidayTypeDescr { get; set; }

    }
}
