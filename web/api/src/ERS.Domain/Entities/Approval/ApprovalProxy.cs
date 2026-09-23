using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ERS.Entities.Approval
{
    /// <summary>
    /// 代理人配置清單
    /// </summary>
    [Table("approval_proxy")] 
    public class ApprovalProxy : BaseEntity
    {
        [StringLength(10)]
        [Required]
        [Comment("系統")]
        public string system { get; set; }

        [StringLength(20)]
        [Required]
        [Comment("被代理人工號")]
        public string requesid { get; set; }

        [StringLength(50)]
        [Comment("被代理人姓名")]
        [Column("reques_name")]
        public string RequesName  { get; set; }

        [StringLength(20)]
        [Required]
        [Comment("代理人工號")]
        public string proxyid { get; set; }

        [StringLength(50)]
        [Comment("代理人姓名")]
        [Column("proxy_name")]
        public string ProxyName { get; set; }

        public virtual DateTime? sdate { get; set; }
        public virtual DateTime? edate { get; set; }
        public virtual bool isproxy { get; set; }
    }
}
