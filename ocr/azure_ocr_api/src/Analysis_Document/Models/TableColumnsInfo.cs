namespace Analysis_Document.Models
{
    public class TableColumnsInfo
    {
        public string? column_name { get; set; }
        public string? data_type { get; set; }
        public int? character_maximum_length { get; set; }
        public string? is_nullable { get; set; }
        public string? column_default { get; set; }
    }
}