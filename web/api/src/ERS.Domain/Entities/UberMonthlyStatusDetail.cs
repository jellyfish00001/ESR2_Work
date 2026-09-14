using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("uber_monthly_status_detail")]
    public class UberMonthlyStatusDetail : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Comment("檔案編號")]
        [StringLength(100)]
        public string fileRno { get; set; }

        [Comment("狀態 True: 符合 False: 不符合")]
        [StringLength(20)]
        public bool? status { get; set; }

        [Comment("Uber 日結 tripid")]
        [Column("day_tripid")]
        [StringLength(100)]
        public string DayTripId { get; set; }

        [Comment("Uber 月結 tripid")]
        [Column("month_tripid")]
        [StringLength(100)]
        public string MonthTripId { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Comment("日結 交易金額（本位幣）")]
        public decimal? Day_TransactionAmountInHomeCurrency { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Comment("月結 交易金額（本位幣）")]
        public decimal? Month_TransactionAmountInHomeCurrency { get; set; }

        [Comment("單號")]
        [StringLength(20)]
        public string rno { get; set; }

        [Comment("簽核狀態")]
        [StringLength(20)]
        public string signStatus { get; set; }

        [Comment("下車日期")]
        public DateTime? DropOffDate { get; set; }

        [Comment("乘客Email")]
        [Column("email")]
        [StringLength(50)]
        public string Email { get; set; }

        [Comment("方案")]
        [Column("program")]
        [StringLength(30)]
        public string Program { get; set; }

        [Comment("費用歸屬部門")]
        [Column("expenseCode")]
        [StringLength(30)]
        public string expenseCode { get; set; }

        [Comment("是否在列表中")]
        public bool? islist { get; set; }
    }
}