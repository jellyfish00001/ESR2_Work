namespace Analysis_Document.Models
{
    public class AnalysisResult
    {
        public string? com_model_id { get; set; }
        public string? model_id { get; set; }
        public string? file_id { get; set; }
        public List<KeyValue>? analysis_result { get; set; }
        public string? minio_file_path { get; set; }
        public DateTime? requesttime { get; set; }
        public DateTime? ocr_start_time { get; set; }
        public DateTime? ocr_completed_time { get; set; }
        public DateTime? minio_start_time { get; set; }
        public DateTime? minio_completed_time { get; set; }
        public DateTime? savetime { get; set; }
        public string? userid { get; set; }
        public string? ocr_content { get; set; }
        public double? confidence { get; set; }
    }
}