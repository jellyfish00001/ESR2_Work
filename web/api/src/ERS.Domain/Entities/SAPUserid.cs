using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("sap_userid")]
    public class SAPUserid : SuperBaseEntity
    {
        [StringLength(12)]
        [Comment("User Name in User Master Record")]
        [Column("bname")]
        public string Bname { get; set; }

        [StringLength(12)]
        [Comment("HR Employee ID")]
        [Column("accnt")]
        public string Accnt { get; set; }

        [StringLength(80)]
        [Comment("Full Name")]
        [Column("name_text")]
        public string NameText { get; set; }
        
        [StringLength(40)]
        [Comment("Department")]
        [Column("department")]
        public string Department { get; set; }
        
        [Comment("User Lock Status")]
        [Column("uflag")]
        public int? Uflag { get; set; }
        
        [StringLength(20)]
        [Comment("Function Group")]
        [Column("functiongroup")]
        public string FunctionGroup { get; set; }
        
        [StringLength(20)]
        [Comment("Sub User Category")]
        [Column("subusercategory")]
        public string SubUserCategory { get; set; }
    }
}