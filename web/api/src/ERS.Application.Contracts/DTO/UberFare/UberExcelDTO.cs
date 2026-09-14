using System;

namespace ERS.DTO.UberFare
{

    public class UberExcelDTO
    {
        // 自定义 ExcelColumn 特性，用于标注 Excel 列对应的属性
        [System.AttributeUsage(System.AttributeTargets.Property)] // 限制只能用于属性
        public class ExcelColumnAttribute : System.Attribute
        {
            public int Index { get; } // Excel列索引

            public ExcelColumnAttribute(int index)
            {
                Index = index; // 初始化列索引
            }
        }

        [ExcelColumn(0)]
        public string trip_id { get; set; }  // 行程 / Uber Eats 優食交易 ID

        [ExcelColumn(1)]
        public DateTime? transaction_timestamp { get; set; }  // 交易时间戳 (UTC)

        [ExcelColumn(2)]
        public DateTime? request_date_utc { get; set; }  // 预约日期 (UTC)

        [ExcelColumn(3)]
        public string request_time_utc { get; set; }  // 预约时间 (UTC)

        [ExcelColumn(4)]
        public DateOnly? request_date { get; set; }  // 预约日期 (本地)

        [ExcelColumn(5)]
        public string request_time { get; set; }  // 预约时间 (本地)

        [ExcelColumn(6)]
        public DateTime? drop_off_date_utc { get; set; }  // 下车日期 (UTC)

        [ExcelColumn(7)]
        public string drop_off_time_utc { get; set; }  // 下车时间 (UTC)

        [ExcelColumn(8)]
        public DateTime? drop_off_date { get; set; }  // 下车日期 (本地时间)

        [ExcelColumn(9)]
        public string drop_off_time { get; set; }  // 下车时间 (本地时间)

        [ExcelColumn(10)]
        public string request_tzone_offset_from_utc { get; set; }  // 时区偏移与 UTC 的差值

        [ExcelColumn(11)]
        public string first_name { get; set; }  // 名字

        [ExcelColumn(12)]
        public string last_name { get; set; }  // 姓氏

        [ExcelColumn(13)]
        public string email { get; set; }  // 电子邮件

        [ExcelColumn(14)]
        public string employee_id { get; set; }  // 员工 ID

        [ExcelColumn(15)]
        public string group { get; set; }  // 群組

        [ExcelColumn(16)]
        public string service { get; set; }  // 服务

        [ExcelColumn(17)]
        public string program { get; set; }  // 方案

        [ExcelColumn(18)]
        public string city { get; set; }  // 城市

        [ExcelColumn(19)]
        public string contury { get; set; }  // 國家

        [ExcelColumn(20)]
        public decimal? distance { get; set; }  // 距离 (英里)

        [ExcelColumn(21)]
        public int? duration { get; set; }  // 总时间 (分钟)

        [ExcelColumn(22)]
        public string pickup_address { get; set; }  // 上车地址

        [ExcelColumn(23)]
        public string drop_off_address { get; set; }  // 下车地址

        [ExcelColumn(24)]
        public string expense_code { get; set; }  // 费用代码

        /// <summary>
        /// Excel Z (欄)
        /// </summary>
        [ExcelColumn(25)]
        public string expense_memo { get; set; }  // 费用备注

        [ExcelColumn(26)]
        public string payment_method { get; set; }  // 付款方式

        [ExcelColumn(27)]
        public string transaction_type { get; set; }  // 交易类型 (例如：行程、优食等)

        [ExcelColumn(28)]
        public decimal? fare_in_local_currency_uber { get; set; }  // Uber 淨行程費用（當地貨幣)

        [ExcelColumn(29)]
        public decimal? discount_in_local_currency_uber { get; set; }  // Uber 優惠/折扺 (當地貨幣)

        [ExcelColumn(30)]
        public decimal? taxes_in_local_currency_uber { get; set; }  // Uber 行程費用的稅金總額（當地幣別）

        [ExcelColumn(31)]
        public decimal? total_trip_cost_Uber_local_currency_uber { get; set; }  // Uber 總行程費用（當地幣別）

        [ExcelColumn(32)]
        public decimal? driver_receipt_net_local_currency { get; set; } // 職業駕駛行程費用淨額（當地貨幣）

        [ExcelColumn(33)]
        public decimal? tip_in_local_currency { get; set; }  // 小费 (当地货币)

        [ExcelColumn(34)]
        public decimal? driver_receip_local_currency_fee { get; set; } //職業駕駛行程費用的稅金總額（當地貨幣）

        [ExcelColumn(35)]
        public decimal? driver_receip_local_currency_total { get; set; } //職業駕駛行程費用總額（當地貨幣）

        [ExcelColumn(36)]
        public decimal? other_amount_local_currency { get; set; } // 其他費用(當地貨幣)

        [ExcelColumn(37)]
        public decimal? total_trip_cost_local_currency { get; set; }  // 總行程費用（當地貨幣）

        [ExcelColumn(38)]
        public decimal? taxes_in_home_currency { get; set; }  // 稅金總額（當地貨幣）

        [ExcelColumn(39)]
        public decimal?  guest_payments_local_currency { get; set; } //員工/賓客付款（當地幣別）

        [ExcelColumn(40)]
        public decimal? transaction_amt_in_local { get; set; }  // 交易金額（當地貨幣）

        [ExcelColumn(41)]
        public decimal? membership_local_currency { get; set; } //會員優惠 (當地貨幣)

        /// <summary>
        /// Excel AQ
        /// </summary>
        [ExcelColumn(42)]
        public string local_currency_code { get; set; }  // 當地貨幣代碼

        [ExcelColumn(43)]
        public decimal? tip_TW_local_currency { get; set; } // 小費(TWD)

        [ExcelColumn(44)]
        public decimal? total_trip_cost_TW_home_currency { get; set; }  // 總行程費用：TWD

        [ExcelColumn(45)]
        public decimal? taxes_TW { get; set; }  // 總稅金：TWD

        [ExcelColumn(46)]
        public decimal? guest_payments_TW { get; set; } //員工/賓客付款（TWD 幣別）

        /// <summary>
        /// Excel AV
        /// </summary>
        [ExcelColumn(47)]
        public decimal? transaction_amt_TW { get; set; }  // 交易金額：TWD

        [ExcelColumn(48)]
        public string trip_receipt_id { get; set; }  // Uber 行程費用收據編號

        [ExcelColumn(49)]
        public DateTime? trip_receipt_date { get; set; }  // Uber 行程費用收據日期

        [ExcelColumn(50)]
        public string trip_receipt_link { get; set; }  // Uber 行程費用收據連結

        [ExcelColumn(51)]
        public string trip_receipt_file_name { get; set; }  // Uber 行程費用收據檔案名稱

        [ExcelColumn(52)]
        public string driver_receipt_id { get; set; }  //職業駕駛行程費用收據編號

        [ExcelColumn(53)]
        public DateTime? driver_receipt_date { get; set; }  // 職業駕駛行程費用收據日期

        [ExcelColumn(54)]
        public string driver_receipt_link { get; set; }  // 職業駕駛行程費用收據連結

        [ExcelColumn(55)]
        public string deiver_receipt_file_name { get; set; }  // 職業駕駛行程費用收據檔案名稱

        [ExcelColumn(56)]
        public string driver_tax_id { get; set; }  // 職業駕駛稅號

        [ExcelColumn(57)]
        public string driver_name { get; set; }  // 職業駕駛姓名

        [ExcelColumn(58)]
        public string driver_address_zip { get; set; }  // 職業駕駛地址和郵遞區號

        [ExcelColumn(59)]
        public string IsGroupOrder { get; set; }

        [ExcelColumn(60)]
        public string completion_type { get; set; }  // 完成类型

        [ExcelColumn(61)]
        public string cancellation_type { get; set; }  // 取消类型

        [ExcelColumn(62)]
        public decimal? estimated_service_and_tech_fee { get; set; }  // 预计服务费和技术费用 (TWD，含税)
    }
}