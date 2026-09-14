namespace Analysis_Document.Models.UIPermission
{
    public class PagePermissions
    {
        public long? id { get; set; }
        public string? page_id { get; set; }
        public string? permissions_type { get; set; }
        public string? create_user { get; set; }
        public DateTime? create_time { get; set; }
        public int? view { get; set; }
        public int? add { get; set; }
        public int? edit { get; set; }
        public int? delete { get; set; }
        public int? download { get; set; }
        public string? page_path { get; set; }
        public int? seq { get; set; }
        public string? icon { get; set; }
    }

    public class PageAuthority
    {
        public string? page_id { get; set; }
        public int? view { get; set; }
        public int? add { get; set; }
        public int? edit { get; set; }
        public int? delete { get; set; }
        public int? download { get; set; }
        public string? page_path { get; set; }
        public int? seq { get; set; }
        public string? icon { get; set; }
        public string? pagegroup { get; set; }
    }
    public class PageId
    {
        public string? page_id { get; set; }
        public int? seq { get; set; }
    }
}