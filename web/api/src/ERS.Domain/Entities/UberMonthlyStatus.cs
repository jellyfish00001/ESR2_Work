using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities
{
    [Table("uber_monthly_status")]
    public class UberMonthlyStatus : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [Comment("檔案編號")]
        [StringLength(100)]
        public string fileRno { get; set; }

        [Comment("檔案名稱")]
        [Column("fileName")]
        [StringLength(100)]
        public string FileName { get; set; }

        [Comment("月結月份")]
        [Column("monthly")]
        [StringLength(20)]
        public string monthly { get; set; }

        [StringLength(200)]
        [Comment("minio 路徑")]
        public string path { get; set; }

        [StringLength(20)]
        [Comment("比對狀態")]
        public string status { get; set; }
    }
}