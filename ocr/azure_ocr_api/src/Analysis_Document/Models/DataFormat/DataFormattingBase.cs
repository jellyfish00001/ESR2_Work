namespace Analysis_Document.Models.DataFormat
{
    public class DataFormattingBase
    {
        public long? id { get; set; }
        public string? model_id { get; set; }
        public string? source_keyname { get; set; }
        public string? target_keyname { get; set; }
        public string? rule_name { get; set; }
        public string? split_by { get; set; }
        public string? number_of_split { get; set; }
        public string? source_format { get; set; }
        public string? target_format { get; set; }
        public string? string_length { get; set; }
        public string? create_user { get; set; }
        public DateTime? create_time { get; set; }

    }
}