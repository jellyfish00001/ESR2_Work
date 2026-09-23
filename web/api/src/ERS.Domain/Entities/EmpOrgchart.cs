using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERS.Entities
{
    [Table("emp_orgchart")]
    public class EmpOrgchart : SuperBaseEntity
    {
        [StringLength(10)]
        [Column("deptid")]
         [Comment("查詢部門")]
        public string deptid { get; set; }

        [StringLength(10)]
        [Column("path_to_root")]
        [Comment("上層部門")]
        public string path_to_root { get; set; }

        [StringLength(1)]
        [Column("cohead_dept")]
        [Comment("cohead部門識別")]
        public string cohead_dept { get; set; }

        [StringLength(11)]
        [Column("managerid")]
        [Comment("部門主管")]
        public string managerid { get; set; }

        [Column("tree_level_num", TypeName = "numeric(2)")]
        [Comment("部門層級")]
        public decimal? tree_level_num { get; set; }

        [StringLength(3)]
        [Column("company")]
        [Comment("公司代碼")]
        public string company { get; set; }

        [StringLength(256)]
        [Column("descr")]
        [Comment("部門描述")]
        public string descr { get; set; }       

        [StringLength(256)]
        [Column("en_descr")]
        [Comment("部門描述(英文)")]
        public string en_descr { get; set; }

        [StringLength(8)]
        [Column("cross_dept_type")]
        [Comment("跨部門報告關係")]
        public string cross_dept_type { get; set; }

        [StringLength(10)]
        [Column("parent_deptid")]
        [Comment("上層部門代碼")]
        public string parent_deptid { get; set; }
    }
}