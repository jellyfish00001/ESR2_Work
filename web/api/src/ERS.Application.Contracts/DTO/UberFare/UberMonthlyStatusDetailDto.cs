using System;

namespace ERS.DTO.UberFare
{
    public class UberMonthlyStatusDetailDto
    {
        public string fileRno { get; set; }
        public bool? status { get; set; }
        public string DayTripId { get; set; }
        public string MonthTripId { get; set; }
        public decimal? Day_TransactionAmountInHomeCurrency { get; set; }
        public decimal? Month_TransactionAmountInHomeCurrency { get; set; }
        public string signStatus { get; set; }
        public DateTime? DropOffDate { get; set; }
        public string Email { get; set; }
        public string Program { get; set; }
        public string expenseCode { get; set; }
        public bool? islist { get; set; }
        public string company { get; set; }
        public string rno { get; set; }
    }
}
