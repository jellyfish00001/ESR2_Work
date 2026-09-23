namespace Analysis_Document.Models.DataFormat
{
    public class RuleBase
    {
        public long? id { get; set; }
        public string? rule_name { get; set; }
        public string? description { get; set; }
        public string? create_user { get; set; }
        public DateTime? create_time { get; set; }
    }
}