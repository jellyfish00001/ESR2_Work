using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace ERS.Entities.Bank
{
    [Table("bd_bank_code")]
    public class BDVenderCode : BaseEntity
    {
        [Comment("銀行名稱")]
        [StringLength(50)]
        public string name { get; set; }
        [StringLength(20)]
        public string code { get; set; }
        [Comment("銀行簡稱")]
        [StringLength(20)]
        public string bank_abbr { get; set; }
    }
}