using System;
using System.Collections.Generic;

namespace ERS.DTO.UberFare
{
    public class UberMonthFileResultDto
    {
        public string FileName { get; set; } // 檔案名稱
        public DateTime CDate { get; set; } // 檔案上傳時間
        public string fileNameMonth { get; set; } // 月結檔案名稱

        public string Cuser { get; set; } // 檔案上傳者
        public List<CheckStatusDetail> checkUberDay { get; set; } // 狀態
        public int Count { get; set; }       // 該檔案的資料筆數
        public List<UberMonthResultDto> Records { get; set; } // 該檔案分組下的所有資料
    }

    public class CheckStatusDetail
    {
        public bool? status { get; set; } // 狀態
        public string DayTripId { get; set; } // 日結ID
        public string MonthTripId { get; set; } // 月結ID
        public decimal Day_TransactionAmountInHomeCurrency { get; set; } // 日結 交易金額（本位幣）
        public decimal Month_TransactionAmountInHomeCurrency { get; set; } // 月結 交易金額（本位幣）
        public string signStatus { get; set; } // 簽核狀態
        public DateTime? DropOffDate { get; set; } // 下車日期
        public string Email { get; set; } // 乘客Email
        public string Program { get; set; } // 方案
        public string dept { get; set; } // 費用歸屬部門
        public bool? islist { get; set; } // 是否在列表中

    }

    public class UberMonthResultDto
    {
        public string TripId { get; set; }

        public DateTimeOffset? TransactionTimestamp { get; set; }

        public DateTime? RequestDateUtc { get; set; }

        public string RequestTimeUtc { get; set; }

        public DateTime? RequestDate { get; set; }

        public string RequestTime { get; set; }
        public DateTimeOffset? DropOffDateUtc { get; set; }

        public string DropOffTimeUtc { get; set; }

        public DateTime? DropOffDate { get; set; }

        public string DropOffTime { get; set; }

        public string RequestTimezoneOffsetFromUtc { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string EmployeeId { get; set; }

        public string Service { get; set; }

        public string City { get; set; }

        public decimal? Distance { get; set; }

        public long? Duration { get; set; }

        public string PickupAddress { get; set; }

        public string DropOffAddress { get; set; }

        public string ExpenseCode { get; set; }

        public string ExpenseMemo { get; set; }

        public string Invoices { get; set; }

        public string Program { get; set; }

        public string Group { get; set; }

        public string PaymentMethod { get; set; }

        public string TransactionType { get; set; }

        public decimal? FareInLocalCurrency { get; set; }

        public decimal? TaxesInLocalCurrency { get; set; }

        public decimal? TipInLocalCurrency { get; set; }

        public decimal? TransactionAmountInLocalCurrency { get; set; }

        public string LocalCurrencyCode { get; set; }

        public decimal? FareInHomeCurrency { get; set; }

        public decimal? TaxesInHomeCurrency { get; set; }

        public decimal? TipInHomeCurrency { get; set; }

        public decimal? TransactionAmountInHomeCurrency { get; set; }

        public decimal? EstimatedServiceAndTechnologyFee { get; set; }

        public string FileName { get; set; }

        public string Country { get; set; }

    }

}

