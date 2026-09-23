namespace Analysis_Document.Models
{
public class ErsResult
{
    public string? rno { get; set; }
    public int? item { get; set; }
    public string? file_type { get; set; }
    public string? file_name { get; set; }
    public string? customer_tax_id { get; set; }
    public string? invoice_date { get; set; }
    public string? invoice_id { get; set; }
    public int invoice_total { get; set; }=0;
    public string? items { get; set; }
    public int sub_total { get; set; }=0;
    public int total_tax { get; set; }=0;
    public string? vendor_name { get; set; }
    public string? vendor_tax_id { get; set; }
    public int customer_tax_id_compare_result { get; set; } =0;
    public int invoice_date_compare_result { get; set; }=0;
    public int invoice_id_compare_result { get; set; }=0;
    public int invoice_total_compare_result { get; set; }=0;
    public int sub_total_compare_result { get; set; }=0;
    public int total_tax_compare_result { get; set; }=0;
    public int vendor_tax_id_compare_result { get; set; }=0;
    public int total_sub_tax_compare_result { get; set; }=0;
    public int total_max_compare_result { get; set; }=0;
    public DateTime? minio_request_time { get; set; }
    public DateTime? minio_response_time { get; set; }
    public DateTime? ocr_request_time { get; set; }
    public DateTime? ocr_response_time { get; set; }
    public DateTime? compare_complete_time { get; set; }
    public DateTime? savetime { get; set; }
    public string? ocr_content { get; set; }
}
}