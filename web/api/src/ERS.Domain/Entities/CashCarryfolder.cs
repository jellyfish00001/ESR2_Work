using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("cash_carryfolder")]
    public class CashCarryfolder : BaseEntity
    {
        public void SetId(Guid id)
        {
            Id = id;
        }

        [StringLength(200)]
        [Column("folder")]
        [Comment("folder 資料夾名稱")]
        public string Folder { get; set; }

        [StringLength(200)]
        [Column("file_name")]
        [Comment("file_name 檔案相關名稱")]
        public string FileName { get; set; }
    }
}

