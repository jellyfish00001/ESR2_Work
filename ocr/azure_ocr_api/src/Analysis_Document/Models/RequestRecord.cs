namespace Analysis_Document.Models
{
    public class RequestRecord
    {
        public string? file_id { get; set; }
        public string? file_name { get; set; }
        public string? request_region { get; set; }
        public string? request_type { get; set; }
        public string? request_clientid { get; set; }
        public string? com_model_id { get; set; }
        public string? model_id { get; set; }
        public DateTime? request_time { get; set; }
        public string? step { get; set; }
        public DateTime? save_time { get; set; }
        public string? user_id { get; set; }
        public string? return_script { get; set; }
    }


}