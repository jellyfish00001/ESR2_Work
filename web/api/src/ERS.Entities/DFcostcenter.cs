using Volo.Abp.Domain.Entities;

namespace ERS.Entities
{
    public class DFcostcenter : IEntity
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

        // Implementation of IEntity
        public object[] GetKeys()
        {
            return new object[] { kostl };
        }
    }
}