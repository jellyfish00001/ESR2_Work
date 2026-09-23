namespace Analysis_Document.Models
{
    public class AnalysisResultItem
    {
        public string? model_id { get; set; }
        public string? file_id { get; set; }
        public string? content_name { get; set; }
        public List<KeyValue>? key_value { get; set; }
        public DateTime? savetime { get; set; }
    }
}