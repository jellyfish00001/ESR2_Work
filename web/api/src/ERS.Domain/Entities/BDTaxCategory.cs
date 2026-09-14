using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("bd_tax_category")]
    public class BDTaxCategory : SuperBaseEntity
    {
        [StringLength(10)]
        [Comment("公司代碼")]
        public string company_sap { get; set; }

        [StringLength(20)]
        [Comment("稅金代碼")]
        public string tax_code { get; set; }
        
        [StringLength(10)]
        [Comment("稅金類型")]
        public string tax_category { get; set; }

        [StringLength(200)]
        [Comment("稅金類型描述")]
        public string description { get; set; }
    }
}
