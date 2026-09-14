﻿using System;

namespace ERS.UberToERS.Model
{
    public enum transactional_Field
    {
        trip_id,
        transaction_timestamp,
        request_date_utc,
        request_time_utc,
        request_date,
        request_time,
        drop_off_date_utc,
        drop_off_time_utc,
        drop_off_date,
        drop_off_time,
        request_tzone_offset_from_utc,
        first_name,
        last_name,
        email,
        employee_id,
        group,
        service,
        program,
        city,
        country,
        distance,
        duration,
        pickup_address,
        drop_off_address,
        expense_code,
        expense_memo,
        invoices,
        payment_method,
        transaction_type,
        fare_in_local_currency,
        taxes_in_local_currency,
        tip_in_local_currency,
        transaction_amt_in_local_curr,
        local_currency_code,
        fare_in_home_currency,
        taxes_in_home_currency,
        tip_in_home_currency,
        transaction_amt_in_home_curr,
        estimated_service_and_tech_fee,
        pay_by_emp_guest_in_local_curr,
        pay_by_emp_guest_in_org_curr
    }

    /// <summary>
    /// 依據 uber_transactional_day  轉 Model class
    /// </summary>
    public class uber_transactional_day
    {
        public Guid? Id { get; set; }

        //[Column("trip_id")]
        //[Comment("Trip/Eats ID")]
        public string trip_id { get; set; }

        //[Column("transaction_timestamp")]
        //[Comment("交易時間戳 （UTC）")]
        public DateTimeOffset? transaction_timestamp { get; set; }

        //[Column("request_date_utc")]
        //[Comment("预约日期 （UTC）")]
        public DateTime? request_date_utc { get; set; }

        //[StringLength(10)]
        //[Column("request_time_utc")]
        //[Comment("预约時間 （UTC）")]
        public string? request_time_utc { get; set; }

        //[Column("request_date")]
        //[Comment("预约日期 （本地）")]
        public DateTime? request_date { get; set; }

        //[StringLength(10)]
        //[Column("request_time")]
        //[Comment("预约時間 （本地）")]
        public string? request_time { get; set; }

        //[Column("drop_off_date_utc")]
        //[Comment("下车日期 （UTC）")]
        public DateTimeOffset? drop_off_date_utc { get; set; }

        //[StringLength(10)]
        //[Column("drop_off_time_utc")]
        //[Comment("下车時間 （UTC）")]
        public string? drop_off_time_utc { get; set; }

        //[Column("drop_off_date")]
        //[Comment("下车日期 （當地）")]
        public DateTime? drop_off_date { get; set; }

        //[StringLength(10)]
        //[Column("drop_off_time")]
        //[Comment("下车時間 （當地）")]
        public string? drop_off_time { get; set; }

        //[StringLength(6)]
        //[Column("request_tzone_offset_from_utc")]
        //[Comment("請求與UTC的時區偏移量")]
        public string? request_tzone_offset_from_utc { get; set; }

        //[StringLength(50)]
        //[Column("first_name")]
        //[Comment("名字")]
        public string? first_name { get; set; }

        //[StringLength(50)]
        //[Column("last_name")]
        //[Comment("姓")]
        public string? last_name { get; set; }

        //[StringLength(50)]
        //[Column("email")]
        //[Comment("電子郵件")]
        public string? email { get; set; }

        //[StringLength(11)]
        //[Column("employee_id")]
        //[Comment("員工ID")]
        public string? employee_id { get; set; }

        //[StringLength(50)]
        //[Column("service")]
        //[Comment("服務")]
        public string? service { get; set; }

        //[StringLength(50)]
        //[Column("city")]
        //[Comment("城市")]
        public string? city { get; set; }

        //[Column("distance")]
        //[Comment("距離 （mi）")]
        public decimal? distance { get; set; }

        //[Column("duration")]
        //[Comment("总時間 （min）")]
        public long? duration { get; set; }

        //[StringLength(200)]
        //[Column("pickup_address")]
        //[Comment("上车位址")]
        public string? pickup_address { get; set; }

        //[StringLength(200)]
        //[Column("drop_off_address")]
        //[Comment("下车位址")]
        public string? drop_off_address { get; set; }

        //[StringLength(10)]
        //[Column("expense_code")]
        //[Comment("費用代碼")]
        public string? expense_code { get; set; }

        //[StringLength(200)]
        //[Column("expense_memo")]
        //[Comment("費用備忘錄")]
        public string? expense_memo { get; set; }

        //[StringLength(500)]
        //[Column("invoices")]
        //[Comment("發票")]
        public string? invoices { get; set; }

        //[StringLength(20)]
        //[Column("program")]
        //[Comment("方案")]
        public string? program { get; set; }

        //[Required]
        //[StringLength(6)]
        //[Column("group")]
        //[Comment("群")]
        public string? group { get; set; }

        //[StringLength(50)]
        //[Column("payment_method")]
        //[Comment("付款方式")]
        public string? payment_method { get; set; }

        //[StringLength(50)]
        //[Column("transaction_type")]
        //[Comment("交易類型")]
        public string? transaction_type { get; set; }

        //[Column("fare_in_local_currency")]
        //[Comment("以當地貨幣計算的票價（不含稅）")]
        public decimal? fare_in_local_currency { get; set; }

        //[Column("taxes_in_local_currency")]
        //[Comment("以當地貨幣表示的稅費")]
        public decimal? taxes_in_local_currency { get; set; }

        //[Column("tip_in_local_currency")]
        //[Comment("以當地貨幣打賞")]
        public decimal? tip_in_local_currency { get; set; }

        //[Column("transaction_amount_in_local_currency")]
        //[Comment("以當地貨幣表示的交易金額（含稅）")]
        public decimal? transaction_amount_in_local_currency { get; set; }

        //[StringLength(6)]
        //[Column("local_currency_code")]
        //[Comment("本地貨幣代碼")]
        public string? local_currency_code { get; set; }

        //[Column("fare_in_home_currency")]
        //[Comment("以本國貨幣計算的票價（不含稅）")]
        public decimal? fare_in_home_currency { get; set; }

        //[Column("taxes_in_home_currency")]
        //[Comment("本幣稅費")]
        public decimal? taxes_in_home_currency { get; set; }

        //[Column("tip_in_home_currency")]
        //[Comment("本幣中的小費")]
        public decimal? tip_in_home_currency { get; set; }

        //[Column("transaction_amount_in_home_currency")]
        //[Comment("以本幣表示的交易金額（含稅）")]
        public decimal? transaction_amount_in_home_currency { get; set; }

        //[Column("estimated_service_and_technology_fee")]
        //[Comment("以本國貨幣計算的預計服務費和技術費用（包括稅費，如有）")]
        public decimal? estimated_service_and_technology_fee { get; set; }

        //[StringLength(20)]
        //[Comment("申请单号")]
        public string? rno { get; set; }

        public string? sign_status { get; set; }

        //[StringLength(50)]
        //[Comment("资料来源文件名")]
        //[Column("file_name")]
        public string? file_name { get; set; }

        //[StringLength(20)]
        //[Comment("公司别")]
        //[Column("company")]
        public string? company { get; set; }

        public decimal? pay_by_emp_guest_in_local_curr { get; set; }  // 員工/賓客付款（當地幣別）
        public decimal? pay_by_emp_guest_in_org_curr { get; set; }  // 員工/賓客付款（TWD 幣別）
    }

    public class uber_transactional_CommDB
    {
        public Guid id { get; set; }
        public string rno { get; set; }  // 申请单号
        public string sign_status { get; set; }  // 签核状态(P,已送单;A,已签核;R,已驳回)
        public DateTime? mdate { get; set; }  // 修改時間
        public DateTime? cdate { get; set; }  // 新增時間
        public string cuser { get; set; }  // 新增者
        public string muser { get; set; }  // 修改者
        public bool isdeleted { get; set; }  // 是否刪除
        public string file_name { get; set; }  // 资料来源文件名
    }

    /// <summary>
    //  *** 不可隨意添加或修改順序，會引響 CsvInsDB ***
    /// </summary>
    public class uber_transactional
    {
        public string trip_id { get; set; }  // Trip/Eats ID
        public DateTime? transaction_timestamp { get; set; }  // 交易時間戳 （UTC）
        public DateOnly? request_date_utc { get; set; }  // 预约日期 （UTC）
        public string request_time_utc { get; set; }  // 预约時間 （UTC）
        public DateOnly? request_date { get; set; }  // 预约日期 （本地）
        public string request_time { get; set; }  // 预约時間 （本地）
        public DateTime? drop_off_date_utc { get; set; }  // 下车日期 （UTC）
        public string drop_off_time_utc { get; set; }  // 下车時間 （UTC）
        public DateOnly? drop_off_date { get; set; }  // 下车日期 （當地）
        public string drop_off_time { get; set; }  // 下车時間 （當地）
        public string request_tzone_offset_from_utc { get; set; }  // 請求與UTC的時區偏移量
        public string first_name { get; set; }  // 名字
        public string last_name { get; set; }  // 姓
        public string email { get; set; }  // 電子郵件
        public string employee_id { get; set; }  // 員工ID
        public string service { get; set; }  // 服務
        public string city { get; set; }  // 城市
        public decimal? distance { get; set; }  // 距離 （mi）
        public int duration { get; set; }  // 总時間 （min）
        public string pickup_address { get; set; }  // 上车位址
        public string drop_off_address { get; set; }  // 下车位址
        public string expense_code { get; set; }  // 費用代碼
        public string expense_memo { get; set; }  // 費用備忘錄
        public string invoices { get; set; }  // 發票
        public string program { get; set; }  // 方案
        public string group { get; set; }  // 群
        public string payment_method { get; set; }  // 付款方式
        public string transaction_type { get; set; }  // 交易類型
        public decimal? fare_in_local_currency { get; set; }  // 以當地貨幣計算的票價（不含稅）
        public decimal? taxes_in_local_currency { get; set; }  // 以當地貨幣表示的稅費
        public decimal? tip_in_local_currency { get; set; }  // 以當地貨幣打賞
        public decimal? transaction_amt_in_local_curr { get; set; }  // 以當地貨幣表示的交易金額（含稅）
        public string local_currency_code { get; set; }  // 本地貨幣代碼
        public decimal? fare_in_home_currency { get; set; }  // 以本國貨幣計算的票價（不含稅）
        public decimal? taxes_in_home_currency { get; set; }  // 本幣稅費
        public decimal? tip_in_home_currency { get; set; }  // 本幣中的小費
        public decimal? transaction_amt_in_home_curr { get; set; }  // 以本幣表示的交易金額（含稅）
        public decimal? estimated_service_and_tech_fee { get; set; }  // 以本國貨幣計算的預計服務費和技術費用（包括稅費，如有）
        public decimal? pay_by_emp_guest_in_local_curr { get; set; }  // 員工/賓客付款（當地幣別）
        public decimal? pay_by_emp_guest_in_org_curr { get; set; }  // 員工/賓客付款（TWD 幣別）
    }

    /// <summary>
    /// 國定假日
    /// </summary>
    public class holiday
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
