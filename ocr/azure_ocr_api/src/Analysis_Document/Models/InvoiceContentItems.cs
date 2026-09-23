namespace Analysis_Document.Models
{
    public class InvoiceContentItems
    {
        public string? file_id { get; set; } //遞增生成22碼
        public string? file_result_id { get; set; }
        public string? item_no { get; set; }
        public string? item_name { get; set; }
        public double? item_unit { get; set; }
        public int? item_quantity { get; set; }
        public double? unit_price { get; set; }
        public double? amount { get; set; }
        public double? tax_rate { get; set; }
        public double? tax_amount { get; set; }
    }
}