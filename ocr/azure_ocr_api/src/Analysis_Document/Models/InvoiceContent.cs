namespace Analysis_Document.Models
{
    public class InvoiceContent
    {
        public string? file_id { get; set; } //遞增生成22碼
        public string? client_id { get; set; }
        public string? model_id { get; set; }
        public string? model_type { get; set; }
        public string? file_type { get; set; }
        public string? file_name { get; set; }
        public string? file_result_id { get; set; } //invoiceId+invoiceDate+customerTaxId
        public string? invoice_title { get; set; }
        public string? machine_no { get; set; }
        public string? invoice_code { get; set; }
        public string? invoice_id { get; set; }
        public string? invoice_date { get; set; }
        public string? verification_code { get; set; }
        public string? buyer_name { get; set; }
        public string? buyer_tax_id { get; set; }
        public string? buyer_address { get; set; }
        public string? buyer_bank_and_account { get; set; }
        public string? password_area { get; set; }
        public string? seller_name { get; set; }
        public string? seller_tax_id { get; set; }
        public string? seller_address { get; set; }
        public string? seller_bank_and_account { get; set; }
        public string? items { get; set; }
        public string sub_amount{ get; set; }
        public string tax_amount{ get; set; }
        public string amount{ get; set; }
        public string? amount_cn { get; set; }
        public string? payee { get; set; }
        public string? reviewer { get; set; }
        public string? invoice_issuer { get; set; }
        public string? seller_seal { get; set; }
        public string? seller_tax_id_in_seal { get; set; }
        public string? remark { get; set; }
        public string? file_save_path { get; set; }
        public string? ocr_content { get; set; }
        public DateTime? request_time { get; set; }
        public DateTime? ocr_start_time { get; set; }
        public DateTime? ocr_completed_time { get; set; }
        public DateTime? minio_start_time { get; set; }
        public DateTime? minio_completed_time { get; set; }
        public DateTime? save_time { get; set; }
        public double? confidence { get; set; }
    }
}