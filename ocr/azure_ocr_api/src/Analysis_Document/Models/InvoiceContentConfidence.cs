namespace Analysis_Document.Models
{
    public class InvoiceContentConfidence
    {
        public string? file_id { get; set; } //遞增生成22碼
        public string? file_type { get; set; }
        public string? file_name { get; set; }
        public string? file_result_id { get; set; } //invoiceId+invoiceDate+customerTaxId

        public double overall_confidence { get; set; }
        public double? invoice_title { get; set; }
        public double? machine_no { get; set; }
        public double? invoice_code { get; set; }
        public double? invoice_id { get; set; }
        public double? invoice_date { get; set; }
        public double? verification_code { get; set; }
        public double? buyer_name { get; set; }
        public double? buyer_tax_id { get; set; }
        public double? buyer_address { get; set; }
        public double? buyer_bank_and_account { get; set; }
        public double? password_area { get; set; }
        public double? seller_name { get; set; }
        public double? seller_tax_id { get; set; }
        public double? seller_address { get; set; }
        public double? seller_bank_and_account { get; set; }
        public double? items { get; set; }
        public double sub_amount{ get; set; }
        public double tax_amount{ get; set; }
        public double amount{ get; set; }
        public double? amount_cn { get; set; }
        public double? payee { get; set; }
        public double? reviewer { get; set; }
        public double? invoice_issuer { get; set; }
        public double? seller_seal { get; set; }
        public double? seller_tax_id_in_seal { get; set; }
        public double? remark { get; set; }
    }
}