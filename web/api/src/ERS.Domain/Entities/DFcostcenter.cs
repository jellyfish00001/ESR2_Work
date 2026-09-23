using System;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities;

namespace ERS.Entities
{
    [Table("df_costcenter")]
    public class DFcostcenter : Entity<Guid>
    {
        public string kostl { get; set; }
        public DateTime? datbi { get; set; }
        public DateTime? datab { get; set; }
        public string bukrs { get; set; }
        public string ktext_cc { get; set; }
        public string ltext_cc { get; set; }
        public string batch_id { get; set; }
        public int? version_id { get; set; }
        public DateTime? updt { get; set; }
        public string prctr { get; set; }
        public string bkzkp { get; set; }
    }
}